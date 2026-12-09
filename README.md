# Library Management System

A role-based library management system with a Windows Forms desktop client and an ASP.NET Core Web API backed by Azure SQL Database.

![.NET](https://img.shields.io/badge/.NET-10-512BD4?logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10-0F6CBD?logo=dotnet&logoColor=white)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10-0F6CBD?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Azure-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/JWT-Bearer-000000?logo=jsonwebtokens&logoColor=white)
![BCrypt](https://img.shields.io/badge/BCrypt-1.6.0-7A3E00)
![Windows Forms](https://img.shields.io/badge/Windows%20Forms-net10.0-0078D4?logo=windows&logoColor=white)
![License: GPL-3.0](https://img.shields.io/badge/license-GPL--3.0-4B5563)

---

## 1. Overview and key features

The system serves four user types — **Student**, **Lecturer**, **Librarian** and **Admin** — through two separate .NET projects:

- **`LibraryManagement`** — a Windows Forms client (8 compiled forms, 13 tab pages) that logs in through the API and opens a role-specific form.
- **`LibraryManagement.API`** — an ASP.NET Core Web API (4 controllers, 23 endpoints) that owns books, users and the request workflow.

Key features found in the code:

- JWT bearer login with refresh-token rotation and BCrypt password hashing.
- A request workflow for borrow, return, new book, reprint and renewal requests, with a pending queue and approve/reject actions reserved for Librarian/Admin.
- Book catalogue with stock counts, usage statistics and stock adjustment.
- Admin user management: list, filter, read, update, delete and password reset.
- Forgot-password / OTP flow and change-password form (these use SQL stored procedures from the client, see Architecture).
- Azure SQL Database with `DefaultAzureCredential` / Azure AD authentication; runtime access tokens are injected by `AzureSqlConnectionInterceptor`.
- Swagger/OpenAPI UI in Development; permissive CORS policy named `AllowAll`.
- SQL scripts for schema creation, Vietnamese table renames, refresh-token migration, Azure AD/ SQL login permissions and seed accounts; 27 stored procedures.

## 2. Architecture

```mermaid
flowchart TB
    subgraph Client[Windows Forms client - net10.0-windows]
        LOGIN[LoginScreen / RegisterForm / ForgotPassword / ChangePassword]
        FORMS[Role forms: Admin, Librarian, Lecturer, Student]
        APIClient[ApiClient.cs - static HttpClient + Bearer token]
        DBHelper[DatabaseHelper.cs - direct SQL for OTP / change password]
        LOGIN --> FORMS
        FORMS --> APIClient
        LOGIN --> DBHelper
        ChangePassword[ChangePassword.cs] --> DBHelper
    end

    subgraph API[ASP.NET Core Web API - net10.0]
        CTRL[4 controllers: Auth, Books, Requests, Admin]
        REPO[5 repositories + JwtTokenProvider]
        EF[EF Core DbContext - LibraryManagementDbContext]
        CTRL --> REPO --> EF
    end

    APIClient -->|REST /api, JSON, Authorization: Bearer| CTRL
    DBHelper -->|SqlClient + stored procedures| SQL[(Azure SQL Database<br/>LibraryMngt)]
    EF -->|Azure AD token or connection string| SQL
    CTRL -->|JWT| APIClient
```

Notes on the boundaries:

- The root `LibraryManagement.slnx` contains **only** the WinForms project; `LibraryManagement.API.sln` contains **only** the API. The two are built and run separately.
- The client normally talks to the API over HTTP (`ApiClient.cs`), but the forgot-password and change-password flows call SQL stored procedures directly through `DatabaseHelper.cs`.
- `AppConfig.cs` reads `ApiSettings:BaseUrl` from `LibraryManagement/appsettings.json` and falls back to a deployed Azure App Service URL.

### Project structure

```text
LibraryManagement/
├── LibraryManagement.slnx              # WinForms solution only
├── LibraryManagement/
│   ├── LibraryManagement.csproj        # net10.0-windows, WinForms
│   ├── Program.cs                      # Application.Run(new LoginScreen())
│   ├── AppConfig.cs                    # API base URL, timeout, in-memory JWT/session
│   ├── LoginScreen.cs, RegisterForm.cs
│   ├── Main Forms/                     # Admin, Librarian, Lecturer, Student
│   ├── ForgotPassword/                 # ForgotPassword, ChangePassword
│   ├── Services/ApiClient.cs           # all HTTP calls + Bearer header + logging
│   ├── RoleFormHelper.cs               # shared grid/request helpers
│   ├── Models/Models.cs, Data/DatabaseHelper.cs, Tools/HashExistingPasswords.cs
│   └── appsettings.json                # API URL, timeout, SQL (AAD), SMTP placeholders
├── LibraryManagement.API/
│   ├── LibraryManagement.API.sln, LibraryManagement.API.csproj  # net10.0
│   ├── Program.cs                      # JWT, CORS, Swagger, EF, minimal GET /
│   ├── appsettings*.json               # connection string, Jwt settings
│   ├── Controllers/                    # Auth, Books, Requests, Admin
│   ├── Data/LibraryManagementDbContext.cs, Data/AzureSqlConnectionInterceptor.cs
│   ├── Data/Repositories/              # Auth, Book, Request, Approval, Admin
│   ├── Services/JwtTokenProvider.cs
│   ├── DTOs/, Models/, Tools/, Migrations/
│   └── Properties/PublishProfiles/     # Azure App Service MSDeploy profile
├── SQl/                                # 7 schema / migration / permission scripts
├── Documents/                          # .docx design documents
├── Graphs/                             # Visio diagrams
├── LICENSE.txt                         # GPL-3.0
└── docs/history/                       # fix logs, audit and verification reports
```

## 3. Tech stack

| Area | Technology | Version / evidence |
|---|---|---|
| Runtime | .NET | API `net10.0`, client `net10.0-windows` (`*.csproj`) |
| Language | C# | 55 `.cs` files in the working tree (excluding generated output) |
| Web framework | ASP.NET Core Web API | `Microsoft.AspNetCore.*` 10.0.5 / 10.0.3 |
| ORM | Entity Framework Core + SQL Server provider | 10.0.5 (`LibraryManagement.API.csproj`) |
| EF CLI tool | `dotnet-ef` | 10.0.5 (`.config/dotnet-tools.json`) |
| Authentication | `Microsoft.AspNetCore.Authentication.JwtBearer` | 10.0.5; `System.IdentityModel.Tokens.Jwt` 8.16.0 |
| Password hashing | `BCrypt.Net-Core` (API), `BCrypt.Net-Next` (client) | 1.6.0 / 4.0.3 |
| Cloud identity | `Azure.Identity` (`DefaultAzureCredential`) | 1.19.0 |
| Database | Azure SQL Database, SQL Server | `library-mgmt-sql.database.windows.net`, catalog `LibraryMngt` (server/database names only) |
| Client DB access | `Microsoft.Data.SqlClient` | 6.1.4 |
| Client config | `Microsoft.Extensions.Configuration.Json` | 10.0.4 |
| Desktop UI | Windows Forms | `<UseWindowsForms>true</UseWindowsForms>` |
| API docs | Swashbuckle / OpenAPI | 10.1.5; UI enabled in Development only |
| Deployment | Azure App Service, MSDeploy publish profile | `library-mgmt - Web Deploy.pubxml` |
| License | GPL-3.0 | `LICENSE.txt` |

## 4. Database design

The SQL scripts define five Vietnamese-named tables plus `RefreshTokens`. The current EF Core `OnModelCreating` maps the same five table names but with some different column names and delete behaviours, and the single checked-in EF migration still uses older English table names. **The deployed schema is `TODO: confirm`** — the three descriptions do not fully agree.

```mermaid
erDiagram
    VAI_TRO ||--o{ TAI_KHOAN : "Vai trò ID"
    TAI_KHOAN ||--o| NGUOI_DUNG : "Tên đăng nhập"
    NGUOI_DUNG ||--o{ YEU_CAU : "Người gửi ID"
    NGUOI_DUNG ||--o{ YEU_CAU : "Người duyệt ID"
    SACH ||--o{ YEU_CAU : "Sách ID"
    TAI_KHOAN ||--o{ REFRESH_TOKENS : "AccountID"

    VAI_TRO {
        int VaiTroID PK IDENTITY
        nvarchar50 TenVaiTro UK
        nvarchar500 MoTa
    }
    TAI_KHOAN {
        int TaiKhoanID PK IDENTITY
        nvarchar100 TenDangNhap UK
        nvarcharMAX MatKhauBam "BCrypt hash"
        int VaiTroID FK
        nvarchar20 TrangThai "default Hoạt động"
        datetime NgayTao "default GETUTCDATE"
    }
    NGUOI_DUNG {
        int NguoiDungID PK IDENTITY
        nvarchar100 TenDangNhap UK
        nvarchar200 HoTen
        nvarchar100 Email
        nvarchar20 SDT
        nvarchar20 LoaiNguoiDung
    }
    SACH {
        int SachID PK IDENTITY
        nvarchar300 TieuDe
        nvarchar200 TacGia
        nvarchar100 TheLoai
        int SoLuongTong "default 0"
        int SoLuongCon "default 0"
    }
    YEU_CAU {
        int YeuCauID PK IDENTITY
        int NguoiGuiID FK
        int SachID FK "nullable"
        nvarchar50 LoaiYeuCau
        nvarcharMAX MoTa
        int TrangThai "0 pending, 1 approved, 2 rejected, 3 complete"
        int NguoiDuyetID FK "nullable"
        datetime HanTra
        datetime NgayTra
    }
    REFRESH_TOKENS {
        int RefreshTokenID PK IDENTITY
        int AccountID FK
        nvarcharMAX Token UK
        datetime2 ExpiryDate
        datetime2 RevokedDate
    }
```

| Table (SQL name) | Purpose |
|---|---|
| `[Vai Trò]` | Role lookup: `Student`, `Lecturer`, `Librarian`, `Admin`; unique `Tên vai trò`. |
| `[Tài khoản]` | Login credentials: username, BCrypt `Mật khẩu băm`, role FK, status and creation date. |
| `[Người dùng]` | User profile (full name, email, phone, user type), 1:1 with account via username. |
| `[Sách]` | Book catalogue: title, author, genre, total and available stock. |
| `[Yêu cầu]` | Borrow/return/new-book/reprint/renewal requests with status, approver, due and return dates. |
| `[dbo].[RefreshTokens]` | Stored refresh tokens with expiry, revocation and cascade delete from accounts. |

Indexes in `CreateDB.sql` cover account role, request sender/book/approver/status/date; `AddRefreshToken_Migration.sql` adds token, account and expiry indexes. `SQl\CreateDB.sql` also creates 26 stored procedures; `AddRefreshToken_Migration.sql` adds `sp_CleanupExpiredRefreshTokens` (27 distinct procedures total). No triggers or views were found.

## 5. API / WebSocket reference

Routes come from `[Route("api/[controller]")]` on four `[ApiController]` classes, plus one minimal API route in `Program.cs`. No WebSocket or SignalR endpoint exists in the code — `TODO: confirm` if real-time behaviour is expected.

| Method | Endpoint | Purpose | Authorization in code |
|---|---|---|---|
| POST | `/api/auth/login` | Validate credentials; return JWT + refresh token + user | `[AllowAnonymous]` |
| POST | `/api/auth/refresh` | Rotate JWT and refresh token | `[AllowAnonymous]` |
| POST | `/api/auth/register` | Create account and user with chosen role | `[AllowAnonymous]` |
| GET | `/api/auth/validate-token` | Manually validate `Authorization` header | `[AllowAnonymous]` |
| GET | `/api/books` | List books (`onlyAvailable` query) | `[AllowAnonymous]` |
| GET | `/api/books/{id}` | Book by id | `[AllowAnonymous]` |
| POST | `/api/books` | Add book | `[Authorize(Roles="Librarian,Admin")]` |
| PUT | `/api/books/{id}/stock` | Adjust stock | `[Authorize(Roles="Librarian,Admin")]` |
| GET | `/api/books/statistics` | Usage statistics | `[Authorize(Roles="Librarian,Admin")]` |
| POST | `/api/requests` | Submit a request; user id from JWT | Authenticated |
| GET | `/api/requests/my` | Caller's requests (`status` query) | Authenticated |
| GET | `/api/requests/pending` | Pending queue (`requestType` query) | `[Authorize(Roles="Librarian,Admin")]` |
| GET | `/api/requests/{id}` | Request detail | Authenticated |
| PUT | `/api/requests/{id}/approve` | Approve by request type | `[Authorize(Roles="Librarian,Admin")]` |
| PUT | `/api/requests/{id}/reject` | Reject with reason | `[Authorize(Roles="Librarian,Admin")]` |
| GET | `/api/admin/users` | List all users | Authenticated (no role filter) |
| GET | `/api/admin/users/by-type/{userType}` | Filter users by type | Authenticated (no role filter) |
| GET | `/api/admin/users/{id}` | User detail | Authenticated (no role filter) |
| PUT | `/api/admin/users/{id}` | Update profile fields | Authenticated (no role filter) |
| DELETE | `/api/admin/users/{id}` | Delete user and account | Authenticated (no role filter) |
| GET | `/api/admin/statistics` | Dashboard counts | Authenticated (no role filter) |
| PUT | `/api/admin/users/{id}/password` | Reset any user's password | Authenticated (no role filter) |
| GET | `/` | `"Library API is Online"` | Anonymous |

The client consumes 19 of these paths in `LibraryManagement\Services\ApiClient.cs`. One client call, `PUT /api/books/{bookId}` (line 186), has no matching server route — the API only exposes `PUT /api/books/{id}/stock`.

## 6. Security

Only what the code does:

- **Password hashing:** BCrypt (`BCrypt.Net.BCrypt.HashPassword` / `Verify`) in `AuthRepository`, `AdminRepository` and standalone helpers (`tools/hashpassword.cs`, `tools/hashpassword.py`). No plaintext password storage in these paths.
- **Tokens:** HMAC-SHA256 JWT bearer with `NameIdentifier`, `Name` and `Role` claims; issuer/audience/lifetime validated, `ClockSkew = 0`; expiry 60 minutes in production and 480 in Development. Refresh tokens are 64 random bytes, stored in `RefreshTokens`, and rotated/revoked on use. Token state in the client is in-memory static fields only.
- **Roles:** four values seeded in `SQl\CreateDB.sql` - `Student`, `Lecturer`, `Librarian`, `Admin`. Six endpoints use `[Authorize(Roles="Librarian,Admin")]`; `AdminController` uses `[Authorize]`, and `POST /api/auth/register` takes a role name from the request body.
- **CORS:** policy `AllowAll` — any origin, method and header (`Program.cs:129-137`).
- **Validation:** data annotations (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Phone]`) in `AuthDtos.cs`, plus manual checks in `AuthController.Register` and `AuthRepository.RegisterAsync` (password length ≥ 6, duplicate username/email, role existence). Other DTOs have no annotations.
- **Error handling:** each controller action uses `try/catch` with 400/401/404/500 `ApiResponse<T>` bodies. There is no global exception middleware.
- **Data access:** EF `CommandTimeout(30)` and `EnableRetryOnFailure(3, 5s)`; approval methods use explicit EF transactions (borrow, return, generic, renewal). No rowversion/`[Timestamp]`/optimistic concurrency and no locks on stock updates.
- **Secrets:** connection strings use Azure AD (`Authentication="Active Directory Default"`) with no embedded password, and `DefaultAzureCredential` supplies the token. The JWT signing key is read from configuration as `Jwt:SecretKey`; `appsettings*.json` ship with an empty value, and the API fails at startup when no key is supplied.

## 7. Getting started

### Prerequisites

- .NET 10 SDK (both projects target `net10.0` / `net10.0-windows`)
- Windows for the WinForms client
- SQL Server or Azure SQL Database (the checked-in config points at an Azure SQL server)
- Azure AD identity with database permissions, or a SQL login you configure yourself
- Visual Studio 2022+ or `dotnet CLI`; `dotnet-ef` 10.0.5 is pinned in the tool manifest

### Installation

```powershell
git clone https://github.com/vibecoder2912/LibraryManagement.git
cd LibraryManagement
dotnet restore LibraryManagement.API\LibraryManagement.API.csproj
dotnet restore LibraryManagement\LibraryManagement.csproj
dotnet build LibraryManagement.API\LibraryManagement.API.csproj
dotnet build LibraryManagement\LibraryManagement.csproj
```

The two solutions are independent: build/run each project separately.

### Configuration

Template only — no real credentials shown:

```jsonc
// LibraryManagement.API/appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=tcp:<your-server>.database.windows.net,1433;Initial Catalog=LibraryMngt;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=\"Active Directory Default\";"
  },
  "Jwt": {
    "SecretKey": "<set via Jwt__SecretKey or dotnet user-secrets>",,
    "Issuer": "<your-issuer>",
    "Audience": "<your-audience>",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7,
    "RefreshThresholdMinutes": 5
  }
}
```

- In `Production`, the API reads the connection string from the `SQLAZURE_CONNECTIONSTRING` environment variable first, then `ConnectionStrings:DefaultConnection`, and throws if neither is set.
- Client config (`LibraryManagement\appsettings.json`): `ApiSettings:BaseUrl` (must be `https://` or `http://localhost`), `Timeout: 30`, `EnableLogging: true`, SMTP settings (`SenderEmail` and `SenderPassword` are placeholders/empty).
- JWT signing key: keep `Jwt:SecretKey` empty in `appsettings*.json`. For local Development, run `dotnet user-secrets set "Jwt:SecretKey" "<your-key>"` from `LibraryManagement.API` (the project declares a `UserSecretsId`); for deployed environments set the `Jwt__SecretKey` environment variable. The API throws at startup if the key is missing. `appsettings.Example.json` lists the expected key names.

### Database setup

Run the scripts in `SQl\` in this order (verify against your live schema first — the EF migration and scripts disagree):

```text
CreateDB.sql → AddRefreshToken_Migration.sql → UpdateSchema_MatchEfCore.sql
             → (optional) RenameTables_Vietnamese_Complete.sql
             → SetupAzureADUserPermissions.sql or SetupSQLLoginUserPermissions.sql
             → InsertAdminAndLibrarian.sql (seed data)
```

### Run

```powershell
# API (Development enables Swagger)
cd LibraryManagement.API
dotnet run --urls "https://localhost:5001"

# Client — set ApiSettings:BaseUrl to the API URL above first
cd ..\LibraryManagement
dotnet run
```

Launch profiles also provide `http://localhost:5202` and `https://localhost:7104`. Swagger UI path is the framework default (`TODO: confirm` exact URL).

### Test

There are **no automated tests** in the repository (no test project, no `[Fact]`/`[Test]`/`[TestMethod]`, no test-framework package). Verification is manual and documented in `docs/history/TEST_VERIFICATION.md` and `docs/history/IMPLEMENTATION_TEST_RESULTS.md`. At minimum:

```powershell
dotnet build LibraryManagement.API\LibraryManagement.API.csproj
dotnet build LibraryManagement\LibraryManagement.csproj
```

## 8. Screenshots

> Placeholders — replace with your own captures.

| Screen | Screenshot |
|---|---|
| Login | `TODO: add screenshot (docs/screenshots/login.png)` |
| Admin — user management | `TODO: add screenshot (docs/screenshots/admin-users.png)` |
| Librarian — request approval / books | `TODO: add screenshot (docs/screenshots/librarian.png)` |
| Lecturer — catalogue / requests | `TODO: add screenshot (docs/screenshots/lecturer.png)` |
| Student — available / borrowed books | `TODO: add screenshot (docs/screenshots/student.png)` |
| Register / forgot password | `TODO: add screenshot (docs/screenshots/auth-flow.png)` |

## 9. My contribution and what I learned

The `LibraryManagement.API` project was authored by me; the Windows Forms client includes contributions from teammates. Per-file authorship is visible in `git log`.

What this project demonstrates:

- Built an ASP.NET Core Web API with JWT authentication, refresh-token rotation and BCrypt password hashing.
- Modelled the domain in EF Core with explicit relationships and used explicit transactions for the multi-step approval workflows.
- Integrated Azure SQL with `DefaultAzureCredential`, including an interceptor that attaches an Azure AD access token to SQL connections.
- Kept a Windows Forms client and a Web API as independent projects communicating over REST with a shared Bearer token.
- Wrote schema, migration and permission SQL scripts, including a stored-procedure layer used by the desktop client.

## 10. Future improvements

1. Centralize secret configuration through environment variables, `dotnet user-secrets`, or a managed secret store, keeping credentials out of source control.
2. Add automated tests for authentication, the request workflow and role-restricted endpoints.
3. Apply role-based authorization to `AdminController` and constrain role selection during registration.
4. Reconcile the EF Core migration and snapshot with the current schema, and move from manual SQL scripts to committed migrations.
5. Deduplicate the client DTOs and align the `PUT /api/books/{bookId}` client call with the server route.

## 11. License

This repository is licensed under the **GNU General Public License v3.0** — see [`LICENSE.txt`](LICENSE.txt). Kept as-is; no license was invented or changed.
