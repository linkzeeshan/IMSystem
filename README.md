# IMSystem — Phase 1 UI/UX Build

Fresh .NET 10 MVC rebuild of the Inventory Management System. This package is Phase 1 only: a complete server-rendered MVC UI/UX with rich mock data and no database dependency.

## Stack
- ASP.NET Core MVC
- Target framework: `net10.0`
- Razor Views and partials
- In-memory mock services
- Plain CSS and vanilla JavaScript
- No Angular, React, API polling, EF Core, Dapper, or database dependency in Phase 1

## Run
```bash
dotnet restore IMSystem.slnx
dotnet run --project IMSystem.Web.csproj
```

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

## Phase 1 Boundary
This version intentionally uses in-memory mock data through `IInventoryMockService`. The profile menu and sign-in page are demo-only; signing out redirects to `/Account/Login`, but neither authentication nor route protection is enabled. Phase 2 should replace mock services with domain services, EF Core/Dapper repositories, SQL persistence, Identity authentication, audit logging, exports and PDF generation.
