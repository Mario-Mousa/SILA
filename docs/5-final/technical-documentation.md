<!--
HANDOFF
Status: Final technical documentation draft for T4.4
Owner: P2 (Database & Documentation)
Scope: Architecture, schema, security, concurrency, and operations notes
Dependencies: SILA.Web ASP.NET Core MVC application; SQL Server; Entity Framework Core; ASP.NET Core Identity
Testing: Cross-check claims against README.md, docs/3-design/erd.md, docs/3-design/schema-description.md, and source services
-->

# SILA (صِلة) — Technical Architecture & System Documentation

## 1. System purpose

SILA is an Egyptian B2B fashion supply-chain platform. It connects Brand Owners, Factory Owners, and Suppliers, with a Platform Admin responsible for organization legal verification. The platform has two deliberately segregated workflows: Manufacturing Requests negotiate production terms between one brand and one factory; Material Orders purchase catalog items from one supplier and manage inventory fulfilment.

## 2. Architecture overview

The application is an ASP.NET Core MVC web application targeting .NET 10, using Razor Views for server-rendered UI. Controllers accept HTTP requests, bind and validate view models, invoke domain services, and return views or redirects. Business rules belong in the modular Services Layer rather than in controllers.

```mermaid
flowchart TB
  Browser[User browser: Brand / Factory / Supplier / Admin]
  MVC[ASP.NET Core MVC: Controllers + Razor Views]
  Identity[ASP.NET Core Identity: authentication + roles]
  Services[Modular Services Layer]
  DB[(SQL Server via EF Core)]
  SMTP[SMTP: account confirmation only]
  Browser --> MVC
  MVC --> Identity
  MVC --> Services
  Services --> DB
  Identity --> DB
  Services --> SMTP
```

The Services Layer exposes contracts and implementations for organizations, verification, ownership checks, notifications, status history, material listings, Material Orders, Manufacturing Requests, and email confirmation. `ApplicationDbContext` maps Identity and domain entities to SQL Server. EF Core Code-First migrations establish the schema and constraints. Bootstrap, HTML/CSS, and JavaScript provide the responsive presentation layer. Operational alerts are in-app; SMTP is used for account email confirmation.

### Main modules

| Module | Responsibility |
|---|---|
| Identity and account | Registration, login, role assignment, email confirmation |
| Organizations and verification | Organization profile, legal-document submission, Admin decision |
| Material catalog | Supplier-owned listings, buyer browsing, activation and stock metadata |
| Material Orders | Single-supplier orders, status lifecycle, transactional stock deduction |
| Manufacturing Requests | Brand-to-factory production requests and offer rounds |
| Shared services | Record ownership, notifications, append-only status history |

## 3. Database design and ERD explanation

`docs/3-design/erd.md` contains the full Mermaid ERD and cardinality table; `docs/3-design/schema-description.md` contains the data dictionary. The model separates ASP.NET Core Identity users from business organizations and keeps each workflow's records independent.

### Core entities and relationships

- **ApplicationUser → Organization:** A unique `Organizations.OwnerUserId` foreign key enforces a one-to-one ownership mapping (an account owns at most one organization). Organization type is Brand, Factory, or Supplier; Admin accounts are platform users and do not require an organization profile.
- **VerificationDocument:** Each document belongs to an organization. Files are stored outside `wwwroot`; records retain type and upload timestamps.
- **Manufacturing Request workflow:** A `ManufacturingRequest` references exactly one Brand organization and one target Factory organization. `RequestOffer` records initial offers, counter-offers, and revisions as separate rounds. This workflow does not affect inventory.
- **Material Order workflow:** A `MaterialOrder` references one Buyer organization (Brand or Factory) and one Supplier. One or more `MaterialOrderLine` rows reference listings owned by that supplier. The service enforces the single-supplier rule. Each line snapshots material name, unit, and unit price so later listing edits do not rewrite order history.
- **StatusHistory:** Records the entity type and record identifier, prior and new status, acting user, note, and timestamp. The service appends entries for transitions; it is an audit ledger and is not updated in place.
- **StockMovements:** Records listing, related Material Order, quantity change, and timestamp. A negative quantity records a deduction. Successful confirmation writes inventory changes and movement records together.
- **Notifications:** User-targeted in-app messages, optional action link, read flag, and creation time.

```mermaid
erDiagram
  APPLICATION_USER ||--o| ORGANIZATION : owns
  ORGANIZATION ||--o{ VERIFICATION_DOCUMENT : submits
  ORGANIZATION ||--o{ MANUFACTURING_REQUEST : brand_or_factory
  MANUFACTURING_REQUEST ||--o{ REQUEST_OFFER : negotiates
  ORGANIZATION ||--o{ MATERIAL_LISTING : supplier
  ORGANIZATION ||--o{ MATERIAL_ORDER : buyer_or_supplier
  MATERIAL_ORDER ||--|{ MATERIAL_ORDER_LINE : contains
  MATERIAL_LISTING ||--o{ MATERIAL_ORDER_LINE : snapshots
  MATERIAL_LISTING ||--o{ STOCK_MOVEMENT : records
  MATERIAL_ORDER ||--o{ STOCK_MOVEMENT : causes
  APPLICATION_USER ||--o{ STATUS_HISTORY : changes
```

Domain foreign keys use restrictive deletion rules to protect operational history. Monetary values use `decimal(18,2)` in EGP. Listing availability is guarded by a nonnegative database check constraint. Material listings have SQL Server `rowversion` concurrency tokens. Timestamps are stored as UTC values. See the schema description for indexes, enum values, and complete columns.

## 4. Security and authorization

### Authentication and roles

ASP.NET Core Identity manages credentials and account state. The four application roles are `Brand`, `Factory`, `Supplier`, and `Admin`; role-aware authorization restricts features to the appropriate actor. Email confirmation is required by the account workflow. Admin sign-up is disabled; the development seeder provisions the administrative account.

### Record-level authorization (BR-07)

Role checks alone are insufficient for private business records. Services use `IOwnershipService` to verify the requesting user's organization is the owner or authorized participant for the specific record. This guards against changing a URL or record ID to access another organization's Material Order, listing, or Manufacturing Request. Controllers should pass the authenticated user identity to services; services enforce ownership before reads or mutations. Admin capabilities are limited to platform review duties.

### Verification documents

Verification documents are stored outside the public web root and should only be served through an authorized access path. Validate document type and file size at upload, avoid exposing storage paths, and record review outcomes with a clear note. Only verified organizations are eligible for protected marketplace actions and verified directory visibility.

## 5. Concurrency and transaction design

### Optimistic concurrency with `RowVersion`

`MaterialListing.RowVersion` maps to SQL Server `rowversion`. When two users edit a listing based on the same version, EF Core detects a stale write and reports a concurrency conflict instead of silently replacing the newer values. The UI/service should reload current values and ask the user to review before retrying.

### Atomic stock deductions (BR-03)

Stock is deducted only when a Supplier confirms a Material Order, never when the buyer submits it. Confirmation runs as one database transaction: for every order line, an update is conditioned on sufficient available quantity; if any line cannot be deducted, the operation rolls back all changes. A nonnegative check constraint is defense in depth. On success, the order status becomes `Confirmed` and corresponding `StockMovements` are persisted in the same transaction. This protects against concurrent confirmations and prevents overselling or partial reservations.

Conceptual conditional update:

```sql
UPDATE MaterialListings
SET AvailableQuantity = AvailableQuantity - @quantity
WHERE Id = @listingId AND AvailableQuantity >= @quantity;
```

The application must check that each expected update affected one row. A zero-row update means stock is insufficient or changed concurrently and the transaction must fail.

## 6. Workflow state and audit

- **Manufacturing Request:** `PendingApproval → CounterOffered / Accepted / Rejected`; negotiations can return through offer/revision rounds until a terminal decision. `Cancelled` is available according to transition rules. Each round is retained in `RequestOffer`.
- **Material Order:** `PendingReview → Confirmed / Rejected`; confirmed orders can progress to `Dispatched → Delivered`. Cancellation is subject to service transition rules.
- **Verification:** `Unverified → PendingReview → Verified / Rejected`; rejected organizations can correct and resubmit documents.

Transition validation belongs in the service layer. Each valid status transition adds a `StatusHistory` row with actor and optional note. History records are append-only and provide traceability for support and review.

## 7. Local setup and operation

Prerequisites: .NET 10 SDK and SQL Server LocalDB, Express, or compatible SQL Server. Configure `ConnectionStrings:DefaultConnection` and SMTP credentials through .NET user-secrets or deployment secret storage; never commit credentials.

```powershell
dotnet user-secrets init --project src/SILA.Web
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<local SQL Server connection string>" --project src/SILA.Web
dotnet ef database update --project src/SILA.Web
dotnet run --project src/SILA.Web
```

The Development seeder ensures roles and the default Admin account exist. Its development credentials are documented in `README.md`; change them for any non-local environment and do not rely on development seed credentials in production. Apply migrations as part of controlled deployment and back up the database according to the hosting plan.

## 8. Operational considerations and extension points

- Use database backups and verify restore procedures before release.
- Protect uploaded verification documents with access checks, size/type validation, and secure storage permissions.
- Monitor failed order confirmation/concurrency conflicts and provide actionable user messages.
- Keep operational notifications in-app; SMTP handles account confirmation as configured.
- Preserve order snapshots, `StatusHistory`, and `StockMovements`; do not delete audit or historical data to clean up listings.
- Keep controllers thin and add business rules to the relevant service contract and implementation. Schema changes require a migration owned by the database owner.

## 9. Source references

- `README.md` — setup, structure, service contracts, and development seed.
- `docs/3-design/erd.md` — relationships and ERD.
- `docs/3-design/schema-description.md` — physical schema and integrity rules.
- `docs/1-planning/project-tasks-issues.md` — business requirements and acceptance criteria.
