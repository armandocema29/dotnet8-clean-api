# TaskTracker API — .NET 8 reference service

A small, production-style REST API that shows how I structure a .NET 8 backend: clear layers, business rules
inside the domain model, consistent error responses, automated tests, and a container image.

![CI](https://github.com/armandocema29/dotnet8-clean-api/actions/workflows/ci.yml/badge.svg)

## Stack

- **.NET 8**, ASP.NET Core Web API (controllers)
- **Entity Framework Core 8** + SQLite
- **xUnit** unit and integration tests (`WebApplicationFactory`, in-memory SQLite)
- **Swagger / OpenAPI**, health check endpoint, RFC 7807 problem details
- **Docker** multi-stage build, **GitHub Actions** CI

## Design decisions

| Decision | Why |
|---|---|
| Business rules live in the `TaskItem` entity (`ChangeStatus`) | Rules are unit-testable without a database or HTTP stack. |
| A completed task can only be reopened as `InProgress`, never back to `Todo` | Example of a real domain invariant, enforced in one place. |
| `DomainException` mapped to HTTP 409 by an `IExceptionHandler` | Controllers stay free of `try/catch`; clients get a standard `application/problem+json`. |
| `TimeProvider` injected into the service | Time is deterministic in tests. |
| Request/response records, entity setters are private | The API contract is decoupled from the persistence model. |
| `nuget.config` pins the public feed | The repo builds anywhere, with no private package sources. |

## Endpoints

| Method | Route | Description |
|---|---|---|
| GET | `/api/tasks?status=Done` | List tasks, optional status filter |
| GET | `/api/tasks/{id}` | Get one task |
| POST | `/api/tasks` | Create a task (`title` 3–120 chars) |
| PATCH | `/api/tasks/{id}/status` | Change status (`Todo`, `InProgress`, `Done`) |
| DELETE | `/api/tasks/{id}` | Delete a task |
| GET | `/health` | Health check (includes the database) |

## Run it

```bash
dotnet run --project src/TaskTracker.Api
# Swagger UI: http://localhost:5000/swagger  (port is printed on startup)
```

With Docker:

```bash
docker build -t tasktracker-api .
docker run -p 8080:8080 -v tasktracker-data:/data tasktracker-api
# http://localhost:8080/swagger
```

## Test it

```bash
dotnet test
```

The suite has 13 tests: domain rules, validation (400), not found (404), business-rule conflict (409), filtering,
deletion and the health check.

## Project layout

```
src/TaskTracker.Api
  Domain/            entity + business rules
  Contracts/         request/response records with validation
  Data/              EF Core DbContext
  Services/          application logic
  Controllers/       HTTP surface
  Infrastructure/    exception handler (problem details)
tests/TaskTracker.Api.Tests
  TaskItemTests      unit tests for the domain
  TasksApiTests      integration tests against the real pipeline
```

## Possible next steps

JWT authentication, pagination, optimistic concurrency, a PostgreSQL provider, and an Angular front end.
