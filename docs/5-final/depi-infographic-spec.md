<!--
HANDOFF
Status: Infographic production specification for T4.4
Owner: P2 (Database & Documentation)
Scope: One-page DEPI graduation project infographic layout and content
Dependencies: SILA project implementation, architecture, workflows, and verified project metrics
Testing: Review hierarchy, legibility, exact track-name line, and all metrics against measured evidence before export
-->

# SILA (صِلة) — DEPI Official Infographic Specification

## 1. Purpose and output

Create a single-page graduation-project infographic presenting SILA's problem, solution, audience, technology, architecture, workflows, and verified outcomes. Follow the current DEPI graduation-project infographic template supplied by the cohort/organizer for final branding, dimensions, logo placement, and submission format. This specification defines content and hierarchy; it does not invent organizer-specific dimensions or logos.

**Prominent exact track name at the top (preserve capitalization and punctuation):**

> **Digital Egypt Pioneers Initiative (DEPI) — Full Stack .NET**

Place the line across the top edge in the primary header, clearly legible above the project title. Do not paraphrase, abbreviate, or split it in a way that alters the exact wording.

## 2. Visual hierarchy and suggested layout

Use a clean portrait poster grid unless the supplied official DEPI template specifies another layout. Maintain strong contrast, generous whitespace, and readable labels at print size. Use SILA's name consistently as **SILA (صِلة)**. Suggested top-to-bottom arrangement:

1. **Header:** DEPI track line, SILA (صِلة), concise subtitle “B2B Fashion Supply Chain Platform,” team/supervisor/cohort details.
2. **Problem → Solution:** short statements and one connecting visual from fragmented coordination to structured digital workflows.
3. **Target audience:** Brand Owner, Factory Owner, Supplier, Platform Admin, with Egypt focus.
4. **Two segregated workflow panels:** side-by-side or vertically stacked with distinct accent colors and no crossing arrows.
5. **Architecture strip:** browser → ASP.NET Core MVC → modular Services Layer → SQL Server / EF Core; Identity and SMTP confirmation shown as supporting components.
6. **Data integrity and security callouts:** ownership / BR-07, `RowVersion`, atomic stock transaction / BR-03, append-only audit.
7. **Metrics and outcomes:** only measured and verifiable numbers, with label, period, and source.
8. **Footer:** technology stack, team attribution, approved DEPI/SILA logos if provided, optional repository/demo QR code after checking its destination.

## 3. Workflow diagrams

### Workflow A — Manufacturing Request

Represent as its own lane, labeled **Manufacturing Request**:

`Brand Owner submits production details + proposed unit price → Factory Owner reviews → Accept / Reject / Counter-Offer → Brand Owner accepts / rejects / revises → recorded outcome`

Include small field labels: product/design specification, material description, quantity, unit price. Add a clear note: **Negotiation workflow; no stock deduction.** Use arrows only between Brand Owner and Factory Owner.

### Workflow B — Material Order

Represent as a separate lane, labeled **Material Order**:

`Supplier publishes listings → Brand Owner or Factory Owner places single-supplier order → Pending Review → Supplier confirms or rejects → atomic stock deduction on confirmation → Dispatched → Delivered`

Include a lock/transaction cue at confirmation and note: **All lines commit together; insufficient stock rolls back the transaction.** Do not draw an arrow from Manufacturing Request into stock. This visual separation is a key design point.

## 4. Architecture diagram

Draw the following compact flow with simple icons and directional arrows:

```text
Brand Owner / Factory Owner / Supplier / Admin
                    ↓
          Web UI — Razor Views
                    ↓
     ASP.NET Core MVC Controllers
                    ↓
          Modular Services Layer
     ├─ Organization & Verification
     ├─ Manufacturing Request
     ├─ Material Listing & Material Order
     └─ Ownership, Status History, Notifications
           ↓                     ↓
 ASP.NET Core Identity      SQL Server + EF Core
                               └─ StatusHistory / StockMovements
```

Show SMTP connected only to account email confirmation. Keep the diagram readable and avoid implying an external public API if none is part of the implemented product.

## 5. Key visual metrics and evidence

Prominently present three to five large metrics, but populate only after checking project evidence. Suitable candidates:

- Number of implemented actor roles: **4** (Brand, Factory, Supplier, Admin).
- Number of independent business workflows: **2** (Manufacturing Request and Material Order).
- Number of passing test cases: `[measured value, date/source]`.
- Number of seeded demo organizations/listings: `[verify current seed data]`.
- Concurrency result for the specified stock scenario: `[actual result from executed test]`.

Do not invent user counts, transactions, time saved, revenue, accuracy, or production deployment claims. Distinguish design facts (such as four roles) from measured test outcomes. Add a small source label or footnote for every measured metric.

## 6. Security and data integrity callouts

Use four concise icon-led callouts:

- **Private records:** record-level authorization via `IOwnershipService` (BR-07).
- **Safe concurrent edits:** SQL Server `RowVersion` optimistic concurrency token.
- **Stock integrity:** transactional atomic deduction only on Supplier confirmation (BR-03); nonnegative database constraint.
- **Traceability:** append-only `StatusHistory` and `StockMovements`; Material Order line snapshots preserve transaction terms.

## 7. Style and accessibility

- Use a restrained palette with one accent per workflow plus neutral background colors; carry the palette consistently through labels, arrows, and callouts.
- Pair color with text labels/icons so workflow meaning remains clear in grayscale and for color-vision differences.
- Keep body copy brief; do not shrink core workflow labels to fit. Prefer vector output for diagrams and typography.
- Use legible Arabic rendering for **صِلة** and check shaping, direction, and font support in the final export.
- Ensure the DEPI track line and project title remain the strongest hierarchy elements, followed by the two workflow lanes.
- Use only approved logos and imagery; keep personal contact information and real legal verification documents off the poster.

## 8. Final production checklist

- Exact top line reads **Digital Egypt Pioneers Initiative (DEPI) — Full Stack .NET**.
- Project name is consistently **SILA (صِلة)**; no legacy “Fashion Supply Hub” text.
- Glossary terms remain **Manufacturing Request** and **Material Order**.
- The two workflows are visually segregated and do not share stock/negotiation arrows.
- Metrics are verified and labeled; placeholders are removed before final export.
- Use the official cohort-provided DEPI layout, logos, dimensions, and file format where mandated.
- Inspect a full-size export and a reduced-size preview for clipped content, Arabic shaping, contrast, and legibility.
