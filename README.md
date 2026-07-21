# CaterLink

CaterLink is a cross-platform application for a single catering company — not a multi-tenant
marketplace. It lets clients browse menus and packages, request and accept quotations, manage
bookings, and track deliveries in real time, while the catering company manages clients, staff,
drivers, menus, bookings, and operations from the same platform.

This repository is being built incrementally, phase by phase, per the project roadmap. This
README reflects **Phase 1: Foundation** — the repository structure, backend Clean Architecture
solution, Flutter app skeleton, local infrastructure, and tooling that every later phase builds on.
No business logic (authentication, quotations, bookings, drivers, tracking, galleries) is
implemented yet.

## Tech stack

- **Backend**: ASP.NET Core Web API on .NET 8 LTS, C# 12, Clean Architecture, EF Core +
  PostgreSQL, Serilog, Swagger/OpenAPI, xUnit.
- **Mobile**: Flutter, Dart, Riverpod, GoRouter, Dio, Material 3.
- **Infrastructure**: Docker Compose (PostgreSQL locally), GitHub Actions CI, Azure hosting for
  production.

## Repository layout

```
CaterLink/
├── backend/            # ASP.NET Core Clean Architecture solution (CaterLink.sln)
├── mobile/              # Flutter application (feature-first architecture)
├── docs/                # Architecture and development setup documentation
├── docker-compose.yml   # Local PostgreSQL
├── .env.example         # Copy to .env for local configuration
└── .github/workflows/   # CI pipelines
```

## Getting started

```bash
cp .env.example .env
docker compose up -d

cd backend
dotnet restore
dotnet build
dotnet test
cd src/CaterLink.Api
dotnet run

cd ../../../mobile
flutter pub get
flutter analyze
flutter test
flutter run
```

See [docs/development-setup.md](docs/development-setup.md) for full setup instructions,
troubleshooting, and CI details, and [docs/architecture.md](docs/architecture.md) for the
architectural decisions behind the backend and mobile app.

## Roadmap

1. **Foundation** *(this phase)* — repository structure, Clean Architecture solution, Flutter
   skeleton, Docker Compose, CI, logging, error handling, health checks.
2. **Identity** — users, roles, permissions, JWT + refresh tokens, email verification, password
   reset.
3. **Core content** — company profile, catering packages, menus, portfolio gallery.
4. **Quotations** — requests, processing, revisions, acceptance, booking conversion.
5. **Bookings** — calendar, availability, conflict prevention, status timeline.
6. **Drivers** — profiles, availability, assignment, delivery workflow.
7. **Tracking** — SignalR live location, client map, delivery status.
8. **Event galleries** — photo upload, private client galleries, downloads.
9. **Administration** — dashboard, client/staff management, reports, audit log.
10. **Production hardening** — security review, performance, rate limiting, CI/CD, deployment.

## Contributing

Follow the code style enforced by `.editorconfig` and `analysis_options.yaml`. Run
`dotnet format` and `dart format` before committing; CI enforces both. Keep changes scoped to the
phase currently under development.
