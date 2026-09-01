# feature: employee-read-api

## Metadata
adw_id: `6ced3cc2`
document_description: `Employee Read API`

## Description
Add the first real domain resource to the `backendDemo` ASP.NET Core 8 minimal API: an `Employee` model, an injected in-memory service with five deterministic seed records, and an anonymous `GET /employees` endpoint. The model, service contract and implementation, and endpoint mapping must live in separate `Models/`, `Services/`, and `Endpoints/` folders so this feature establishes the project structure for later domain models.

The endpoint must return a bare JSON array of the five employees ordered by ascending `Id`, using ASP.NET Core's existing default camelCase serialization. It must accept no inputs, ignore unrecognized query-string values, use the `IEmployeeService` abstraction rather than the concrete service, and be discoverable in Development Swagger. The existing `/weatherforecast` endpoint, its inline `WeatherForecast` record, the current package references, and the net8.0 project configuration must remain unchanged. No persistence, authentication, extra endpoint, package, or automated test project is part of this change.

## Objective
Deliver a stable, read-only `GET /employees` resource that consumers can call anonymously and that demonstrates the repository's intended model/service/endpoint separation without altering the existing weather forecast behavior or adding infrastructure beyond the current minimal API template.

## Problem Statement
The project currently contains only the stock `/weatherforecast` endpoint and an inline `WeatherForecast` record in `Program.cs`. It has no domain models, service abstraction, or endpoint folder convention, so consumers have no realistic resource to integrate with and future developers have no established pattern for adding one. The solution must introduce that pattern while keeping the implementation intentionally narrow and deterministic.

## Solution Statement
Create a non-nullable `backendDemo.Models.Employee` type with exactly five properties: `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`. Add an `IEmployeeService` contract returning a read-only employee sequence and an `EmployeeService` singleton whose readonly collection is initialized once with the exact five records from the specification. Add an `EmployeeEndpoints` extension method that maps `GET /employees`, resolves `IEmployeeService` through minimal API dependency injection, returns the service collection directly as a bare array response, and applies `.WithName("GetEmployees")` and `.WithOpenApi()`. Register the abstraction-to-implementation mapping as a singleton and invoke the endpoint mapper from `Program.cs`; add the matching request block to `backendDemo.http`.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:24-37` is the existing minimal API mapping pattern; preserve its `.WithName(...)` and `.WithOpenApi()` chain and leave the `/weatherforecast` handler and `WeatherForecast` record untouched.
- `Program.cs:1-17` is the existing host, service-registration, and HTTPS pipeline setup; add the employee singleton registration with the existing builder style and invoke employee mapping after `app.UseHttpsRedirection()`.
- `backendDemo.http:1-6` is the existing HTTP request-file format; use its host variable, `Accept: application/json`, and `###` separator.
- `backendDemo.csproj:3-12` defines the net8.0, nullable-enabled, implicit-usings project and the only two package references; use language/framework features already supported by this project and add no packages.
- Use standard ASP.NET Core minimal API parameter injection rather than controllers, `[ApiController]`, static stores, repositories, or a unit-of-work abstraction.

## Relevant Files
Use these files to complete the task:
- `Program.cs` - add the singleton `IEmployeeService` registration and one `MapEmployeeEndpoints()` call, with only required namespace imports; do not move or edit the weather forecast implementation.
- `backendDemo.csproj` - confirm `net8.0`, nullable, implicit usings, and the exact existing package references remain unchanged.
- `backendDemo.http` - add the `GET {{backendDemo_HostAddress}}/employees` request with the required JSON accept header and separator.
- `docs/spec/spec-employee-read-api.md` (source referenced by the task document) - authoritative functional requirements, decisions, out-of-scope constraints, and acceptance checks to implement.
- `.app_config.yaml` - configured validation commands and backend-only application metadata.

### New Files
- `Models/Employee.cs` - `backendDemo.Models.Employee` with exactly five non-nullable members and no additional domain properties or computed members.
- `Services/IEmployeeService.cs` - the single-member service abstraction returning the complete employee collection as a read-only sequence.
- `Services/EmployeeService.cs` - the singleton-backed, readonly, fixed five-record in-memory implementation with no I/O or database access.
- `Endpoints/EmployeeEndpoints.cs` - the extension method that maps the anonymous `GET /employees` route and keeps the handler out of `Program.cs`.

## Implementation Plan
### Phase 1: Foundation
- Establish the `Models/`, `Services/`, and `Endpoints/` folder structure with the four focused source files.
- Define the employee contract and service boundary using nullable-safe types supported by the existing net8.0 project; do not introduce persistence or new dependencies.

### Phase 2: Core Implementation
- Implement the exact five-property `Employee` shape and the five exact seed records from FR-6, preserving their spelling, casing, email values, and job titles.
- Implement `EmployeeService` with a private readonly collection initialized once at construction and expose it only through the read-only service contract.
- Implement `MapEmployeeEndpoints()` so its handler receives `IEmployeeService`, returns the full collection, maps only `GET /employees`, and uses the existing default JSON serializer behavior for camelCase output.

### Phase 3: Integration
- Register `IEmployeeService` to `EmployeeService` with singleton lifetime and call the endpoint extension once from `Program.cs` after HTTPS redirection, while leaving `/weatherforecast` unchanged.
- Add the developer request block to `backendDemo.http`.
- Build and run the configured test command, then perform the specification's manual HTTP/Swagger checks separately to verify response shape, exact data, anonymity, query-string behavior, and weather endpoint regression.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Add the Employee Model
- Create `Models/Employee.cs` in namespace `backendDemo.Models`.
- Define `Employee` with exactly `Id` (`int`), `FirstName` (`string`), `LastName` (`string`), `Email` (`string`), and `JobTitle` (`string`) as non-nullable, initialization-safe members.
- Do not add `Department`, `HireDate`, `Salary`, `PhoneNumber`, computed properties, or any other members.

### 2. Define and Implement the Service
- Create `Services/IEmployeeService.cs` with exactly one member that returns the complete employee collection as a read-only sequence of `Employee`.
- Create `Services/EmployeeService.cs` implementing the interface with a private readonly in-memory collection initialized once during construction.
- Populate exactly these five records in ascending `Id` order:

  | Id | FirstName | LastName | Email | JobTitle |
  |----|-----------|----------|-------|----------|
  | 1 | Ada | Lovelace | ada.lovelace@example.com | Software Engineer |
  | 2 | Grace | Hopper | grace.hopper@example.com | Engineering Manager |
  | 3 | Alan | Turing | alan.turing@example.com | Principal Engineer |
  | 4 | Katherine | Johnson | katherine.johnson@example.com | Data Analyst |
  | 5 | Linus | Torvalds | linus.torvalds@example.com | Platform Engineer |
- Ensure callers cannot mutate the service's stored collection through the interface; perform no I/O, database access, filtering, pagination, or runtime mutation.

### 3. Add the Endpoint Mapping
- Create `Endpoints/EmployeeEndpoints.cs` with a public `MapEmployeeEndpoints` extension method on `IEndpointRouteBuilder` (or the equivalent existing minimal API builder type).
- Map only anonymous `GET /employees`; inject `IEmployeeService` into the handler and return its complete read-only collection without referencing `EmployeeService` concretely or duplicating seed data.
- Add `.WithName("GetEmployees")` and `.WithOpenApi()` to match the existing weather endpoint and make the operation appear in Development Swagger.
- Do not add route, query, header, or body parameters, authentication/authorization, an envelope, a 404 path, or a second employee route.

### 4. Wire the Feature into the Host
- Add the required namespace imports and one singleton registration for `IEmployeeService` to `EmployeeService` in `Program.cs`.
- Invoke `app.MapEmployeeEndpoints()` exactly once after `app.UseHttpsRedirection()`.
- Verify that `Program.cs` contains no employee handler body or seed data and that the existing `/weatherforecast` mapping and inline `WeatherForecast` record are unchanged.

### 5. Add the HTTP Request Example
- Append a `###`-separated request block to `backendDemo.http` for `GET {{backendDemo_HostAddress}}/employees`.
- Include `Accept: application/json` and follow the file's existing request formatting.

### 6. Perform Runtime Acceptance Checks
- Confirm no `PackageReference` or project configuration changes were introduced in `backendDemo.csproj`.
- Start the Development app and manually verify `GET http://localhost:5013/employees` returns `200`, `application/json`, a bare five-element array, ascending ids, exact record values, and camelCase keys.
- Manually verify the endpoint succeeds without credentials and returns the same five records for `?id=3&foo=bar`.
- Verify Development Swagger lists the named employees operation and that the existing weather request still returns five forecast records.

### 7. Run Validation Commands
- Execute every command in the `Validation Commands` section.
- Confirm every command completes without errors and report any regression before considering the implementation complete.

## Testing Strategy
### Unit Tests
No automated test project will be added. The source specification explicitly rejects new xUnit/FakeXrmEasy/WebApplicationFactory infrastructure for this small, dependency-free endpoint, and `backendDemo.sln` currently contains no test project. Validate compilation with the configured build command, run the configured solution test command (which should remain passing without a test project), and use manual HTTP/Swagger checks for the runtime acceptance criteria.

### Edge Cases
- An empty service collection, if the implementation is ever changed later, must still serialize as `200 OK` with `[]`, not `404`; the current fixed five-record construction makes this unreachable.
- Unknown query parameters such as `id=3&foo=bar` must be ignored and must not filter or alter the response.
- Requests without credentials or extra headers must remain anonymous and return `200`, not `401` or `403`.
- Serialization must remain a bare JSON array with exactly the five camelCase keys per object and no wrapper or null body.
- The existing `/weatherforecast` endpoint must continue to return its five-element array and retain its inline declaration.
- The implementation must compile warning-free under `<Nullable>enable</Nullable>` and add no package or persistence dependency.

## Acceptance Criteria
- `dotnet build backendDemo.csproj --nologo` succeeds with no errors or new warnings.
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist in the specified locations.
- `Employee` exposes exactly the five required members, all non-nullable, with no extra domain or computed members.
- The service contract has one read member, the implementation is readonly and in-memory, and the seed data contains exactly the five specified records and values.
- `IEmployeeService` is registered to `EmployeeService` with singleton lifetime, and `Program.cs` contains one employee endpoint-mapper call with no employee logic or seed data.
- `GET http://localhost:5013/employees` anonymously returns `200 OK` with `Content-Type: application/json` and a bare array of exactly five objects.
- The response ids are `1, 2, 3, 4, 5` in that order; every object has exactly `id`, `firstName`, `lastName`, `email`, and `jobTitle`; and all five objects match the specified values.
- `GET /employees?id=3&foo=bar` returns the same unfiltered five-element array as `GET /employees`.
- The endpoint registration has a name and OpenAPI metadata, and Development Swagger lists the employees operation and returns the five records through Try it out.
- `backendDemo.http` contains the required employees request block with `Accept: application/json`.
- `/weatherforecast` still returns `200 OK` with five forecasts, `WeatherForecast` remains in `Program.cs`, and `backendDemo.csproj` still has only the original `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` package references.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

```text
dotnet build backendDemo.csproj --nologo
dotnet test backendDemo.sln --nologo
```

The first command is `commands.build` from `.app_config.yaml`; the second is `commands.test`. No browser or E2E command is included because this is a backend-only task and runtime HTTP/Swagger checks are manual acceptance checks, not validation commands.

## Notes
- The source specification is `C:\Users\Omar Taladeh\Desktop\flutter-test\backend\backendDemo\docs\spec\spec-employee-read-api.md`; its FRs, decisions, and acceptance criteria are the authority for implementation.
- The task has no attachments, no UI surface, and no `AGENTS.md`, `CLAUDE.md`, or `docs/tasks/conditional_docs.md` guidance file in the repository.
- The requested change is additive and can be rolled back by reverting the four new files, the two host wiring statements/imports, and the HTTP request block.
