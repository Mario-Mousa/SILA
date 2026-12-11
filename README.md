# SILA (صِلة) — Egypt's Unified B2B Apparel Supply-Chain OS

[![DEPI Track](https://img.shields.io/badge/DEPI-Full_Stack_.NET-153D35?style=for-the-badge)](https://depi.gov.eg)
[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![EF Core 10](https://img.shields.io/badge/EF_Core-10.0-512BD4?style=for-the-badge)](https://learn.microsoft.com/ef/)
[![SQL Server 2022](https://img.shields.io/badge/SQL_Server-2022-CC292B?style=for-the-badge)](https://www.microsoft.com/sql-server)
[![Docker Compose](https://img.shields.io/badge/Docker-Compose-2496ED?style=for-the-badge&logo=docker&logoColor=white)](https://www.docker.com/)
[![Swagger OpenAPI](https://img.shields.io/badge/Swagger-OpenAPI_3.0-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)](http://localhost:8080/swagger)
[![Tests](https://img.shields.io/badge/xUnit_Tests-38%2F38_Passing-15803D?style=for-the-badge)](#running-automated-tests-38--38)

> **SILA (صِلة)** is a production-grade B2B operating system connecting verified Egyptian **Clothing Brands**, **Garment Manufacturing Factories**, and **Raw Material Suppliers** inside one bilingual (**English / Natural Egyptian Arabic RTL**), containerized ASP.NET Core 10 platform.

Built as our capstone graduation project for the **Digital Egypt Pioneers Initiative (DEPI) — Full Stack .NET Track**.

![SILA DEPI Executive Roadmap Infographic](docs/5-final/SILA_DEPI_Infographic.png)

---

## DEPI Final Deliverables Map (6 / 6 Complete)

| # | DEPI Requirement | Location in Repository | Highlights |
|---|---|---|---|
| **1** | **Source Code** (Frontend + Backend + Tests + Docker) | [`src/SILA.Web/`](src/SILA.Web) · [`tests/SILA.Tests/`](tests/SILA.Tests) · [`docker-compose.yml`](docker-compose.yml) | ASP.NET Core 10 MVC + REST APIs, 10 Scoped Services, Bilingual EN/AR RTL (988 keys), 38/38 passing xUnit tests, 0 C# compiler warnings. |
| **2** | **Database Files** (Migrations, SQL Scripts & ERD) | [`database/01_SILA_Schema.sql`](database/01_SILA_Schema.sql) · [`src/SILA.Web/Data/Migrations/`](src/SILA.Web/Data/Migrations) · [`docs/3-design/erd.md`](docs/3-design/erd.md) | Idempotent T-SQL script, EF Core migrations (incl. `AddSubscriptionsAndUpgradeRequests`), verification queries, and 11-entity Mermaid ERD. |
| **3** | **Project Documentation (PDF)** | [`docs/5-final/SILA_Project_Documentation.pdf`](docs/5-final/SILA_Project_Documentation.pdf) | Complete project overview, problem, Freemium monetization, architecture, 3-layer concurrency shield, Docker deployment, and test evidence. |
| **4** | **API Documentation** | [`docs/5-final/api-documentation.md`](docs/5-final/api-documentation.md) · [`docs/5-final/SILA_API_Documentation.pdf`](docs/5-final/SILA_API_Documentation.pdf) | Live `/swagger` OpenAPI 3.0 reference (all 9 REST endpoints + exact JSON DTOs) and full MVC route map. |
| **5** | **README.md** | [`README.md`](README.md) *(this file)* | Architecture, monetization, Docker & local setup guides, seeded accounts, and repository index. |
| **6** | **Presentation & DEPI Infographic** | [`docs/presentation/index.html`](docs/presentation/index.html) · [`docs/5-final/SILA_Presentation.pptx`](docs/5-final/SILA_Presentation.pptx) · [`docs/5-final/SILA_DEPI_Infographic.png`](docs/5-final/SILA_DEPI_Infographic.png) | 10-slide 3D interactive web deck (100% offline) + synced PowerPoint `.pptx` (with real screenshots & Arabic speaker notes) + 2560×1440 DEPI Roadmap Infographic (`.png`, `.pdf`, `.pptx`). |

---

## Core Capabilities & Business Model

### 1. Dual B2B Supply-Chain Workflows
- **Raw Material Orders (`Brand` / `Factory` → `Supplier`):** Browse 61 seeded Egyptian fabrics/trims in EGP, place single-supplier orders with frozen price/name/unit snapshots (`MaterialOrderLine`), and guarantee zero overselling via our **3-Layer Anti-Overselling Shield**:
  1. Atomic EF Core database transaction (`BeginTransactionAsync`) in `MaterialOrderService.ConfirmOrderAsync`.
  2. SQL Server optimistic concurrency token (`MaterialListing.RowVersion`) catching `DbUpdateConcurrencyException`.
  3. Database-level constraint `CK_MaterialListing_AvailableQuantity_NonNegative` (`[AvailableQuantity] >= 0`).
- **Manufacturing Requests & Multi-Round Negotiation (`Brand` → `Factory`):** Structured garment briefs with full round-by-round counter-offers (`RequestOffer`), isolated completely from raw-material stock.
- **Legal Trust & Governance (`Admin`):** Mandatory verification document review (Commercial Register / Tax Card) before protected marketplace actions unlock, backed by append-only `StatusHistory` and in-app `Notification` alerts.

### 2. Freemium SaaS Monetization (Built for Egyptian B2B)
Instead of per-order commissions (which trigger offline disintermediation), SILA monetizes growth and top-of-directory visibility:

| Tier | Monthly Price | Active Listings / Open RFQs | Search Priority | Trust Badge |
|---|---:|---|---|---|
| **Free** | `0 EGP` | Max **3** active listings or **3** open RFQs | Standard | — |
| **PRO** | `499 EGP` | **Unlimited** | Priority above Free | Golden **`★ PRO`** |
| **Enterprise** | `1,299 EGP` | **Unlimited** | **#1 Top** above Pro & Free | **`Enterprise`** |

- Quotas are enforced inside the **Service Layer** (`MaterialListingService` & `ManufacturingRequestService` via `QuotaExceededException`), never bypassable from UI or API.
- **Local Egyptian Upgrade Flow:** Users track usage via a live progress bar on `/Pricing`, submit an **InstaPay / Bank Transfer** reference number, and Admins approve/reject with one click on `/Admin?tab=upgrades` — activating the tier for 30 days and dispatching an instant notification.

### 3. Bilingual EN / Natural Egyptian Arabic + Full RTL
- Custom Singleton `JsonLocalizationStore` (`988` translation keys across `en.json` and `ar.json`) with instant navbar toggle and `<html dir="rtl" lang="ar">` layout mirroring.
- Numeric formatting stays locked to `en` while UI culture switches between `en` and `ar`, preventing decimal `FormatException` issues across forms.

---

## Architecture & Verified Tech Stack

**Layered Monolith (ASP.NET Core 10 MVC + OpenAPI REST API Hybrid):**
- **Presentation:** 12 Razor MVC Controllers + 4 OpenAPI REST Controllers (`/api/health`, `/api/materials`, `/api/suppliers`, `/api/factories`, `/api/plans`) + Swagger UI (`/swagger`).
- **Business Logic:** 10 Scoped Domain Services registered via Dependency Injection (`IMaterialOrderService`, `IMaterialListingService`, `IManufacturingRequestService`, `ISubscriptionService`, `IOwnershipService`, `IVerificationService`, `IOrganizationService`, `IStatusHistoryService`, `INotificationService`, `IEmailSender`).
- **Security:** ASP.NET Core Identity (`.SILA.Auth` HttpOnly cookie), Role-Based Access Control (`Admin`, `Brand`, `Factory`, `Supplier`), **Anti-IDOR** record-level ownership (`IOwnershipService`), **100%** CSRF `[ValidateAntiForgeryToken]`, strict ViewModels/DTOs, and `DeleteBehavior.Restrict` + soft deactivation.
- **Data Access:** Entity Framework Core 10 + SQL Server 2022 (`11` custom domain tables + Identity).

---

## Quick Start

### Option 1: Docker Compose (Recommended — Zero Local SQL Setup)

**Prerequisites:** [Docker Desktop](https://www.docker.com/products/docker-desktop/) (with WSL2 enabled on Windows).

```bash
git clone https://github.com/Mario-Mousa/SILA.git
cd SILA
docker compose up --build
```

- **Web Application:** `http://localhost:8080`
- **Swagger UI (Live REST APIs):** `http://localhost:8080/swagger`
- **Health Check:** `http://localhost:8080/api/health`

`sila-db` (SQL Server 2022 Linux) starts with a `sqlcmd` healthcheck and persistent volume (`sila_sql_data`). Once healthy, `sila-web` automatically runs EF Core migrations (with a 10-attempt retry loop) and seeds all demo accounts, 61 fabrics, and sample `PRO` / `Free` organizations.

### Option 2: Run Locally with .NET 10 SDK

**Prerequisites:** [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and SQL Server / LocalDB (`(localdb)\mssqllocaldb`).

```bash
dotnet restore src/SILA.sln
dotnet run --project src/SILA.Web
```

- **Web Application:** `http://localhost:5093` (or `https://localhost:7246`)
- **Swagger UI:** `http://localhost:5093/swagger`

*(Migrations and demo seeding execute automatically on startup in Development / LocalDB mode.)*

---

## Seeded Demo Accounts

| Role | Email | Password | Organization | Seeded Plan | Demo Purpose |
|---|---|---|---|---|---|
| **Admin** | `admin@sila.com` | `Admin@123456` | SILA Operations | — | Approve verifications & subscription upgrades (`/Admin?tab=upgrades`) |
| **Brand** | `brand1@sila.com` | `Brand@123456` | Nile Chic Apparel | `Free` | Test Quota progress bar (`2/3` used) & submit live upgrade request |
| **Brand** | `brand2@sila.com` | `Brand@123456` | Lotus Haute Couture | `Free` | Submit manufacturing RFQs & counter-offers |
| **Factory** | `factory1@sila.com` | `Factory@123456` | Delta Garments & Apparel Co. | **`★ PRO`** | Priority factory placement + counter-offer workflow |
| **Factory** | `factory2@sila.com` | `Factory@123456` | Alexandria Modern Garments | `Free` | Standard directory comparison |
| **Supplier** | `supplier1@sila.com` | `Supplier@123456` | Misr Fine Weaving & Yarns | **`★ PRO`** | Top-ranked catalog cards with golden `★ PRO` badge |
| **Supplier** | `supplier2@sila.com` | `Supplier@123456` | Al-Ahram Fabrics & Textiles | `Free` | Confirm material orders & verify atomic stock deduction |

---

## Running Automated Tests (38 / 38)

```bash
dotnet test src/SILA.sln
```

Covers **38 automated xUnit tests** across:
- `ConcurrencyVerificationTests` — RowVersion conflict rollback & atomic stock protection.
- `AuthorizationNegativeTests` — Anti-IDOR cross-organization access denial & role enforcement.
- `BusinessRuleValidationTests` & `SubscriptionTests` — Freemium quotas (`3`-item cap), Pro/Enterprise upgrade approval & instant notification, and pricing validation.
- `DomainModelTests`, `HomeControllerTests`, and `SharedServiceTests`.

---

## Team — DEPI Full Stack .NET Track

- **Mohamed Ebrahim**
- **Mario Mousa**
- **Mahmoud Mohamed Lotfy**
- **Mohammed Diaa**
