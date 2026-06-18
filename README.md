# DGA Google Forms Clone — .NET 8

A full-stack bilingual (Arabic / English) digital forms platform built with ASP.NET Core 8,
Entity Framework Core, and Blazor Server. Follows DGA design standards.

## Project Structure

```
GoogleForms/
├── src/
│   ├── GoogleForms.Core/            # Models, DTOs, ViewModels, Interfaces, Enums
│   ├── GoogleForms.Infrastructure/  # EF Core DbContext, Services, AES-256 Encryption
│   ├── GoogleForms.API/             # REST API (Swagger enabled)
│   ├── GoogleForms.BackOffice/      # MVC + Blazor — internal creators & admins
│   └── GoogleForms.Frontend/        # MVC — public form takers
└── GoogleForms.sln
```

## Prerequisites

| Tool | Version |
|---|---|
| .NET SDK | 8.0+ |
| SQL Server / LocalDB | 2019+ |
| Node / npm | Optional (Tailwind via CDN) |

## Quick Start

### 1. Clone / extract

```bash
cd GoogleForms
```

### 2. Restore packages

```bash
dotnet restore
```

### 3. Database migration

Run from repo root:

**Bash / macOS / Linux:**
```bash
dotnet ef migrations add InitialCreate \
  --project src/GoogleForms.Infrastructure \
  --startup-project src/GoogleForms.API

dotnet ef database update \
  --project src/GoogleForms.Infrastructure \
  --startup-project src/GoogleForms.API
```

**Windows PowerShell:**
```powershell
dotnet ef migrations add InitialCreate `
  --project src/GoogleForms.Infrastructure `
  --startup-project src/GoogleForms.API

dotnet ef database update `
  --project src/GoogleForms.Infrastructure `
  --startup-project src/GoogleForms.API
```

> The `ApplicationDbContext` seeds two users automatically:
> - `admin@dga.gov.sa` (Admin)
> - `creator1@dga.gov.sa` (Creator)

### 4. Configure secrets (optional)

`appsettings.json` already contains placeholder AES-256 keys. For production, use
`dotnet user-secrets` or environment variables:

```bash
# In GoogleForms.API / BackOffice / Frontend
dotnet user-secrets set "Encryption:Key" "YOUR_32_CHAR_SECRET_KEY_HERE!!!!"
dotnet user-secrets set "Encryption:IV"  "YOUR_16_CHAR_IV!!"
```

### 5. Run all three apps

Open three terminals:

```bash
# Terminal 1 — API (port 5000)
cd src/GoogleForms.API && dotnet run

# Terminal 2 — BackOffice (port 5001)
cd src/GoogleForms.BackOffice && dotnet run

# Terminal 3 — Frontend (port 5002)
cd src/GoogleForms.Frontend && dotnet run
```

Or use the solution launch profile in Visual Studio / Rider (set multiple startup projects).

## URLs

| App | URL | Purpose |
|---|---|---|
| API | http://localhost:5000/swagger | REST API + Swagger UI |
| BackOffice | http://localhost:5001 | Dashboard, Form Builder, Responses |
| Frontend | http://localhost:5002/forms/{token} | Public form taking |

## Feature Overview

### BackOffice
- **Dashboard** — list all forms with stats, toggle active state, delete
- **Form Builder** — drag-and-drop question editor (Text, Multiple Choice, Checkbox)
  - Bilingual question text (EN + AR)
  - Per-question data classification (Public / Internal / Confidential / Restricted)
  - Required toggle
- **Responses** — summary analytics (Blazor component) + individual submission detail view

### Frontend
- Clean, responsive form-taking UI
- RTL Arabic label support
- Client-side required-field validation
- Thank-you confirmation page

### API Endpoints

| Method | Route | Description |
|---|---|---|
| GET | /api/forms | List all forms |
| GET | /api/forms/{id} | Get form by ID |
| GET | /api/forms/share/{token} | Get form by share token |
| POST | /api/forms | Create form |
| PUT | /api/forms/{id} | Update form |
| PATCH | /api/forms/{id}/toggle | Toggle active |
| DELETE | /api/forms/{id} | Delete form |
| POST | /api/forms/{id}/share-token | Regenerate share token |
| GET | /api/responses/form/{formId} | All responses for a form |
| GET | /api/responses/form/{formId}/summary | Analytics summary |
| POST | /api/responses | Submit response |
| DELETE | /api/responses/{id} | Delete response |

## Security Notes

- **AES-256-CBC encryption** is applied to answers where `DataClassification >= Confidential`
- Encrypted values are stored with an `ENC::` prefix in the JSON answers column
- Replace session-based user simulation with proper authentication (e.g., ASP.NET Identity or Azure AD) before production use

## Design System

Follows DGA design guidelines (https://design.dga.gov.sa/):
- Primary `#1B4F8E` (dga-blue)
- Secondary `#006C35` (dga-green)
- Accent `#F5A623` (dga-amber)
- Fonts: Inter (English), Cairo (Arabic)
- Tailwind CSS via CDN
