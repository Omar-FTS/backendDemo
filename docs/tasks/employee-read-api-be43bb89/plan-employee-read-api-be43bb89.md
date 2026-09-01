# feature: Employee Read API

## Metadata
adw_id: `be43bb89`
document_description: `Employee Read API`

## Description
Add the first real domain resource to the `backendDemo` ASP.NET Core 8 minimal API. The change
introduces an `Employee` model with exactly five non-nullable properties, a read-only
`IEmployeeService` abstraction backed by a fixed five-record in-memory seed collection, and an
anonymous `GET /employees` minimal-API endpoint. The endpoint must return a deterministic bare JSON
array ordered by employee id and use the injected interface rather than the concrete service.

The implementation also establishes the requested `Models/`, `Services/`, and `Endpoints/` folder
conventions, wires the service as a singleton, documents the request in `backendDemo.http`, and
leaves the existing `/weatherforecast` endpoint and `WeatherForecast` record unchanged. No database,
authentication, filtering, pagination, new package, controller, or automated test project is in scope.

## Objective
Provide consumers with a stable, anonymous `GET /employees` resource returning the exact five seeded
employee records, while establishing a small, reusable model/service/endpoint structure for future
domain resources without disturbing the template weather endpoint.

## Problem Statement
The project currently contains only the stock inline `/weatherforecast` endpoint and has no domain
model, service layer, or persistence boundary. Consumers have no realistic resource to integrate
against, and future contributors have no established location or registration pattern for domain
features. The solution must add that precedent with minimal additive change and without introducing
unnecessary persistence or security infrastructure.

## Solution Statement
Create four focused source files: `Employee` under `Models`, `IEmployeeService` and its singleton
in-memory implementation under `Services`, and an endpoint-mapping extension under `Endpoints`.
Register the interface-to-implementation mapping as a singleton in `Program.cs`, invoke the endpoint
mapping extension after `UseHttpsRedirection()`, and keep the weather registration and record exactly
as they are. The endpoint handler receives `IEmployeeService` through minimal-API dependency
injection and returns its read-only collection directly, allowing ASP.NET Core's existing default
camelCase JSON serialization to produce the required array shape.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:24-37` is the existing minimal-API pattern for `MapGet`, `.WithName(...)`, and
  `.WithOpenApi()`. Preserve the weather endpoint and use the same metadata chain for employees.
- `Program.cs:1-17` is the existing host and middleware setup. Add service registration to the
  builder before `Build()` and invoke employee mapping after `UseHttpsRedirection()`.
- `backendDemo.csproj:3-12` establishes the `net8.0`, nullable-enabled, implicit-usings project
  settings and the complete package set. Do not add package references or alter these settings.
- `backendDemo.http:1-6` establishes the host variable, request syntax, `Accept` header, and `###`
  separator to follow for the new request block.
- `docs/spec/spec-employee-read-api.md` is the authoritative feature contract, including exact
  names, values, endpoint behavior, architecture decisions, and acceptance criteria.

## Relevant Files
Use these files to complete the task:

- `Program.cs`: Add the singleton `IEmployeeService` registration and one `MapEmployeeEndpoints()`
  call; do not move or modify the existing weather endpoint or record.
- `backendDemo.http`: Add the `GET {{backendDemo_HostAddress}}/employees` request with
  `Accept: application/json` and the existing separator style.
- `backendDemo.csproj`: Verify the nullable-enabled `net8.0` project configuration and preserve the
  two original package references; no source edit is expected.
- `backendDemo.sln`: Existing solution used by the configured test validation; no project additions
  are expected because the spec explicitly rejects a new automated test project.
- `.app_config.yaml`: Provides the authoritative build and test commands and confirms this is a
  backend-only application with no frontend or E2E pipeline in this task.
- `docs/spec/spec-employee-read-api.md`: Source requirements and acceptance criteria to implement
  and verify.

### New Files
- `Models/Employee.cs`: Define `backendDemo.Models.Employee` with exactly the five public,
  non-nullable properties `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`, with no additional
  domain properties or computed members.
- `Services/IEmployeeService.cs`: Define the single-member service abstraction returning the full
  employee collection through a read-only `Employee` sequence.
- `Services/EmployeeService.cs`: Implement the interface with a readonly collection initialized once
  in the constructor, containing the exact five records from FR-6 and performing no I/O.
- `Endpoints/EmployeeEndpoints.cs`: Define the endpoint extension method and the `GET /employees`
  mapping, including injected-interface handling, named operation metadata, and OpenAPI metadata.

## Implementation Plan
### Phase 1: Foundation
- Create the `Models`, `Services`, and `Endpoints` folders and define the public contracts with the
  namespaces implied by those folders.
- Keep `Employee` limited to the five required non-nullable fields and select a construction pattern
  that allows the service to seed exact values without exposing mutable setters.
- Define the service return type as a read-only sequence and ensure the implementation's backing
  collection is readonly, initialized once, and not backed by database or external I/O.

### Phase 2: Core Implementation
- Populate the service with exactly five employees in ascending id order and preserve every exact
  first name, last name, `example.com` email, and job title from the specification.
- Map `GET /employees` in the endpoint extension, resolve only `IEmployeeService` via dependency
  injection, and return the complete service collection as the top-level response.
- Add `.WithName(...)` and `.WithOpenApi()` to match the existing weather endpoint's Swagger
  discoverability and operation metadata pattern.

### Phase 3: Integration
- Register `IEmployeeService` to `EmployeeService` with singleton lifetime in `Program.cs`.
- Invoke the endpoint extension once after `app.UseHttpsRedirection()` while leaving the existing
  weather mapping and `WeatherForecast` declaration untouched.
- Add the HTTP request example using the existing host variable and JSON `Accept` header.
- Perform static review against all FRs and ACs, especially the exact model shape, exact seed values,
  bare-array response, lack of input/authentication, and unchanged package/project structure.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Establish the Employee Model
- Create `Models/Employee.cs` in namespace `backendDemo.Models`.
- Define `Employee` with exactly five public non-nullable members: `int Id`, `string FirstName`,
  `string LastName`, `string Email`, and `string JobTitle`.
- Use non-null-safe construction so nullable analysis produces no warnings, and do not add
  `Department`, `HireDate`, `Salary`, `PhoneNumber`, computed properties, or other exposed members.

### 2. Define the Service Contract
- Create `Services/IEmployeeService.cs` in the services namespace.
- Declare exactly one operation that returns the full collection as a read-only sequence of
  `Employee`; do not add filtering, id lookup, mutation, persistence, or repository abstractions.

### 3. Implement the Seeded Service
- Create `Services/EmployeeService.cs` implementing `IEmployeeService`.
- Store the seed data in a readonly in-memory collection initialized once at construction, using the
  exact five rows from the specification in id order:
  - `1, Ada, Lovelace, ada.lovelace@example.com, Software Engineer`
  - `2, Grace, Hopper, grace.hopper@example.com, Engineering Manager`
  - `3, Alan, Turing, alan.turing@example.com, Principal Engineer`
  - `4, Katherine, Johnson, katherine.johnson@example.com, Data Analyst`
  - `5, Linus, Torvalds, linus.torvalds@example.com, Platform Engineer`
- Return the collection through the read-only service contract without exposing a mutable setter or
  performing I/O, database access, caching, or external calls.

### 4. Add the Employee Endpoint Mapping
- Create `Endpoints/EmployeeEndpoints.cs` with an extension method such as
  `MapEmployeeEndpoints` on the application/endpoint builder type.
- Register only `GET /employees`; have its handler receive `IEmployeeService` and return the service
  collection, with no concrete `EmployeeService` dependency, copied seed data, route/query/header/
  body parameters, or authorization requirement.
- Chain `.WithName(...)` and `.WithOpenApi()` so the operation appears in Development Swagger with a
  stable named operation id, while relying on default ASP.NET Core camelCase serialization.

### 5. Wire the Feature Without Regressing the Template Endpoint
- Add the singleton `IEmployeeService` to `Program.cs` before `builder.Build()`.
- Add exactly one `MapEmployeeEndpoints()`-style invocation after `app.UseHttpsRedirection()`.
- Keep the existing `/weatherforecast` mapping, its metadata, its inline forecast generation, and
  the `WeatherForecast` record unchanged; do not add controllers or alter project package
  references.

### 6. Add the HTTP Consumer Example
- Append a `###`-separated request block to `backendDemo.http` for
  `GET {{backendDemo_HostAddress}}/employees`.
- Include `Accept: application/json` and preserve the existing host variable and request formatting.

### 7. Review Requirements and Tests
- Review the diff against every FR, BD, AD, NFR, and AC in `docs/spec/spec-employee-read-api.md`.
- Confirm statically that the service is singleton-registered, the endpoint depends on the interface,
  the model has no extra properties, the response is not wrapped, and no query input or auth was
  introduced.
- Do not create an automated test project; the specification explicitly chooses manual endpoint and
  Swagger acceptance for this zero-test-project template. The configured solution test command must
  still be run to confirm the existing solution remains healthy.

### 8. Run Validation Commands
- Run every command in the `Validation Commands` section and require all commands to complete
  successfully with no new build warnings or errors.

## Testing Strategy
### Unit Tests
No unit or integration test files are added. The source specification explicitly rejects adding a
new test project for this narrow feature because the solution currently contains no test project.
Validation therefore combines compilation, the existing solution test command, static contract
review, and the specification's manual runtime acceptance checks outside these command-only
validation steps.

### Edge Cases
- A request with no credentials or headers remains anonymous and returns `200`, never `401` or `403`.
- Unknown query values such as `id=3&foo=bar` are ignored and return the same five-element array;
  no query parameter should be bound by the handler.
- The response remains a bare JSON array, not an object envelope, and uses exactly the five camelCase
  keys per element.
- The fixed collection is non-empty by construction; if it is ever empty in a future implementation,
  the contract is still `200` with `[]`, not `404` or a null body.
- The existing `/weatherforecast` endpoint continues to return its five-element array and retains its
  inline `WeatherForecast` declaration.
- Default JSON serialization must remain camelCase without adding serializer configuration or package
  changes.

## Acceptance Criteria
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and
  `Endpoints/EmployeeEndpoints.cs` exist in the specified folders and compile under `net8.0`.
- `Employee` exposes exactly `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`, all non-nullable,
  with no extra domain or computed properties.
- `EmployeeService` exposes exactly the five specified records and keeps them in a readonly,
  construction-time in-memory collection with no I/O.
- `IEmployeeService` is registered as a singleton and the endpoint resolves that interface rather than
  the concrete implementation.
- `GET /employees` is anonymous, accepts no defined input parameters, returns `200` with JSON, and
  returns a bare array of exactly five objects ordered by ids `1, 2, 3, 4, 5`.
- Each response object has exactly `id`, `firstName`, `lastName`, `email`, and `jobTitle` keys in
  camelCase, matching the specification's five records value-for-value.
- The endpoint mapping has a name and OpenAPI metadata and is invoked once from `Program.cs`; the
  handler and seed data are not inline in `Program.cs`.
- `backendDemo.http` contains the requested `/employees` block with the JSON `Accept` header.
- `/weatherforecast` and its `WeatherForecast` record remain untouched and continue to work.
- `backendDemo.csproj` retains `Nullable` enabled, targets `net8.0`, and retains exactly the original
  `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` package references.
- `dotnet build backendDemo.csproj --nologo` and `dotnet test backendDemo.sln --nologo` complete
  successfully.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

## Notes
- Complexity: `medium`, because the feature is small but establishes three folder conventions, a DI
  boundary, a Swagger-visible endpoint, exact deterministic data, and several regression constraints.
- No attachments were provided in the task document.
- No `README.md`, `AGENTS.md`, `CLAUDE.md`, or `docs/tasks/conditional_docs.md` exists in the checked
  repository, so no additional repository-specific instructions or documentation conditions apply.
- Runtime calls, Swagger checks, and HTTP-file execution are acceptance checks for the implementation
  workflow; they are intentionally not listed as validation commands because this task has no UI/E2E
  pipeline and the plan format reserves browser or running-app probes for `test_e2e`.
