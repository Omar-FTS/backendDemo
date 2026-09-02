# feature: Employee Read API

## Metadata
adw_id: `a6042765`
document_description: `Employee Read API`

## Description
Add the first real domain resource to the ASP.NET Core 8 minimal API: an immutable, fixed in-memory employee collection exposed through a single anonymous `GET /employees` endpoint. The work establishes the project's first `Models/`, `Services/`, and `Endpoints/` conventions while preserving the existing `/weatherforecast` endpoint unchanged.

The employee contract is deliberately narrow and deterministic. `Employee` must contain exactly `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`, all non-nullable. A singleton `IEmployeeService` implementation owns exactly five fabricated seed records, and an endpoint extension maps the collection as a bare camelCase JSON array ordered by ascending ID. No database, authentication, filtering, pagination, controller, package, or automated test-project work is in scope.

## Objective
Deliver a buildable .NET 8 minimal API with a stable `GET /employees` read resource, exact deterministic response data, and a clear model/service/endpoint structure that future domain resources can follow. Keep the existing weather sample behavior and project dependencies intact, and provide a request block for the new endpoint in `backendDemo.http`.

## Problem Statement
The application is still the stock minimal API template: the only domain type and handler are inline in `Program.cs`, there are no reusable domain or service conventions, and consumers have no realistic resource to read. Adding a narrowly scoped employee collection provides a useful integration target without introducing persistence or authentication infrastructure that the current demo does not need.

## Solution Statement
Create an `Employee` model under `backendDemo.Models`, an `IEmployeeService` abstraction and singleton `EmployeeService` under `Services`, and an `EmployeeEndpoints` mapping extension under `Endpoints`. Register the abstraction-to-concrete implementation in `Program.cs`, invoke the endpoint mapping after `UseHttpsRedirection()`, and leave the existing weather code intact. Have the handler resolve only `IEmployeeService`, return the service's full read-only sequence, and use the existing minimal API `.WithName(...).WithOpenApi()` convention. Add the exact five-record request fixture to `backendDemo.http`; rely on the framework's existing camelCase JSON defaults and current two package references.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:24-37` — existing minimal API `MapGet` registration, endpoint naming, OpenAPI metadata, and placement after HTTPS redirection. Preserve this weather endpoint verbatim.
- `Program.cs:41-44` — existing inline record and nullable style; use the project's enabled nullable context while placing the new domain type in its required namespace/file instead of changing the weather record.
- `backendDemo.csproj:3-12` — target `net8.0`, nullable/implicit usings enabled, and exactly the existing `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` references. Do not add dependencies.
- `backendDemo.http:1-6` — host variable, request headers, and `###` separator format for the developer request block.
- `.app_config.yaml:7-15` — validation commands and backend-only project assumptions.

## Relevant Files
Use these files to complete the task:
- `Program.cs` — add the singleton `IEmployeeService` registration and one `MapEmployeeEndpoints()` call; do not move, refactor, or inline employee data/handler logic here, and do not alter `/weatherforecast`.
- `backendDemo.csproj` — verify the existing .NET 8 nullable/implicit-using settings and preserve the exact two package references; no edit is expected unless implementation validation finds a necessary project issue.
- `backendDemo.http` — append the `GET {{backendDemo_HostAddress}}/employees` request with `Accept: application/json` and the existing separator style.
- `.app_config.yaml` — authoritative backend/build/test configuration for validation.
- `docs/spec/spec-employee-read-api.md` — source specification containing all functional requirements, decisions, exclusions, and acceptance criteria; use it as the contract during implementation.

### New Files
- `Models/Employee.cs` — namespace `backendDemo.Models`; define exactly five non-nullable members: `int Id`, `string FirstName`, `string LastName`, `string Email`, and `string JobTitle`.
- `Services/IEmployeeService.cs` — namespace-appropriate service contract with exactly one member returning the complete employee collection as a read-only sequence of `Employee`.
- `Services/EmployeeService.cs` — implement `IEmployeeService`; initialize one readonly, non-mutated in-memory collection in the constructor with the exact Ada Lovelace, Grace Hopper, Alan Turing, Katherine Johnson, and Linus Torvalds values from FR-6.
- `Endpoints/EmployeeEndpoints.cs` — define the endpoint mapping extension and handler; resolve `IEmployeeService`, return the bare collection, add a route name and OpenAPI metadata, and avoid concrete service/data references in the handler.

## Implementation Plan
### Phase 1: Foundation
- Create the `Models`, `Services`, and `Endpoints` directories/files using the project namespace and nullable conventions.
- Define the exact five-member `Employee` shape and the one-member `IEmployeeService` contract without adding computed fields, setters that expose mutation, or extra abstractions.
- Confirm the endpoint's return shape can use the existing ASP.NET Core JSON defaults, so no serializer configuration or package changes are necessary.

### Phase 2: Core Implementation
- Implement `EmployeeService` with a readonly collection initialized once at construction and the exact five records, preserving ascending ID order and `example.com` addresses.
- Implement `MapEmployeeEndpoints()` in `EmployeeEndpoints.cs` with a `GET /employees` route whose handler depends on `IEmployeeService` and returns the full read-only sequence.
- Add `.WithName(...)` and `.WithOpenApi()` to the mapped route, with no auth metadata and no route/query/header/body inputs.

### Phase 3: Integration
- Register `IEmployeeService` to `EmployeeService` with singleton lifetime in `Program.cs` and invoke `MapEmployeeEndpoints()` exactly once after `app.UseHttpsRedirection()`.
- Add the `backendDemo.http` request block for the new route, retaining the existing weather request.
- Verify `Program.cs` contains no employee seed data or inline employee handler, the existing weather route remains untouched, and the project file still has only its original package references.
- Run the configured build and test commands; perform static contract checks for file placement, member count, registration lifetime, route metadata, exact seed values, and unchanged weather/project behavior. Runtime/browser checks are intentionally not included because this is backend-only and the spec explicitly assigns manual endpoint checks outside the automated test project.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Establish the Employee Contract
- Create `Models/Employee.cs` in namespace `backendDemo.Models` with exactly the five required public members and non-nullable `string` types.
- Create `Services/IEmployeeService.cs` with one collection-returning member that exposes employees as a read-only sequence.
- Keep the model free of `Department`, `HireDate`, `Salary`, `PhoneNumber`, computed properties, or other members.

### 2. Add the Deterministic Service
- Create `Services/EmployeeService.cs` implementing `IEmployeeService`.
- Initialize the readonly in-memory collection once in the constructor with exactly these records in ascending ID order: `(1, Ada, Lovelace, ada.lovelace@example.com, Software Engineer)`, `(2, Grace, Hopper, grace.hopper@example.com, Engineering Manager)`, `(3, Alan, Turing, alan.turing@example.com, Principal Engineer)`, `(4, Katherine, Johnson, katherine.johnson@example.com, Data Analyst)`, and `(5, Linus, Torvalds, linus.torvalds@example.com, Platform Engineer)`.
- Return the collection without I/O, database access, mutation, or a second repository abstraction.

### 3. Implement the Endpoint Mapping
- Create `Endpoints/EmployeeEndpoints.cs` with an app-builder extension such as `MapEmployeeEndpoints`.
- Map only `GET /employees`; inject `IEmployeeService` into the handler and return its complete collection as a bare JSON array.
- Add a stable `.WithName(...)` and `.WithOpenApi()` registration, and do not add authorization or input parameters.

### 4. Wire the Feature Without Refactoring Existing Code
- Add the singleton `IEmployeeService`/`EmployeeService` registration to `Program.cs` before the app is built.
- Add one `MapEmployeeEndpoints()` invocation after `app.UseHttpsRedirection()`.
- Leave the existing `/weatherforecast` mapping, `WeatherForecast` record, middleware, and summary generation unchanged; do not add employee seed data or handler code to `Program.cs`.

### 5. Add the Developer HTTP Request
- Append a `GET {{backendDemo_HostAddress}}/employees` request to `backendDemo.http` with `Accept: application/json` and a `###` separator consistent with the existing request block.
- Preserve the existing `/weatherforecast/` request block.

### 6. Verify Static Contracts and Tests
- Check the new files and namespaces, exact model member count, service contract shape, exact seed values/count/order, singleton registration, one endpoint mapping call, route metadata, lack of auth/input handling, and absence of employee logic in `Program.cs`.
- Check `backendDemo.csproj` still targets `net8.0`, has nullable enabled, and contains exactly the original two package references.
- Run the configured build and test commands in the final validation step; do not add or run browser/E2E steps because `.app_config.yaml` declares `has_web_ui: false` and the specification explicitly excludes an automated test project.

### 7. Run Validation Commands
- Execute every command listed in `Validation Commands` and resolve any errors or new warnings before considering the implementation complete.

## Testing Strategy
### Unit Tests
- No automated test project is planned, matching ID-1 and the current solution structure. Do not introduce xUnit, NUnit, xUnit integration hosting, `WebApplicationFactory`, or other test dependencies as part of this feature.
- Validate compile-time contracts with the configured build: nullable warnings must remain clear, the model/service namespaces and signatures must compile, and DI registration must resolve.
- Validate endpoint behavior manually in a separate implementation/QA workflow by calling the running app if required: expect HTTP 200, JSON content, a bare five-element array, ascending IDs, exact field values, anonymous access, ignored `id`/`foo` query values, and unchanged weather output. These runtime checks are not validation commands for this plan because browser/HTTP probes are prohibited here.

### Edge Cases
- An empty service collection, if ever introduced later, must still serialize as HTTP 200 with `[]`, not 404, null, or an object envelope; the current fixed five-record seed makes this unreachable.
- Unrecognized query values such as `?id=3&foo=bar` must not filter or otherwise change the five-element response.
- Requests without credentials or custom headers must remain anonymous and avoid 401/403 responses.
- Default serialization must produce exactly `id`, `firstName`, `lastName`, `email`, and `jobTitle`; do not add serializer overrides or alternate casing.
- Repeated requests must return the same ordered five records because the singleton's readonly data is immutable and contains no time-, random-, or I/O-dependent values.
- Existing `/weatherforecast` behavior and its inline `WeatherForecast` declaration must not regress.

## Acceptance Criteria
- `dotnet build backendDemo.csproj --nologo` succeeds with no errors or new warnings.
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist in the required locations; `Employee` exposes exactly `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle`, all with required types and non-nullability.
- `EmployeeService` implements the one-member service contract, stores exactly five fixed records with the specified values, initializes them once in readonly in-memory state, and performs no I/O or database work.
- `Program.cs` registers `IEmployeeService` as a singleton, invokes the employee mapping extension once after HTTPS redirection, and contains no employee data or handler body.
- `GET /employees` returns HTTP 200 with `application/json`, a bare array of exactly five objects ordered by IDs `1, 2, 3, 4, 5`, with exactly the expected camelCase keys and FR-6 values.
- The endpoint is anonymous, accepts no defined inputs, and returns the same five records for `?id=3&foo=bar` as for the unqualified route.
- The route has a name and OpenAPI metadata so Development Swagger lists the operation and its named operation ID.
- `backendDemo.http` contains the required employees request and JSON `Accept` header while retaining the weather request.
- `/weatherforecast` still returns its existing five-element forecast response and `WeatherForecast` remains declared in `Program.cs`.
- `backendDemo.csproj` remains a net8.0 nullable minimal API project with exactly the original `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` package references and no new packages.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

No lint or type-check command is configured in `.app_config.yaml`. No browser, Playwright, or HTTP probe belongs here; the application is backend-only and runtime endpoint/Swagger checks are handled separately from this plan's static/build/test validation.

## Notes
- The referenced source specification is available at `docs/spec/spec-employee-read-api.md` in this worktree and is the authoritative contract.
- No attachments were provided in the task JSON.
- No `README.md`, `AGENTS.md`, `CLAUDE.md`, or `docs/tasks/conditional_docs.md` exists in the worktree, so no additional repository-specific documentation rules or conditional docs apply.
- The task is assessed as medium complexity because it is a small additive feature but establishes three new architectural folders, DI wiring, endpoint metadata, exact response behavior, and preservation checks across the existing template.
