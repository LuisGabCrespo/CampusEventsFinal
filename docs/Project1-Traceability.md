# CEMS SRS Traceability Record

This document consolidates the working traceability evidence for Lessons 1–9.

Status values:
- `PLANNED` — scheduled work.
- `DEFERRED` — explicitly deferred work.
- `PARTIAL` — incomplete scope or missing observed evidence.
- `IMPLEMENTED—UNVERIFIED` — implementation exists, but the relevant check has not been verified.
- `VERIFIED FOR LESSON SLICE` — bounded behavior observed successfully.
- `FAILED` — an executed check did not meet expectations.

Use `NOT EXECUTED` only in verification/evidence fields. Do not upgrade a status without recorded observed results. The approved SRS is not modified.

---

## Lesson 1 — SRS to MVC: First Vertical Slice

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| SRS §3.1–3.2 | `Program.cs`, MVC project, `wwwroot/css/site.css`, `tests/CampusEvents.Tests`, Git repository | Build, test, and staged-diff results — CI build and test execution subsequently completed | PARTIAL | Broader design constraints continue in later lessons. |
| SRS §9.2 | `GET /Events` → controller → Razor → HTML | Browser response and `Content-Type` observation — not separately recorded | IMPLEMENTED—UNVERIFIED | Update after recording the actual HTTP response. |

## Lesson 2 — Relational Data and the Public Event Catalog

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | `EventsController.Index`, `Details`; Events Razor Views | Catalog and Details browser scenarios — not fully recorded | PARTIAL | Remaining scope includes search, Category filtering, pagination, and registration availability. |
| FR-SRH-001 / BR-EVT-005 | `EventsController.Index`; `Views/Events/Index.cshtml` | SQL Server catalog test output and public-list browser observation — not separately recorded | IMPLEMENTED—UNVERIFIED | Query uses the Published/upcoming predicate. |
| FR-SRH-002 | `EventsController.Index` | Ordering assertion output and visible order — not separately recorded | IMPLEMENTED—UNVERIFIED | Chronological order with ID tie-breaker. |
| FR-SRH-003 | `EventsController.Details`; `Views/Events/Details.cshtml` | Published Details scenario; Draft/missing-ID 404 test — not separately recorded | IMPLEMENTED—UNVERIFIED | Details and controlled missing-resource response implemented. |
| FR-SRH-004 | `Views/Events/Details.cshtml` | Displayed Event fields and configured capacity — not separately recorded | PARTIAL | Current availability requires the active-registration count. |
| FR-SRH-008 | Published-only `Details` query | Direct-link Cancelled Event scenario | DEFERRED | Direct Details access to previously Published Cancelled Events was not implemented in this lesson baseline. Later lifecycle work addresses Cancelled Details. |
| BR-EVT-001 / BR-EVT-003 / BR-EVT-004 | `ApplicationDbContext`; `InitialCemsCatalog` migration | Applied-schema check-constraint and FK inspection — not separately recorded | IMPLEMENTED—UNVERIFIED | Date, capacity, and Category constraints mapped in the initial migration. |
| BR-CAT-001 | Category relational mapping | Category-name uniqueness scenario | DEFERRED | Case-insensitive Category-name uniqueness was not implemented in this lesson baseline. |
| BR-CAT-002 | Event–Category restricted-delete mapping | Migration FK inspection — not separately recorded | IMPLEMENTED—UNVERIFIED | Restricted Category deletion configured. |
| NFR-SEC-004–005 / NFR-ACC-002–003 / NFR-COM-002 | Configuration (User Secrets), 404 handling, `Views/Events`, `site.css` | Safe-config review, keyboard/focus inspection, error-page observation, viewport checks — not fully recorded | PARTIAL | Requires environment-specific observations. |
| NFR-PER-001–002 | Composed public query in `EventsController.Index` | Generated SQL and executed command logs — not separately recorded | PARTIAL | Eligibility evaluated in SQL, but result count was unbounded in this lesson. |
| AC-001 / AC-005 / AC-008–011 / AC-013 | Relational models, queries, migrations, tests, setup workflow | Migration/restart observations, test output, browser checks — not fully recorded | PARTIAL | Record individual checks as they are completed. |

**Lesson 2 evidence log:** date ____ · OS ____ · SQL Server endpoint type ____ · discovered/passed/failed/skipped ____ · fixture cleanup outcome ____.

## Lesson 3 — Public Catalog Search, Filtering, and Pagination

Record observed results only after a check has actually run.

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-001 | Events Index and retained Details | Browser catalog and Details scenarios — not fully recorded | PARTIAL | Registration availability and Cancelled Details remain open in the original lesson baseline. |
| FR-SRH-001–002 | `EventsController.Index` | SQL Server eligibility and ordering regression — not separately recorded | IMPLEMENTED—UNVERIFIED | Retained baseline; record regression output. |
| FR-SRH-003 | Details action and View | Details 404 test and link walk — not separately recorded | IMPLEMENTED—UNVERIFIED | Retained behavior requires observed evidence. |
| FR-SRH-004 / FR-SRH-008 | Details scope | Availability and Cancelled direct-link behavior — not fully recorded | PARTIAL | Complete availability calculations and previously Published Cancelled-event Details visibility. |
| FR-SRH-005–006 | Index predicates and GET form | Combined-filter test and browser criteria — not separately recorded | IMPLEMENTED—UNVERIFIED | Confirm filter intersection and public eligibility. |
| FR-SRH-007 | Index empty state | Zero-match assertion and HTTP 200 browser check — not separately recorded | IMPLEMENTED—UNVERIFIED | Record response and visible message. |
| FR-SRH-009 | Count, bounds, and navigation | Page cases and navigation checks — not separately recorded | IMPLEMENTED—UNVERIFIED | Record range, links, and carried criteria. |
| SRS §11 | Page normalization | Boundary tests and malformed GET — not separately recorded | IMPLEMENTED—UNVERIFIED | Verify first, last, and empty-page policies. |
| NFR-PER-002 | Database query | Query inspection and bounded-row assertions — not separately recorded | PARTIAL | No measured performance evidence yet. |
| NFR-ACC-001–003 / NFR-COM-002 | Razor and `site.css` | Keyboard and narrow-viewport inspection — not fully recorded | PARTIAL | Record actual accessibility and responsive observations. |
| AC-001 / AC-010 | Catalog and automated checks | Full acceptance evidence — not available | PARTIAL | Final-system acceptance remains open. |

**Lesson 3 evidence log:** date ____ · OS ____ · SQL Server endpoint type ____ · discovered/passed/failed/skipped ____ · fixture cleanup outcome ____.

The original Lesson 3 working record anticipated 17 cases (14 controller and 3 HTTP), plus any retained earlier tests. Record the actual discovered and executed counts rather than assuming that expected count was achieved.

## Lesson 4 — Identity, Authentication, and Authorization

**Execution record**

- Date: ____
- Branch / commit: ____
- Application / test target: `net10.0`
- Database environment: ____
- Automated results: discovered ____ / executed ____ / passed ____ / failed ____ / skipped ____
- Manual observations: browser and date ____

Do not record passwords, live cookies, or other secrets here.

| SRS reference | Implementation | Check | Result |
| --- | --- | --- | --- |
| UC-002, FR-ACC-001–002 | Register action and Identity store | Registration and duplicate email | NOT EXECUTED |
| FR-ACC-003–004 | Login and `SignInManager` | Valid and invalid credentials | NOT EXECUTED |
| FR-ACC-005, NFR-SEC-003 | Logout POST | Logout and CSRF protection | NOT EXECUTED |
| FR-ACC-006, BR-AUT-001, BR-AUT-004 | Protected endpoints | Anonymous and role access | NOT EXECUTED |
| FR-ACC-007 | Local return URL processing | Local and external return URL | NOT EXECUTED |
| NFR-SEC-001–002 | Identity configuration and roles | Migration and protected access | NOT EXECUTED |
| NFR-SEC-004–005 | Secrets and safe error responses | Source review and UI errors | NOT EXECUTED |
| AC-002, AC-010 | Account and regression suites | HTTP, database, and browser checks | NOT EXECUTED |

**Migration upgrade check:** Compare the `seed-organizer-001` user key and associated `Events.OrganizerId` values before and after migration. Record the observed comparison here: ____.

Do not assume that a successful deployment alone proves that all existing Identity and Event relationships were preserved.

## Lesson 5 — Organizer Event Forms, Validation, and Ownership

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-005, FR-EVT-001–003 | `EventsController.Create`; `EventInputModel`; `Views/Events/Create.cshtml` | SQL-backed valid Create and server-assigned Draft/owner test — not separately recorded | IMPLEMENTED—UNVERIFIED | Create accepts only allowlisted editable fields; owner, Draft status, and CreatedAt are assigned server-side. |
| FR-EVT-004, BR-EVT-001, BR-EVT-003–004 | `EventInputModel` validation; `ValidateCategoryAsync`; existing SQL constraints | Invalid chronology, positive capacity, missing input, nonexistent Category checks — not separately recorded | IMPLEMENTED—UNVERIFIED | Database constraints remain the final integrity boundary. |
| FR-EVT-005, FR-ACC-006, BR-AUT-001–002, BR-AUT-004 | `EventsController.Manage`; Organizer navigation; owner-filtered query | Anonymous/Participant/Organizer and foreign-owner scenarios — not separately recorded | IMPLEMENTED—UNVERIFIED | Management query includes all statuses but only the current Organizer's rows. |
| FR-EVT-006, NFR-SEC-001–003 | Owner-scoped Edit GET/POST; `EventInputModel`; antiforgery | Foreign and ineligible Edit GET/POST; forged protected fields; invalid no-write check — not separately recorded | IMPLEMENTED—UNVERIFIED | Lesson 5 limits Edit to owned Drafts. Lesson 6 extends it to Published Events. |
| NFR-USA-002, NFR-ACC-001–003, NFR-COM-002 | `Manage`, `Create`, `Edit` Razor Views and `site.css` | Keyboard, focus, mobile-width, labels, and validation feedback — not fully recorded | PARTIAL | Requires browser and assistive-technology observation. |

## Lesson 6 — Event Lifecycle, Business Rules, and Protected Mutations

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| FR-EVT-007, BR-EVT-002 | `EventsController.Publish`; POST form in `Manage.cshtml` | Future Draft success; nonfuture and wrong-state refusals; persisted snapshots — not separately recorded | IMPLEMENTED—UNVERIFIED | Strict `StartDateTime > now` guard uses injected `TimeProvider`. |
| FR-EVT-009, BR-EVT-006 | `EventsController.Cancel`; POST form in `Manage.cshtml` | Future Published success; exact/past-start and wrong-state refusals — not separately recorded | IMPLEMENTED—UNVERIFIED | Cancellation preserves the row with `Cancelled` status. |
| FR-EVT-008, BR-EVT-008 | `Delete` confirmation GET and `DeleteConfirmed` POST | GET no-write, explicit POST deletion, wrong-state and foreign-owner checks — not separately recorded | PARTIAL | The lesson baseline had no Registration entity; the zero-current-Registration invariant remains a cross-record dependency. |
| FR-EVT-010, FR-SRH-008 | Cancelled-aware `Details` query and cancelled message | Direct Cancelled Details HTTP 200; Draft/missing Details 404; catalog excludes Cancelled — not separately recorded | IMPLEMENTED—UNVERIFIED | Public Index remains Published/upcoming-only. |
| FR-EVT-006, BR-EVT-009 | Published/Draft Edit GET/POST | Published Edit, invalid no-write, protected owner/status/CreatedAt checks — not separately recorded | PARTIAL | Current-registration Capacity floor depends on the Registration entity. |
| BR-AUT-001–004, NFR-SEC-001–003 | Action-level Organizer authorization, owner-scoped resource queries, antiforgery on every mutation POST | Anonymous, non-Organizer, foreign-ID, and missing-token requests — not separately recorded | IMPLEMENTED—UNVERIFIED | UI visibility is not treated as authorization. |
| NFR-USA-002, NFR-ACC-001–003 | Lifecycle action forms, confirmation page, feedback regions, focus styles | Keyboard-only and narrow-viewport checks — not fully recorded | PARTIAL | Requires manual browser/accessibility verification. |

**Lesson 6 execution record:** Source changes and regression tests were authored. Do not mark rows `VERIFIED` until actual build/test and browser/database observations are recorded.

## Lesson 7 — Participant Registration, Capacity, and Reliability

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-003/004; FR-REG-001–008; AC-004 | `Registration`, `RegistrationService`, `RegistrationsController`, Participant views | SQL Server service/HTTP suite and browser checks — not separately recorded | IMPLEMENTED—UNVERIFIED | Current associations only; user-scoped list and owned cancellation. |
| BR-REG-002–004; AC-005; NFR-REL-002/003 | Unique `(UserId, EventId)` index, Event-row `UPDLOCK/HOLDLOCK`, capacity recount and locked Organizer Edit | Competing last-seat and Register/Edit interleavings — not separately recorded | IMPLEMENTED—UNVERIFIED | SQL Server locking is provider-specific; do not substitute EF InMemory/SQLite evidence. |
| FR-SRH-004/008 | `EventDetailsViewModel` and Details view | Counts compared with persisted rows — not separately recorded | IMPLEMENTED—UNVERIFIED | Count is derived from current Registration rows. |

## Lesson 8 — Organizer Oversight and Administrator Workflows

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| UC-006; FR-REG-009/010 | Organizer Registration projection and Event-first owner query | Owner/foreign/dual-role HTTP cases — not separately recorded | IMPLEMENTED—UNVERIFIED | Organizer required; cross-owner exception only for dual-role account. |
| UC-007; FR-ADM-001–003; AC-007 | Administrator dashboard, all-status/owner paged Event oversight and cancellation | Role/direct-route, pagination, and persisted cancellation tests — not separately recorded | IMPLEMENTED—UNVERIFIED | Page sizes 10/25/50; preserves OrganizerId. |
| UC-007; FR-ADM-004/005 | `AdminUsersController` Organizer role grant/removal | Identity role and refreshed-session checks — not separately recorded | IMPLEMENTED—UNVERIFIED | Changes only Organizer membership; existing Event owner IDs remain. |
| UC-008; FR-ADM-006/007; BR-CAT-001/002 | Category forms, CI collation, unique index, guarded deletion | Migration, case-variant, referenced/unreferenced Category tests — not separately recorded | IMPLEMENTED—UNVERIFIED | Preflight duplicate/length checks required before migration. |

## Lesson 9 — Hardening, Regression Testing, Deployment, and Midterm Delivery

| Requirement / Reference | Implementation / Artifact | Verification / Evidence | Status | Notes |
| --- | --- | --- | --- | --- |
| NFR-SEC-005; AC-009 | Non-Development exception handler, `HomeController.Error`, shared generic Error view | Disposable local Production-mode HTTP 500 check — not separately recorded | IMPLEMENTED—UNVERIFIED | No exception/SQL/connection details should be rendered. |
| BR-AUT-001–004; NFR-SEC-001–004 | Controller authorization, owner checks, anti-forgery POSTs, User Secrets boundary | Full direct-route, missing-token, and secret review — not fully recorded | PARTIAL | Confirm every POST and environment-specific secret setup. |
| NFR-PER-001/002; NFR-USA-001–004; NFR-ACC-001–003; NFR-COM-001/002 | Query review, responsive Razor/CSS, and manual quality matrix | Browser versions, viewports, keyboard, dataset, and timings — not fully recorded | PARTIAL | Requires instructor dataset and two desktop browsers. |
| AC-010/011 | Relational and authenticated HTTP regression suite | GitHub Actions CI: Windows runner, 41 tests passed | IMPLEMENTED—UNVERIFIED | CI execution succeeded. This does not independently verify every manual or acceptance criterion. |
| AC-012 | Release publish and deployed application | GitHub Actions CD succeeded; Azure App Service deployment completed | PARTIAL | Live deployment exists. Record migration approval and complete deployed smoke-test evidence separately. |
| AC-013 | Root `README.md` and `docs/Project1-Traceability.md` | README updated with setup, Azure deployment, and CI/CD information; local reproduction not fully recorded | IMPLEMENTED—UNVERIFIED | Record installed SDK, SQL Server, and EF tool versions locally. |

### Lesson 9 execution and deployment evidence

**Repository and automation**
- Repository: `LuisGabCrespo/CampusEventsFinal`
- Branch used for CI/CD: `lesson-070809`
- CI workflow: `.github/workflows/ci.yml`
- CD workflow: `.github/workflows/cd.yml`
- CI runner: `windows-latest`
- CI result: successful; 41 tests passed.
- CD result: successful; Azure deployment completed.
- GitHub Actions deployment secret: `AZURE_WEBAPP_PUBLISH_PROFILE` (secret value must never be recorded here).

**Azure hosting**
- App Service: `campusevents-web`
- Region: Spain Central
- Application URL: https://campusevents-web-asfyc6f6hbhmdgfq.spaincentral-01.azurewebsites.net/
- Database: `CampusEventsDb`
- SQL Server: `campusevents-sql-server`
- Database region: Spain Central.

**Manual observations**
- Application was successfully loaded after deployment.
- Organizer, Administrator, and Participant login workflows were successfully tested.
- These observations do not replace a complete deployed acceptance test.

**Outstanding evidence**
- Record the exact CI/CD run dates and commit SHA from GitHub Actions.
- Record deployed database migration verification.
- Record the final deployed smoke-test scenarios and results.
- Confirm the application's approved campus time-zone policy before treating deployment as fully compliant.

## Application Time Policy Gate

**Status: BLOCKED—POLICY UNDECIDED.**

The application currently uses the inherited `TimeProvider.GetLocalNow().DateTime` wall-clock convention.

The approved campus time-zone ID, daylight-saving ambiguous/nonexistent-time policy, and production host OS have not been supplied.

Do not infer a time zone from a developer machine or convert existing `datetime2` values without an approved migration/data policy.

Obtain the institutional decision before declaring this requirement resolved. Add fixed-clock tests for the approved zone and daylight-saving behavior.

---

## Final Evidence Log

Update this section as additional checks are actually performed.

| Evidence item | Observed result |
| --- | --- |
| Repository branch | `lesson-070809` |
| CI runner | Windows |
| CI tests | 41 passed |
| CI workflow | Successful |
| CD workflow | Successful |
| Azure App Service deployment | Completed |
| Application URL | https://campusevents-web-asfyc6f6hbhmdgfq.spaincentral-01.azurewebsites.net/ |
| Organizer login | Successfully tested |
| Administrator login | Successfully tested |
| Participant login | Successfully tested |
| Database migration comparison | Not yet recorded |
| Full acceptance-test matrix | Not yet completed |
| Approved campus time-zone policy | Pending |

**Important:** A successful build, test run, or deployment does not automatically make every SRS requirement `VERIFIED`. Update each status only when its own verification evidence has been observed and recorded.
