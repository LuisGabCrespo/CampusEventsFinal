# CEMS Requirements Traceability Matrix (RTM)

Campus Events Management System — traces every requirement in SRS v1.4.0 to its implementation, its automated tests, and its recorded evidence.

- **Repository:** https://github.com/LuisGabCrespo/CampusEventsFinal
- **Branch:** `lesson-070809`
- **Live application:** https://campusevents-web-asfyc6f6hbhmdgfq.spaincentral-01.azurewebsites.net/
- **Application:** ASP.NET Core MVC (`net10.0`), EF Core, SQL Server, ASP.NET Core Identity

## How to read this document

Status values describe the evidence that exists, not the intent:

| Status | Meaning |
| --- | --- |
| `AUTO` | Implemented, and asserted by an automated test (`T##`, section 2) that passed in CI. |
| `LOCAL` | Implemented, and observed working by hand on a local run (see section 4). |
| `LIVE` | Observed working on the deployed site (see section 4). |
| `REVIEW` | Satisfied by a design or configuration choice confirmed by source inspection. |
| `PENDING` | Implemented, but no executed evidence yet. The named smoke test (`S##`, section 4) must be run, then this status changes. |
| `OPEN` | Not yet satisfied or decided. See section 5. |

A passing CI run or a successful deployment does not by itself verify a requirement. A row is `AUTO` only when a named test asserts that behavior.

---

## 1. Evidence log

| Item | Value |
| --- | --- |
| Commit under verification | `37b9205` (update if later commits change behavior) |
| CI workflow | `.github/workflows/ci.yml` — Windows runner (`windows-latest`), SQL Server LocalDB fixture |
| CI result | Success, 2026-12-12 |
| Automated test cases in repository | 41 (27 test methods; theories expand to 41 cases) |
| Automated tests passed in CI | ▶ FILL: confirm "41 passed" from the Actions run log |
| CD workflow | `.github/workflows/cd.yml` — publish and deploy to Azure App Service `campusevents-web` |
| CD result | Success, 2026-12-12 |
| Hosting | Azure App Service (Spain Central), Azure SQL Database `CampusEventsDb` |
| Manual local checks | 2026-12-12: registration, cancel registration (confirmation panel), Published-event edit with capacity floor |
| Manual deployed checks | Organizer, Administrator, and Participant logins succeeded on the live site. Full smoke test: section 4. |
| Production migration applied and verified | ▶ FILL: date and how it was verified |

---

## 2. Automated test inventory

All tests run against a disposable SQL Server database created from the EF Core migrations (`IsolatedSqlServerDatabase`).

| ID | Test | Cases | What it asserts |
| --- | --- | --- | --- |
| T01 | `EventsControllerTests.Index_ReturnsPublishedUpcomingEventsInChronologicalOrder` | 1 | Only Published upcoming events are listed, ordered by start time. |
| T02 | `EventsControllerTests.Details_DraftOrMissing_ReturnsEventNotFoundWith404` | 1 | Draft or missing Event ID returns the not-found page with HTTP 404. |
| T03 | `EventsControllerTests.Index_SearchAndCategory_ReturnsOnlyMatchingPublicEvents` | 1 | Title/location search and Category filter return only matching public events. |
| T04 | `EventsControllerTests.Index_Pagination_UsesAllowedSizesAndStablePageBoundaries` | 3 | Page sizes 10, 25, 50; stable page boundaries and total counts. |
| T05 | `EventsControllerTests.Index_UnsupportedPageSize_ReturnsBadRequestViewAnd400` | 3 | Unsupported or malformed `pageSize` returns HTTP 400. |
| T06 | `EventsHttpTests.Index_HandlesMalformedQueryThroughHttp` | 3 | Malformed `page` falls back to page 1; bad `pageSize` returns 400. |
| T07 | `AuthenticationHttpTests.Anonymous_ParticipantRequest_RedirectsToLoginWithLocalReturnUrl` | 1 | Anonymous access to a protected page redirects to login with a local return URL. |
| T08 | `AuthenticationHttpTests.AuthenticatedParticipant_WithIdentityCookie_CanAccessParticipantPage` | 1 | Login through the form creates an Identity cookie that grants access. |
| T09 | `AuthenticationHttpTests.AuthenticatedParticipant_RoleProtectedProbe_IsDenied` | 1 | A user without the role is refused (403 / AccessDenied) on a role-protected endpoint. |
| T10 | `AuthenticationHttpTests.DuplicateRegistration_IsRejectedWithoutCreatingSecondAccount` | 1 | Account registration works once; a duplicate email is rejected and no second account is created. |
| T11 | `AuthenticationHttpTests.UnknownEmail_AndWrongPassword_ShowSameGenericLoginError` | 1 | Unknown email and wrong password show the same generic error. |
| T12 | `AuthenticationHttpTests.ExternalReturnUrl_FallsBackToLocalEventsPage` | 1 | An external return URL is ignored (no open redirect). |
| T13 | `AuthenticationHttpTests.Logout_RejectsMissingToken_ThenEndsSignedInSession` | 1 | Logout without an anti-forgery token is rejected; with a token it ends the session. |
| T14 | `AuthenticationHttpTests.OrganizerRole_AllowsTestOnlyProtectedEndpoint` | 1 | A user in the Organizer role is allowed on a role-protected endpoint. |
| T15 | `OrganizerEventHttpTests.Manage_RealRoleAndOwnerScoping_IsEnforced` | 1 | Manage page: anonymous redirected, non-organizer denied, organizer sees only own Draft/Published/Cancelled events and not another organizer's. |
| T16 | `OrganizerEventHttpTests.Create_ValidPost_ForcesAuthenticatedOwnerAndDraft` | 1 | New event is saved as Draft and owned by the signed-in organizer, ignoring forged fields. |
| T17 | `OrganizerEventHttpTests.Create_InvalidInput_RedisplaysFormWithoutWrite` | 5 | Missing title, whitespace title, end before start, capacity 0, and unknown Category are rejected, valid values are kept, nothing is written. |
| T18 | `OrganizerEventHttpTests.Edit_ForeignOrIneligibleEvent_DoesNotMutate` | 2 | Editing another organizer's event, or a Cancelled event, returns 404 and changes nothing (forged owner/status fields ignored). |
| T19 | `OrganizerEventHttpTests.Edit_OwnedDraft_ValidAndInvalidPosts_PreserveBoundaries` | 1 | Valid Draft edit persists without changing owner, status, or `CreatedAt`; invalid edit writes nothing. |
| T20 | `OrganizerEventHttpTests.Edit_OwnedPublished_EnforcesCapacityFloorAndAllowsValidEdit` | 1 | Published event: capacity below current registrations is rejected; a valid edit persists and keeps status and owner. |
| T21 | `RegistrationHttpTests.Register_ValidPost_PersistsAndConfirms` | 1 | Authenticated registration persists, redirects to Details, shows "Registration confirmed", and appears in My Registrations. |
| T22 | `RegistrationServiceTests.DraftEvent_IsUnavailable` | 1 | Registering for a Draft event is refused and nothing is saved. |
| T23 | `RegistrationServiceTests.SameUser_CannotRegisterTwice` | 1 | A second registration by the same user is refused; exactly one row exists. |
| T24 | `RegistrationServiceTests.CompetingRequests_ForLastSeat_OnlyOnePersists` | 1 | Two concurrent requests for the last seat: one succeeds, one is told the event is full, registrations never exceed capacity. |
| T25 | `AdminWorkflowHttpTests.AdminRoutes_RequireAdministrator` | 4 | `/Admin`, `/Admin/Events`, `/AdminUsers`, `/AdminCategories` redirect a non-administrator to AccessDenied. |
| T26 | `AdminWorkflowHttpTests.Categories_CaseVariantNamesConflict` | 1 | Creating "music" after "Music" is rejected; one Category remains. |
| T27 | `AdminWorkflowHttpTests.AdminEvents_PaginatesAllStatusesAndCancellationRetainsOwner` | 1 | Administrator list covers all statuses with 10/25/50 paging, last-page clamping, 400 on invalid size, and cancellation keeps the record and its owner. |

**Known automated-test gaps** (these rows rely on `LOCAL`, `LIVE`, or `REVIEW` evidence instead): Organizer Publish, Cancel, and Delete Draft; participant cancellation of a registration; the Organizer registration view; Administrator grant/remove Organizer access; Category edit and delete; direct-link view of a Cancelled event; registration for a past or Cancelled event.

---

## 3. Requirement matrices

Implementation references are under `src/CampusEvents/`.

### 3.1 Use cases

| UC | Implementation | Tests | Status | Smoke |
| --- | --- | --- | --- | --- |
| UC-001 Browse, search, view | `EventsController.Index/Details`, `Views/Events/Index.cshtml`, `Details.cshtml` | T01–T06 | `AUTO` (browse/search/page); detail fields `PENDING` | S01 |
| UC-002 Account and login | `AccountController`, `Views/Account/*`, Identity | T07–T13 | `AUTO` | S02 |
| UC-003 Register for event | `RegistrationsController.Register`, `RegistrationService`, `EventWriteLock` | T21–T24 | `AUTO`, `LOCAL` | S03 |
| UC-004 Review and cancel registrations | `RegistrationsController.Mine/Cancel`, `Views/Registrations/Mine.cshtml` | T21 (list) | `LOCAL` | S04 |
| UC-005 Create and manage owned event | `EventsController` (Create/Edit/Publish/Cancel/Delete) | T15–T20 | `AUTO` (create/edit); publish/cancel/delete `PENDING` | S05 |
| UC-006 Review event registrations | `EventsController.Registrations`, `Views/Events/Registrations.cshtml` | — | `PENDING` | S06 |
| UC-007 Categories and Organizer access | `AdminCategoriesController`, `AdminUsersController` | T25, T26 | `AUTO` (access, create); rest `PENDING` | S07 |
| UC-008 Administrative event oversight | `AdminController.Events/CancelEvent`, `Views/Admin/Events.cshtml` | T25, T27 | `AUTO` | S08 |

### 3.2 Accounts and authentication (FR-ACC)

| ID | Implementation | Tests | Status |
| --- | --- | --- | --- |
| FR-ACC-001 | `AccountController.Register` (POST), `RegisterViewModel` | T10 | `AUTO` |
| FR-ACC-002 | Identity `RequireUniqueEmail` | T10 | `AUTO` |
| FR-ACC-003 | `AccountController.Login` (POST), `SignInManager` | T07, T08 | `AUTO` |
| FR-ACC-004 | Single generic "Invalid login attempt." message | T11 | `AUTO` |
| FR-ACC-005 | `AccountController.Logout` (POST, `[Authorize]`, anti-forgery) | T13 | `AUTO` |
| FR-ACC-006 | `[Authorize]` on Registrations, Participant, organizer and administrator actions | T07, T15, T25 | `AUTO` (anonymous registration attempt covered by S02) |
| FR-ACC-007 | `Login` honors `returnUrl` only when `Url.IsLocalUrl` | T07, T12 | `AUTO` |

### 3.3 Discovery, search, browsing (FR-SRH)

| ID | Implementation | Tests | Status |
| --- | --- | --- | --- |
| FR-SRH-001 | `EventsController.Index` (Published and `StartDateTime > now`) | T01 | `AUTO` |
| FR-SRH-002 | `OrderBy(StartDateTime).ThenBy(Id)` | T01, T04 | `AUTO` |
| FR-SRH-003 | `EventsController.Details` | T02 | `AUTO` |
| FR-SRH-004 | `Views/Events/Details.cshtml` shows all required fields | — | `PENDING` (S01) |
| FR-SRH-005 | Title/Location `Contains` in the database query | T03 | `AUTO` |
| FR-SRH-006 | `CategoryId` filter | T03 | `AUTO` |
| FR-SRH-007 | No-results message in `Index.cshtml` | — | `PENDING` (S01) |
| FR-SRH-008 | `Details` includes Cancelled events; view shows a cancelled notice; registration unavailable | — | `PENDING` (S01) |
| FR-SRH-009 | Count, `Skip/Take`, page normalization, First/Previous/Next/Last, retained criteria | T04, T05, T06 | `AUTO` |

### 3.4 Event management (FR-EVT)

| ID | Implementation | Tests | Status |
| --- | --- | --- | --- |
| FR-EVT-001 | `EventsController.Create`, owner set from the signed-in user | T16 | `AUTO` |
| FR-EVT-002 | New event status forced to Draft | T16 | `AUTO` |
| FR-EVT-003 | `EventInputModel` (title, description, category, location, start, end, capacity) | T16, T17 | `AUTO` |
| FR-EVT-004 | Data annotations, `IValidatableObject`, `ValidateCategoryAsync` | T17, T19 | `AUTO` |
| FR-EVT-005 | `EventsController.Manage` (owner-filtered, all statuses) | T15 | `AUTO` |
| FR-EVT-006 | `EventsController.Edit` (Draft, or Published and not started) | T18, T19, T20 | `AUTO`, `LOCAL` |
| FR-EVT-007 | `EventsController.Publish` (POST) | — | `PENDING` (S05) |
| FR-EVT-008 | Public `Index` query includes Published upcoming events | T01 | `AUTO` (publish-then-visible flow: S05) |
| FR-EVT-009 | `EventsController.Cancel` (POST, before start) | — | `PENDING` (S05) |
| FR-EVT-010 | Cancellation changes status only; record preserved | T27 (administrator path) | `AUTO` (organizer path: S05) |
| FR-EVT-011 | `Delete` (confirmation) and `DeleteConfirmed` (no registrations) | — | `PENDING` (S05) |

### 3.5 Registration (FR-REG)

| ID | Implementation | Tests | Status |
| --- | --- | --- | --- |
| FR-REG-001 | `RegistrationService.TryRegisterAsync` | T21, T24 | `AUTO`, `LOCAL` |
| FR-REG-002 | "Registration confirmed." message after redirect | T21 | `AUTO` |
| FR-REG-003 | Application check plus unique `(UserId, EventId)` index; unique-violation caught | T23 | `AUTO` |
| FR-REG-004 | Event row lock (`UPDLOCK, HOLDLOCK`) and count under lock | T24 | `AUTO` |
| FR-REG-005 | Service refuses non-Published events and events that have started | T22 (Draft) | `AUTO` (Draft); Cancelled/past by code review |
| FR-REG-006 | `RegistrationsController.Mine` | T21 | `AUTO` |
| FR-REG-007 | `RegistrationsController.Cancel` (owner-scoped, before start) | — | `LOCAL` (S04 on live) |
| FR-REG-008 | Removal under the event lock frees the place | — | `LOCAL` (S04 on live) |
| FR-REG-009 | `EventsController.Registrations` | — | `PENDING` (S06) |
| FR-REG-010 | Count and remaining capacity on the registrations view | — | `PENDING` (S06) |

### 3.6 Administration (FR-ADM)

| ID | Implementation | Tests | Status |
| --- | --- | --- | --- |
| FR-ADM-001 | `[Authorize(Roles = Administrator)]` on all admin controllers | T25 | `AUTO` |
| FR-ADM-002 | `AdminUsersController.GrantOrganizer/RemoveOrganizer` | — | `PENDING` (S07) |
| FR-ADM-003 | `AdminController.Events` (all owners and statuses, 10/25/50, normalization, 400, empty state) | T27 | `AUTO` |
| FR-ADM-004 | `AdminController.CancelEvent` (Published and not started) | T27 | `AUTO` |
| FR-ADM-005 | `AdminCategoriesController.Create` | T26 | `AUTO` |
| FR-ADM-006 | `AdminCategoriesController.Edit` (same uniqueness check) | — | `PENDING` (S07) |
| FR-ADM-007 | `AdminCategoriesController.DeleteConfirmed` (refused when in use) | — | `PENDING` (S07) |

### 3.7 Business rules (BR)

| ID | Implementation | Tests | Status |
| --- | --- | --- | --- |
| BR-AUT-001 | `[Authorize]` on registration, organizer, and administrator functions | T07, T15, T25 | `AUTO` |
| BR-AUT-002 | Owner predicate in `Edit`, `Publish`, `Cancel`, `Delete`; `Registrations` allows owner or Administrator | T15, T18 | `AUTO` (dual-role registration read: S09) |
| BR-AUT-003 | `[Authorize(Roles = Administrator)]` | T25 | `AUTO` |
| BR-AUT-004 | Server-side `[Authorize]`, owner-scoped queries, forged fields ignored | T09, T18, T25 | `AUTO` |
| BR-EVT-001 | `IValidatableObject` and `CK_Events_StartBeforeEnd` | T17 (`time`) | `AUTO` |
| BR-EVT-002 | `Publish` requires `StartDateTime > now` | — | `PENDING` (S05) |
| BR-EVT-003 | `[Range(1, int.MaxValue)]` and `CK_Events_CapacityPositive` | T17 (`capacity`) | `AUTO` |
| BR-EVT-004 | `ValidateCategoryAsync` and FK | T17 (`category`) | `AUTO` |
| BR-EVT-005 | Public query: Published and upcoming | T01 | `AUTO` |
| BR-EVT-006 | `Cancel` requires `StartDateTime > now` | — | `PENDING` (S05) |
| BR-EVT-007 | Edit, Publish, and Cancel reject Cancelled events | T18 (edit) | `AUTO` (edit); publish/cancel by code review |
| BR-EVT-008 | `DeleteConfirmed` requires Draft and no registrations | — | `PENDING` (S05) |
| BR-EVT-009 | Capacity floor checked under the event row lock | T20 | `AUTO`, `LOCAL` |
| BR-EVT-010 | Cancelled events are not editable or publishable | T18 | `AUTO` |
| BR-REG-001 | `[Authorize]` on `RegistrationsController` | — | `REVIEW` (S02) |
| BR-REG-002 | Unique index and service check | T23 | `AUTO` |
| BR-REG-003 | Lock and recount | T24 | `AUTO` |
| BR-REG-004 | Service requires Published and not started | T22 | `AUTO` (Draft); rest by code review |
| BR-REG-005 | Cancel query filtered by `UserId == current user` | — | `PENDING` (S04) |
| BR-REG-006 | Count is derived from current registration rows | T21 | `AUTO`, `LOCAL` |
| BR-CAT-001 | CI collation and unique index, plus pre-check | T26 | `AUTO` |
| BR-CAT-002 | `OnDelete(Restrict)` FK and guarded delete | — | `PENDING` (S07) |

### 3.8 Non-functional requirements (NFR)

| ID | Implementation / basis | Tests | Status |
| --- | --- | --- | --- |
| NFR-SEC-001 | Server-side authorization on every protected action | T09, T15, T18, T25 | `AUTO` |
| NFR-SEC-002 | ASP.NET Core Identity password hashing; no custom storage | — | `REVIEW` |
| NFR-SEC-003 | `[ValidateAntiForgeryToken]` on all 18 POST actions (source-checked) | T13 | `AUTO` (logout), `REVIEW` (all POST actions) |
| NFR-SEC-004 | Connection string and seed credentials come from User Secrets or App Service settings. No secrets in tracked files (source-checked). | — | `REVIEW` |
| NFR-SEC-005 | `UseExceptionHandler("/Home/Error")` outside Development, generic `Error.cshtml` | — | `PENDING` (S10) |
| NFR-PER-001 | — | — | `OPEN` (S13: no timings recorded) |
| NFR-PER-002 | Count and `Skip/Take` executed in SQL | T04 | `AUTO` |
| NFR-USA-001 | Role-aware navigation in `_Layout.cshtml` | — | `PENDING` (S12) |
| NFR-USA-002 | Server validation redisplays the form with entered values | T17 | `AUTO` |
| NFR-USA-003 | Draft-delete and Category-delete confirmation pages; event and registration cancellation use an explicit confirmation panel | — | `LOCAL` (registration cancel); others `PENDING` (S04, S05) |
| NFR-USA-004 | Status and error messages after important actions | T21 | `AUTO` (registration); others `PENDING` |
| NFR-ACC-001 | Labels (`asp-for`, `<label for>`) on form controls | — | `REVIEW` (S12) |
| NFR-ACC-002 | Pagination is plain links; confirmation uses `<details>`; no JavaScript required | — | `PENDING` (S12) |
| NFR-ACC-003 | Headings, `<nav aria-label>`, `<time>`, `role` attributes | — | `REVIEW` (S12) |
| NFR-REL-001 | Operations persist to SQL Server | T16, T21 | `AUTO` (S11 on live) |
| NFR-REL-002 | Transactions; invalid submissions write nothing | T17, T18, T19 | `AUTO` |
| NFR-REL-003 | Lock and recount; unique index | T24 | `AUTO` |
| NFR-COM-001 | — | — | `OPEN` (S12: two desktop browsers) |
| NFR-COM-002 | Responsive CSS (`@media` rules in `site.css`) | — | `PENDING` (S12) |

### 3.9 Design constraints (SRS section 3)

| Constraint | Basis | Status |
| --- | --- | --- |
| ASP.NET Core MVC, Razor, C# | `CampusEvents.csproj`, `Controllers/`, `Views/` | `REVIEW` |
| Entity Framework Core, SQL Server | `ApplicationDbContext`, `Migrations/` | `REVIEW` |
| ASP.NET Core Identity | `AddIdentity<ApplicationUser, IdentityRole>` | `REVIEW` |
| No CSS framework, no JS framework | `wwwroot/css/site.css` only; no scripts in `Views/` or `wwwroot/` | `REVIEW` |
| Git and GitHub | Commit history | `REVIEW` |
| Automated tests | `tests/CampusEvents.Tests` (section 2) | `AUTO` |
| Deployment to an approved environment | Azure App Service via `cd.yml` | `LIVE` (logins); full smoke test S01–S09 |

### 3.10 Acceptance criteria (AC)

| ID | Evidence | Status |
| --- | --- | --- |
| AC-001 | T01, T03, T04, T05, T06 | `AUTO` (S01) |
| AC-002 | T07, T10, T11, T12, T13 | `AUTO` |
| AC-003 | T16–T20 | `AUTO` (publish/cancel/delete: S05) |
| AC-004 | T21, T22; cancellation by hand | `AUTO`, `LOCAL` (S03, S04) |
| AC-005 | T22, T23, T24, T18 | `AUTO` |
| AC-006 | Owner predicate in code | `PENDING` (S06, S09) |
| AC-007 | T25, T26, T27 | `AUTO` (S07, S08) |
| AC-008 | Data persisted in SQL Server | `PENDING` (S11) |
| AC-009 | T11, T17, T18, T25 | `AUTO` (S10 for unexpected errors) |
| AC-010 | T22, T23, T24 (registration eligibility and capacity), T09, T15, T18, T25 (authorization) | `AUTO` (CI run, section 1) |
| AC-011 | Section 3.8 | `OPEN` (S12, S13) |
| AC-012 | CD succeeded; logins observed | `LIVE` (partial), full smoke test S01–S09 `PENDING` |
| AC-013 | `README.md` covers prerequisites, configuration, migrations, running, testing, deployment | `REVIEW` |

---

## 4. Manual and deployed smoke test

Run on the **deployed URL**. Record the date and result honestly. Change the related `PENDING` rows above to `LIVE` only after a step has actually passed.

| ID | Scenario | Environment | Date | Result |
| --- | --- | --- | --- | --- |
| S01 | UC-001: browse, search, filter, page (11+ events needed), open Details, open a Cancelled event by direct link, confirm no-results message | ▶ FILL | ▶ FILL | ▶ FILL |
| S02 | UC-002: register a new account, log in, hit a protected page and return after login, log out; confirm anonymous registration is refused | ▶ FILL | ▶ FILL | ▶ FILL |
| S03 | UC-003: register for an event, availability decreases, duplicate refused | Local | 2026-12-12 | Registration works (student-observed). Live: ▶ FILL |
| S04 | UC-004: list registrations, cancel (confirmation panel), place released | Local | 2026-12-12 | Cancel confirmation and release observed locally. Live: ▶ FILL |
| S05 | UC-005: create Draft, edit, publish, edit Published (capacity floor), cancel, delete eligible Draft | Local (partial) | 2026-12-12 | Published edit and capacity floor observed locally. Remainder: ▶ FILL |
| S06 | UC-006: organizer registration view, count and remaining capacity | ▶ FILL | ▶ FILL | ▶ FILL |
| S07 | UC-007: grant/remove Organizer; Category create, edit, delete, and refusal when in use | ▶ FILL | ▶ FILL | ▶ FILL |
| S08 | UC-008: cross-owner list, paging, cancel an eligible Published event | ▶ FILL | ▶ FILL | ▶ FILL |
| S09 | Authorization: another organizer's draft returns 404 on `/Events/Edit/{id}` and `/Events/Registrations/{id}`; participant denied on `/Admin` | ▶ FILL | ▶ FILL | ▶ FILL |
| S10 | Unexpected error shows the generic error page with no stack trace or connection details (Production mode) | ▶ FILL | ▶ FILL | ▶ FILL |
| S11 | Data persists after page refresh and after an application restart | ▶ FILL | ▶ FILL | ▶ FILL |
| S12 | Keyboard-only use of main workflows; narrow-viewport layout; two desktop browsers (name and version) | ▶ FILL | ▶ FILL | ▶ FILL |
| S13 | Page timing on the instructor dataset (up to 500 events, 2,000 registrations), with timing method | ▶ FILL | ▶ FILL | ▶ FILL |

---

## 5. Open items

| Item | Status |
| --- | --- |
| **Application time zone (SRS 2.5).** The app compares times using `TimeProvider.GetLocalNow()`. Azure App Service defaults to UTC. The optional `AppTimeZone` setting (for example `America/Puerto_Rico`) sets the zone, but the approved campus time zone has not been supplied. | `OPEN` — set `AppTimeZone` in App Service once the zone is approved, then record it here. |
| **Production migration verification.** Migrations are applied deliberately, not at startup (see README). | ▶ FILL: record how the production schema was verified (section 1). |
| **Manual quality checks** (NFR-COM-001, NFR-PER-001, accessibility, responsive layout). | `OPEN` — S12, S13. |

Do not record passwords, cookies, publishing profiles, or other secrets in this document.
