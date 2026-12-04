# Origin Event — Event Management Platform (.NET Full-Stack Capstone)

A full-stack **Event Management System** for Origin Event Pvt Ltd, replacing manual
Excel/email based registration with a central platform: secure auth, event
publishing, booking with capacity control & waitlists, notifications and reports.

| Layer | Technology |
|---|---|
| Frontend | Angular 18 (standalone components, role-based routing) |
| Backend | ASP.NET Core 8 Web API, Clean Architecture |
| Auth | ASP.NET Core Identity + JWT (roles: Admin, Organiser, Participant) |
| Data | EF Core 8 — **SQL Server (localdb)** primary, **SQLite** zero-setup fallback |
| Tests | xUnit + Moq + EF Core InMemory |
| CI/CD | GitHub Actions (build + test on PR; deploy to Azure on main) |
| Cloud | Azure App Service (workflow + docs included), Docker support |

## Repository structure

```
├── src/
│   ├── EventManagement.Domain/         Entities, enums (no dependencies)
│   ├── EventManagement.Application/    DTOs + service interfaces
│   ├── EventManagement.Infrastructure/ EF Core, Identity, service implementations
│   └── EventManagement.API/            Controllers, JWT, Program.cs
├── tests/EventManagement.Tests/        xUnit unit tests
├── client/                             Angular SPA
├── .github/workflows/                  CI + Azure deploy pipelines
├── Dockerfile                          Multi-stage build (API)
└── docs/architecture.md                Architecture notes
```

## Quick start (local, zero-setup — SQLite)

Requirements: .NET 8 SDK, Node 18+.

```bash
# 1. Backend (seeds roles + demo users + sample events, auto-migrates)
cd src/EventManagement.API
dotnet run
# API: http://localhost:5000  Swagger: http://localhost:5000/swagger

# 2. Frontend (new terminal)
cd client
npm install
npm start          # http://localhost:4200
```

### Demo accounts (seeded)

| Role | Username | Password |
|---|---|---|
| Super Admin | `admin` | `Admin@123` |
| Event Organiser | `organiser` | `Organiser@123` |
| Participant | `participant` | `Participant@123` |

## Switching to SQL Server (localdb)

```bash
cd src/EventManagement.API
dotnet user-secrets init
dotnet user-secrets set "Database:Provider" "SqlServer"
dotnet ef database update   # or just run — AutoMigrate applies migrations on startup
```

Or set environment variables: `Database__Provider=SqlServer` and a
`ConnectionStrings__SqlServer` value. In Azure, point it at Azure SQL and store
the connection string in App Service configuration or Key Vault — **never in source control**.

## Roles & key journeys

- **Participant** — register/login, browse & search published events, book
  (auto-waitlist when full), cancel (triggers waitlist promotion), booking history, notifications.
- **Organiser** — create/edit/publish/cancel events, track capacity, view registrations,
  mark attendance, attendance report.
- **Admin** — user & role management (assign Organiser/Admin, lock users), platform
  dashboard stats, full attendance reports.

## Architecture notes

See [docs/architecture.md](docs/architecture.md) for the layering diagram, auth flow,
booking/waitlist state machine and key design decisions.

## CI/CD

- `ci.yml` — on every push/PR to `main`/`develop`: restore → build (Release) → unit tests →
  publish artifact (main only).
- `deploy-azure.yml` — on merge to `main`: test, publish, deploy to Azure App Service using
  a publish-profile secret. Add `AZUREAPPSERVICE_PUBLISHPROFILE` in repo secrets and set your
  App Service name. For stronger demos add deployment slots (staging ↔ production swap).

## Docker

```bash
docker build -t origin-event .
docker run -p 8080:8080 origin-event
```

## Security notes

- JWT bearer auth; role-based authorization attributes on every sensitive endpoint.
- One active booking per user/event enforced at DB level (filtered unique index) and service level.
- Secrets via user-secrets / env vars / GitHub Secrets only — nothing sensitive in the repo.
- Change the seeded admin password and the `Jwt:Key` before any real deployment.

## Capstone evaluation mapping

| Criterion | Where it lives |
|---|---|
| Functionality (30%) | Booking/capacity/waitlist logic, 3 role UIs |
| Architecture & Code (25%) | Clean Architecture layers, tests in `tests/` |
| GitHub Practice (15%) | Branching strategy below, this README, atomic commits |
| CI/CD (15%) | `.github/workflows/` |
| Azure Deployment (15%) | `deploy-azure.yml` + docs/architecture.md deployment section |

### Suggested branching strategy

`main` (protected, deployable) ← PRs from `develop` ← feature branches
`feature/booking-waitlist`, `feature/admin-ui`, `fix/capacity-validation` …
with atomic, conventional commit messages (`feat:`, `fix:`, `test:`, `docs:`).
