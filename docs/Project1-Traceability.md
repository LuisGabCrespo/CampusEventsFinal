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


## Lesson 5 — Organizer Event Forms, Validation, and Ownership

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-001–003 | `EventsController.Create`; `EventInputModel`; `Views/Events/Create.cshtml` | SQL-backed valid Create and server-assigned Draft/owner test — not executed | IMPLEMENTED—UNVERIFIED | Create accepts only allowlisted editable fields; owner, Draft status, and CreatedAt are assigned server-side. |
| FR-EVT-004, BR-EVT-001, BR-EVT-003–004 | `EventInputModel` validation; `ValidateCategoryAsync`; existing SQL constraints | Invalid chronology, positive capacity, missing input, nonexistent Category checks — not executed | IMPLEMENTED—UNVERIFIED | Database constraints remain the final integrity boundary. |
| FR-EVT-005, FR-ACC-006, BR-AUT-001–002, BR-AUT-004 | `EventsController.Manage`; Organizer navigation; owner-filtered query | Anonymous/Participant/Organizer and foreign-owner scenarios — not executed | IMPLEMENTED—UNVERIFIED | Management query includes all statuses but only the current Organizer's rows. |
| FR-EVT-006, NFR-SEC-001–003 | Owner-scoped Edit GET/POST; `EventInputModel`; antiforgery | Foreign and ineligible Edit GET/POST; forged protected fields; invalid no-write check — not executed | IMPLEMENTED—UNVERIFIED | Lesson 5 limits Edit to owned Drafts. Lesson 6 extends it to Published Events. |
| NFR-USA-002, NFR-ACC-001–003, NFR-COM-002 | `Manage`, `Create`, `Edit` Razor Views and `site.css` | Keyboard, focus, mobile-width, labels and validation feedback — not executed | PARTIAL | Requires browser and assistive-technology observation. |

## Lesson 6 — Event Lifecycle, Business Rules, and Protected Mutations

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| FR-EVT-007, BR-EVT-002 | `EventsController.Publish`; POST form in `Manage.cshtml` | Future Draft success; nonfuture and wrong-state refusals; persisted snapshots — not executed | IMPLEMENTED—UNVERIFIED | Strict `StartDateTime > now` guard uses injected `TimeProvider`. |
| FR-EVT-009, BR-EVT-006 | `EventsController.Cancel`; POST form in `Manage.cshtml` | Future Published success; exact/past-start and wrong-state refusals — not executed | IMPLEMENTED—UNVERIFIED | Cancellation preserves the row with `Cancelled` status. |
| FR-EVT-008, BR-EVT-008 | `Delete` confirmation GET and `DeleteConfirmed` POST | GET no-write, explicit POST deletion, wrong-state and foreign-owner checks — not executed | PARTIAL | The current lesson baseline has no Registration entity; the zero-current-Registration invariant remains a cross-record dependency for the later Registration lesson. |
| FR-EVT-010, FR-SRH-008 | Cancelled-aware `Details` query and cancelled message | Direct Cancelled Details HTTP 200; Draft/missing Details 404; catalog excludes Cancelled — not executed | IMPLEMENTED—UNVERIFIED | Public Index remains Published/upcoming-only. |
| FR-EVT-006, BR-EVT-009 | Published/Draft Edit GET/POST | Published Edit, invalid no-write, protected owner/status/CreatedAt checks — not executed | PARTIAL | The current baseline has no Registration entity, so the current-registration Capacity floor is not yet enforceable here. |
| BR-AUT-001–004, NFR-SEC-001–003 | Action-level Organizer authorization, owner-scoped resource queries, antiforgery on every mutation POST | Anonymous, non-Organizer, foreign-ID, and missing-token requests — not executed | IMPLEMENTED—UNVERIFIED | UI visibility is not treated as authorization. |
| NFR-USA-002, NFR-ACC-001–003 | Lifecycle action forms, confirmation page, feedback regions, focus styles | Keyboard-only and narrow-viewport checks — not executed | PARTIAL | Requires manual browser/accessibility verification. |

**Execution record:** The source changes and regression tests are authored. Build/test execution and browser/database observations have not been performed in this environment; do not mark these rows `VERIFIED` until actual results are recorded.


## Lesson 7 — Participant Registration, Capacity, and Reliability

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-003/004; FR-REG-001–008; AC-004 | `Registration`, `RegistrationService`, `RegistrationsController`, Participant views | SQL Server service/HTTP suite and browser checks: NOT EXECUTED in this handoff | IMPLEMENTED—UNVERIFIED | Current associations only; user-scoped list and owned cancellation. |
| BR-REG-002–004; AC-005; NFR-REL-002/003 | Unique `(UserId, EventId)` index, Event-row `UPDLOCK/HOLDLOCK`, capacity recount and locked Organizer Edit | Competing last-seat and Register/Edit interleavings: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | SQL Server locking is provider-specific; do not substitute EF InMemory/SQLite evidence. |
| FR-SRH-004/008 | `EventDetailsViewModel` and Details view | Counts compared with persisted rows: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Count is derived from current Registration rows. |

## Lesson 8 — Organizer Oversight and Administrator Workflows

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-006; FR-REG-009/010 | Organizer Registration projection and Event-first owner query | Owner/foreign/dual-role HTTP cases: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Organizer required; cross-owner exception only for dual-role account. |
| UC-007; FR-ADM-001–003; AC-007 | Administrator dashboard, all-status/owner paged Event oversight and cancellation | Role/direct-route, pagination and persisted cancellation tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | 10/25/50; preserves OrganizerId. |
| UC-007; FR-ADM-004/005 | AdminUsersController Organizer role grant/removal | Identity role and refreshed-session checks: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Changes only Organizer membership; existing Event owner IDs remain. |
| UC-008; FR-ADM-006/007; BR-CAT-001/002 | Category forms, CI collation, unique index, guarded deletion | Migration, case-variant, referenced/unreferenced Category tests: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Preflight duplicate/length checks required before migration. |

## Lesson 9 — Hardening, Regression Testing, Deployment, and Midterm Delivery

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| NFR-SEC-005; AC-009 | Non-Development exception handler, `HomeController.Error`, shared generic Error view | Disposable local Production-mode HTTP 500 check: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | No exception/SQL/connection details rendered. |
| BR-AUT-001–004; NFR-SEC-001–004 | Controller authorization, owner checks, anti-forgery POSTs, User Secrets boundary | Full direct-route, missing-token and secret review: NOT EXECUTED | PARTIAL | Confirm every POST and environment-specific secret setup. |
| NFR-PER-001/002; NFR-USA-001–004; NFR-ACC-001–003; NFR-COM-001/002 | Query review, responsive Razor/CSS and manual quality matrix | Browser versions, viewports, keyboard, dataset and timings: NOT EXECUTED | PARTIAL | Requires instructor dataset and two desktop browsers. |
| AC-010/011 | Relational and authenticated HTTP regression suite | `dotnet test`: NOT EXECUTED in this environment | IMPLEMENTED—UNVERIFIED | Record actual discovered/passed/failed/skipped counts. |
| AC-012 | Release publish and instructor-approved host | Host, migration approval and deployed smoke test: NOT EXECUTED | PARTIAL | Hosting provider and migration policy not supplied; no deployment performed. |
| AC-013 | Root `README.md` and `docs/Project1-Traceability.md` | Setup instructions reviewed; local reproduction: NOT EXECUTED | IMPLEMENTED—UNVERIFIED | Record installed SDK, SQL Server and EF tool versions locally. |

## Lesson 9 evidence context

Date: 2026-12-11 | Environment: source archive reconstructed from supplied project ZIP plus Lessons 5–6 patch; no .NET CLI available in authoring environment | Build/test: NOT EXECUTED | Release publish: NOT EXECUTED | Approved deployment/time-zone policy: BLOCKED—POLICY/ENVIRONMENT NOT SUPPLIED |


## Final status legend (Lesson 9)

- PLANNED — scheduled work.
- DEFERRED — explicitly approved deferral.
- PARTIAL — incomplete scope or missing observed evidence.
- IMPLEMENTED—UNVERIFIED — implementation exists; the check has not run.
- VERIFIED FOR LESSON SLICE — bounded behavior observed successfully.
- FAILED — an executed check did not meet expectation.

Use NOT EXECUTED only in verification/evidence fields. Do not upgrade status without recorded observed results.

## Application time policy gate

Status: BLOCKED—POLICY UNDECIDED. The application currently uses the inherited `TimeProvider.GetLocalNow().DateTime` wall-clock convention. The approved campus time-zone ID, daylight-saving ambiguous/nonexistent-time policy, and production host OS have not been supplied. Do not infer a zone from a developer machine or convert existing `datetime2` values without an approved migration/data policy. Obtain the institutional decision before deployment and add fixed-clock tests for the approved zone and DST behavior.
