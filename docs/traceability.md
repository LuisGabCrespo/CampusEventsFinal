# CEMS SRS Traceability Record

Status values: `IMPLEMENTED—UNVERIFIED`, `PARTIAL`, `DEFERRED`, `VERIFIED`. Replace "Not executed" with observed results
(date, environment, counts) only after the check has actually been run. The approved SRS is not modified.

## Lesson 1 — SRS to MVC: First Vertical Slice

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| SRS §3.1‑3.2 | `Program.cs`, MVC project, `wwwroot/css/site.css`, `tests/CampusEvents.Tests`, Git repository | Not executed; record build, test, and staged-diff results | PARTIAL | Broader design constraints continue in later lessons |
| SRS §9.2 | `GET /Events` → controller → Razor → HTML | Not executed; record response status and `Content-Type` | IMPLEMENTED—UNVERIFIED | Update to `VERIFIED` after observing the HTML response |

## Lesson 2 — Relational Data and the Public Event Catalog

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | `EventsController.Index`, `Details`; Events Razor Views | Catalog and Details browser scenarios — not executed | PARTIAL | Public catalog and Details retrieval are implemented. Remaining: search, Category filtering, pagination, registration availability. |
| FR-SRH-001 / BR-EVT-005 | `EventsController.Index`; `Views/Events/Index.cshtml` | Migrated SQL Server catalog test output and public-list browser observation — not executed | IMPLEMENTED—UNVERIFIED | Query uses the Published/upcoming predicate. |
| FR-SRH-002 | `EventsController.Index` | Ordering assertion output and visible order — not executed | IMPLEMENTED—UNVERIFIED | Chronological order with ID tie-breaker. |
| FR-SRH-003 | `EventsController.Details`; `Views/Events/Details.cshtml` | Manual Published Details scenario; authored Draft/missing-ID 404 test — not executed | IMPLEMENTED—UNVERIFIED | Details and controlled missing-resource response implemented. |
| FR-SRH-004 | `Views/Events/Details.cshtml` | Displayed Event fields and configured capacity — not executed | PARTIAL | Current availability requires the active-registration count. |
| FR-SRH-008 | Published-only `Details` query | Direct-link Cancelled Event scenario | DEFERRED | Direct Details access to previously Published Cancelled Events not yet implemented. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | `ApplicationDbContext`; `InitialCemsCatalog` migration | Applied-schema check-constraint and FK inspection — not executed | IMPLEMENTED—UNVERIFIED | Date, capacity, and Category constraints mapped in the initial migration. |
| BR-CAT-001 | Category relational mapping | Category-name uniqueness scenario | DEFERRED | Case-insensitive Category-name uniqueness not yet implemented. |
| BR-CAT-002 | Event–Category restricted-delete mapping | Migration FK inspection — not executed | IMPLEMENTED—UNVERIFIED | Restricted Category deletion configured. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration (User Secrets) and 404 handling; `Views/Events`; `site.css` | Safe-config review, keyboard/focus inspection, error-page observation, viewport checks — not executed | PARTIAL | Require environment-specific observations. |
| NFR-PER-001–002 | Composed public query in `EventsController.Index` | Generated SQL and executed command logs — not executed | PARTIAL | Eligibility evaluated in SQL, but result count is unbounded in this lesson. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Relational models, queries, migrations, tests, setup workflow | Migration/restart observations, test output, browser checks — not executed | PARTIAL | Record individually as workflows and checks are completed. |

**Evidence log (fill in after running):** date ____ · OS ____ · SQL Server endpoint type ____ · discovered/passed/failed/skipped ____ · fixture cleanup outcome ____
