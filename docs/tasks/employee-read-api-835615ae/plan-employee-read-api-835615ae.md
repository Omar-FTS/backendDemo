# feature: Employee Read API

## Metadata
adw_id: `835615ae`
document_description: `Employee Read API`

## Description
Add the first real domain resource to the `backendDemo` ASP.NET Core 8 minimal API: an `Employee` model, a fixed in-memory service containing five deterministic employee records, and one anonymous `GET /employees` endpoint. The endpoint must return the service data as a bare camelCase JSON array ordered by employee ID.

The implementation also establishes the project's first reusable folder conventions: `Models/` for domain types, `Services/` for service abstractions and implementations, and `Endpoints/` for minimal API mapping extensions. `Program.cs` should only gain the singleton service registration and the endpoint-mapping call; the existing `/weatherforecast` endpoint and `WeatherForecast` record must remain untouched.

Complexity assessment: `medium`. The runtime behavior is intentionally narrow, but the change establishes a new application structure and has a precise response contract with exact data, serialization, DI, OpenAPI, and regression requirements.

## Objective
Deliver a build-clean, dependency-free employee read resource that consumers can call at `/employees`, while providing a clear model/service/endpoint pattern for future domain resources and preserving all existing weather forecast behavior.

## Problem Statement
The project is still the stock minimal API template. It has no domain model, service layer, or realistic resource for the sibling Flutter client to consume, and adding future resources directly to `Program.cs` would make the host file grow without an established structure.

## Solution Statement
Create an `Employee` type under `backendDemo.Models`, an `IEmployeeService` abstraction with a single read method, and an `EmployeeService` implementation whose readonly collection is initialized once with the five specified records. Register the implementation as a singleton. Add an `EmployeeEndpoints` extension method that maps `GET /employees`, resolves only `IEmployeeService`, and applies the same named endpoint/OpenAPI conventions as `/weatherforecast`. Add the corresponding request block to `backendDemo.http` without adding packages, persistence, authentication, controllers, or automated test infrastructure.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:1-18` for minimal-host setup, service registration placement, development Swagger, and HTTPS redirection.
- `Program.cs:24-37` for minimal API mapping, named operations via `.WithName(...)`, and `.WithOpenApi()`.
- `backendDemo.csproj:5-6` for the existing nullable and implicit-using settings; new code must compile cleanly under both.
- `backendDemo.http:1-6` for the host-address variable, request format, `Accept` header, and `###` separator.
- The spec's AD-3 and AD-5 decisions for the `Models/`, `Services/`, and `Endpoints/` structure and the interface-backed singleton service.

No `README.md`, `AGENTS.md`, `CLAUDE.md`, or `docs/tasks/conditional_docs.md` exists in the repository, so there are no additional repository-specific instructions or conditional documentation requirements to apply.

## Relevant Files
Use these files to complete the task:

- `Program.cs` - add only `IEmployeeService` singleton registration and one `MapEmployeeEndpoints()` call; do not alter the existing weather endpoint or record.
- `backendDemo.csproj` - verify the `net8.0`, nullable, implicit-using, and exactly-two-package-reference constraints; no edit or package addition is expected.
- `backendDemo.http` - add the exact `/employees` request block with `Accept: application/json` and the existing separator style.
- `.app_config.yaml` - authoritative project commands and backend-only configuration; use its build and test commands for validation.
- `docs/spec/spec-employee-read-api.md` - source requirements, decisions, exact seed values, acceptance criteria, and out-of-scope constraints.

### New Files
- `Models/Employee.cs` - define `backendDemo.Models.Employee` with exactly the five required non-nullable members: `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`.
- `Services/IEmployeeService.cs` - define the single-member read-only employee service contract.
- `Services/EmployeeService.cs` - implement the contract with the readonly, construction-time in-memory seed collection containing exactly the five specified records.
- `Endpoints/EmployeeEndpoints.cs` - define the endpoint mapping extension and handler that depend on `IEmployeeService`, return the collection, and apply the named/OpenAPI metadata.

## Implementation Plan
### Phase 1: Foundation
- Create the `Models`, `Services`, and `Endpoints` directories/files without introducing a new package or test project.
- Define the employee contract and model so nullable analysis is clean and the model exposes no fields or properties beyond the five specified members.
- Confirm the service API returns a read-only sequence and does not expose mutability or perform I/O.

### Phase 2: Core Implementation
- Populate `EmployeeService` once at construction with the exact five records and values from FR-6, preserving ascending ID order.
- Implement the endpoint extension as a `WebApplication` mapping method. Inject `IEmployeeService` into the handler, return the service collection directly as a bare array response, and add `.WithName(...)` and `.WithOpenApi()`.
- Keep the endpoint parameterless from the HTTP consumer's perspective: no route, query, header, or body parameters and no auth/authorization metadata.

### Phase 3: Integration
- Register `IEmployeeService` to `EmployeeService` using singleton lifetime before `builder.Build()`.
- Invoke `MapEmployeeEndpoints()` once from `Program.cs` after `app.UseHttpsRedirection()`, leaving the weather mapping and `WeatherForecast` declaration unchanged.
- Add the `backendDemo.http` request block using `GET {{backendDemo_HostAddress}}/employees` and `Accept: application/json`.
- Review the final diff for exact file placement, unchanged package references, no seed data or handler body in `Program.cs`, and no out-of-scope API surface.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Confirm the Existing Host and Constraints
- Read `docs/spec/spec-employee-read-api.md` and use FR-1 through FR-18, AC-1 through AC-14, and the Do's and Don'ts as the implementation checklist.
- Confirm `backendDemo.csproj` remains a `net8.0` nullable-enabled minimal API with only `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` package references.
- Preserve the current `/weatherforecast` mapping and inline `WeatherForecast` record byte-for-byte unless a compiler requires no change.

### 2. Add the Employee Model
- Create `Models/Employee.cs` under namespace `backendDemo.Models`.
- Expose exactly `Id` (`int`), `FirstName` (`string`), `LastName` (`string`), `Email` (`string`), and `JobTitle` (`string`), using non-nullable initialization compatible with the project's nullable warnings.
- Do not add computed members, setters that permit unintended mutation, or any department, hire-date, salary, or phone fields.

### 3. Add the Service Contract and Seed Implementation
- Create `Services/IEmployeeService.cs` with exactly one member returning the full employee collection as a read-only sequence, such as `IReadOnlyList<Employee> GetAll()`.
- Create `Services/EmployeeService.cs` implementing `IEmployeeService` with a readonly collection initialized once during construction and no database, file, network, or other I/O.
- Seed exactly these records, in ascending ID order: Ada Lovelace / `ada.lovelace@example.com` / `Software Engineer`; Grace Hopper / `grace.hopper@example.com` / `Engineering Manager`; Alan Turing / `alan.turing@example.com` / `Principal Engineer`; Katherine Johnson / `katherine.johnson@example.com` / `Data Analyst`; and Linus Torvalds / `linus.torvalds@example.com` / `Platform Engineer`, with IDs 1 through 5 respectively.
- Return the read-only collection without adding filtering, pagination, sorting inputs, mutation methods, or an additional repository abstraction.

### 4. Add the Employee Endpoint Mapping
- Create `Endpoints/EmployeeEndpoints.cs` with an extension method such as `MapEmployeeEndpoints(this WebApplication app)`.
- Map only `GET /employees`; inject `IEmployeeService` into the handler and return its full collection without referring to `EmployeeService` concretely or duplicating seed data.
- Add `.WithName("GetEmployees")` (or an equivalent stable employee-specific operation name) and `.WithOpenApi()` so the operation appears in Development Swagger.
- Ensure the endpoint has no HTTP input parameters, remains anonymous, serializes as ASP.NET Core's default camelCase JSON, and returns an empty `[]` with HTTP 200 if the service ever returns no records.

### 5. Wire the Service and Endpoint in the Host
- Add one `builder.Services.AddSingleton<IEmployeeService, EmployeeService>();` registration before `builder.Build()`.
- Add one `app.MapEmployeeEndpoints();` call after `app.UseHttpsRedirection()`.
- Do not move, refactor, or improve the existing weather endpoint; do not put employee seed data or the employee handler body in `Program.cs`.

### 6. Add the HTTP Request Example
- Append a `GET {{backendDemo_HostAddress}}/employees` request to `backendDemo.http` with `Accept: application/json` and a `###` separator consistent with the existing request block.
- Do not add query parameters, request bodies, credentials, or client-side changes.

### 7. Review Contract Coverage and Diff Scope
- Inspect all new files and the final diff to confirm the exact five model members, exact five seed records, read-only service boundary, singleton registration, one endpoint mapping call, endpoint metadata, and unchanged weather/template/package content.
- Verify the response contract expected by the acceptance criteria: bare array, five records, IDs 1-5 in order, exact camelCase keys, exact values, anonymous access, ignored unknown query values, and no extra endpoints or input semantics.
- Do not create an automated test project; the source specification explicitly rejects new test infrastructure for this feature. Record the required runtime checks for the implementer/reviewer using Swagger or `backendDemo.http` separately from the static validation commands.

### 8. Run Validation Commands
- Run `dotnet build backendDemo.csproj --nologo` and require zero errors and no new warnings.
- Run `dotnet test backendDemo.sln --nologo` and require success; this solution currently has no test project, so the command is expected to pass without adding one.
- Treat runtime endpoint, Swagger, HTTP-file, and weather regression checks as acceptance verification outside this command list, because the plan must not substitute browser or running-app probes for the configured build/test validation commands.

## Testing Strategy
### Unit Tests
No automated test project is added, matching infrastructure decision ID-1 and the current solution structure. The implementer should use the exact acceptance checklist for manual runtime verification: call `/employees` anonymously with and without irrelevant query parameters, inspect status/content type/body shape/order/keys/values, confirm the named Swagger operation, execute the HTTP request block, and verify `/weatherforecast` still returns five records. Static source review must additionally confirm DI lifetime, abstraction usage, exact member counts, and unchanged package references.

### Edge Cases
- An empty service collection, if ever introduced later, must serialize as HTTP 200 with `[]`, not 404, null, or an envelope.
- Unknown query values such as `id=3&foo=bar` must be ignored and must not filter or alter the five-record response.
- Calls without headers or credentials must remain anonymous and return 200 rather than 401 or 403.
- Default JSON serialization must retain lowercase-first camelCase property names without custom serializer configuration.
- The singleton collection must not be mutable through the service contract or endpoint response path.
- The existing weather endpoint must continue to compile and return its five-element response.
- Nullable analysis must produce no warnings for all five required string members.

## Acceptance Criteria
- `dotnet build backendDemo.csproj --nologo` succeeds with zero errors and no new warnings.
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist in the specified locations.
- `backendDemo.Models.Employee` exposes exactly `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`, with the specified types and non-nullable strings and no additional members.
- `IEmployeeService` declares exactly one read operation returning a read-only employee sequence, and `EmployeeService` implements it with one readonly, construction-time in-memory collection and no I/O.
- The service contains exactly the five FR-6 records with IDs 1, 2, 3, 4, and 5 and the exact names, example.com email addresses, and job titles.
- `Program.cs` contains a singleton `IEmployeeService` registration and one `MapEmployeeEndpoints()`-style call, with no employee seed data or handler body, while the existing weather endpoint and `WeatherForecast` record remain intact.
- `GET http://localhost:5013/employees` returns HTTP 200 and `Content-Type: application/json` with a bare JSON array of exactly five elements.
- The response IDs are ordered `1, 2, 3, 4, 5`; every element has exactly `id`, `firstName`, `lastName`, `email`, and `jobTitle`; and values match FR-6 exactly.
- `/employees` resolves through `IEmployeeService`, is anonymous, accepts no defined HTTP inputs, and returns the same five records for `?id=3&foo=bar` as for no query string.
- The endpoint mapping has an employee-specific `.WithName(...)` and `.WithOpenApi()`, and Development Swagger lists the operation and can return the five records.
- `backendDemo.http` contains the exact `/employees` request with `Accept: application/json` and its request returns the five records.
- `/weatherforecast` still returns HTTP 200 with five forecasts, and `WeatherForecast` remains declared in `Program.cs`.
- `backendDemo.csproj` retains exactly its two original package references and no new dependencies are added.
- `dotnet test backendDemo.sln --nologo` succeeds without introducing a test project.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

No browser, Playwright, or running-app HTTP command is included here. Runtime and Swagger checks are acceptance verification performed separately through the documented HTTP request or Development Swagger UI, as required by the source specification and the backend-only project configuration.

## Notes
- The source task document references `C:\Users\Omar Taladeh\Desktop\flutter-test\backend\backendDemo\docs\spec\spec-employee-read-api.md`; the checked-out copy at `docs/spec/spec-employee-read-api.md` is the requirements source used for this plan.
- `.app_config.yaml` reports `app_type: backend-only`, `has_web_ui: false`, build command `dotnet build backendDemo.csproj --nologo`, and test command `dotnet test backendDemo.sln --nologo`.
- No attachments were provided.
- Keep the implementation additive and limited to the requested employee read resource. Do not add persistence, CRUD operations, filtering, pagination, auth, controllers, caching, logging, migrations, feature flags, or Flutter/client work.
