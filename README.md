# ObjectVault.CleanArchitecture

A .NET 8 Web API that demonstrates **Clean Architecture** applied to a small CRUD service: it wraps the public [restful-api.dev](https://restful-api.dev) "objects" resource behind a well-layered backend with use cases, ports/adapters, validation, and consistent error handling.

The goal of this project is to showcase architectural patterns and conventions rather than to be a product on its own — it's a reference for how I like to structure ASP.NET Core services.

## Architecture

The solution is split into three projects, each with a single, explicit responsibility and a one-way dependency flow (`Api` → `Application` ← `Infra`):

```
ObjectVault.CleanArchitecture.sln
├── ObjectVault.CleanArchitecture.Api            # HTTP layer: controllers, DI wiring, Swagger
├── ObjectVault.CleanArchitecture.Application    # Use cases, DTOs, validation, mapping, ports
└── ObjectVault.CleanArchitecture.Infra          # Adapters that implement ports (HTTP client to the external API)
```

- **Api** — thin controllers. They don't contain business logic; they just dispatch a request through MediatR and translate the `Result<T>` outcome into an HTTP response.
- **Application** — the core of the system. Each operation is a MediatR use case (`CreateObjectUseCase`, `SearchObjectUseCase`, `UpdateObjectUseCase`, `RemoveObjectUseCase`) with its own request/response DTOs, a `Ports` abstraction (`IObjectsPort`) it depends on, and `FluentValidation` validators for input rules. This layer has no knowledge of HTTP or of the concrete external API.
- **Infra** — implements `IObjectsPort` via `ObjectsAdapter`, which talks to the external objects API over `HttpClient`. Swapping the data source only means writing a new adapter here.

### Patterns used

| Pattern | Where | Purpose |
|---|---|---|
| Clean Architecture / Ports & Adapters | solution-wide | Isolate business rules from HTTP and external I/O |
| CQRS-style use cases via MediatR | `Application/UseCases/*` | One handler per operation, single responsibility |
| Result pattern (`FluentResults`) | `Application`, `Infra` | Explicit success/failure flow without exceptions for expected error cases |
| Request validation (`FluentValidation`) | `Application/UseCases/*/*Validator.cs` | Declarative input validation, auto-wired into the pipeline |
| Object mapping (`AutoMapper`) | `Application/MapperProfiles` | Keep DTO ↔ domain model conversion out of use cases |
| Problem Details for error responses | `Api/ResultExtensions.cs` | Consistent, RFC-7807-style error payloads (404, 400, 502) mapped from domain errors |

## Main endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/objects` | Search objects, with optional name filter and pagination |
| `POST` | `/objects` | Create a new object |
| `PUT` | `/objects/{id}` | Update an existing object |
| `DELETE` | `/objects/{id}` | Delete an object by id |

All endpoints return `application/json` and use [ProblemDetails](https://www.rfc-editor.org/rfc/rfc7807) for error responses.

## Tech stack

- .NET 8 / ASP.NET Core Web API
- MediatR — use case dispatch
- FluentValidation — request validation
- AutoMapper — DTO/model mapping
- FluentResults — result/error handling
- Swashbuckle (Swagger) — API documentation

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022+ (optional, any editor works)

### Run locally

```bash
dotnet restore
dotnet run --project ObjectVault.CleanArchitecture.Api
```

The API will be available at:
- https://localhost:5001
- http://localhost:5000

### Swagger

With the API running in Development mode, open:
- https://localhost:5001/swagger
- http://localhost:5000/swagger

### Configuration

The base URL of the external objects API is set in `ObjectVault.CleanArchitecture.Api/appsettings.Development.json`:

```json
{
  "ObjectsApiConfigs": {
    "Url": "https://api.restful-api.dev"
  }
}
```

### Try it out

A ready-to-use `.http` file with sample requests for all endpoints is available at `ObjectVault.CleanArchitecture.Api/ObjectVault.CleanArchitecture.Api.http` (supported by VS Code's REST Client extension and Visual Studio's built-in HTTP editor).
