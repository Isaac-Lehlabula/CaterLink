# CaterLink Architecture

CaterLink is a cross-platform application for a single catering company. It is **not** a
multi-tenant marketplace. This document describes the Phase 1 foundation architecture; later
phases add business modules on top of these building blocks without changing the overall shape.

## High-level system

```
┌──────────────────────┐        ┌──────────────────────┐
│   Flutter mobile app  │◄──────►│  ASP.NET Core Web API │
│  (clients, staff,     │  HTTPS │      (CaterLink.Api)  │
│   drivers, admins)    │  JSON  │                       │
└──────────────────────┘  +SignalR└──────────┬────────────┘
                                              │
                                   ┌──────────▼────────────┐
                                   │      PostgreSQL        │
                                   └────────────────────────┘
                                              │
                                   ┌──────────▼────────────┐
                                   │  Azure Blob Storage    │
                                   │ (images, documents)    │
                                   └────────────────────────┘
```

A single backend serves every user type (Client, Administrator, Staff, Driver). Authorization is
role- and permission-based rather than tenant-based, since there is only one catering company.

## Backend: Clean Architecture

The backend solution (`backend/CaterLink.sln`) is split into four projects with a strict
dependency direction — outer layers depend on inner layers, never the reverse:

```
CaterLink.Api  ──depends on──►  CaterLink.Infrastructure  ──depends on──►  CaterLink.Application  ──depends on──►  CaterLink.Domain
      │                                                                            ▲
      └────────────────────────────────depends on──────────────────────────────────┘
```

### CaterLink.Domain

- No dependencies on any other project or framework.
- Contains entities, value objects, domain enums, domain exceptions, and domain rules.
- `Common/BaseEntity` and `Common/BaseAuditableEntity` provide the standard identity and audit
  fields (`Id`, `CreatedAtUtc`, `CreatedBy`, `UpdatedAtUtc`, `UpdatedBy`, `IsDeleted`,
  `DeletedAtUtc`, `DeletedBy`) that every auditable entity in later phases will inherit.

### CaterLink.Application

- Depends only on `CaterLink.Domain`.
- Holds use cases (commands/queries), DTOs, interfaces implemented by Infrastructure,
  FluentValidation validators, and application-level exceptions.
- `Common/Models/Result` and `Result<T>` give use cases a consistent success/failure return type
  instead of throwing exceptions for expected business outcomes.
- `Common/Exceptions/ValidationException` and `NotFoundException` are mapped to HTTP responses by
  the API layer's global exception handler.
- Organized as vertical slices by feature as business modules are added (e.g.
  `Application/Quotations/Commands/CreateQuotation`), rather than by technical type
  (`Commands/`, `Queries/`, `Handlers/` folders spanning every feature).

### CaterLink.Infrastructure

- Implements interfaces defined in `CaterLink.Application`.
- Owns EF Core, the PostgreSQL provider (Npgsql), Identity (added in Phase 2), Azure Blob Storage,
  email/push notification senders, and SignalR infrastructure as those phases land.
- `Persistence/ApplicationDbContext` is intentionally empty in Phase 1 — no business entities or
  Identity tables exist yet. Entity configurations are added per-module in later phases.
- Repositories are added only where they provide meaningful domain abstraction, not as a blanket
  wrapper around every `DbSet<T>`.

### CaterLink.Api

- Composition root: dependency injection wiring, ASP.NET Core middleware pipeline, controllers.
- Cross-cutting concerns configured here:
  - **Serilog** structured logging (console + rolling file sinks), configured via
    `appsettings.json`, enriched with machine name, environment name, and a per-request
    `CorrelationId` (see `Middleware/CorrelationIdMiddleware`).
  - **Global exception handling** via the .NET 8 `IExceptionHandler` pipeline
    (`Middleware/GlobalExceptionHandler`), returning RFC 9457 `ProblemDetails` for every
    unhandled exception, with FluentValidation failures mapped to 400 responses.
  - **API versioning** via `Asp.Versioning.Mvc`, URL-segment based (`/api/v1/...`), with a
    fallback header reader (`X-Api-Version`).
  - **Swagger/OpenAPI** via Swashbuckle, one document per API version
    (`Configuration/ConfigureSwaggerOptions`).
  - **Health checks**: `/health/live` (process liveness, no dependency checks) and
    `/health/ready` (readiness, includes a PostgreSQL connectivity check and a DbContext check).

Never expose EF Core entities directly through API endpoints — controllers accept and return DTOs
defined in the Application layer, mapped explicitly or with AutoMapper where it adds clear value.

## Data conventions

- `Guid` primary keys by default.
- All persisted timestamps are UTC, stored as `DateTimeOffset`.
- `decimal` for all monetary values; ISO currency codes where currency is stored.
- Soft deletion (`IsDeleted`, `DeletedAtUtc`, `DeletedBy`) is applied only where recoverability and
  auditability matter — not as a blanket default for every table.
- Stable workflow states (quotation status, booking status, delivery status, etc.) are modeled as
  strongly typed enums. Business data that the company must be able to edit at runtime — package
  names, menu categories, service areas — is modeled as database-driven reference data, not enums.

## Mobile: feature-first Flutter architecture

The Flutter app (`mobile/`) uses feature-first organization:

```
lib/
  app/          # App entry point, top-level widget, root providers
  core/         # Cross-cutting: config, networking, routing, storage, theme, errors
  shared/       # Reusable models and widgets shared across features
  features/     # One folder per feature (authentication, bookings, tracking, ...)
    <feature>/
      data/         # API clients, DTOs, repositories
      domain/       # Feature-specific models and business rules
      presentation/ # Screens, widgets, Riverpod providers
```

State management is Riverpod, navigation is GoRouter, and networking goes through a shared Dio
client configured in `core/networking`. Freezed and json_serializable generate immutable models
and JSON (de)serialization where that reduces boilerplate meaningfully.

## What Phase 1 deliberately excludes

Per the roadmap, this foundation phase does not implement authentication, business entities,
quotation/booking/driver logic, delivery tracking, or gallery features. Those land in Phases 2–8.
Building them now would mean guessing at requirements that later phases define explicitly.
