# AgriConnect

Service-oriented platform that connects **farmers**, **suppliers** and **agriculture officers**.
Built for CSE5203 Service Oriented Computing (ICBT / Cardiff Met) with .NET 10.

Every supplier quotation is price-checked by an agriculture officer before the farmer sees it.

## Architecture

| Project | Port | Owner | Purpose |
|---|---|---|---|
| ApiGateway (Ocelot) | 5000 | Mathan | Single entry point: `/gateway/...` |
| FarmerService | 5001 | Shanthosh | Supply requests, crop listings, orders |
| SupplierService | 5002 | Thinesh | Products, quotations, deliveries, profile |
| OfficerService | 5003 | Mathan | Price verification, compliance, recommendations |
| AdminService | 5004 | Mathan | Login/register (JWT), users, analytics, monitoring |
| ClientApp (MVC) | 5100 | Mathan + team | Web pages for all four roles |
| AgriConnect.Shared | - | Mathan | Shared JWT setup and DTOs |

Each service has its **own database** (AdminDB, OfficerDB, FarmerDB, SupplierDB).
The ClientApp only talks to the gateway. All services validate the same JWT issued by the Admin service.

### Main workflow

1. **Farmer** creates a supply request (FarmerService).
2. **Supplier** sees it under Farmer Requests (SupplierService reads it from FarmerService) and sends a quotation.
3. SupplierService submits the quotation to **OfficerService** (`POST /api/verifications/submit`).
4. **Officer** approves or rejects it (a second decision returns 409 Conflict).
5. OfficerService notifies SupplierService (`PUT /api/quotations/{id}/verification`) and FarmerService
   (`PUT /api/requests/{id}/status`). Notifications are best effort with a 5 s timeout, so a stopped
   service never undoes a decision.
6. **Farmer** sees the officer-approved price under My Supply Requests.

**Admin** manages users and sees analytics and service health for all services.

## How to run

**Requirements:**
- Visual Studio 2026 with .NET SDK 10.0.4xx (see `global.json`).
- SQL Server Express (`.\SQLEXPRESS`).

**Steps:**
1. **Databases**
   - AdminDB and OfficerDB are created automatically on first run (EF migrations).
   - SupplierDB is created automatically on first run (`EnsureCreated`).
   - FarmerDB: open `sql/FarmerDB_setup.sql` in SSMS and press Execute.
   - The SQL login used by Admin and Officer must exist on your SQL Server, and the connection strings
     in `appsettings.json` must match it.
2. **Start all projects:** Solution → *Configure Startup Projects* → *Multiple startup projects* → set
   ApiGateway, AdminService, OfficerService, FarmerService, SupplierService and ClientApp to **Start**.
3. Press **F5** and open <http://localhost:5100>.
4. **Create users**
   - Farmers and suppliers can register themselves.
   - Officer accounts are created by an Admin (Admin → Users → Create user).

## API documentation

Each service shows its API with Scalar (not Swagger) in Development:
`http://localhost:5001/scalar/v1` … `http://localhost:5004/scalar/v1`.

## Security notes

- Passwords are hashed with BCrypt (AdminService).
- JWT with role claims. Every API except login/register needs a token, and role checks protect
  officer, admin and supplier actions.
- The JWT key and database passwords in `appsettings.json` are for local development only.
  In production they would come from user secrets or environment variables.
