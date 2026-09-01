# feature: employee-read-api

## Metadata
adw_id: `95fa09c7`
document_description: `Employee Read API`

## Description
Add the first real domain resource to the ASP.NET Core 8 minimal API: an `Employee` model, a
singleton-backed in-memory employee service, and a read-only `GET /employees` endpoint. The endpoint
must return a deterministic bare JSON array containing exactly five specified employee records,
ordered by ascending `Id`, with ASP.NET Core's default camelCase serialization. The implementation
also establishes the `Models/`, `Services/`, and `Endpoints/` folder conventions without adding
persistence, authentication, query parameters, controllers, packages, or an automated test project.
The existing `/weatherforecast` endpoint and its inline `WeatherForecast` record must remain
untouched and functional.

## Objective
Provide API consumers with a stable anonymous employee list endpoint and give future developers a
small, explicit model/service/endpoint example to follow. The completed change must build cleanly for
`net8.0`, preserve the existing template behavior, and satisfy the exact response, dependency
injection, OpenAPI, and developer-request requirements in the source specification.

## Problem Statement
The application is still the stock minimal API template. Its only resource is the inline
`/weatherforecast` endpoint in `Program.cs`; it has no domain model, service layer, or reusable folder
structure. Consumers therefore have no realistic resource to integrate with, and future domain work
has no established pattern. A narrow read-only employee resource is needed without introducing the
cost or scope of persistence, authentication, writes, filtering, or a new test framework.

## Solution Statement
Create `Employee` under `Models/`, `IEmployeeService` and its fixed `EmployeeService` implementation
under `Services/`, and an `EmployeeEndpoints` mapping extension under `Endpoints/`. Register the
interface-to-concrete implementation as a singleton and call the endpoint mapping extension from
`Program.cs`. The handler will depend only on `IEmployeeService` and return its read-only collection
directly. Seed the service once with the five exact records from the specification, relying on the
existing default JSON options for camelCase output. Add one matching request block to
`backendDemo.http`; do not alter the weather endpoint or project package references.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:24-37`: preserve the existing minimal API mapping style, including `.WithName(...)` and `.WithOpenApi()`.
- `Program.cs:1-17`: keep the current builder, Swagger, and HTTPS pipeline setup; add only the employee DI registration and mapping call required by the spec.
- `backendDemo.http:1-6`: follow the existing host variable, `Accept: application/json` header, and `###` request separator format.
- `backendDemo.csproj:3-12`: retain `net8.0`, nullable/implicit usings, and exactly the existing two package references.
- `docs/spec/spec-employee-read-api.md`: treat FR-1 through FR-18, all architecture/design decisions, non-functional requirements, and AC-1 through AC-14 as the source contract.

## Relevant Files
Use these files to complete the task:

- `Program.cs`: add the singleton `IEmployeeService` registration and one `MapEmployeeEndpoints()`-style call while leaving the weather implementation and `WeatherForecast` declaration unchanged.
- `backendDemo.http`: add the `GET {{backendDemo_HostAddress}}/employees` request block with the required JSON accept header.
- `backendDemo.csproj`: verify the existing nullable/net8.0 settings and exactly two package references remain; no edit should be necessary.
- `backendDemo.sln`: verify the solution has no test project and therefore no new test project is required by the specification.
- `docs/spec/spec-employee-read-api.md`: detailed functional requirements, exact seed values, decisions, scope boundaries, and acceptance criteria.
- `.app_config.yaml`: authoritative build and test commands for validation; no lint or type-check command is configured.

### New Files
- `Models/Employee.cs`: define the `backendDemo.Models.Employee` type with exactly the five required non-nullable data properties: `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`.
- `Services/IEmployeeService.cs`: define the single-member service abstraction returning the full employee collection as a read-only sequence.
- `Services/EmployeeService.cs`: implement the abstraction with a readonly, construction-time in-memory collection containing the exact five records and no I/O or database access.
- `Endpoints/EmployeeEndpoints.cs`: define the endpoint mapping extension and injected-service handler for anonymous `GET /employees`, including the route name and OpenAPI metadata.

## Implementation Plan
### Phase 1: Foundation
- Add the three feature folders/files using the project namespace and minimal API conventions.
- Define the model with five non-nullable string/int properties only; initialize values through a constructor or equivalent safe pattern so nullable analysis produces no warnings.
- Define the service contract with exactly one operation that represents retrieving all employees as a read-only collection/sequence.
- Implement the service with a readonly collection initialized once during construction, preserving the exact five records, their values, and ascending ID order.

### Phase 2: Core Implementation
- Implement an endpoint mapping extension in `Endpoints/EmployeeEndpoints.cs` for `GET /employees`.
- Inject `IEmployeeService` into the route handler rather than referencing `EmployeeService` or embedding seed data in the handler.
- Return the service collection directly as a successful bare array, with no envelope, parameters, filtering, sorting input, authentication, or authorization.
- Apply `.WithName(...)` and `.WithOpenApi()` so the operation appears in Development Swagger using the existing application conventions.

### Phase 3: Integration
- Register `IEmployeeService` to `EmployeeService` with singleton lifetime in `Program.cs`.
- Invoke `MapEmployeeEndpoints()` once from `Program.cs` after `app.UseHttpsRedirection()`, keeping the employee handler and seed data out of the top-level file.
- Add the exact `backendDemo.http` request block and `###` separator.
- Confirm the existing `/weatherforecast` code is not refactored or moved and that no package, persistence, auth, or test-project changes are introduced.
- Perform the specification's manual runtime checks through `backendDemo.http` and Development Swagger after implementation; these checks are not part of the static validation command list.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Establish the Employee Model
- Create `Models/Employee.cs` in namespace `backendDemo.Models`.
- Expose exactly `Id` (`int`), `FirstName` (`string`), `LastName` (`string`), `Email` (`string`), and `JobTitle` (`string`) as the model's public data properties.
- Use a construction/initialization pattern compatible with `<Nullable>enable</Nullable>` and avoid any additional computed, domain, or convenience properties.

### 2. Add the Service Contract and Seeded Implementation
- Create `Services/IEmployeeService.cs` with one member for retrieving the full employee collection as a read-only sequence of `Employee`.
- Create `Services/EmployeeService.cs` implementing `IEmployeeService`.
- Store the seed data in a readonly in-memory collection initialized once at construction with exactly these records: `(1, Ada, Lovelace, ada.lovelace@example.com, Software Engineer)`, `(2, Grace, Hopper, grace.hopper@example.com, Engineering Manager)`, `(3, Alan, Turing, alan.turing@example.com, Principal Engineer)`, `(4, Katherine, Johnson, katherine.johnson@example.com, Data Analyst)`, and `(5, Linus, Torvalds, linus.torvalds@example.com, Platform Engineer)`.
- Do not add I/O, a database, mutation APIs, a repository abstraction, filtering, or sorting inputs; preserve ascending ID order in the fixed collection.

### 3. Implement Employee Endpoint Mapping
- Create `Endpoints/EmployeeEndpoints.cs` with an extension method such as `MapEmployeeEndpoints`.
- Map only anonymous `GET /employees` and resolve data through the injected `IEmployeeService` abstraction.
- Return a bare JSON array and rely on the existing ASP.NET Core default camelCase serializer to produce exactly `id`, `firstName`, `lastName`, `email`, and `jobTitle` keys.
- Add a route name and `.WithOpenApi()` metadata consistent with `GetWeatherForecast`; do not add route/query/header/body parameters or an inline `Program.cs` handler.

### 4. Wire the Service and Endpoint into the Host
- Add the singleton `IEmployeeService` to `EmployeeService` registration in `Program.cs`.
- Add one `MapEmployeeEndpoints()` invocation after `app.UseHttpsRedirection()`.
- Keep all existing `/weatherforecast` mapping code and the `WeatherForecast` record unchanged, and keep `Program.cs` free of employee seed data and handler logic.

### 5. Add the HTTP Request Affordance
- Append a request block to `backendDemo.http` for `GET {{backendDemo_HostAddress}}/employees`.
- Include `Accept: application/json` and the existing `###` separator style without adding unsupported parameters.

### 6. Review Scope and Static Regression Risks
- Inspect the diff to confirm only the four new source files, `Program.cs`, and `backendDemo.http` are changed, with no package or solution/test-project additions.
- Verify the model has no fields beyond the required five public properties, the service exposes no mutable collection, and the endpoint depends on `IEmployeeService` rather than its concrete implementation.
- Verify all five email addresses remain under `example.com` and all exact names, IDs, and job titles match the source specification.

### 7. Run Validation Commands
- Execute every command in the `Validation Commands` section below and resolve all errors or new warnings before considering the implementation complete.

## Testing Strategy
### Unit Tests
- Do not create an automated test project or add test packages, matching infrastructure decision ID-1 and the current solution structure.
- Use the configured build to validate compilation, nullable safety, namespace resolution, and DI/endpoint wiring.
- Validate runtime acceptance manually after implementation using the existing `backendDemo.http` request and Development Swagger: status/content type, bare-array shape, five exact records, ascending IDs, camelCase keys, anonymous access, ignored query values, named Swagger operation, and continued weather behavior.

### Edge Cases
- A future empty service collection must still serialize as `200 OK` with `[]`, not `404`, a null body, or an envelope; the current fixed five-record seed makes this state unreachable.
- Unrecognized query values such as `?id=3&foo=bar` must be ignored and return the same five records as the parameterless request.
- Requests with no credentials or custom headers must remain anonymous and must not produce `401` or `403`.
- The fixed service collection must not be mutable by callers, and repeated requests must return the same values and ordering.
- Default serialization must remain camelCase without custom serializer configuration or a regression to PascalCase.
- Existing `/weatherforecast` must continue returning its five-element array, and its inline record must remain in `Program.cs`.

## Acceptance Criteria
- `dotnet build backendDemo.csproj --nologo` succeeds with no errors and no new warnings.
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist with the required namespaces and responsibilities.
- `Employee` exposes exactly the five required properties and no additional domain members/properties; every string property is non-nullable.
- The service contains exactly the five specified records and initializes them once in a readonly in-memory collection with IDs ordered `1, 2, 3, 4, 5`.
- `IEmployeeService` is registered with singleton lifetime, and the endpoint handler uses the abstraction rather than the concrete service or local seed data.
- `GET /employees` returns `200 OK`, `application/json`, and a bare array containing exactly five elements with exact camelCase keys and exact FR-6 values.
- `GET /employees?id=3&foo=bar` returns the same unfiltered array as `GET /employees`.
- The endpoint is anonymous, has no input parameters, and is listed in Development Swagger with a named operation and OpenAPI metadata.
- `backendDemo.http` contains the exact employee request block and executing it returns the five records.
- `/weatherforecast` still returns `200` with five forecast elements, and `WeatherForecast` remains declared in `Program.cs`.
- `backendDemo.csproj` retains exactly its original `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` package references; no new dependencies or test project are added.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

```text
dotnet build backendDemo.csproj --nologo
dotnet test backendDemo.sln --nologo
```

No lint or type-check command is configured in `.app_config.yaml`. Do not add browser or HTTP-probe
commands here; runtime endpoint and Swagger checks are performed separately through the existing
manual acceptance workflow described above.

## Notes
- Complexity: medium, because the feature is small but establishes three new architectural layers and has an exact API contract with multiple integration checks.
- Change type is `feature`; there is no bug reproduction or root-cause section.
- The referenced `README.md`, `AGENTS.md`, `CLAUDE.md`, and `docs/tasks/conditional_docs.md` do not exist in this repository, so no additional repository-specific instructions or conditional documentation apply.
- No attachments were supplied in the task document.
- No E2E test file is required because `.app_config.yaml` declares a backend-only application with no web UI; the generated Swagger UI is an API development affordance, not a custom UI scope.
