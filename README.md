# Catalog Service

Catalog microservice of **MigApp**, a multi-vendor e-commerce marketplace built on a microservices architecture.
It owns the product catalog and the product moderation workflow: vendors create and edit products, moderators approve or block them, and the rest of the platform consumes the resulting state through integration events.

> Built with .NET, DDD, CQRS, MassTransit (transactional outbox), EF Core, gRPC and Hangfire.

---

## Goals

- **Single source of truth for products.** Name, slug, descriptions, SEO metadata, attributes, tags, markets and lifecycle status live here and nowhere else.
- **Rich domain model.** Business rules live in the aggregate and in specifications, not in handlers or controllers.
- **Reliable cross-service consistency.** State changes and the messages that announce them are saved atomically; consumers tolerate duplicates and out-of-order delivery.
- **Autonomy.** The service never makes synchronous calls to other services on the write path. Data it needs from Vendor, Brand and Category services is kept locally as versioned snapshots.
- **Observable by default.** Every command, query and consumer is traced and measured.

## Responsibilities

| Area | What the service does |
|---|---|
| Products | Create, update info, attributes, tags, markets, soft delete |
| Variants | Keeps variable attributes in sync with product variants |
| Moderation | Submit for publish, approve, reject, withdraw, unpublish, block, unblock |
| Availability | Suspends and restores products when a vendor, brand or category becomes unavailable, or vendor markets are restricted |
| Lifecycle | Archive and restore, scheduled cleanup of deleted data |
| Integration | Publishes product events and consumes Vendor, Brand, Category, Characteristic, Variant and Price events |

---

## Product lifecycle

The `Product` aggregate is an explicit state machine. Every transition is guarded by a specification and raises a domain event.

```mermaid
stateDiagram-v2
    [*] --> Draft
    Draft --> PendingApproval: SubmitForPublish
    PendingApproval --> Published: ApprovePublish
    PendingApproval --> Rejected: RejectPublish
    PendingApproval --> Draft: WithdrawPublishSubmission
    Rejected --> PendingApproval: SubmitForPublish
    Published --> Draft: Unpublish
    Published --> Suspended: Suspend(reason)
    Suspended --> Draft: TryRestore (last reason removed)
    Published --> Blocked: Block
    Blocked --> Published: Unblock
    Archived --> Draft: Restore
```

`Archive` and `Delete` are available from the states allowed by their specifications. Deletion is soft (`DeletedAt`) and hidden by a global query filter.

**Suspension is multi-reason.** A product can be suspended for several independent reasons at once (for example a restricted vendor market and an unavailable brand). It returns to `Draft` only when the last reason is removed.

**Derived flags** (`CanEditContent`, `CanEditOperationalData`, `IsVisiblePublicly`, `IsActive`) are computed from the status and carried inside domain events, so other services never have to re-implement the rules.

---

## Architecture

```
┌──────────────────────────────────────────────────────────┐
│  API (gRPC)                                              │
│  maps Result / Error → gRPC status + metadata            │
├──────────────────────────────────────────────────────────┤
│  Application                                             │
│  commands · queries · integration commands               │
│  pipeline: Tracing → Validation → handler                │
├──────────────────────────────────────────────────────────┤
│  Domain                                                  │
│  Product aggregate · value objects · specifications      │
│  domain events · errors · snapshots                      │
├──────────────────────────────────────────────────────────┤
│  Infrastructure                                          │
│  EF Core · MassTransit consumers & outbox · Hangfire     │
│  domain event dispatcher · telemetry                     │
└──────────────────────────────────────────────────────────┘
```

Dependencies point inwards: the domain depends only on the shared primitives and has no knowledge of EF Core, MediatR or MassTransit.

---

## Patterns and design decisions

### Domain-driven design
- **Aggregate root** `Product` with private setters, encapsulated collections (`Attributes`, `Tags`, `Markets`) and all mutations exposed as intention-revealing methods.
- **Value objects** for every constrained field (`ProductName`, `Slug`, `Description`, `SeoMetadata`, `Tag`, `Market`, ...). Invalid values cannot be constructed, `Create` returns a `Result`.
- **Specification pattern.** Context-based specifications (`ProductSubmitForPublishSpecification`, ...) hold cross-entity rules; the aggregate receives a plain context object and stays free of repositories.
- **Domain events** are raised by the aggregate and dispatched in two phases: *pre-commit* (inside the transaction, used for outbox writes) and *post-commit*.
- **Idempotent operations.** Commands that would not change state return success without raising events or bumping the version.

### CQRS
- Commands and queries are separate MediatR requests with dedicated marker interfaces (`ICommand`, `IQuery`, `IIntegrationCommand`).
- The write model uses its own schema (`CatalogWrite`).
- A pipeline behaviour chain provides tracing, metrics and validation without touching handlers.

### Explicit error handling (Result pattern)
Expected failures are values, not exceptions.

- `Result` / `Result<T>` with implicit conversion from `Error`, so domain code reads as `return ProductErrors.StaleSubmission();`.
- Errors are typed (`NotFound`, `InvalidArgument`, `FailedPrecondition`, `AlreadyExists`, `PermissionDenied`, `Aborted`, ...) and map one-to-one to gRPC status codes.
- Machine-readable codes (`Slug.TooLong`) plus structured parameters let clients localize messages.
- Validation errors from FluentValidation and from domain builders share one format:

```json
[
  { "field": "name", "code": "ProductName.TooLong", "metadata": { "max": 100 } },
  { "field": "tags[2]", "code": "Tag.TooLong", "metadata": { "max": 50 } }
]
```

### Messaging and consistency
- **Transactional outbox** (MassTransit + EF Core). Entity changes and outgoing messages are committed atomically; messages are delivered only after commit.
- **Local snapshots** of Vendor, Brand, Category, Characteristic, ProductVariant and ProductVariantPrice data replace synchronous cross-service calls.
- **Version guard.** Every snapshot stores the version of the last applied event; stale and duplicate events are ignored, which makes consumers idempotent and tolerant of reordering.
- **Upsert instead of create/update.** Events that arrive before their `Created` counterpart still produce a correct snapshot.
- **Tombstones.** Deleted snapshots are kept (with a version) for a retention period so that late events cannot resurrect them, then purged by a background job.
- **Stale submission protection.** Moderation decisions carry a `SubmissionId`; a decision for an outdated submission is ignored.

### Concurrency
- **Optimistic concurrency** through the aggregate `Version`, configured as an EF Core concurrency token.
- The version is incremented in the aggregate on every state change and published inside each domain event, so downstream consumers can order and deduplicate.
- Unique constraints (such as the slug) are enforced in the database; violations are translated into domain errors.

### Persistence (EF Core)
- Value objects mapped with converters; primitive collections (`Tags`, `Markets`, `SuspensionReasons`) stored as JSON columns.
- Owned types for SEO metadata, product attributes and variable values.
- Soft delete with a global query filter and filtered unique index on the slug.

### Observability
- OpenTelemetry **traces and metrics** for every request through a single pipeline behaviour.
- Spans are classified as `command`, `query` or `integration`; business failures are tagged with the error code, while infrastructure failures (`Internal`, `Unavailable`, `Timeout`) mark the span as failed.
- Business metrics (for example `product created`, `snapshot outdated`) exported next to handler duration and error counters.

### Background jobs (Hangfire)
- Recurring cleanup of soft-deleted products and of expired snapshot tombstones, executed in batches with throttling.
- Jobs that react to domain changes (for example suspending products of an unavailable brand) are triggered after the originating transaction commits, via outbox messages, and are written to be idempotent.

---

## Tech stack

| Concern | Technology |
|---|---|
| Runtime | .NET, C# |
| API | gRPC |
| CQRS | MediatR |
| Validation | FluentValidation |
| Persistence | EF Core, SQL Server |
| Messaging | MassTransit with EF Core transactional outbox |
| Background jobs | Hangfire |
| Observability | OpenTelemetry (traces, metrics) |

---

## Integration events

**Published:** product created, info updated, attributes replaced, variant added or removed, tags replaced, markets changed, submitted for publish, published, rejected, submission withdrawn, unpublished, blocked, unblocked, suspended, unsuspended, archived, restored, deleted.

**Consumed:** brand, vendor, category, characteristic, product variant and variant price events (kept as local snapshots), and moderation decisions on product publication.

Every published event carries the aggregate `Version` and the derived visibility and editing flags.

---

## Project structure

```
CatalogService/
├── CatalogService.Domain          Aggregate, value objects, specifications, events, errors, snapshots
├── CatalogService.Application     Commands, queries, integration commands, interfaces
├── CatalogService.Infrastructure  EF Core, consumers, outbox, jobs, telemetry
└── CatalogService.Api             gRPC services, composition root
```

<!-- TODO: adjust names to the actual solution layout -->

## Getting started

<!-- TODO: fill in prerequisites (.NET SDK, SQL Server, message broker), configuration keys, migration and run commands -->

```bash
dotnet restore
dotnet ef database update --project CatalogService.Infrastructure --startup-project CatalogService.Api
dotnet run --project CatalogService.Api
```

## Testing

<!-- TODO: describe unit tests for the aggregate and specifications, and integration tests for handlers and consumers -->

## Contributing

Please read the [Code of Conduct](CODE_OF_CONDUCT.md) before participating.

---

## Related services

Part of the **MigApp** platform. <!-- TODO: link to the platform repository and sibling services (Order, Inventory, Cart, ...) -->

## Contributing

Read [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md) before opening a pull request.
