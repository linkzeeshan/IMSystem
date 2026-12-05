# IMSystem - Phase 1 Production-Ready UI Package

## Stack
- ASP.NET Core MVC targeting .NET 10 (`net10.0`)
- Razor Views + MVC Controllers
- Mock/static in-memory services only
- No Angular, no SPA runtime, no API polling, no database dependency in Phase 1

## Included modules
- Dashboard
- Bookings
- Stock / Godown
- Delivery Orders
- Billing / Invoices
- Users
- Roles
- Settings / Master Data
- Reports

## Run
```bash
dotnet restore
dotnet run
```

Open the URL shown by the .NET runner.

## Phase boundary
Phase 1 is UI/UX + mock data only. Phase 2 should add domain/application layers, EF Core, Dapper where appropriate, SQL persistence, Identity, audit logs, real PDF/export generation, and production validation.
