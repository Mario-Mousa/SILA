<!--
═══════════ HANDOFF ═══════════════════════════════════
Task:        T4.4 | Owner: P2 / P4 | Status: DONE
What exists: Complete API & MVC Endpoints Documentation for SILA (صِلة) covering all Controllers, Routes, Auth, DTOs/ViewModels, JSON Endpoints, and Status Codes
Depends on:  Controllers/*, Models/ViewModels/*, Services/Interfaces/*
Used by:     DEPI Evaluation Committee, Developers, QA Team
How to test: Cross-check every route and HTTP method against src/SILA.Web/Controllers/*
Notes:       Follows SILA ASP.NET Core MVC architecture (Part 5.1): server-rendered MVC endpoints + JSON notification endpoints
═══════════════════════════════════════════════════════
-->

# SILA (صِلة) — API & Endpoints Documentation

> **Project:** SILA (صِلة) — Egyptian Fashion Supply Chain B2B Platform  
> **Architecture:** ASP.NET Core 10 MVC + JSON Endpoints (`NotificationsController`)  
> **Authentication:** Cookie-based ASP.NET Core Identity (`.SILA.Auth`) + Anti-Forgery Tokens (`[ValidateAntiForgeryToken]`)  
> **Authorization Standard:** Role-Based Access Control (`Admin`, `Brand`, `Factory`, `Supplier`) + Record-Level Ownership (`BR-07` via `IOwnershipService`)  
> **Base URLs (Local Development):** `https://localhost:7246` | `http://localhost:5093`

---

## 1. Security & Response Conventions

| Convention | Behavior |
|---|---|
| **Authentication Scheme** | ASP.NET Core Identity Cookie (`.SILA.Auth`), 7-day sliding expiration. Unauthenticated requests to `[Authorize]` endpoints redirect (`302`) to `/Account/Login`. |
| **CSRF Protection** | All state-changing `POST` endpoints validate `[ValidateAntiForgeryToken]`. |
| **Role Authorization** | Violations return `302` redirect to `/Account/AccessDenied` (or `403 Forbidden` for API/non-interactive calls). |
| **Record-Level Authorization (`BR-07`)** | Protected `Orders`, `ManufacturingRequests`, `Materials`, `History`, and `Profile` actions verify organization ownership via `IOwnershipService` and return **`403 Forbidden`** (`ForbidResult`) on cross-organization access attempts. |
| **JSON Endpoints** | `NotificationsController` exposes lightweight JSON endpoints for the top-nav notification bell (`GET /Notifications/UnreadCount`) and AJAX read toggling (`POST /Notifications/MarkAsRead/{id}`, `POST /Notifications/MarkAllAsRead`). |

---

## 2. Public & Directory Endpoints (`HomeController`)

| Method | Route | Auth | Parameters | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/` or `/Home/Index` | Anonymous | — | `200 OK` (HTML) | Public landing page with role value propositions and directory CTAs. |
| `GET` | `/Home/RoleChoice` | Anonymous | `actionType` (`Register`\|`Login`), `role` (`Brand`\|`Factory`\|`Supplier`) | `200 OK` (HTML) | Role-selection gateway before sign-up or login. |
| `GET` | `/Home/Suppliers` | Anonymous | `search` (string?), `city` (string?), `page` (int = 1) | `200 OK` (HTML) | Paginated directory of **Verified** Suppliers (9 per page). |
| `GET` | `/Home/Factories` | Anonymous | `search` (string?), `city` (string?), `page` (int = 1) | `200 OK` (HTML) | Paginated directory of **Verified** Factories (9 per page). |
| `GET` | `/Home/Privacy` | Anonymous | — | `200 OK` (HTML) | Platform privacy and data isolation policy. |
| `GET` | `/Home/Error` | Anonymous | — | `200 OK` (HTML) | Non-cached error view displaying diagnostic `RequestId`. |

---

## 3. Authentication & Account Endpoints (`AccountController`)

| Method | Route | Auth | Request Model / Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/Account/Register` | Anonymous | `role` (string?) | `200 OK` (HTML) | Registration form tailored for Brand, Factory, or Supplier. |
| `POST` | `/Account/Register` | Anonymous | `RegisterViewModel` (`FullName`, `Email`, `Password`, `ConfirmPassword`, `Role`, `OrganizationName`, `City`, `ContactPhone`, role-specific fields) | `302 Redirect` to `EmailConfirmationSent` / `200` on validation error | Atomically creates `ApplicationUser` + `Organization` (`VerificationStatus = Unverified`) in one transaction, assigns role (blocks `Admin`), dispatches confirmation email. |
| `GET` | `/Account/EmailConfirmationSent` | Anonymous | — | `200 OK` (HTML) | Displays email confirmation instructions. |
| `GET` | `/Account/ConfirmEmail` | Anonymous | `userId` (string), `token` (string) | `200 OK` / Error view | Validates Identity email token and sets `EmailConfirmed = true`. |
| `GET` | `/Account/ResendConfirmationEmail` | Anonymous | — | `200 OK` (HTML) | Renders resend confirmation email form. |
| `POST` | `/Account/ResendConfirmationEmail` | Anonymous | `ResendConfirmationEmailViewModel` (`Email`) | `302 Redirect` | Re-sends email verification link if unconfirmed. |
| `GET` | `/Account/Login` | Anonymous | `returnUrl` (string?) | `200 OK` (HTML) | Renders sign-in page. |
| `POST` | `/Account/Login` | Anonymous | `LoginViewModel` (`Email`, `Password`, `RememberMe`), `returnUrl` | `302 Redirect` to `/Dashboard` or `/Admin` | Authenticates user, enforces `EmailConfirmed`, attaches `TempData["UnverifiedNotice"]` if unverified. |
| `GET` | `/Account/UnverifiedNotice` | `[Authorize]` | — | `200 OK` (HTML) | Displays verification status guidance for unverified accounts. |
| `POST` | `/Account/Logout` | `[Authorize]` | `[ValidateAntiForgeryToken]` | `302 Redirect` to `/` | Signs out current session cookie. |
| `GET` | `/Account/AccessDenied` | Anonymous | — | `200 OK` (HTML) | Displays role/access denial notice. |

---

## 4. Organization Profile & Verification (`ProfileController`)

All routes require `[Authorize]`. Mutations verify organization ownership (`BR-07`).

| Method | Route | Auth | Request Model / Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/Profile` | Authenticated | — | `200 OK` (HTML) / `302` to `/Admin` for Admin | Displays organization profile, verification status, and uploaded documents. |
| `GET` | `/Profile/Edit` | Authenticated | — | `200 OK` (HTML) | Renders profile editor pre-populated with current organization data. |
| `POST` | `/Profile/Edit` | Authenticated | `EditProfileViewModel` (`OrganizationId`, `Name`, `City`, `ContactPhone`, `Description`, `InstagramUrl`, `PortfolioText`, `Address`, `LogoFile` [`.png,.jpg,.jpeg,.svg`, $\le 2\text{MB}$]) | `302 Redirect` / **`403 Forbidden`** if `OrganizationId` mismatch | Updates organization profile and optional logo. |
| `POST` | `/Profile/UploadDocument` | Authenticated | `UploadVerificationDocumentViewModel` (`OrganizationId`, `DocumentType`, `File` [`.pdf,.png,.jpg,.jpeg`, $\le 5\text{MB}$]) | `302 Redirect` / **`403 Forbidden`** if `OrganizationId` mismatch | Saves verification file, records `VerificationDocument`, sets status to `PendingReview`, notifies Admin. |

---

## 5. Admin Verification Queue (`AdminController`)

All endpoints strictly enforce `[Authorize(Roles = "Admin")]`.

| Method | Route | Auth | Request Model / Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/Admin` | `Admin` | — | `200 OK` (HTML) | Lists all organizations with `VerificationStatus == PendingReview`. |
| `GET` | `/Admin/Review/{id}` | `Admin` | `id` (int, Organization ID) | `200 OK` / `404 NotFound` | Displays organization profile details and submitted legal documents. |
| `POST` | `/Admin/Decide` | `Admin` | `AdminDecisionInputModel` (`OrganizationId`, `Action` = `"Approve"`\|`"Reject"`, `Note`) | `302 Redirect` / `400 BadRequest` / `404 NotFound` | Approves (`Verified`) or rejects (`Rejected`, mandatory `Note`) organization and dispatches in-app notification. |

---

## 6. Supplier Material Catalog (`MaterialsController`)

| Method | Route | Auth | Request Model / Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/Materials` or `/Materials/Browse` | Anonymous | `search` (string?), `category` (string?), `page` (int = 1) | `200 OK` (HTML) | Browses active listings from **Verified** suppliers with keyword search, category filter, and 12-item pagination. |
| `GET` | `/Materials/Details/{id}` | Anonymous | `id` (int, Listing ID) | `200 OK` / `404 NotFound` | Displays listing price, unit, stock availability (`Out of Stock` when `0`), and supplier info. |
| `GET` | `/Materials/Manage` | `Supplier` | — | `200 OK` (HTML) | Lists all active and deactivated listings owned by the signed-in supplier. |
| `GET` | `/Materials/Create` | `Supplier` | — | `200 OK` (HTML) / `302` if unverified | Renders create listing form (requires `Verified` organization). |
| `POST` | `/Materials/Create` | `Supplier` | `MaterialListingFormViewModel` (`Name`, `Category`, `Description`, `Unit`, `UnitPrice` $> 0$, `AvailableQuantity` $\ge 0$) | `302 Redirect` / `200` on validation error | Creates active listing (`BR-01`). |
| `GET` | `/Materials/Edit/{id}` | `Supplier` | `id` (int) | `200 OK` / **`403 Forbidden`** if not owner / `404` | Renders edit form with `RowVersion` concurrency token (`BR-07`). |
| `POST` | `/Materials/Edit/{id}` | `Supplier` | `id` (int), `MaterialListingFormViewModel` | `302 Redirect` / **`403 Forbidden`** / `200` on concurrency conflict | Updates listing with optimistic `RowVersion` check. |
| `POST` | `/Materials/Deactivate/{id}` | `Supplier` | `id` (int), `[ValidateAntiForgeryToken]` | `302 Redirect` / **`403 Forbidden`** | Soft-deactivates listing (`IsActive = false`, `BR-05`) preserving order history. |

---

## 7. Material Orders & Atomic Stock (`OrdersController`)

All routes require `[Authorize]`. Every record-specific endpoint validates `IOwnershipService.CanAccessMaterialOrderAsync` (`BR-07`).

| Method | Route | Auth | Request Model / Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/Orders` | `Brand`, `Factory`, `Supplier` | `status` (`MaterialOrderStatus?`) | `200 OK` (HTML) | Lists orders placed (Buyer) or received (Supplier) with status counters. |
| `GET` | `/Orders/Checkout` | `Brand`, `Factory` | `listingId` (int), `quantity` (int = 1) | `200 OK` / `400` / `404` | Checkout summary for a single active listing (`BR-02`, `BR-06`). |
| `POST` | `/Orders/SubmitCheckout` | `Brand`, `Factory` | `OrderCheckoutSubmitModel` (`ListingId`, `SupplierOrgId`, `Quantity`) | `302` to `/Orders/Details/{id}` / `200` on rule error | Creates `MaterialOrder` (`PendingReview`), snapshots name/unit/price (`BR-04`), logs `StatusHistory` (`BR-08`), notifies Supplier (`BR-10`). |
| `GET` | `/Orders/Details/{id}` | `Brand`, `Factory`, `Supplier` | `id` (int) | `200 OK` / **`403 Forbidden`** / `404` | Shows line snapshots, totals, and chronological `StatusHistory`. |
| `POST` | `/Orders/Confirm/{id}` | `Supplier` | `id` (int), `[ValidateAntiForgeryToken]` | `302 Redirect` / **`403 Forbidden`** | **Atomic Transaction (`BR-03`)**: re-checks stock, deducts `AvailableQuantity`, inserts `StockMovement` (`BR-09`), sets `Confirmed`, handles `DbUpdateConcurrencyException` rollback. |
| `POST` | `/Orders/Reject` | `Supplier` | `OrderRejectViewModel` (`OrderId`, `Reason` [Required]) | `302 Redirect` / **`403 Forbidden`** | Transitions `PendingReview` $\to$ `Rejected` with mandatory reason (`Part 4.4`). |
| `POST` | `/Orders/Dispatch/{id}` | `Supplier` | `id` (int), `[ValidateAntiForgeryToken]` | `302 Redirect` / **`403 Forbidden`** | Transitions `Confirmed` $\to$ `Dispatched`. |
| `POST` | `/Orders/Deliver/{id}` | `Supplier` | `id` (int), `[ValidateAntiForgeryToken]` | `302 Redirect` / **`403 Forbidden`** | Transitions `Dispatched` $\to$ `Delivered` (final state). |
| `POST` | `/Orders/Cancel/{id}` | `Brand`, `Factory` | `id` (int), `[ValidateAntiForgeryToken]` | `302 Redirect` / **`403 Forbidden`** | Cancels order **only** while `PendingReview` (`Confirmed` orders cannot be cancelled). |

---

## 8. Manufacturing Requests & Negotiation (`ManufacturingRequestsController` & `RequestsController`)

Both workflows are strictly segregated from material inventory (`Part 4.3`). Record access is protected by `IOwnershipService.CanAccessManufacturingRequestAsync` (`BR-07`).

| Method | Route | Auth | Request Model / Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/ManufacturingRequests/Create` | `Brand` | — | `200 OK` / **`403 Forbidden`** | Displays request submission form populated with Verified Factories. |
| `POST` | `/ManufacturingRequests/Create` | `Brand` | `CreateManufacturingRequestViewModel` (`FactoryOrganizationId`, `ProductType`, `DesignSpecification`, `MaterialDescription`, `Quantity`, `InitialOfferPrice`, `AttachmentPath`, `Notes`) | `302` to `Details/{id}` / `200` on validation error | Validates verified Brand & Factory, creates `ManufacturingRequest` (`PendingApproval`) + Round 1 `RequestOffer`. |
| `GET` | `/ManufacturingRequests/Details/{id}` | `Brand`, `Factory` | `id` (int) | `200 OK` / **`403 Forbidden`** / `404` | Displays request specs, negotiation round timeline (`RequestOffer`), and role-appropriate action forms. |
| `POST` | `/ManufacturingRequests/Accept` | `Factory` | `RequestDecisionViewModel` (`RequestId`, `Note`) | `302 Redirect` / **`403 Forbidden`** | Factory accepts `PendingApproval` request $\to$ `Accepted`. |
| `POST` | `/ManufacturingRequests/Reject` | `Factory` | `RequestDecisionViewModel` (`RequestId`, `Note`) | `302 Redirect` / **`403 Forbidden`** | Factory rejects `PendingApproval` request $\to$ `Rejected`. |
| `POST` | `/ManufacturingRequests/CounterOffer` | `Factory` | `OfferActionViewModel` (`RequestId`, `OfferPrice` $> 0$, `Note`) | `302 Redirect` / **`403 Forbidden`** | Factory sends counter-offer $\to$ `CounterOffered` (new `RequestOffer` round). |
| `POST` | `/ManufacturingRequests/AcceptCounterOffer` | `Brand` | `RequestDecisionViewModel` (`RequestId`, `Note`) | `302 Redirect` / **`403 Forbidden`** | Brand accepts factory counter-offer $\to$ `Accepted`. |
| `POST` | `/ManufacturingRequests/RejectCounterOffer` | `Brand` | `RequestDecisionViewModel` (`RequestId`, `Note`) | `302 Redirect` / **`403 Forbidden`** | Brand rejects factory counter-offer $\to$ `Rejected`. |
| `POST` | `/ManufacturingRequests/ReviseOffer` | `Brand` | `OfferActionViewModel` (`RequestId`, `OfferPrice` $> 0$, `Note`) | `302 Redirect` / **`403 Forbidden`** | Brand submits revised offer $\to$ `PendingApproval` (new `RequestOffer` round). |
| `POST` | `/ManufacturingRequests/Cancel` | `Brand` | `RequestDecisionViewModel` (`RequestId`) | `302 Redirect` / **`403 Forbidden`** | Brand withdraws request while `PendingApproval` or `CounterOffered` $\to$ `Cancelled`. |

*(Note: Streamlined routes under `/Requests/Create`, `/Requests/Details/{id}`, and decision actions in `RequestsController` delegate to the same `IManufacturingRequestService`.)*

---

## 9. Dashboards, Audit History & Notification JSON APIs

### 9.1 Dashboards & Unified Hub (`DashboardController`)

| Method | Route | Auth | Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/Dashboard` | `[Authorize]` | — | `200 OK` (Role View) / `302` to `/Admin` | Renders Brand, Factory, or Supplier live dashboard metrics. |
| `GET` | `/Requests`, `/Dashboard/Requests` | `[Authorize]` | `tab` (`"sent"` \| `"received"`) | `200 OK` (HTML) | Unified Sent/Received Hub displaying Manufacturing Requests & Material Orders visually separated. |

### 9.2 Chronological Status History (`HistoryController`)

| Method | Route | Auth | Params | Response | Description |
|---|---|---|---|---|---|
| `GET` | `/History` | `[Authorize]` | `filter` (`"All"` \| `"Request"` \| `"Order"`), `page` (int = 1) | `200 OK` (HTML) | Organization-scoped append-only status audit timeline (`BR-07`, `BR-08`, 25/page). |
| `GET` | `/History/Details` | `[Authorize]` | `recordType` (`"Request"` \| `"Order"`), `recordId` (int) | `302 Redirect` / **`403 Forbidden`** | Verifies record ownership (`BR-07`) and redirects to the entity's Details page. |

### 9.3 Notifications & JSON API (`NotificationsController`)

| Method | Route | Auth | Request / Headers | Response Format | Description |
|---|---|---|---|---|---|
| `GET` | `/Notifications` | `[Authorize]` | `page` (int = 1) | `200 OK` (HTML) | Paginated notification center (20 items/page) with unread count. |
| `GET` | `/Notifications/UnreadCount` | `[Authorize]` | — | `200 OK` (`application/json`) | **JSON API:** Returns `{"count": 3}` for live top-nav bell polling. |
| `POST` | `/Notifications/MarkAsRead/{id}` | `[Authorize]` | `id` (int), `[ValidateAntiForgeryToken]`, optional `X-Requested-With: XMLHttpRequest` | `200 OK` (`{"success": true}`) or `302 Redirect` | Marks a single notification owned by the current user as read. |
| `POST` | `/Notifications/MarkAllAsRead` | `[Authorize]` | `[ValidateAntiForgeryToken]`, optional `X-Requested-With: XMLHttpRequest` | `200 OK` (`{"success": true}`) or `302 Redirect` | Marks all unread notifications for the signed-in user as read. |

