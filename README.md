# Busverhuur adminpanel

<!-- TODO: project description goes here -->

## Solution structure

The solution is split into three projects, each with one responsibility:

```
Busverhuur.slnx
├── Busverhuur/            Web UI (ASP.NET Core Razor Pages)
├── Busverhuur.Core/       Domain models, database access and business rules
└── Busverhuur.Tests/      Unit tests (xUnit)
```

| Project | Contains | Depends on |
| --- | --- | --- |
| **Busverhuur** | Razor Pages (`Pages/`), layout, CSS/JS (`wwwroot/`), `Program.cs`, configuration | Busverhuur.Core |
| **Busverhuur.Core** | Entities (`Models/`), `BusverhuurContext` and migrations (`Data/`), services with business rules (`Services/`) | Entity Framework Core (SQLite) |
| **Busverhuur.Tests** | Unit tests for Core, run against an in-memory SQLite database | Busverhuur.Core |

Dependencies point one way: the web project uses Core, Core never uses the web
project. Core does not reference ASP.NET at all, so its logic can be tested
without starting a website.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Getting started

Restore the local tools (installs `dotnet-ef` for this repository):

```bash
dotnet tool restore
```

Create the SQLite database (`Busverhuur/busverhuur.db`):

```bash
dotnet ef database update --project Busverhuur.Core --startup-project Busverhuur
```

Start the website:

```bash
dotnet run --project Busverhuur
```

Run the tests:

```bash
dotnet test
```

## Database migrations

Migrations live in `Busverhuur.Core/Data/Migrations`. After changing a model, add a migration:

```bash
dotnet ef migrations add <MigrationName> --project Busverhuur.Core --startup-project Busverhuur --output-dir Data/Migrations
```

## Backlog

The product backlog with user stories is in [BACKLOG.md](BACKLOG.md).
