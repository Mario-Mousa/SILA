<!--
HANDOFF
Status: Graduation defense presentation script for T4.4
Owner: P2 (Database & Documentation)
Scope: Slide-by-slide DEPI graduation defense outline
Dependencies: SILA system implementation and project evidence
Testing: Presenter rehearsal; replace bracketed placeholders with measured project evidence before defense
-->

# SILA (صِلة) — DEPI Graduation Defense Presentation

**Recommended format:** 10–12 minutes plus questions; 12 slides. Replace bracketed team names, dates, and measured metrics with verified project values. Do not present proposed figures as measured results.

## Slide 1 — Title

**On screen:** SILA (صِلة); “Connecting Egypt's Fashion Supply Chain”; Digital Egypt Pioneers Initiative (DEPI) — Full Stack .NET; team and supervisor names; defense date.

**Script:** “Good [morning/afternoon]. We are presenting SILA, pronounced صِلة, a B2B platform designed to connect Egyptian clothing brands, garment factories, and raw material suppliers through clear, traceable digital workflows.”

## Slide 2 — Problem

**On screen:** fragmented discovery; production specifications exchanged informally; opaque offer revisions; supplier stock/orders tracked separately; limited accountability.

**Script:** “Fashion businesses often find partners through fragmented channels and coordinate detailed production and material purchases manually. That makes specifications, price changes, availability, and order progress hard to track. SILA addresses these coordination gaps with structured records and status history.”

## Slide 3 — Solution

**On screen:** SILA marketplace with two lanes: Manufacturing Request and Material Order; Brand Owner, Factory Owner, Supplier, Platform Admin.

**Script:** “SILA brings these participants into one role-aware platform. A Manufacturing Request supports production negotiation between a Brand Owner and one Factory Owner. A separate Material Order lets a Brand Owner or Factory Owner buy catalog materials from one Supplier. The workflows remain independent, while shared verification, notifications, and audit history support trust.”

## Slide 4 — Target Audience in Egypt

**On screen:** Egyptian clothing brands; garment factories/workshops; fabric and accessories suppliers; platform verification administrator. Show Cairo, Alexandria, and other governorates as audience examples, not usage claims.

**Script:** “Our target users are Egyptian fashion businesses at different stages: brands looking for production partners, factories receiving structured briefs, and suppliers publishing raw materials such as fabrics, buttons, and zippers. A Platform Admin reviews legal verification documents such as a Tax Card and Commercial Register.”

## Slide 5 — User journey

**On screen:** register → confirm email → organization profile → legal verification → browse / transact → status and history.

**Script:** “Each business account is linked one-to-one with an organization. After email confirmation, the organization submits its legal verification documents. Verified organizations can use the appropriate marketplace actions. Users see role-appropriate pages, and private records are protected at the record level.”

## Slide 6 — Workflow A: Manufacturing Request

**On screen:** Brand Owner submits product/design/material specification, quantity, proposed unit price → Factory Owner accepts, rejects, or counter-offers → Brand Owner responds → recorded outcome. Cite no stock change.

**Script:** “A brand selects one factory and submits a Manufacturing Request with production details and a proposed unit price. The factory can accept, reject, or counter-offer. The brand can accept, reject, or revise. Each negotiation round is retained. This is a production agreement workflow and it does not change material stock.”

## Slide 7 — Workflow B: Material Order

**On screen:** supplier listings → buyer places a single-supplier Material Order → Pending Review → supplier confirmation / rejection → atomic stock movement → Dispatched → Delivered.

**Script:** “Suppliers publish listings with units, prices, and quantities. A buyer creates a Material Order from one supplier. The order waits for review; only supplier confirmation deducts stock. All required deductions happen atomically. If any item is short, the whole transaction rolls back, protecting against overselling. Dispatch and delivery are tracked as later statuses.”

## Slide 8 — Technical highlights

**On screen:** ASP.NET Core MVC, .NET 10, Razor, modular Services Layer, ASP.NET Core Identity, SQL Server, Entity Framework Core, Bootstrap; simplified architecture diagram.

**Script:** “The application uses ASP.NET Core MVC with thin controllers and a modular Services Layer for business rules. ASP.NET Core Identity handles authentication and role membership. Entity Framework Core maps the domain model to SQL Server through migrations. We use typed decimal EGP amounts, foreign-key restrictions, and explicit audit entities.”

## Slide 9 — Data integrity, security, and audit

**On screen:** one user ↔ one organization; `IOwnershipService` / BR-07; `RowVersion`; transaction + nonnegative constraint / BR-03; append-only `StatusHistory` and `StockMovements`; order snapshots.

**Script:** “Authorization checks ownership of individual records, not only the user's role. A SQL Server `RowVersion` detects stale listing edits. Conditional stock updates inside one database transaction prevent negative inventory and partial deductions. `StatusHistory` and `StockMovements` preserve who changed what and when, while order-line snapshots preserve the terms at purchase time.”

## Slide 10 — Key challenges and solutions

| Challenge | Design response |
|---|---|
| Concurrent buyers competing for finite stock | Conditional atomic updates, transaction rollback, nonnegative check constraint |
| Users guessing another record identifier | Central record-level ownership checks via `IOwnershipService` |
| Price/listing edits changing old orders | Immutable Material Order line snapshots |
| Negotiation history becoming ambiguous | Separate `RequestOffer` rounds and append-only `StatusHistory` |
| Legal trust between organizations | Admin review of verification documents before protected actions |

**Script:** “The hardest problems were preserving correctness when users act concurrently and maintaining a trustworthy history. We addressed these at the service and database layers, rather than relying on interface behavior alone.”

## Slide 11 — Live demo script

**Pre-demo setup:** use seeded or prepared accounts for Brand, Factory, Supplier, and Admin; use a non-sensitive demo dataset; verify all accounts and listings in advance; keep a backup screenshot/video in case of connectivity issues.

1. Sign in as Brand Owner and browse a verified factory and supplier listing.
2. Submit a Manufacturing Request and show the details/offer timeline.
3. Switch to Factory Owner; open the received request and submit a counter-offer. Return to Brand and accept or revise it.
4. As Supplier, show a listing and an incoming Material Order. Confirm it and show the stock change and order status history.
5. Show dispatch/delivery updates, then briefly show Admin verification review and a decision note.

**Narration:** “This walkthrough demonstrates role-specific actions, the separation between production negotiation and material purchasing, and the persisted audit/status records.” Avoid exposing real legal documents or credentials during the defense.

## Slide 12 — Impact, limitations, and next steps

**On screen:** project outcomes backed by actual evidence only: `[number] implemented workflows`, `[number] verified test cases`, `[measured concurrency result]`; next steps: deployment hardening, usability feedback, broader onboarding.

**Script:** “SILA provides a structured foundation for Egyptian fashion businesses to discover partners and coordinate two important commercial workflows. Our next steps are guided by actual user feedback and test evidence. Thank you; we welcome your questions.”

## Q&A preparation

- **Why two workflows?** A Manufacturing Request negotiates production; a Material Order buys stock. Keeping them separate prevents accidental inventory coupling.
- **How is overselling prevented?** Conditional database updates, a transaction that rolls back all lines on failure, and a nonnegative stock constraint.
- **How do you protect organizations' records?** Role authorization is supplemented by `IOwnershipService` record-level checks (BR-07).
- **Can order history change when a supplier edits a listing?** No; Material Order lines store name, unit, and unit price snapshots.
- **What evidence should accompany claims?** Show actual test results, measured figures, and the currently running implementation. Avoid unsupported adoption or performance claims.
