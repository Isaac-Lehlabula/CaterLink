# CaterLink Development Setup

## Prerequisites

| Tool | Version used in this repo | Notes |
|---|---|---|
| .NET SDK | 8.0 LTS (or later SDK with `net8.0` support) | `global.json` pins to 8.0.100 and rolls forward to the latest installed major if 8.x isn't present |
| Flutter | 3.24.x (stable channel) | Includes Dart 3.5+ |
| Docker Desktop + Compose | Recent | For local PostgreSQL |
| Git | Recent | |

Verify your environment:

```bash
dotnet --version
flutter --version
docker compose version
```

## Repository layout

```
CaterLink/
├── backend/            # ASP.NET Core Clean Architecture solution
│   ├── CaterLink.sln
│   ├── src/
│   │   ├── CaterLink.Domain
│   │   ├── CaterLink.Application
│   │   ├── CaterLink.Infrastructure
│   │   └── CaterLink.Api
│   └── tests/
│       ├── CaterLink.Domain.Tests
│       ├── CaterLink.Application.Tests
│       ├── CaterLink.Infrastructure.Tests
│       └── CaterLink.Api.IntegrationTests
├── mobile/              # Flutter application (feature-first)
├── docs/                # Architecture and setup documentation
├── docker-compose.yml   # Local PostgreSQL
├── .env.example         # Copy to .env for local secrets/config
└── .github/workflows/   # CI
```

## First-time setup

1. **Clone and configure environment variables**

   ```bash
   cp .env.example .env
   ```

   Adjust PostgreSQL credentials in `.env` if desired. `.env` is git-ignored and must never be
   committed.

2. **Start PostgreSQL**

   ```bash
   docker compose up -d
   ```

   This starts a `postgres:16-alpine` container on host port `5433` by default (configurable via
   `.env`'s `POSTGRES_PORT`; the non-standard default avoids colliding with any other local
   PostgreSQL instance already using `5432`) with a named volume for data persistence. Check
   status with `docker compose ps`.

3. **Restore and build the backend**

   ```bash
   cd backend
   dotnet restore
   dotnet build
   ```

4. **Run backend tests**

   ```bash
   dotnet test
   ```

5. **Run the API**

   ```bash
   cd src/CaterLink.Api
   dotnet run
   ```

   By default the API listens on the ports configured in `Properties/launchSettings.json` and
   opens Swagger UI at `/swagger`. Health checks are available at `/health/live` and
   `/health/ready` (the latter checks PostgreSQL connectivity).

   The API reads its PostgreSQL connection string from `ConnectionStrings:DefaultConnection` in
   `appsettings.json`/`appsettings.Development.json`, or the environment variable
   `ConnectionStrings__DefaultConnection`, matching the credentials in your `.env`.

6. **Install Flutter dependencies**

   ```bash
   cd mobile
   flutter pub get
   ```

7. **Run static analysis and tests for the mobile app**

   ```bash
   flutter analyze
   flutter test
   ```

8. **Run the mobile app**

   ```bash
   flutter run
   ```

## Code style and analysis

- **Backend**: `.editorconfig` at the repository root defines C# formatting and naming rules.
  `Directory.Build.props` under `backend/` enables nullable reference types, .NET analyzers, and
  code-style enforcement during build for every project in the solution. Run `dotnet format` to
  auto-fix style issues; CI runs `dotnet format --verify-no-changes` and fails the build if
  formatting drifts.
- **Backend package versions** are centrally managed in `backend/Directory.Packages.props`
  (NuGet Central Package Management) — individual `.csproj` files reference packages without
  version numbers.
- **Mobile**: `mobile/analysis_options.yaml` enables the `flutter_lints` rule
  set. Run `dart format .` and `flutter analyze` before committing.

## Continuous integration

`.github/workflows/build.yml` runs on every push and pull request to `main`:

- **Backend job**: restores, format-checks, builds, and tests the .NET solution against a
  PostgreSQL service container.
- **Mobile job**: fetches Flutter dependencies, checks formatting, runs `flutter analyze`, and
  runs `flutter test`.

## Troubleshooting

- **`dotnet build` can't find the SDK**: check `global.json` — it pins to .NET SDK 8.0.100 with
  `rollForward: latestMajor`, so any installed 8.x or later SDK will work.
- **Postgres health check never turns healthy**: confirm Docker Desktop's engine is running
  (`docker info`) before `docker compose up`.
- **EF Core design-time tools**: migrations will be added starting in Phase 2 once the Identity
  and first business entities exist. `Microsoft.EntityFrameworkCore.Design` is already referenced
  by `CaterLink.Api` so `dotnet ef` commands work once a `DbContext` has entities to migrate.
