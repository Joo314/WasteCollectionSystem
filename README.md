# Smart Multi-Vendor Waste Collection Platform

A backend system for a multi-vendor smart waste collection platform, built
with **ASP.NET Core (.NET 8)**. Citizens request waste pickups, vendors
manage trucks and drivers, drivers complete pickups on a schedule, and the
platform takes a 15% commission on every completed pickup before paying
vendors out monthly.

## Tech Stack

- **ASP.NET Core Web API** (.NET 8)
- **Entity Framework Core** (Code First) + SQL Server
- **JWT Bearer Authentication** with role-based authorization
- **N-Tier Architecture** (API / BLL / DAL / Domain) with the **Repository Pattern**
- **Unit Testing** — xUnit, Moq, FluentAssertions

## What This Project Demonstrates

- A clean separation between layers: controllers never touch the database
  directly, and business logic never depends on Entity Framework Core —
  everything goes through `IGenericRepository<T>`, which also makes the
  business logic fully unit-testable without a real database.
- Role-based access control across three distinct user types (Citizen,
  VendorAdmin, Driver), enforced consistently on every endpoint.
- Real business logic beyond CRUD: dynamic pricing, commission calculation,
  special-truck assignment rules, and monthly payout aggregation via LINQ.
- A test suite that catches actual edge cases — duplicate transaction
  prevention, case-insensitive area matching, and access-control gaps.
- Complete API documentation so a frontend team can integrate without
  reading the backend source.

```
Controller  →  Service (BLL)  →  IGenericRepository<T> (DAL)  →  ApplicationDbContext (EF Core)
```

## Core Business Rules

- Price = `BasePricePerKg × Weight` + optional weight/distance fees from a
  matching pricing rule.
- Waste types marked as requiring a special truck can only be assigned to
  drivers with a matching special truck.
- A fixed 15% platform commission is applied automatically when a driver
  marks a pickup as completed.
- Monthly vendor payouts are generated via LINQ aggregation (`GroupBy` on
  vendor/month/year), skipping any month that already has a payout.
- Vendors only see pickup requests in their own operating area
  (case-insensitive match).

## Project Structure

```
WasteCollection.Api            -> Controllers, Program.cs, appsettings
WasteCollection.BLL            -> Services (business rules, pricing, commission)
WasteCollectoin.DAL            -> ApplicationDbContext, Migrations, Repositories
WasteCollection.Domain         -> Entities, DTOs
WasteCollection.Tests          -> Unit tests (xUnit + Moq + FluentAssertions)
```

## API Reference

Base URL (local development): `https://localhost:{port}/api`
All protected endpoints require the header:
```
Authorization: Bearer {token}
```

| Method | Route | Role required | Description |
|---|---|---|---|
| POST | `/auth/register` | none | Create a Citizen, VendorAdmin, or Driver account |
| POST | `/auth/login` | none | Returns a JWT |
| POST | `/requests` | Citizen | Create a waste pickup request |
| GET | `/requests/waste-types` | Citizen | List the waste types and their prices |
| GET | `/requests/my` | Citizen | List the citizen's own requests |
| GET | `/vendor/requests/pending` | VendorAdmin | Pending requests in the vendor's operating area |
| GET | `/vendor/drivers` | VendorAdmin | List the drivers |
| POST | `/vendor/assign-driver/{requestId}` | VendorAdmin | Assign a driver to a request |
| GET | `/vendor/transactions` | VendorAdmin | This vendor's own transactions only |
| GET | `/vendor/payout-summary` | VendorAdmin | This vendor's own monthly payout summary only |
| GET | `/vendor/assigned-requests` | VendorAdmin | Requests currently assigned |
| POST | `/vendor/accept-request/{requestId}` | VendorAdmin | Accept a request for this vendor |
| POST | `/driver/complete-pickup/{id}` | Driver | Mark a pickup completed, creates the transaction |
| GET | `/driver/schedule` | Driver | The driver's own schedule |
| GET | `/driver/my-requests` | Driver | Requests assigned to this driver |
| POST | `/driverschedule` | VendorAdmin | Add a driver's schedule for an area/date |
| GET | `/driverschedule` | VendorAdmin, Driver | List all schedules |
| GET | `/payout/payout-summary` | VendorAdmin | Payout summary across all vendors |
| POST | `/payout/generate-payouts` | VendorAdmin | Generate monthly payouts from completed transactions |
| GET | `/admin/transactions` | VendorAdmin | All transactions, unfiltered |



## Getting Started

1. Clone the repo
2. Check `DefaultConnection` in `WasteCollection.Api/appsettings.json`. It uses
   the local SQL Server by default
3. Open `WasteCollection.Api.sln` and run the `WasteCollection.Api` project. The
   first run creates the database and adds four waste types
4. The website opens in the browser, and Swagger UI is at `/swagger`

## Frontend

A simple website in `WasteCollection.Api/wwwroot`, written in plain HTML, CSS, and
JavaScript. It calls the API with `fetch` and sends the JWT with every request.

| Page | What the user can do |
|---|---|
| Citizen | Request a pickup and follow its status, company, and driver |
| Collection company | Accept requests in its area, assign and schedule drivers, and see its earnings |
| Driver | See assigned pickups, complete them, and check the schedule |

To try it, create one account of each type. The company and the pickup request
must use the same area.

## Testing

```bash
cd WasteCollection.Tests
dotnet test
```

Coverage includes authentication and JWT claims, dynamic pricing
calculation, driver assignment and special-truck rules, commission
calculation, duplicate-transaction/duplicate-payout prevention, and
vendor-scoped data access.

## Known Limitations

- `DistanceFee` is a flat configured value, not a real distance calculation
  between coordinates — that would require latitude/longitude fields not
  currently in the schema.
- There is no dedicated `Admin` role separate from `VendorAdmin`; the
  vendor-scoped `/vendor/transactions` endpoint is the recommended one for
  day-to-day use over the unscoped `/admin/transactions`.
- Trucks can only be added in the database, so waste types that need a special
  truck cannot be assigned from the website.

## Deliverables
- Full source code + unit tests (`WasteCollection.Tests`)
