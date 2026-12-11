# SILA (صِلة) — Database Files, Migrations & ERD Guide

This directory contains the idempotent SQL Server DDL script and verification queries alongside the Entity Framework Core 10 Code-First migrations in [`src/SILA.Web/Data/Migrations/`](../src/SILA.Web/Data/Migrations).

---

## Contents

| File / Folder | Purpose |
|---|---|
| [`01_SILA_Schema.sql`](01_SILA_Schema.sql) | Idempotent T-SQL DDL script generated directly from EF Core migrations (`InitialCreate` + `AddSubscriptionsAndUpgradeRequests`). Creates all ASP.NET Core Identity tables, all **11 SILA domain tables** (including `Organization.SubscriptionPlan`, `Organization.SubscriptionExpiresAt`, and `SubscriptionUpgradeRequests`), foreign keys (`DeleteBehavior.Restrict`), `decimal(18,2)` financial precision, `RowVersion` concurrency token, indexes, and the `CK_MaterialListing_AvailableQuantity_NonNegative` check constraint. |
| [`02_SILA_Verification_Queries.sql`](02_SILA_Verification_Queries.sql) | Read-only T-SQL queries for inspecting tables, check constraints, `RowVersion`, seeded roles/organizations, subscription tiers & upgrade requests, non-negative stock, and append-only audit logs. |
| [`../src/SILA.Web/Data/Migrations/`](../src/SILA.Web/Data/Migrations) | EF Core Code-First migrations (`20261029164505_InitialCreate.cs`, `20261211145948_AddSubscriptionsAndUpgradeRequests.cs`, and `ApplicationDbContextModelSnapshot.cs`). |
| [`../src/SILA.Web/Data/Seed/`](../src/SILA.Web/Data/Seed) | `DbSeeder.cs` and `DemoCatalogSeeder.cs` populating roles, Admin account, verified organizations (including seeded `Pro` & `Free` demo tiers), 61 raw material listings, and sample orders/requests on startup. |
| [`../docs/3-design/erd.md`](../docs/3-design/erd.md) | Updated Entity-Relationship Diagram (Mermaid) reflecting all 11 domain entities including `SubscriptionUpgradeRequest`. |
| [`../docs/3-design/schema-description.md`](../docs/3-design/schema-description.md) | Logical and physical data dictionary. |

---

## Option A — Automated Setup via Docker Compose (Recommended)

```powershell
docker compose up --build
```
`sila-db` boots SQL Server 2022 Linux with persistent volume `sila_sql_data` and a `sqlcmd` healthcheck. Once healthy, `sila-web` automatically executes `Database.MigrateAsync()` (with 10-attempt retry) and seeds all demo data.

## Option B — Local Setup via EF Core Migrations

```powershell
dotnet ef database update --project src/SILA.Web
```

## Option C — Manual Setup via T-SQL Script

1. Create an empty database named `SilaDb` on SQL Server (LocalDB, Express, or SQL Server 2022).
2. Execute [`01_SILA_Schema.sql`](01_SILA_Schema.sql) against `SilaDb`.
3. Run `dotnet run --project src/SILA.Web` so `DbSeeder` & `DemoCatalogSeeder` populate initial roles, demo accounts, and catalog items.
4. Run [`02_SILA_Verification_Queries.sql`](02_SILA_Verification_Queries.sql) to verify all constraints and seeded records.
