# SILA (صِلة) — API & Endpoints Documentation

> **Project:** SILA (صِلة) — Egypt's B2B Apparel Supply-Chain Operating System  
> **Track:** DEPI — Full Stack .NET  
> **Architecture:** ASP.NET Core 10 Hybrid (OpenAPI 3.0 REST APIs + Server-Rendered MVC & JSON Endpoints)  
> **Swagger UI (Enabled in All Environments):**  
> • Docker Compose: `http://localhost:8080/swagger`  
> • Local Development: `http://localhost:5093/swagger` (or `https://localhost:7246/swagger`)  
> **OpenAPI Spec JSON:** `/swagger/v1/swagger.json`

---

## 1. Public REST API Endpoints (Swagger / OpenAPI 3.0)

All REST API controllers reside in `src/SILA.Web/Controllers/Api/`, return `application/json`, map domain entities through immutable DTOs (`src/SILA.Web/Models/Api/ApiDtos.cs`), and support CORS (`SilaApiCors` policy).

### 1.1 Health Check (`HealthController`)

| Method | Route | Status Codes | Description |
|---|---|---|---|
| `GET` | `/api/health` | `200 OK`, `503 ServiceUnavailable` | Verifies application liveness and live SQL Server connectivity (`CanConnectAsync`). |

**Example `200 OK` Response (`HealthStatusDto`):**
```json
{
  "status": "Healthy",
  "database": "Connected",
  "timestampUtc": "2026-12-11T15:17:56Z",
  "environment": "Production"
}
```

### 1.2 Subscription Plans (`PlansApiController`)

| Method | Route | Status Codes | Description |
|---|---|---|---|
| `GET` | `/api/plans` | `200 OK` | Lists all SILA Freemium SaaS subscription tiers (`Free`, `Pro`, `Enterprise`), EGP pricing, quotas, and search priority ranks. |

**Example `200 OK` Response (`SubscriptionPlanDto[]`):**
```json
[
  {
    "plan": "Free",
    "monthlyPriceEgp": 0,
    "currency": "EGP",
    "maxActiveListings": 3,
    "maxOpenManufacturingRequests": 3,
    "searchPriorityRank": 1,
    "hasProBadge": false
  },
  {
    "plan": "Pro",
    "monthlyPriceEgp": 499,
    "currency": "EGP",
    "maxActiveListings": null,
    "maxOpenManufacturingRequests": null,
    "searchPriorityRank": 2,
    "hasProBadge": true
  },
  {
    "plan": "Enterprise",
    "monthlyPriceEgp": 1299,
    "currency": "EGP",
    "maxActiveListings": null,
    "maxOpenManufacturingRequests": null,
    "searchPriorityRank": 3,
    "hasProBadge": true
  }
]
```

### 1.3 Raw Materials Catalog (`MaterialsApiController`)

| Method | Route | Query / Path Params | Status Codes | Description |
|---|---|---|---|---|
| `GET` | `/api/materials` | `search` (string?), `category` (string?), `page` (int = 1), `pageSize` (int = 12, clamped 1–50) | `200 OK` | Paginated active material listings from verified suppliers, ranked by `SubscriptionPlan` (`Enterprise > Pro > Free`) then newest. |
| `GET` | `/api/materials/categories` | — | `200 OK` | Returns distinct active material categories. |
| `GET` | `/api/materials/{id}` | `id` (int, path) | `200 OK`, `404 NotFound` | Returns full DTO for a single active material listing. |

**Example `200 OK` Response (`PagedApiResponse<MaterialListingDto>`):**
```json
{
  "items": [
    {
      "id": 1,
      "name": "Giza 86 Combed Cotton Poplin (60s)",
      "category": "100% Egyptian Cotton",
      "description": "Ultra-smooth lightweight poplin woven from long-staple Giza 86 cotton.",
      "unit": "Meter",
      "unitPrice": 145.00,
      "currency": "EGP",
      "availableQuantity": 1800,
      "isOutOfStock": false,
      "supplierOrganizationId": 5,
      "supplierName": "Misr Fine Weaving & Yarns",
      "supplierPlan": "Pro",
      "supplierCity": "El-Mahalla El-Kubra",
      "createdAt": "2026-12-11T12:00:00Z"
    }
  ],
  "totalCount": 61,
  "page": 1,
  "pageSize": 12,
  "totalPages": 6
}
```

### 1.4 Verified Partner Directories (`DirectoryApiController`)

| Method | Route | Query / Path Params | Status Codes | Description |
|---|---|---|---|---|
| `GET` | `/api/suppliers` | `search` (string?), `city` (string?), `page` (int = 1), `pageSize` (int = 12, clamped 1–50) | `200 OK` | Paginated directory of verified Egyptian raw material suppliers, ordered by subscription priority (`Enterprise > Pro > Free`). |
| `GET` | `/api/suppliers/{id}` | `id` (int, path) | `200 OK`, `404 NotFound` | Single verified supplier organization summary. |
| `GET` | `/api/factories` | `search` (string?), `city` (string?), `page` (int = 1), `pageSize` (int = 12, clamped 1–50) | `200 OK` | Paginated directory of verified garment manufacturing factories, ordered by subscription priority. |
| `GET` | `/api/factories/{id}` | `id` (int, path) | `200 OK`, `404 NotFound` | Single verified factory organization summary. |

**Example `200 OK` Item (`OrganizationSummaryDto`):**
```json
{
  "id": 3,
  "name": "Delta Garments & Apparel Co.",
  "type": "Factory",
  "city": "10th of Ramadan",
  "description": "Specialized in denim manufacturing, woven shirts, and outerwear with 500+ sewing stations.",
  "address": "Industrial Zone B3, Plot 14",
  "contactPhone": "01122223333",
  "verificationStatus": "Verified",
  "subscriptionPlan": "Pro",
  "createdAt": "2026-12-11T12:00:00Z"
}
```

---

## 2. MVC Security & Localization Conventions

| Convention | Implementation |
|---|---|
| **Authentication** | ASP.NET Core Identity Cookie (`.SILA.Auth`, `HttpOnly = true`, 7-day sliding expiration). |
| **CSRF Protection** | **100%** of state-changing MVC `POST` actions enforce `[ValidateAntiForgeryToken]`. |
| **Role & Record Authorization** | `[Authorize(Roles = "...")]` paired with `IOwnershipService` record-level ownership checks (`403 Forbidden` on cross-organization IDOR attempts). |
| **Bilingual Localization** | `CookieRequestCultureProvider` + `JsonLocalizationStore` (`en.json` & `ar.json`, 988 keys each). Numeric parsing stays on `en` while UI switches seamlessly between `en` (LTR) and Egyptian `ar` (RTL). |
| **Quota Enforcement** | Enforced inside `MaterialListingService` & `ManufacturingRequestService` via `QuotaExceededException` (Free tier max: 3 active listings / 3 open manufacturing requests). |

---

## 3. Core Web Application Routes (MVC Controllers)

### 3.1 Public, Pricing & Authentication
| Method | Route | Auth | Description |
|---|---|---|---|
| `GET` | `/`, `/Home/Suppliers`, `/Home/Factories` | Anonymous | Landing page and priority-ranked verified partner directories. |
| `GET` | `/Pricing` | Anonymous / Authenticated | Displays `Free`, `Pro` (499 EGP), and `Enterprise` (1,299 EGP) tiers + live Quota progress bar & upgrade history for signed-in organizations. |
| `POST` | `/Pricing/RequestUpgrade` | `Brand`, `Factory`, `Supplier` | Submits a `SubscriptionUpgradeRequest` with InstaPay / Bank transfer reference (`[ValidateAntiForgeryToken]`). |
| `GET`/`POST` | `/Account/Register`, `/Account/Login`, `/Account/Logout` | Anonymous / Auth | Atomic User + Organization registration, Identity sign-in, and cookie sign-out. |

### 3.2 Admin Verification & Subscription Upgrades (`AdminController` — `[Authorize(Roles = "Admin")]`)
| Method | Route | Description |
|---|---|---|
| `GET` | `/Admin?tab=verifications\|upgrades` | Dual-tab queue for pending legal verifications and pending subscription upgrade requests. |
| `GET` | `/Admin/Review/{id}` | Inspects organization profile and uploaded legal documents. |
| `POST` | `/Admin/Decide` | Approves (`Verified`) or rejects (`Rejected`, note required) organization verification. |
| `POST` | `/Admin/ApproveUpgrade` | Approves upgrade request, activates `Pro`/`Enterprise` for 30 days atomically, and sends instant in-app notification. |
| `POST` | `/Admin/RejectUpgrade` | Rejects upgrade request with mandatory admin feedback note and notifies the owner. |

### 3.3 Supplier Catalog (`MaterialsController`)
| Method | Route | Auth | Description |
|---|---|---|---|
| `GET` | `/Materials`, `/Materials/Browse`, `/Materials/Details/{id}` | Anonymous | Priority-sorted active raw material catalog (`Enterprise > Pro > Free`) and listing details. |
| `GET` | `/Materials/Manage` | `Supplier` | Lists all active and deactivated listings owned by the signed-in supplier. |
| `GET`/`POST` | `/Materials/Create` | `Supplier` (Verified) | Creates active listing; catches `QuotaExceededException` when Free tier reaches 3 active listings. |
| `GET`/`POST` | `/Materials/Edit/{id}` | `Supplier` (Owner) | Updates listing with `IOwnershipService` check and `RowVersion` optimistic concurrency validation. |
| `POST` | `/Materials/Deactivate/{id}` | `Supplier` (Owner) | Soft-deactivates listing (`IsActive = false`), preserving historical orders. |

### 3.4 Material Orders & 3-Layer Anti-Overselling (`OrdersController`)
| Method | Route | Auth | Description |
|---|---|---|---|
| `GET` | `/Orders`, `/Orders/Details/{id}` | `Brand`, `Factory`, `Supplier` | Lists orders and shows frozen line snapshots (`MaterialNameSnapshot`, `UnitSnapshot`, `UnitPriceSnapshot`) + audit trail. |
| `GET`/`POST` | `/Orders/Checkout`, `/Orders/SubmitCheckout` | `Brand`, `Factory` | Creates `PendingReview` order with immutable price snapshots, logs `StatusHistory`, notifies Supplier. |
| `POST` | `/Orders/Confirm/{id}` | `Supplier` (Owner) | **Atomic Transaction:** re-checks stock, deducts `AvailableQuantity`, writes `StockMovement`, checks `RowVersion`, rolls back on conflict. |
| `POST` | `/Orders/Reject`, `/Dispatch/{id}`, `/Deliver/{id}`, `/Cancel/{id}` | Role & Owner | Enforces strict legal order state machine transitions. |

### 3.5 Manufacturing Requests & Multi-Round Counter-Offers (`ManufacturingRequestsController` / `RequestsController`)
| Method | Route | Auth | Description |
|---|---|---|---|
| `GET`/`POST` | `/Requests/Create`, `/ManufacturingRequests/Create` | `Brand` (Verified) | Submits production brief + Round 1 offer; enforces Free-tier 3 open-request quota (`QuotaExceededException`). |
| `GET` | `/Requests/Details/{id}`, `/ManufacturingRequests/Details/{id}` | `Brand`, `Factory` (Owner) | Displays specs, full `RequestOffer` negotiation timeline, and role actions. |
| `POST` | `/ManufacturingRequests/Accept`, `/Reject`, `/CounterOffer`, `/AcceptCounterOffer`, `/RejectCounterOffer`, `/ReviseOffer`, `/Cancel` | Role & Owner | Manages full multi-round negotiation state machine with append-only `StatusHistory` and notifications. |

### 3.6 Dashboards, History & Notifications JSON
| Method | Route | Auth | Response | Description |
|---|---|---|---|---|
| `GET` | `/Dashboard`, `/Dashboard/Requests` | `[Authorize]` | HTML | Role-specific KPIs and unified Sent/Received request & order hub. |
| `GET` | `/History`, `/History/Details` | `[Authorize]` | HTML / Redirect | Organization-scoped append-only status audit trail (`IOwnershipService` verified). |
| `GET` | `/Notifications`, `/Notifications/UnreadCount` | `[Authorize]` | HTML / JSON | Notification center and live JSON badge counter (`{"count": 3}`). |
| `POST` | `/Notifications/MarkAsRead/{id}`, `/Notifications/MarkAllAsRead` | `[Authorize]` | JSON / Redirect | Marks notifications read (`{"success": true}`). |
