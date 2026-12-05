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
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=InventoryOS;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True" --project IMSystem.Web.csproj
dotnet user-secrets set "BootstrapAdmin:UserName" "admin" --project IMSystem.Web.csproj
dotnet user-secrets set "BootstrapAdmin:Email" "admin@example.com" --project IMSystem.Web.csproj
dotnet user-secrets set "BootstrapAdmin:Password" "<set-a-unique-secret-locally>" --project IMSystem.Web.csproj
dotnet ef database update --project IMSystem.Web.csproj
dotnet run --project IMSystem.Web.csproj
```

The bootstrap password must be at least 12 characters and satisfy the configured complexity rules. The first administrator is provisioned only when the Identity database contains no users; bootstrap secrets are not needed on later starts. Remove the bootstrap password from local secrets after provisioning with `dotnet user-secrets remove "BootstrapAdmin:Password" --project IMSystem.Web.csproj`. Public registration is disabled. In production, supply `ConnectionStrings__DefaultConnection` and `BootstrapAdmin__*` from the deployment secret store, and use a SQL Server certificate trusted by the host rather than `TrustServerCertificate=True`.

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
