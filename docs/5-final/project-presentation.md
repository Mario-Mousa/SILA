# SILA (صِلة) — Graduation Defense Presentation Guide

> **Track:** Digital Egypt Pioneers Initiative (DEPI) — **Full Stack .NET**  
> **Team:** Mohamed Ebrahim · Mario Mousa · Mahmoud Mohamed Lotfy · Mohammed Diaa  
> **Target Duration:** 5–7 minutes presentation + 3-minute Live Demo (Docker, Swagger, Freemium Upgrade) + Code & Git Q&A

---

## Presentation Formats (100% Synchronized)

| Format | File Path | Highlights |
|---|---|---|
| **3D Interactive Web Deck (Primary)** | [`docs/presentation/index.html`](../presentation/index.html) | 100% offline 60fps 3D supply-chain canvas, 3D tilted live screenshots (click-to-zoom), animated SVG architecture/concurrency/Docker diagrams, built-in Arabic speaker notes + 6-minute pitch timer (`N`), 3D overview grid (`O`), fullscreen (`F`). |
| **PowerPoint Deck (DEPI Deliverable)** | [`docs/5-final/SILA_Presentation.pptx`](SILA_Presentation.pptx) | 10-slide 16:9 widescreen dark-luxury deck synced 1:1 with the 3D web deck, embedding all 5 real screenshots, 3 visual architecture/shield/Docker diagrams, and Egyptian Arabic speaker notes in every slide's Notes pane. |
| **Printable Arabic Speaker Script** | [`docs/presentation/SPEAKER_NOTES.md`](../presentation/SPEAKER_NOTES.md) | Word-for-word natural Egyptian Arabic pitch script (~30–45 seconds per slide). |
| **DEPI Single-Slide Roadmap Infographic** | [`docs/5-final/SILA_DEPI_Infographic.png`](SILA_DEPI_Infographic.png) | High-resolution 2560×1440 16:9 executive summary slide (`Track: Full Stack .NET`) also exported as `.pdf` and `.pptx`. |

---

## Slide-by-Slide Blueprint (10 Slides: 5 Business + 5 Technical)

1. **Slide 01 — Cinematic Title & Hook (Business):** DEPI Full Stack .NET branding, SILA positioning ("Egypt's Unified B2B Apparel Supply-Chain OS"), 4-role overview (`Brand`, `Factory`, `Supplier`, `Admin`), and team credits.
2. **Slide 02 — The Real Market Pain (Business):** Fragmented WhatsApp/phone coordination in Egyptian fashion B2B — zero legal trust, verbal stock mismatches, buried negotiations, and missing audit trails.
3. **Slide 03 — The SILA Solution & Live Product Showcase (Business):** Embedded live screenshot (`01-home.png`) showcasing our dual-lane B2B architecture (Material Orders vs. Manufacturing RFQs), Admin verification gate, and full EN/AR RTL localization (988 keys).
4. **Slide 04 — The 4-Role Ecosystem & Priority Visibility (Business):** Role-specific workspaces paired with live Materials Catalog screenshot (`02-pro-directory.png`) showing 61 Egyptian fabrics and golden `★ PRO` priority placement.
5. **Slide 05 — Business Model & Freemium SaaS Monetization (Business):** `Free` (0 EGP, max 3 listings / 3 open RFQs), `Pro` (499 EGP/mo, unlimited + `★ PRO` badge + search priority), and `Enterprise` (1,299 EGP/mo, #1 priority). Embedded live screenshots of `/Pricing` (`03-pricing.png`) and `/Admin?tab=upgrades` (`04-admin-upgrades.png`), explaining why SaaS subscriptions eliminate offline disintermediation in Egypt.
6. **Slide 06 — System Architecture & Tech Stack (Technical):** Layered Monolith MVC + REST API Hybrid diagram (ASP.NET Core 10, 10 Scoped Domain Services, EF Core 10, ASP.NET Identity, SQL Server 2022) and why ACID transactions beat microservices complexity for this domain.
7. **Slide 07 — Clean Code, Design Patterns & Security (Technical):** `IOwnershipService` (Anti-IDOR), 100% CSRF `[ValidateAntiForgeryToken]`, DTOs/ViewModels, Soft Delete + `DeleteBehavior.Restrict`, `QuotaExceededException` in Services, and verified metrics (`38/38` tests, `0` C# compiler warnings, `988` AR/EN keys, `10` Services).
8. **Slide 08 — Hardest Engineering Challenge: 3-Layer Anti-Overselling Shield (Technical):** Deep-dive visual of `BeginTransactionAsync` + `RowVersion` optimistic concurrency + SQL `CHECK ([AvailableQuantity] >= 0)`, immutable `MaterialOrderLine` price snapshots, and `38/38` automated xUnit tests (`ConcurrencyVerificationTests`, `AuthorizationNegativeTests`, `BusinessRuleValidationTests`, `SubscriptionTests`).
9. **Slide 09 — DevOps, Docker Compose & Live Swagger APIs (Technical):** Container topology (`sila-web:8080` ↔ `sila-network` ↔ `sila-db:1433`, SQL healthcheck, persistent volumes, automated migrations + demo seed) paired with live Swagger UI screenshot (`05-swagger.png`) covering all 8 REST endpoints.
10. **Slide 10 — Live Demo Roadmap & Q&A Launchpad:** 3-minute live walkthrough plan: Docker containers & Swagger (`/api/health`, `/api/plans`) → `★ PRO` priority & EN/AR RTL toggle → 30-second Freemium upgrade (`brand1@sila.com` → `admin@sila.com` instant approval) → Code, `dotnet test` (38/38), and Git history review.
