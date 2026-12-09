# Contributing to Catalog Service

Thanks for your interest in contributing. This guide explains how to set up the project, the conventions the codebase follows, and how to submit changes.

By participating you agree to follow the [Code of Conduct](CODE_OF_CONDUCT.md).

## Getting started

1. Fork the repository and clone your fork.
2. Install the prerequisites: .NET SDK, SQL Server and the message broker used by MassTransit. <!-- TODO: exact versions and broker -->
3. Restore, build and apply migrations:

```bash
dotnet restore
dotnet build
dotnet ef database update --project CatalogService.Infrastructure --startup-project CatalogService.Api
```

4. Run the tests:

```bash
dotnet test
```

<!-- TODO: adjust project names and commands to the real solution layout -->

## Workflow

- Open an issue before starting a large change so the approach can be discussed.
- Create a branch from `main`: `feature/<short-name>`, `fix/<short-name>` or `docs/<short-name>`.
- Keep pull requests focused: one logical change per PR.
- Make sure the build and all tests pass before requesting a review.
- Describe **what** changed and **why** in the PR description, and link the related issue.

### Commit messages

Use short, imperative messages, ideally following [Conventional Commits](https://www.conventionalcommits.org):

```
feat: add suspension reason for restricted vendor markets
fix: ignore stale submission in approve publish
docs: describe snapshot tombstones
```

## Architecture rules

The service follows DDD and CQRS. Please keep these boundaries intact.

| Layer | Rules |
|---|---|
| Domain | No references to EF Core, MediatR, MassTransit or Hangfire. All business rules live in the aggregate, value objects and specifications. |
| Application | Commands, queries and handlers. Depends on the domain and on interfaces, never on infrastructure implementations. |
| Infrastructure | EF Core, consumers, outbox, jobs, telemetry. |
| API | Thin gRPC services that only translate `Result` to gRPC responses. |

## Coding conventions

### Domain model

- Aggregates expose behavior through methods; properties have private setters.
- Every state change must update `UpdatedAt`, increment `Version` and raise a domain event that carries the new version.
- Operations that would not change state return success without raising an event or bumping the version.
- Constrained values are value objects with a `Create` method returning a `Result`. Prefer `sealed record` for simple single-value objects.
- Cross-entity rules belong in specifications that take a context object, not in handlers.
- Add a test for every new aggregate method that checks the version increment and the raised event.

### Error handling

- Expected failures are returned as `Result` / `Result<T>`; do not throw exceptions for business rules.
- Pick the error type by meaning:

| Type | Use when |
|---|---|
| `InvalidArgument` | The request is wrong regardless of system state |
| `FailedPrecondition` | The request is valid, but the current state does not allow it |
| `NotFound` / `AlreadyExists` | The resource is missing or conflicts with an existing one |
| `PermissionDenied` | The caller is authenticated but not allowed |
| `Aborted` | Concurrency conflict; the caller may retry |
| `Internal` / `Unavailable` | Server-side failure |

- Error codes follow `Entity.Reason` (`Slug.TooLong`) and are declared as constants next to the error factory.
- Numeric parameters go into error metadata using the shared keys (`max`, `min`, `limit`, `current`) from `ErrorMetadataKeys`, never ad-hoc names.
- Add new `ErrorType` values only at the end of the enum.

### Validation

- Use FluentValidation for request shape, with explicit error codes (`.WithErrorCode(...)`).
- Domain value objects validate themselves; request builders collect all failures with `ValidationCollector` so clients receive every problem at once.

### Messaging

- Handlers that change state and announce it must publish through the outbox **before** `SaveChanges`, so both are committed atomically.
- Do not enqueue Hangfire jobs from inside a state-changing handler. Publish an outbox message and let a consumer do the work after commit.
- Consumers and jobs must be idempotent: assume at-least-once delivery and possible reordering.
- Snapshots of other services' data are updated with a version guard; late events for deleted snapshots must be ignored.
- Integration commands (triggered by events) return nothing: returning normally acknowledges the message, throwing triggers a retry.

### Persistence

- Schema changes require an EF Core migration. Name it descriptively and review the generated SQL.
- Do not edit or delete migrations that have already been merged.
- Indexes must be justified by a real query; filtered indexes are preferred for soft-deleted data.
- Respect the global query filter for soft delete and use `IgnoreQueryFilters()` only where deleted rows are intentionally needed.

### Style

- Follow the repository `.editorconfig`.
- Use file-scoped namespaces, primary constructors where they simplify code, and nullable reference types.
- Keep methods small and names explicit; avoid comments that restate the code.

## Testing

- **Unit tests** for aggregates, value objects and specifications. They must not need a database.
- **Handler and consumer tests** for application behavior, including idempotency and stale-event handling.
- Bug fixes should include a test that fails without the fix.

## Reporting bugs and requesting features

Open an issue with:

- what you expected and what happened;
- steps to reproduce;
- relevant logs, error codes or trace ids;
- the version or commit you tested.

For security problems, do not open a public issue; contact the maintainer privately. <!-- TODO: contact -->

## Pull request checklist

- [ ] The build passes and tests are green
- [ ] New behavior is covered by tests
- [ ] Aggregate changes bump the version and raise an event
- [ ] Migrations are included and reviewed (if the schema changed)
- [ ] Error types and metadata keys follow the conventions above
- [ ] Documentation and README are updated when behavior changes

## License

By contributing, you agree that your contributions will be licensed under the same license as the project. <!-- TODO: state the license -->
