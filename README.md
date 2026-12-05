# InventoryOS

InventoryOS is a .NET 10 MVC inventory operations portal. Business modules currently use in-memory mock data; sign-in accounts and roles use ASP.NET Core Identity with SQL Server.

## Stack
- ASP.NET Core MVC
- Target framework: `net10.0`
- Razor Views and partials
- ASP.NET Core Identity
- Entity Framework Core with SQL Server
- In-memory mock business services
- Plain CSS and vanilla JavaScript
- No Angular, React, API polling, or Dapper

## Run

Configure local SQL Server and first-admin settings in user secrets. Do not put database credentials or passwords in source control:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=InventoryManagement;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True" --project IMSystem.Web.csproj
dotnet user-secrets set "BootstrapAdmin:UserName" "admin" --project IMSystem.Web.csproj
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project IMSystem.Web.csproj
dotnet user-secrets set "BootstrapAdmin:Password" "<set-a-unique-secret-locally>" --project IMSystem.Web.csproj
dotnet ef database update --project IMSystem.Web.csproj --context ApplicationDbContext
dotnet run --project IMSystem.Web.csproj
```

The bootstrap password must be at least 12 characters and satisfy the configured complexity rules. The first administrator is provisioned only when the Identity database contains no users; bootstrap secrets are not needed on later starts. Remove the bootstrap password from local secrets after provisioning with `dotnet user-secrets remove "BootstrapAdmin:Password" --project IMSystem.Web.csproj`. Public registration is disabled. The local `InventoryManagement` database already contains an integer-key Identity schema and existing records. Its baseline migration must only be applied after verifying the schema; back up existing databases before migration. In production, supply `ConnectionStrings__DefaultConnection` and `BootstrapAdmin__*` from the deployment secret store, and use a SQL Server certificate trusted by the host rather than `TrustServerCertificate=True`.

The current application uses integer-key Identity models for `InventoryManagement`. The original string-key migration is retained under `LegacyApplicationDbContext`; specify `--context ApplicationDbContext` for current migration commands. The existing `InventoryManagement` schema was backed up, checked against the current model, and baselined in `__EFMigrationsHistory`; its existing administrator and role assignments were preserved. For a new empty database, the initial migration creates the Identity schema normally. Do not apply that create-table migration directly to an existing database whose Identity tables already exist.

To add another administrator, run `.\Scripts\Create-Admin.ps1` from PowerShell. The command is restricted to local SQL Server instances, displays the target database, and requires typing `CREATE` to confirm. It prompts for a unique username and email and reads the password twice without displaying it or saving it to user secrets. Passwords must satisfy the Identity password policy. The existing `admin@inventory.com` account is not changed.

Default URLs from `launchSettings.json`:
- https://localhost:7045
- http://localhost:5045

## Included Modules
- Dashboard
- Bookings
- Stock / Godown Inventory
- Delivery Orders
- Billing / Invoices
- Users
- Roles
- Settings / Master Data
- Reports

## Authentication and data boundary
- Portal pages require authentication. User, role, and settings administration require the `Admin` role.
- Sign in with the provisioned username or email at `/Account/Login`; profile and password changes are available from the account menu.
- Business records, including the Users administration listing, are still mock data held in memory and reset on restart. Only Identity accounts and roles are persisted in SQL Server.
- Database schema changes are managed with EF Core migrations. Apply migrations during deployment before starting the application.
