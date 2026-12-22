# JobTrack AI

![CI](https://github.com/ShivangiSinha26/jobtrack-ai/actions/workflows/ci.yml/badge.svg)

A full stack web app to **track job applications** and **check how well your resume matches a job description**, with a match score and the skills you're missing.

Built with **.NET 10 Web API**, **Angular**, **SQL Server**, **JWT authentication** and **Azure OpenAI**.

## Screenshots

| Dashboard | Applications |
|---|---|
| ![Dashboard](docs/screenshots/dashboard.png) | ![Applications](docs/screenshots/applications.png) |

| Resume match |
|---|
| ![Resume match](docs/screenshots/match.png) |

## Features

- **Register / log in** with JWT authentication; passwords are stored as salted hashes (PBKDF2)
- **Track applications**: company, role, location, link, status (Wishlist → Applied → Interview → Offer / Rejected), notes
- **Filter and search** applications by status, company or role
- **Dashboard**: totals, applications per status, applications in the last 7/30 days, response rate, average match score
- **Resume match**: paste a job description and get a 0–100 match score, a short summary, matched skills and missing skills
  - Uses **Azure OpenAI** (GPT model) when configured
  - Falls back to a built-in **keyword matcher** (no AI, free) when it isn't
- **Per-user data isolation**: every query is filtered by the user id from the token, so users can never see each other's data
- **Unit tests** with xUnit and **CI** with GitHub Actions

## Tech stack

| Layer | Technology |
|---|---|
| Frontend | Angular (standalone components, signals, reactive forms, HTTP interceptor, route guards), TypeScript, SCSS |
| Backend | ASP.NET Core Web API (.NET 10), C#, Entity Framework Core (code-first migrations) |
| Database | SQL Server (LocalDB for development) |
| Auth | JWT bearer tokens, ASP.NET Core `PasswordHasher` |
| AI | Azure OpenAI (chat completions, JSON output) |
| API docs | OpenAPI + Scalar |
| Testing / CI | xUnit, EF Core InMemory, GitHub Actions |

## Architecture

```
Angular (http://localhost:4200)
   │  HTTP + "Authorization: Bearer <JWT>"
   ▼
ASP.NET Core Web API (http://localhost:5080)
   ├─ Controllers   → Auth, JobApplications, Dashboard, Profile
   ├─ Services      → TokenService, IResumeMatcher (Azure OpenAI | Keyword)
   ├─ DTOs          → request/response contracts with validation
   └─ EF Core       → AppDbContext → SQL Server
```

## API endpoints

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Create an account, returns a JWT |
| POST | `/api/auth/login` | Log in, returns a JWT |
| GET | `/api/jobapplications?status=&search=` | List my applications |
| GET | `/api/jobapplications/{id}` | Get one application |
| POST | `/api/jobapplications` | Add an application |
| PUT | `/api/jobapplications/{id}` | Update an application |
| DELETE | `/api/jobapplications/{id}` | Delete an application |
| POST | `/api/jobapplications/{id}/match` | Match my resume against the job description |
| GET | `/api/dashboard` | Dashboard statistics |
| GET / PUT | `/api/profile` | Get / update my name and resume text |

All endpoints except register and login need a valid JWT.

## Run it locally

**Prerequisites:** .NET 10 SDK, Node.js 22+, SQL Server LocalDB, `dotnet-ef` tool.

### 1. Backend
```bash
cd backend/JobTrack.Api
dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 characters>"
dotnet ef database update
dotnet run
```
API: http://localhost:5080 · API docs: http://localhost:5080/scalar

**Optional, Azure OpenAI:** set `AzureOpenAI:Endpoint` and `AzureOpenAI:Deployment` in `appsettings.json`, then:
```bash
dotnet user-secrets set "AzureOpenAI:ApiKey" "<your key>"
```
Without these, the app uses the built-in keyword matcher.

### 2. Frontend
```bash
cd frontend
npm install
npx ng serve
```
Open http://localhost:4200

### 3. Tests
```bash
dotnet test backend/JobTrack.Api.Tests
```

## Security notes

- Secrets (JWT signing key, Azure OpenAI key) are kept in **User Secrets**, never in source control. In production they would go in **Azure Key Vault** or App Service settings.
- The owner of a record always comes from the token, never from the request body.
- Requests for another user's record return **404**, so the API doesn't reveal that the record exists.
- Login returns the same error for an unknown email and a wrong password.

## Author

**Shivangi Sinha**, Full Stack Developer (.NET, Angular, Azure) · [LinkedIn](www.linkedin.com/in/shivangi-sinha26)
