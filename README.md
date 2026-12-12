# Campus Events Management System (CEMS)

CEMS is a server-rendered ASP.NET Core MVC/Razor application for managing campus events, registrations, categories, and user roles. It uses ASP.NET Core Identity, Entity Framework Core (EF Core), SQL Server, project-owned CSS, and an automated xUnit test suite.

## Live Application

The application is deployed to Microsoft Azure App Service.

- **Hosting provider:** Microsoft Azure
- **App Service:** `campusevents-web`
- **Region:** Spain Central
- **Production database:** Azure SQL Database (`CampusEventsDb`)

**Live application:**

https://campusevents-web-asfyc6f6hbhmdgfq.spaincentral-01.azurewebsites.net/

## Repository Layout

- `CampusEvents.slnx` — solution file.
- `src/CampusEvents/` — MVC application, Identity configuration, EF Core models, and migrations.
- `tests/CampusEvents.Tests/` — SQL Server relational and authenticated HTTP tests.
- `docs/Project1-Traceability.md` — requirements, lesson status, implementation references, and acceptance evidence.
- `artifacts/CampusEvents-Release/` — generated Release output (not source-controlled).
- `.github/workflows/ci.yml` — Continuous Integration workflow.
- `.github/workflows/cd.yml` — Continuous Deployment workflow.

## Prerequisites

- .NET 10 SDK (`TargetFramework` is `net10.0`).
- SQL Server.
- On Windows, SQL Server Express LocalDB is the default test fixture provider.
- EF Core tools matching the project package version. The checked-in tool manifest requests `dotnet-ef` 10.0.13.
- Git and a code editor such as Visual Studio.

Check installed versions before changing packages or migrations:

```cmd
dotnet --info
dotnet ef --version
```

## Development Configuration

Restore the local tool and configure an isolated Development database using User Secrets. Never put credentials in tracked files.

```cmd
dotnet tool restore
dotnet user-secrets init --project src\CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True;TrustServerCertificate=True" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Email" "organizer@example.test" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Organizer:Password" "<development-only-password>" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Email" "admin@example.test" --project src\CampusEvents
dotnet user-secrets set "SeedAccounts:Administrator:Password" "<development-only-password>" --project src\CampusEvents
```

Replace the example emails and password placeholders with local-only values that satisfy the configured Identity password policy.

Do not commit these values. The application's development seed setup reads these configuration keys. Do not reuse classroom seed credentials in production.

## Database and Application

From the solution root, inspect and apply migrations to the intended Development database:

```cmd
dotnet ef migrations list --project src\CampusEvents --startup-project src\CampusEvents -- --environment Development
dotnet ef database update --project src\CampusEvents --startup-project src\CampusEvents -- --environment Development
```

Build the solution:

```cmd
dotnet build .\CampusEvents.slnx
```

Run the application:

```cmd
dotnet run --project src/CampusEvents
```

Stop the application with `Ctrl+C`.

Do not use `EnsureCreated`, drop and recreate databases, or apply migrations to a production database without instructor approval, database identity confirmation, and the required backup and recovery procedure.

## Category Migration Preflight

Before applying the Lesson 8 Category migration to an existing database, inspect duplicate names after trimming and names that exceed the new 100-character limit.

```sql
SELECT LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS AS CandidateName, COUNT(*) AS MatchingRows
FROM dbo.Categories
GROUP BY LTRIM(RTRIM([Name])) COLLATE SQL_Latin1_General_CP1_CI_AS
HAVING COUNT(*) > 1;

SELECT Id, [Name], DATALENGTH([Name]) / 2 AS NameCodeUnits
FROM dbo.Categories
WHERE DATALENGTH([Name]) / 2 > 100;
```

If either query returns rows, reconcile the affected Category/Event relationships deliberately and rerun both queries before applying the migration.

Do not drop referenced Categories or discard Event associations to make the migration pass.

## Automated Tests

Run the automated test suite from the solution root:

```cmd
dotnet test .\tests\CampusEvents.Tests\CampusEvents.Tests.csproj
```

The relational fixture creates a GUID-named disposable SQL Server database from migrations. By default, it uses `(localdb)\MSSQLLocalDB`.

To use another authorized SQL Server, set `CEMS_TEST_SQLSERVER` to a connection string whose initial catalog is `master`. The fixture rejects other database targets.

Do not point automated tests at the Development or production application database.

### Continuous Integration Test Results

The GitHub Actions CI workflow has successfully completed on a Windows GitHub-hosted runner.

- **Result:** Successful.
- **Automated tests:** 41 passed.
- **Runner:** `windows-latest`.
- **Reason for Windows runner:** The SQL Server test fixture uses LocalDB, which is not supported on Linux runners.

The CI result demonstrates that the automated test suite passed in that workflow execution. It does not replace manual browser, accessibility, or complete acceptance testing.

## Roles, Error Handling, and Quality Checks

- Participant access follows account registration.
- Organizer and Administrator privileges are managed through protected workflows.
- Protected state-changing requests use POST and anti-forgery validation.
- Server-side role and resource checks remain authoritative.
- Organizer participant oversight requires Organizer membership.
- Foreign-owner viewing is allowed only for a dual-role Organizer/Administrator.
- Administrator-only accounts do not receive access to participant names or email addresses.
- The shared Error page handles unexpected non-Development failures without exposing exception details.

Use `docs/Project1-Traceability.md` to track security, accessibility, usability, compatibility, reliability, concurrency, and performance checks.

Record observed browser versions, viewport widths, test counts, dataset sizes, timing methods, dates, and outcomes. Do not mark checks verified until they have actually been executed.

## Release and Deployment

Create a portable Release publish folder from the solution root:

```cmd
dotnet publish .\src\CampusEvents\CampusEvents.csproj -c Release -o .\artifacts\CampusEvents-Release
```

### Azure App Service Configuration

The production application is hosted on Azure App Service.

The production connection string and other sensitive configuration values are stored in Azure App Service configuration settings.

The following configuration must be supplied through protected hosting settings:

- `ConnectionStrings__DefaultConnection`
- `ASPNETCORE_ENVIRONMENT=Production`
- Required production seed-account configuration, where applicable.

Never commit production connection strings, passwords, or publishing credentials to the repository.

### Production Database, Roles, and Time Zone

Migrations are **not** applied automatically in Production. With instructor approval and a backup, apply them deliberately, for example by generating a script and running it against Azure SQL:

```cmd
dotnet ef migrations script --idempotent --project src\CampusEvents --startup-project src\CampusEvents -o migrate.sql
```

Record the date, database identity, and observed result in `docs/Project1-Traceability.md`.

The `Organizer` and `Administrator` roles and the classroom accounts are created by the Identity seed. It runs in Development, or in Production only when this App Service setting is present:

- `Seeding__IdentityOnStartup=true` (set it, restart once, then remove it)
- `SeedAccounts__Administrator__Email`, `SeedAccounts__Administrator__Password`, `SeedAccounts__Organizer__Email`, `SeedAccounts__Organizer__Password`

Event Categories are created in the Administrator UI.

The application time zone follows the host unless `AppTimeZone` is set (for example `AppTimeZone=America/Puerto_Rico`). Azure App Service defaults to UTC, so set this to the zone approved for the course. Until the instructor approves a zone, the time-zone gate in the traceability document stays open.

### Continuous Integration (CI)

GitHub Actions automates the build and test process.

**Workflow file:** `.github/workflows/ci.yml`

The CI workflow:

1. Checks out the repository.
2. Sets up the .NET 10 SDK.
3. Restores project dependencies.
4. Builds the application and test project in Release configuration.
5. Runs the automated xUnit tests.

The workflow runs on a Windows GitHub-hosted runner because the SQL Server test fixture uses LocalDB.

### Continuous Deployment (CD)

GitHub Actions also automates publishing and deployment to Azure App Service.

**Workflow file:** `.github/workflows/cd.yml`

The CD workflow:

1. Checks out the repository.
2. Sets up the .NET 10 SDK.
3. Restores application dependencies.
4. Publishes the ASP.NET Core application in Release configuration.
5. Deploys the published application to the `campusevents-web` Azure App Service.

Azure publishing credentials are stored as the GitHub repository secret:

`AZURE_WEBAPP_PUBLISH_PROFILE`

The deployment workflow targets the `lesson-070809` branch and can also be started manually through GitHub Actions.

### CI/CD Verification

The GitHub Actions workflows have been successfully executed.

- **CI:** Successful. All 41 automated tests passed on a Windows GitHub-hosted runner.
- **CD:** Successful. The Release application was deployed to Azure App Service.
- **Hosting:** Azure App Service `campusevents-web`, Spain Central.
- **Live application:** https://campusevents-web-asfyc6f6hbhmdgfq.spaincentral-01.azurewebsites.net/

Successful CI and CD workflow executions can be reviewed under the repository's **Actions** tab.

After deployment, perform a live smoke test covering Visitor, Participant, Organizer, and Administrator workflows. Record the results in `docs/Project1-Traceability.md`.

## Documentation and Evidence

The consolidated traceability document is:

`docs/Project1-Traceability.md`

It contains the requirements and implementation mapping for Lessons 1–9, verification status, CI/CD and deployment evidence, and outstanding acceptance checks.

Keep verification records accurate. A successful CI run or Azure deployment does not automatically mean every requirement has been independently verified.

Do not store passwords, publishing profiles, access tokens, or other secrets in the README or traceability document.
