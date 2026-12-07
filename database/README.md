# SILA (صِلة) — Database Files & Migrations Guide

This directory contains the standalone SQL Server database scripts alongside the Entity Framework Core Code-First migrations located in [`src/SILA.Web/Data/Migrations/`](../src/SILA.Web/Data/Migrations).

---

## Contents

| File / Folder | Purpose |
|---|---|
| [`01_SILA_Schema.sql`](01_SILA_Schema.sql) | Idempotent T-SQL DDL script generated directly from EF Core migrations (`InitialCreate`). Creates all ASP.NET Core Identity tables, SILA domain tables, foreign keys (`DeleteBehavior.Restrict`), decimal `(18,2)` columns, `rowversion` concurrency token, indexes, and the `CK_MaterialListing_AvailableQuantity_NonNegative` check constraint. |
| [`02_SILA_Verification_Queries.sql`](02_SILA_Verification_Queries.sql) | Read-only verification queries for reviewing table integrity, check constraints, seeded roles/organizations, inventory non-negativity (`BR-01`), and audit logs (`BR-08`, `BR-09`). |
| [`../src/SILA.Web/Data/Migrations/`](../src/SILA.Web/Data/Migrations) | EF Core Code-First migration classes (`20261029164505_InitialCreate.cs` and `ApplicationDbContextModelSnapshot.cs`). |
| [`../src/SILA.Web/Data/Seed/`](../src/SILA.Web/Data/Seed) | `DbSeeder.cs` and `DemoCatalogSeeder.cs` that populate Identity roles, Admin account, verified organizations, 50+ material listings, and demo workflows on startup. |
| [`../docs/3-design/erd.md`](../docs/3-design/erd.md) | Entity-Relationship Diagram (Mermaid) and cardinality specification. |
| [`../docs/3-design/schema-description.md`](../docs/3-design/schema-description.md) | Logical and physical data dictionary. |

---

## Option A — Setup via EF Core Migrations (Recommended)

```powershell
dotnet ef database update --project src/SILA.Web
```

## Option B — Setup via T-SQL Script

1. Create an empty database named `SilaDb` on SQL Server (LocalDB, Express, or Standard).
2. Execute [`01_SILA_Schema.sql`](01_SILA_Schema.sql) against `SilaDb`.
3. Run the web application (`dotnet run --project src/SILA.Web`) in `Development` mode so `DbSeeder` populates the initial roles, accounts, and catalog data.
4. Optionally run [`02_SILA_Verification_Queries.sql`](02_SILA_Verification_Queries.sql) to inspect the schema and seeded records.

