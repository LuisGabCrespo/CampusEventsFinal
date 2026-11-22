# Campus Events Management System (CEMS)

Course Project #1 — server-rendered ASP.NET Core MVC application.

## Prerequisites

- .NET 10.x SDK
- SQL Server (Windows: SQL Server Express LocalDB; other platforms: an instructor-provided SQL Server endpoint)

## Database setup (Development)

Run from the solution folder. Keep the connection string in User Secrets, not in tracked files:

```cmd
dotnet tool restore
dotnet user-secrets init --project src\CampusEvents
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\MSSQLLocalDB;Database=CampusEventsDb;Trusted_Connection=True" --project src\CampusEvents
dotnet ef database update --project src\CampusEvents --startup-project src\CampusEvents -- --environment Development
```

In Development the application seeds sample Events on startup.

## Run from the solution folder

```cmd
dotnet build
dotnet test
dotnet run --project src\CampusEvents
```

Tests use a disposable, GUID-named database on `(localdb)\MSSQLLocalDB` by default. To target another authorized
SQL Server, set `CEMS_TEST_SQLSERVER` to a `Database=master` connection string.

If you want to use HTTPS run:

```cmd
dotnet dev-certs https --trust
```

once, from then on only this:

```cmd
dotnet run --project src\CampusEvents --launch-profile https
```

## Current scope

Home, Privacy, and Events pages through MVC with shared navigation and project-owned CSS. `/Events` lists Published
upcoming Events from SQL Server in chronological order; `/Events/Details/{id}` shows a Published Event or a controlled 404.
Requirement status is tracked in `docs/traceability.md`.
