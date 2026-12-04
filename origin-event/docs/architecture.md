# Architecture Notes

## Layering (Clean Architecture)

```
Angular SPA (client/)
      │  HTTP + JWT
      ▼
EventManagement.API          Controllers, auth wiring, DI composition root
      │  depends on ▼
EventManagement.Application  DTOs, service interfaces (use-cases contract)
      │  depends on ▼
EventManagement.Domain       Entities + enums — no external dependencies
      ▲
EventManagement.Infrastructure  EF Core DbContext, Identity, service implementations
```

Dependency direction: API → Application → Domain; Infrastructure implements
Application interfaces and is registered in Program.cs (composition root).
Domain has exactly one pragmatic concession: `ApplicationUser` extends
`IdentityUser` so roles/profile travel with the user entity everywhere.

## Authentication & authorization flow

1. `POST /api/auth/register|login` → Identity validates credentials → `TokenService`
   issues a JWT (2h expiry) with `role` claims.
2. Angular stores the token in `localStorage`; an `HttpInterceptor` attaches it
   as `Authorization: Bearer` on every request.
3. API endpoints use `[Authorize(Roles = "...")]`; ownership checks
   (organiser owns event, participant owns booking) are enforced in services via
   `organiserId` comparisons, not just roles — so Admins bypass ownership but
   Organisers can never touch each other's events.

## Booking / waitlist state machine

```
            capacity available?                full?
book()  ──────────────────────────►  Confirmed │ ──► Waitlisted (queuePosition)
                │                                  │
cancel() ◄──────┴──── frees seat? No: nothing    │ cancel() → removed from queue
                │ Yes: promote first waitlisted  │
                ▼ (notify WaitlistPromotion)     ▼
cancel() ► Cancelled                        Cancelled
Confirmed ──(organiser)──► Attended
```

Business rules enforced:
- Only `Published` events accept bookings.
- Capacity checked transactionally at service level; one ACTIVE booking per
  user/event guaranteed by a filtered unique index
  (`(EventId, ParticipantId)` where `Status <> Cancelled`).
- Event cancellation and updates notify participants (in-app notifications).

## Key decisions

- **SQLite default / SQL Server switchable**: lets mentors run the demo with zero
  installation while keeping the deck's SQL Server/Azure SQL target one config
  value away (`Database:Provider`).
- **Auto-migrate + seed on startup** for the demo; in real pipelines, run
  `dotnet ef database update` as a release step instead.
- **In-app notifications** instead of email (no SMTP dependency for the demo);
  the `INotificationWriter` abstraction makes an email/SMS implementation a
  drop-in later.

## Deployment (Azure App Service path)

1. `az group create` + `az appservice plan create` (B1) + `az webapp create --runtime "DOTNETCORE:8.0"`.
2. Create an Azure SQL database; add its connection string as
   `ConnectionStrings__SqlServer` + `Database__Provider=SqlServer` in App Service
   Configuration (or Key Vault with a Managed Identity).
3. Set `Jwt:Key` as an app setting (or secret) — long random string.
4. Download the App Service publish profile → save as repo secret
   `AZUREAPPSERVICE_PUBLISHPROFILE` → the `deploy-azure.yml` workflow deploys on
   every merge to `main`. Optionally add a staging slot for slot-swap deployments.
5. Serve the Angular `dist/` from the same app (add static-file middleware + SPA
   fallback) or deploy separately to Azure Static Web Apps and add its origin to CORS.

## Monitoring basics

- `GET /health` health endpoint (load-balancer / App Service health check ready).
- Structured console logging via `Microsoft.AspNetCore` log levels; in Azure,
  enable Application Insights and add the SDK package for richer telemetry.
