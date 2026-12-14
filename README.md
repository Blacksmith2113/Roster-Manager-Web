# Roster Manager Web

An ASP.NET Core Razor Pages web app for managing a catalog of tabletop army units. Create, view, edit and delete units with a name, point cost, category, rules and picture, all stored in a local SQLite database.

It is the web version of my desktop app [Roster Manager](https://github.com/Blacksmith2113/Roster-Manager) (WPF).

## Features
- Full CRUD on units (add, view, edit, delete with a confirmation dialog)
- Units grouped by category (Character, Battleline, Dedicated Transport, ...) and sorted by name
- Picture upload with a live preview; the picture can be replaced or removed
- Server-side and client-side form validation (required fields, point range, image type and size limit)
- Database created automatically on first run

## Tech Stack
C# · .NET 10 · ASP.NET Core Razor Pages · Entity Framework Core · SQLite · Bootstrap 5

## Architecture
- `Model/Unit`: domain model with validation attributes
- `Model/AppDbContext`: EF Core context, registered in dependency injection with a per-request (scoped) lifetime
- `Repositories/IUnitRepository` / `UnitRepository`: data access layer behind an interface, injected into the pages
- `Model/UnitCategories`: one list of categories, used by the forms and by the sorting on the unit list
- `Helpers/ImageHelper`: validation of uploaded pictures and conversion to a data URL for display
- `Pages/`: Razor Pages (`UnitList`, `Create`, `Edit`, `View`); a missing unit returns 404

```
Pages (UI)  ->  IUnitRepository  ->  UnitRepository  ->  AppDbContext (EF Core)  ->  SQLite
```

## Getting Started
```bash
git clone https://github.com/Blacksmith2113/Roster-Manager-Web.git
cd Roster-Manager-Web
dotnet run
```
Then open http://localhost:5126 and go to **View Units**.

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download). The database file `dbUnits.db` is created in the project folder on first run; the connection string is in `appsettings.json`.

## Possible improvements
- Unit tests for the repository and page models
- EF Core migrations instead of `EnsureCreated`
- Search and filtering on the unit list
- Building whole army rosters from units, with a point total
