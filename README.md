# Campus Events Management System (CEMS)

CEMS is a server-rendered ASP.NET Core MVC/Razor application using ASP.NET Core Identity, EF Core, SQL Server, project-owned CSS, and an xUnit test project.

## Repository layout

- `CampusEvents.slnx` — solution
- `src/CampusEvents/` — MVC application, Identity, EF Core models and migrations
- `tests/CampusEvents.Tests/` — SQL Server relational and authenticated HTTP tests
- `docs/Project1-Traceability.md` — requirements, lesson status, and acceptance evidence
- `artifacts/CampusEvents-Release/` — generated Release output (not source-controlled)

## Prerequisites and Development configuration

- .NET 10 SDK (`TargetFramework` is `net10.0`)
- SQL Server; on Windows, SQL Server Express LocalDB is the default test fixture provider
- EF Core tools matching the project package version (the checked-in tool manifest requests `dotnet-ef` 10.0.13)

Check the installed versions before changing packages or migrations:

```cmd
dotnet --info
dotnet ef --version
```

Restore the local tool and configure an isolated Development database using User Secrets (never put credentials in tracked files):

```cmd
dotnet tool restore
dotnet user-secrets init --project src\CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True;TrustServerCertificate=True" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@example.test" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" "<development-only-password>" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@example.test" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" "<development-only-password>" --project src\CampusEvents
```

Replace the example emails/password placeholders with local-only values that satisfy the configured Identity password policy. Do not commit the values. The app's development seed setup reads these configuration keys; do not reuse classroom seed credentials in production.

## Database and application

From the solution root, inspect and apply migrations to the intended Development database:

```cmd
dotnet ef migrations list --project src\CampusEvents --startup-project src\CampusEvents -- --environment Development
dotnet ef database update --project src\CampusEvents --startup-project src\CampusEvents -- --environment Development
dotnet build .\CampusEvents.slnx
dotnet run --project src\CampusEvents
```

Stop the application with Ctrl+C. Do not use `EnsureCreated`, drop/recreate, or apply migrations to a production database without instructor approval, database identity confirmation, and the required backup/recovery procedure.

## Category migration preflight (before applying the Lesson 8 migration)

The Category migration adds a case-insensitive unique index and limits names to 100 characters. Before applying it to an existing database, inspect duplicate names after trimming and names that exceed the new limit:

```sql
SELECT LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS AS CandidateName, COUNT(*) AS MatchingRows
FROM dbo.Categories
GROUP BY LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS
HAVING COUNT(*) > 1;

SELECT Id, [Name], DATALENGTH([Name]) / 2 AS NameCodeUnits
FROM dbo.Categories
WHERE DATALENGTH([Name]) / 2 > 100;
```

If either query returns rows, reconcile the affected Category/Event relationships deliberately and rerun both queries before applying the migration. Do not drop referenced Categories or discard Event associations to make the migration pass.

## Automated tests

```cmd
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj
```

The relational fixture creates a GUID-named disposable SQL Server database from migrations. By default it uses `(localdb)\MSSQLLocalDB`. To use another authorized SQL Server, set `CEMS_TEST_SQLSERVER` to a connection string whose initial catalog is `master`; the fixture rejects other database targets. Do not point tests at the Development or production application database.

## Roles, error handling, and quality checks

Participant access follows account registration. Organizer and Administrator privileges are managed through protected workflows. Protected state-changing requests use POST and anti-forgery validation; server-side role and resource checks remain authoritative. Organizer participant oversight requires Organizer membership; foreign-owner viewing is allowed only for a dual-role Organizer/Administrator. Administrator-only accounts do not receive access to participant names/emails. The shared Error page handles unexpected non-Development failures without exposing exception details.

Use `docs/Project1-Traceability.md` to track security, accessibility, usability, compatibility, reliability, concurrency, and performance checks. Record observed browser versions, viewport widths, test counts, dataset sizes, timing method, dates, and outcomes; do not mark checks verified until executed.

## Release and deployment

Create a portable Release publish folder from the solution root:

```cmd
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release -o .\artifacts\CampusEvents-Release
```

The hosting provider, deployment target, production SQL Server, approved time-zone/DST policy, protected configuration mechanism, and migration/backup authorization must be supplied by the instructor/institution. They are intentionally not invented here. Before deployment, confirm the target database identity, schema history, migration plan, backup/recovery expectations, and app/schema compatibility. Supply `ConnectionStrings__DefaultConnection` and `ASPNETCORE_ENVIRONMENT=Production` through the approved host's protected configuration. Apply schema changes only through the instructor-approved migration procedure, then perform and record a live smoke test for Visitor, Participant, Organizer, and Administrator workflows.

CI workflow verification.
