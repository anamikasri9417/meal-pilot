# MealPilot - Meal Expense Submission & Approval App

## Overview / Purpose

Web application for employee meal expense submission with configurable daily limits, auto-approval rules, and manager workflow for over-limit bills.
Built with **ASP.NET Core 8 MVC** using a clean layered architecture.

**What it does:**
- Employee submits meal bills with mandatory receipt proof
- Auto-approves bills within configured daily limit
- Routes over-limit bills to manager approval queue
- Tracks status lifecycle (`Approved`, `PendingApproval`, `Rejected`)
- Auto-rejects stale pending approvals after 30 days

**Tech stack:** .NET 8, ASP.NET Core MVC, Entity Framework Core, SQLite, xUnit + Moq.

---

## Setup Instructions

**Requirements:** .NET 8 SDK (8.x), optional trusted HTTPS dev cert

```bash
cd /path/to/MealPilot
dotnet restore MealPilot.sln
dotnet build MealPilot.sln
dotnet run --project MealPilot.csproj
```

**Optional (recommended for local HTTPS):**
```bash
dotnet dev-certs https --trust
```

**Quick smoke test:**
1. Open app URL shown in terminal (`https://localhost:5001` or `http://localhost:5000`)
2. Login with seeded demo account (see below)
3. Submit a bill with receipt
4. Open My Bills and Approvals (for manager account)

---

## Demo Sign-In

**Demo password (all accounts):** `demo` (configured via `DemoLogin:Password` in `appsettings.json`)

| Employee code | Name | Access |
|---|---|---|
| `EMP001` | Anamika Srivastava | Submit Bill, My Bills |
| `EMP002` | Rahul Sharma | Submit Bill, My Bills |
| `EMP003` | Priya Patel | Submit Bill, My Bills |
| `MGR001` | Vikram Singh | Submit Bill, My Bills, Approvals |

Employee codes are case-insensitive.

---

## Assumptions / Decisions

- **Single user model + RBAC:** Manager is a role, not a subclass. A user can hold both `Employee` and `Manager`.
- **Approval trigger:** Daily limit is compared against running daily total (excluding rejected bills).
- **Date rule for submission:** Employees can submit bills only for expenses within the last 30 days (about 1 month). Future dates are blocked.
- **Status model:** Exactly three statuses (`Approved`, `PendingApproval`, `Rejected`) to keep workflow explicit and simple.
- **Receipt proof:** Receipt is mandatory at submit flow and service layer; file metadata is stored in `Bill`.
- **Storage:** Local file system (`wwwroot/uploads`) is used for receipt files in this scope.
- **Authentication:** Cookie auth with policy-based authorization (no external identity provider).
- **Scope:** Hiring assignment scope; no production-grade multi-tenant auth, rate limiting, or distributed file/object storage.

---

## Application Endpoints (MVC)

Base URL (local): `https://localhost:5001` or `http://localhost:5000`

### Account / Navigation

| Method | Endpoint | Description |
|---|---|---|
| GET | `/Account/Login` | Login page |
| POST | `/Account/Login` | Login with employee code + demo password |
| POST | `/Account/Logout` | Logout |
| GET | `/` | Redirects by role (manager -> Approvals, others -> Submit) |
| GET | `/Home/Error?code=500` | Friendly error page |

### Bill Submission / Employee

| Method | Endpoint | Description |
|---|---|---|
| GET | `/Bill/Submit` | Bill submission form |
| POST | `/Bill/Submit` | Submit meal bill + receipt |
| POST | `/Bill/StageReceipt` | Temporarily stage receipt during form flow |
| GET | `/Bill/MyBills` | Employee bill history (with status filter + pagination) |
| GET | `/Bill/MyBillsJson` | Lightweight JSON for live status polling |
| GET | `/Bill/Stats?date=yyyy-mm-dd` | Daily spend stats snapshot |

### Manager Approvals

| Method | Endpoint | Description |
|---|---|---|
| GET | `/Approval` | Pending approval queue |
| POST | `/Approval/Approve` | Approve bill (optional comment) |
| POST | `/Approval/Reject` | Reject bill (comment required) |

---

## Configuration

`appsettings.json`

```json
{
  "AppSettings": {
    "DailyMealLimit": 500
  },
  "DemoLogin": {
    "Password": "demo"
  },
  "ConnectionStrings": {
    "Default": "Data Source=mealpilot.db"
  }
}
```

- `AppSettings:DailyMealLimit` controls auto-approval threshold
- `DemoLogin:Password` controls shared demo sign-in password
- SQLite file is created at startup as `mealpilot.db`

---

## Database / Seeding

- Database is created at app startup using `EnsureCreated()`
- Seed data includes:
  - 4 users
  - role mappings (including one user with both Employee + Manager)
  - 40 sample bills across statuses
- To reset data:

```bash
rm mealpilot.db
dotnet run --project MealPilot.csproj
```

---

## Testing Info

**Run all tests:**
```bash
dotnet test MealPilot.sln
```

**Run test project only:**
```bash
dotnet test MealPilot.Tests/MealPilot.Tests.csproj
```

**Coverage collection:**
```bash
dotnet test MealPilot.sln --collect:"XPlat Code Coverage" --results-directory ./coverage
```

Current test count: **173 passing tests**.

Coverage includes domain entities/utilities, services, strategies, middleware, validation attributes, and infrastructure/background jobs.

---

## Trade-offs / Simplifications & Future Improvements

**In scope:**
- Employee submission + manager approval flow
- Daily limit strategy with automatic routing
- Mandatory receipt validation and local file handling
- Status tracking, comments, role-based access, test suite

**Out of scope by design (future improvements):**
- **Authentication hardening** (SSO/OAuth/JWT, MFA, account lockout)
- **Cloud file storage** (S3/Azure Blob/GCS) and virus scanning
- **Pagination/filter expansion** (date range filters in list pages)
- **Timezone-aware daily rules** (save timestamps in UTC, store user/team timezone separately, and evaluate per-day limits/30-day submission windows using local timezone boundaries to avoid cross-timezone day-split bugs)
- **Audit trail depth** (field-level change history and immutable events)
- **Soft deletes / archival** for long-term retention policies
- **Notifications** (email/slack) for approval events
- **Configurable tax/compliance policy** if scope extends beyond meal reimbursement

---

## Design / Architectural Decisions

### Layered architecture
- `Domain`: entities, enums, invariants, core utilities
- `Application`: DTOs, service orchestration, approval strategy abstraction
- `Infrastructure`: EF Core, repositories, file storage, background jobs
- `Web`: MVC controllers, view models, middleware, authorization policies

### Key decisions
- **RBAC via policy** keeps controllers simple and explicit
- **`IBillApprovalStrategy`** keeps approval logic extensible
- **`Money` utility** centralizes rounding behavior
- **DB check constraints + app validation** for defense-in-depth
- **Background jobs**:
  - stale pending bill auto-rejection
  - cleanup of abandoned staged receipts

---

## Database Schema (high level)

Core tables:
- `Users`
- `UserRoles`
- `Bills`

Notable indexes:
- `idx_users_empcode_unique` on `Users.EmployeeCode`
- `idx_bills_employee_date` on `Bills(EmployeeId, DateOfExpense)`
- `idx_bills_status` on `Bills(Status)`

---

## Project Structure

```text
MealPilot/
|- Domain/
|  |- Entities/
|  |- Enums/
|  |- Interfaces/
|  |- Utilities/
|- Application/
|  |- DTOs/
|  |- Interfaces/
|  |- Services/
|  |- Strategies/
|  |- Extensions/
|- Infrastructure/
|  |- Data/
|  |- Repositories/
|  |- Services/
|  |- BackgroundJobs/
|- Web/
|  |- Authorization/
|  |- Controllers/
|  |- Middleware/
|  |- ViewModels/
|  |- Validation/
|  |- Views/
|  |- Extensions/
|- MealPilot.Tests/
|- MealPilot.sln
|- MealPilot.csproj
|- appsettings.json
|- WORKFLOW.md
|- README.md
```

---

## License / Context

Created as part of a hiring assignment and interview-focused engineering exercise.
