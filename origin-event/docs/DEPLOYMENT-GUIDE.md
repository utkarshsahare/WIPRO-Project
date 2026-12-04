# Origin Event — Complete Beginner Guide (Run → Deploy → Use)

This guide assumes you have **never used GitHub, Azure, or command-line tools**. Follow the parts in order. Every step is exact — copy/paste commands where shown.

---

## Part 1 — Install the tools (one time, ~15 minutes)

You need three things installed on your computer:

### 1.1 .NET 8 SDK (the backend)
1. Go to https://dotnet.microsoft.com/download/dotnet/8.0
2. Click **.NET 8.0 SDK** → download the **x64 installer** for Windows.
3. Run the installer (keep all default options).

**Verify:** open a terminal and run:
```bash
dotnet --version
```
You should see a version like `8.0.xxx`. (On Windows: press `Win + R`, type `cmd`, press Enter — that opens the terminal.)

### 1.2 Node.js (the frontend)
1. Go to https://nodejs.org
2. Download the **LTS** version and install with default options.

**Verify:**
```bash
node --version
npm --version
```
Both should print a version number (e.g. `v20.x.x`).

### 1.3 Git (to publish code to GitHub)
1. Go to https://git-scm.com/downloads and install **Git for Windows** with all default options.
   - During install, when asked about the default editor — any choice is fine.
   - When asked to choose a credential helper, keep the default (Git Credential Manager). This lets you sign in to GitHub in a browser instead of typing passwords.

**Verify:**
```bash
git --version
```

### 1.4 Optional but recommended: VS Code
1. Go to https://code.visualstudio.com and install. It makes editing files much easier.

---

## Part 2 — Run the project on your own computer (5 minutes)

1. Extract the ZIP to a simple path, e.g. `C:\origin-event`
2. Open a terminal **in that folder** (Windows: open the folder in File Explorer, click the address bar, type `cmd`, press Enter).

### 2.1 Start the backend (API)
```bash
cd src\EventManagement.API
dotnet run --urls http://localhost:5000
```
The first run downloads packages and creates + seeds the database. When you see a line like `Now listening on: http://localhost:5000`, it is ready.

**Check it works:** open http://localhost:5000/health in your browser — you should see `{"status":"Healthy",...}`.
The API documentation (Swagger) is at http://localhost:5000/swagger.

> Keep this terminal open — the API is running inside it. Stop it anytime with `Ctrl + C`.

### 2.2 Start the frontend (website)
Open a **second terminal** in the project root folder:
```bash
cd client
npm install
npm start
```
`npm install` takes a few minutes the first time (it downloads the Angular libraries). When it finishes, `npm start` opens the site at **http://localhost:4200** — the Origin Event homepage.

### 2.3 Log in with the seeded demo accounts

| Role | Username | Password |
|---|---|---|
| Super Admin | `admin` | `Admin@123` |
| Event Organiser | `organiser` | `Organiser@123` |
| Participant | `participant` | `Participant@123` |

**Tip:** open the site in two browser windows (one normal, one Incognito/private) and log in as `organiser` in one and `participant` in the other — you can watch bookings and waitlists happen live.

### 2.4 Quick tour (what to click)

**As a Participant** (or register a brand-new account):
1. Browse the seeded events → open one → click **Book**.
2. Try booking the same event twice — the app blocks it (one active booking per user).
3. Go to **My Bookings** → cancel a booking.
4. Check the bell/unread count in the top bar — cancellations and waitlist promotions create notifications.

**As an Organiser** (`organiser` account):
1. Click **Manage Events** → **Create event** → Save (it starts as a Draft).
2. Use **Publish** — only now does it appear to participants.
3. Open the event → see the registrations list, **Mark attendance**, and open the **Attendance report**.

**As an Admin** (`admin` account):
1. Click **Admin** — see platform stats, attendance, and the user list.
2. Promote a registered user to Organiser/Admin, or lock/unlock accounts.

### 2.5 Common local problems

| Problem | Fix |
|---|---|
| `Port 5000 is already in use` | Another program uses the port. Use another: `dotnet run --urls http://localhost:5005` and temporarily change `apiUrl` in `client/src/environments/environment.ts`. |
| `npm` not recognized | Node.js isn't installed or the terminal was open before install — close and reopen the terminal. |
| Browser shows CORS errors | You started the frontend before the API, or the API stopped. Make sure the API terminal shows `Now listening on`. |
| Want to reset the demo data | Stop the API, delete the file `src/EventManagement.API/eventmanagement.db`, start the API again (it re-creates and re-seeds everything). |

---

## Part 3 — Secure it before going live (10 minutes)

Before real people use this, change two things:

### 3.1 Change the JWT secret key
The key in `appsettings.json` is a placeholder. Generate a random one — any **48+ random characters** works. Easiest ways:
- Use a password generator site (e.g. https://passwordsgenerator.net, 64 characters, all character types), **or**
- PowerShell: `[System.Web.Security.Membership]::GeneratePassword(64,10)` isn't always available — the website is simpler.

**Where to put it (local machine):** keep using user-secrets so the key never sits in the code:
```bash
cd src/EventManagement.API
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "paste-your-64-random-characters-here"
```
**Where to put it (Azure):** Part 5.7 below.

### 3.2 Change the seeded admin password
In `src/EventManagement.Infrastructure/Data/DbSeeder.cs` line 26, change `"Admin@123"` to your own strong password **before deploying** (the seeder only creates users on an empty database, so this must be changed before the first real run — or delete the database file to make it re-seed).

---

## Part 4 — Put the code on GitHub (first time, ~15 minutes)

### 4.1 Create a GitHub account and repository
1. Go to https://github.com and sign up (free).
2. Click the **+** (top right) → **New repository**.
3. Repository name: `origin-event` · keep it **Public** · **do NOT tick** "Add a README" (the project already has one).
4. Click **Create repository**. GitHub shows you a page with commands — ignore it, use the ones below.

### 4.2 Push the project from your computer
In a terminal, in the project root folder (`C:\origin-event`):
```bash
git init
git add .
git commit -m "Initial commit - Origin Event platform"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/origin-event.git
git push -u origin main
```
Replace `YOUR-USERNAME` with your GitHub username. **The first push opens a browser window** asking you to sign in to GitHub (that's the Git Credential Manager) — approve it, and the upload continues.

**Verify:** refresh your repository page on GitHub — all the files should be there.

> The project already contains a `.gitignore`, so temporary files (build output, `node_modules`) are automatically excluded. That's why the upload is small and fast.

---

## Part 5 — Deploy the API to Azure (free tier, ~20 minutes)

### 5.1 Create an Azure account
1. Go to https://azure.microsoft.com/free and sign up with a Microsoft account. You need a credit/debit card for identity verification, but **the resources we use cost $0** (F1 free tier). Students: sign up for **Azure for Students** instead — $100 credit, no card needed.

### 5.2 Create the App Service (the server that runs your API)
1. In the Azure Portal (https://portal.azure.com), click **Create a resource**.
2. Search for **Web App** → click it → **Create**.
3. Fill the form:
   - **Resource Group:** click *Create new* → name it `origin-event-rg`
   - **Name:** `origin-event-api` (must be globally unique — if taken, try `origin-event-api-yourname`; remember what you chose)
   - **Publish:** Code
   - **Runtime stack:** .NET 8 (LTS)
   - **Operating system:** Linux is fine
   - **Region:** choose the one closest to you
   - **Pricing plan:** Free F1 (click *See additional options* if you don't see it)
4. Click **Review + create** → **Create**. Deployment takes 1–2 minutes.

### 5.3 Download the "publish profile"
1. When deployment finishes, click **Go to resource**.
2. On the **Overview** page, click **Download publish profile** — it saves an `.PublishSettings` file. Keep it secret.

### 5.4 Add it to GitHub secrets
1. Open your publish profile file in Notepad, select all (`Ctrl + A`), copy (`Ctrl + C`).
2. On GitHub, open your `origin-event` repository → **Settings** → **Secrets and variables** → **Actions** → **New repository secret**.
3. Name it exactly: `AZUREAPPSERVICE_PUBLISHPROFILE` · paste the file contents as the value → **Add secret**.

### 5.5 Point the workflow at your app
In your local copy, open `.github/workflows/deploy-azure.yml` and on line 36 change:
```yaml
app-name: 'origin-event-api'        # <-- must be the exact name from step 5.2
```
Save, then commit and push:
```bash
git add .
git commit -m "Point deploy workflow at Azure app"
git push
```

### 5.6 Watch it deploy
1. On GitHub, open the **Actions** tab — you'll see **Deploy to Azure** running.
2. Green check mark = deployed (takes ~3–5 minutes the first time). If it fails, click the failed run and expand the red step — the error message usually says exactly what's wrong.

**Test it:** open `https://origin-event-api.azurewebsites.net/health` (use your app name) — you should see the healthy JSON. Swagger UI: `https://origin-event-api.azurewebsites.net/swagger`.

### 5.7 Set the secret key and CORS on Azure
In the Azure Portal → your App Service → **Configuration** → **Application settings** → **New application setting** — add each of these, then click **Save** (this restarts the app):

| Setting name | Value |
|---|---|
| `Jwt__Key` | the long random key you generated in Part 3.1 |
| `Cors__AllowedOrigins__0` | `http://localhost:4200` (we'll add the website URL in Part 6) |

> Note the **double underscore** `__` — in Azure, `Jwt__Key` means the config section `Jwt` → key `Key`.

---

## Part 6 — Deploy the website (frontend) to Azure (free, ~15 minutes)

The frontend goes on **Azure Static Web Apps** (free tier) — it automatically builds your Angular app from GitHub every time you push.

### 6.1 Point the frontend at your deployed API
Open `client/src/environments/environment.prod.ts` and change the `apiUrl` line to your API's address:
```ts
apiUrl: 'https://origin-event-api.azurewebsites.net/api'
```
(Use your actual app name from Part 5.2.) Commit and push:
```bash
git add .
git commit -m "Point frontend at deployed API"
git push
```

### 6.2 Create the Static Web App
1. Azure Portal → **Create a resource** → search **Static Web App** → **Create**.
2. Fill the form:
   - **Resource Group:** `origin-event-rg`
   - **Name:** `origin-event-app` (globally unique)
   - **Hosting plan:** Free
   - **Region:** same as before
   - **Source:** GitHub → **Sign in with GitHub** → authorize → select:
     - Organization: your account
     - Repository: `origin-event`
     - Branch: `main`
3. Under **Build details**:
   - **Build presets:** Angular
   - **App location:** `/client`
   - **Output location:** `dist/event-management-client/browser`
4. Click **Review + create** → **Create**.

Azure adds a new workflow file to your GitHub repo (you'll see a commit called something like `ci: add Azure Static Web Apps workflow file`). The **Actions** tab will show a run called `Azure Static Web Apps CI/CD` — when it finishes, your site is live at `https://origin-event-app.azurewebsites.net` (exact URL shown on the Static Web App's **Overview** page).

### 6.3 Allow the website to talk to the API (CORS)
1. Azure Portal → **origin-event-api** App Service → **Configuration** → **Application settings**.
2. Edit `Cors__AllowedOrigins__0` → set it to your frontend URL, e.g. `https://origin-event-app.azurewebsites.net` → **Save**.
3. Wait ~30 seconds, then open the frontend URL, log in as `admin` — **done, the system is live.**

---

## Part 7 — Using Origin Event in real life

### 7.1 The three roles
- **Participants** register themselves (Register page). They browse, book, join waitlists, cancel, and get notifications.
- **Organisers** are created by the **Admin** (Admin panel → Users → assign the *Organiser* role). They manage their own events end-to-end.
- **Admins** manage users/roles, lock abusive accounts, and see platform-wide stats.

### 7.2 Recommended first steps on the live site
1. Log in as `admin` → change the password (Part 3.2) — or better, create your own admin account, promote it, and delete/lock the seeded one from the Admin panel.
2. Register a real account for yourself, promote it to Organiser, and create your first real event → Publish it.
3. Share the participant URL with friends: they click **Register**, confirm their email is unique, and can immediately book.

### 7.3 Data & cost notes (read before real use)
- The deployed API uses **SQLite stored on the App Service disk** — perfect for demos, coursework, and small pilots. It persists across restarts, but for anything serious (multiple server instances, heavy use) switch to **Azure SQL Database** by adding two app settings: `Database__Provider` = `SqlServer` and `ConnectionStrings__SqlServer` = your Azure SQL connection string (see README for details).
- The **Free F1 App Service stops after 60 minutes of daily compute** — fine for demos; for always-on use upgrade to a Basic (B1) plan (~$13/month) or enable "Always On" on paid plans.
- GitHub Actions, Static Web Apps (free tier), and the workflows in this repo cost **$0**.

---

## Part 8 — Troubleshooting

| Symptom | Likely cause & fix |
|---|---|
| Push to GitHub asks for a password | Use the browser sign-in popup (Git Credential Manager). If it doesn't appear: update Git for Windows. |
| `Deploy to Azure` action fails at the deploy step | The secret is missing/misnamed. It must be **exactly** `AZUREAPPSERVICE_PUBLISHPROFILE`, and `app-name` in `deploy-azure.yml` must exactly match the App Service name. Redeploy: Actions → failed run → *Re-run jobs*. |
| Website loads but login/API calls fail with CORS errors | `Cors__AllowedOrigins__0` doesn't match the frontend URL exactly (https, no trailing slash). Fix → Save → wait 30s. |
| `401 Unauthorized` in Swagger | Click **Authorize**, paste `Bearer <token>` where the token comes from `POST /api/auth/login`. Tokens expire after 2 hours — log in again. |
| Live site shows old content after a change | You pushed to GitHub but the Actions run didn't trigger (check the **Actions** tab) or is still running. |
| Local API won't start: "database is locked" | Another copy of the API is still running — close extra terminals, or reboot. |
| `npm install` errors | You're on an old Node version — install Node 20 LTS. Also try deleting `client/node_modules` and running `npm install` again. |

---

### Quick reference — your live URLs after Parts 5–6

| What | URL |
|---|---|
| Website (frontend) | `https://origin-event-app.azurewebsites.net` |
| API health check | `https://origin-event-api.azurewebsites.net/health` |
| API docs (Swagger) | `https://origin-event-api.azurewebsites.net/swagger` |
