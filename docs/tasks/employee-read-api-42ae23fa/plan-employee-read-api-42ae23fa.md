# feature: Employee Read API

## Metadata
adw_id: `42ae23fa`
document_description: `Employee Read API`

## Description
Add the first real domain resource to the ASP.NET Core 8 minimal API: an `Employee` model, a
singleton in-memory service containing exactly five deterministic seed records, and a read-only
`GET /employees` endpoint. Keep the endpoint contract intentionally narrow: it accepts no input,
returns a bare camelCase JSON array ordered by ascending `Id`, and is anonymous. Establish the
`Models/`, `Services/`, and `Endpoints/` folder conventions without adding persistence, packages,
controllers, authentication, or a test project. Preserve the existing `/weatherforecast` endpoint,
its inline `WeatherForecast` record, and the current package references.

## Objective
Deliver a buildable, deterministic employee collection endpoint that consumers can call at
`GET /employees`, while demonstrating the project's intended separation between model, service,
and endpoint registration and leaving the existing template behavior unchanged.

## Problem Statement
The project currently contains only the template `/weatherforecast` endpoint and keeps its model and
handler in `Program.cs`. Consumers have no realistic domain resource to integrate with, and future
domain additions have no established structure. The change must add a useful read-only resource at
minimal cost without introducing persistence or authentication concerns that are outside this
feature.

## Solution Statement
Create a non-nullable `backendDemo.Models.Employee` type with exactly five properties. Define
`IEmployeeService` as the single abstraction for retrieving a read-only employee sequence and
implement it with a constructor-initialized, readonly in-memory collection containing the exact five
records from the specification. Add an `Endpoints/EmployeeEndpoints.cs` extension that maps
`GET /employees`, resolves only `IEmployeeService`, and applies the same `.WithName(...)` and
`.WithOpenApi()` metadata style as the existing endpoint. Register the service as a singleton and
invoke the endpoint mapping once from `Program.cs`, keeping those changes separate from the weather
implementation. Add the matching request block to `backendDemo.http`.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:1-18` for the existing minimal-host setup, service registration location, and
  `UseHttpsRedirection()` pipeline placement.
- `Program.cs:24-37` for minimal API mapping, named operations, and `.WithOpenApi()` metadata.
- `backendDemo.csproj:3-7` for the existing `net8.0`, nullable-enabled, implicit-using project
  constraints.
- `backendDemo.http:1-6` for the request-file variable, `Accept` header, and `###` separator format.
- `docs/spec/spec-employee-read-api.md` for the resolved functional requirements, exact seed values,
  decisions, non-functional requirements, out-of-scope boundaries, and acceptance criteria.

No `README.md`, `AGENTS.md`, `CLAUDE.md`, or `docs/tasks/conditional_docs.md` exists in the
repository, so there are no additional repository-specific instructions or conditional documents to
include.

## Relevant Files
Use these files to complete the task:
- `Program.cs` - Add the singleton `IEmployeeService` registration and one
  `MapEmployeeEndpoints()` call, while leaving the existing weather endpoint and record untouched.
- `backendDemo.csproj` - Verify the existing nullable/implicit-using settings and exactly two package
  references remain; no edit or dependency addition is expected.
- `backendDemo.http` - Add the `GET {{backendDemo_HostAddress}}/employees` request with
  `Accept: application/json` and the existing separator style.
- `docs/spec/spec-employee-read-api.md` - Source specification to implement and validate against.
- `.app_config.yaml` - Defines the backend-only project and the required build and test commands.

### New Files
- `Models/Employee.cs` - Define `backendDemo.Models.Employee` with exactly `Id`, `FirstName`,
  `LastName`, `Email`, and `JobTitle`; all members must be non-nullable.
- `Services/IEmployeeService.cs` - Declare the one read-only collection-returning service member.
- `Services/EmployeeService.cs` - Implement the service and its readonly, constructor-initialized
  five-record seed collection with no I/O or mutable public exposure.
- `Endpoints/EmployeeEndpoints.cs` - Define the endpoint-mapping extension and injected-service
  handler for `GET /employees`, including operation name and OpenAPI metadata.

## Implementation Plan
### Phase 1: Foundation
- Create the `Models`, `Services`, and `Endpoints` directories/files using the namespaces and
  responsibilities in the specification.
- Define the exact five-property non-nullable model and the single service contract before wiring
  the host so the endpoint depends on an abstraction.
- Keep the project dependency set unchanged and rely on the existing ASP.NET Core JSON defaults for
  camelCase output.

### Phase 2: Core Implementation
- Implement `EmployeeService` with one readonly collection initialized once in the constructor.
- Populate the collection with exactly the five specified records, preserving their IDs, names,
  `example.com` emails, and job titles in ascending ID order.
- Implement the endpoint extension so the handler accepts no route, query, header, or body input,
  resolves `IEmployeeService` rather than `EmployeeService`, and returns the service sequence as a
  bare array with HTTP 200 behavior, including `[]` if the sequence were ever empty.
- Add `.WithName(...)` and `.WithOpenApi()` to the endpoint mapping, matching the weather endpoint's
  registration style.

### Phase 3: Integration
- Register `IEmployeeService` to `EmployeeService` with singleton lifetime in `Program.cs`.
- Invoke `MapEmployeeEndpoints()` once after `app.UseHttpsRedirection()` and keep employee handler
  logic and seed data out of `Program.cs`.
- Add the employee request block to `backendDemo.http` without changing the existing weather request.
- Review the resulting source against all FRs, decisions, out-of-scope constraints, and the
  preservation requirement for `/weatherforecast`.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Establish the employee model contract
- Create `Models/Employee.cs` in namespace `backendDemo.Models`.
- Define `Employee` with exactly five non-nullable members: `int Id`, `string FirstName`, `string LastName`, `string Email`, and `string JobTitle`.
- Do not add computed properties, extra fields, setters or members that violate the exact model
  shape; use a construction pattern that compiles cleanly with nullable reference types enabled.

### 2. Add the service abstraction
- Create `Services/IEmployeeService.cs` with exactly one member returning the full employee collection
  as a read-only sequence of `Employee`.
- Use the model namespace consistently and avoid adding repository, unit-of-work, filtering, or
  persistence abstractions.

### 3. Implement deterministic in-memory data
- Create `Services/EmployeeService.cs` implementing `IEmployeeService`.
- Initialize one readonly collection once during construction and expose it only through the
  read-only service contract.
- Add exactly these records in ascending ID order: Ada Lovelace / `ada.lovelace@example.com` /
  `Software Engineer`; Grace Hopper / `grace.hopper@example.com` / `Engineering Manager`; Alan
  Turing / `alan.turing@example.com` / `Principal Engineer`; Katherine Johnson /
  `katherine.johnson@example.com` / `Data Analyst`; and Linus Torvalds /
  `linus.torvalds@example.com` / `Platform Engineer`, with IDs 1 through 5 respectively.
- Ensure the implementation performs no I/O, database access, mutation, or runtime filtering.

### 4. Add the endpoint mapping extension
- Create `Endpoints/EmployeeEndpoints.cs` with an extension method such as
  `MapEmployeeEndpoints` on the appropriate minimal API builder type.
- Map only `GET /employees`; inject `IEmployeeService` into the handler and return its full sequence
  without a wrapper, query processing, credentials requirement, or concrete-service dependency.
- Apply `.WithName(...)` and `.WithOpenApi()` so the operation is represented in Development
  Swagger/OpenAPI using the established project convention.
- Keep the handler body out of `Program.cs` and do not add controllers or authorization.

### 5. Wire the service and endpoint into the host
- Add the singleton mapping from `IEmployeeService` to `EmployeeService` in `Program.cs` before
  building the app.
- Add exactly one `MapEmployeeEndpoints()` call after `app.UseHttpsRedirection()`.
- Leave `/weatherforecast`, its summaries, its handler, its metadata, and the inline
  `WeatherForecast` declaration untouched; keep employee seed data and handler logic out of the file.

### 6. Add the developer HTTP request
- Add a `GET {{backendDemo_HostAddress}}/employees` request block to `backendDemo.http`.
- Include `Accept: application/json` and preserve the existing request format and `###` separator.
- Do not add query parameters, request bodies, authentication headers, or a second employee endpoint.

### 7. Create the implementation verification coverage
- Verify the source structure and exact member/property shapes against FR-1 through FR-7 and FR-15.
- Verify the exact five seed records, ascending ordering, default camelCase serialization expectation,
  anonymous/no-input contract, and bare-array response requirements against FR-6 and FR-8 through
  FR-16.
- Verify `backendDemo.http`, unchanged weather behavior expectations, unchanged package references,
  and no new package/test-project scope against FR-17, FR-18, AC-12 through AC-14, and the decisions.
- Do not add an automated test project; the source specification explicitly defers that infrastructure
  and the repository currently has no test project. Runtime endpoint/Swagger checks belong to the
  separate execution workflow, not to this plan's validation command list.

### 8. Run the validation commands
- Run `dotnet build backendDemo.csproj --nologo` and require success with no errors or new warnings.
- Run `dotnet test backendDemo.sln --nologo` and require success; this is the configured solution test
  command and currently has no test project to execute.
- Do not run browser, Playwright, HTTP, or application-start commands as validation commands; the
  plan's runtime acceptance checks are documented in the acceptance criteria for the implementation
  workflow.

## Testing Strategy
### Unit Tests
- No unit or integration test project is added, per infrastructure decision ID-1 in the specification.
- Validate compile-time contracts through the build: nullable-safe model members, interface
  implementation, DI registration, endpoint extension invocation, and unchanged package references.
- Validate runtime behavior during the implementation workflow by calling `GET /employees` and
  checking status, content type, bare-array shape, exact count, exact records, ordering, ignored
  query values, anonymous access, and Swagger visibility as listed in the acceptance criteria.

### Edge Cases
- The endpoint has no accepted inputs; arbitrary query values such as `id=3&foo=bar` must not alter
  the five-record response.
- The fixed service cannot become empty through its public contract; if an empty sequence is ever
  supplied by a future implementation, the endpoint contract remains HTTP 200 with a bare `[]`, not
  404 or an envelope.
- Non-nullable model members must not produce compiler warnings under `<Nullable>enable</Nullable>`.
- The anonymous endpoint must work without credentials and must not accidentally acquire auth or
  authorization metadata.
- Existing `/weatherforecast` behavior and the exact two original package references must remain
  intact.

## Acceptance Criteria
- `dotnet build backendDemo.csproj --nologo` succeeds with no errors and no new warnings.
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and
  `Endpoints/EmployeeEndpoints.cs` exist, and `Employee` exposes exactly `Id`, `FirstName`,
  `LastName`, `Email`, and `JobTitle` with the specified types.
- `IEmployeeService` has one read-only collection-returning member, `EmployeeService` implements it,
  and the service is registered as a singleton in `Program.cs`.
- `GET http://localhost:5013/employees` returns HTTP 200 with `application/json`, a bare array of
  exactly five elements, IDs `1, 2, 3, 4, 5`, camelCase keys, and the exact values from the spec.
- The endpoint is anonymous, accepts no defined inputs, and `GET /employees?id=3&foo=bar` returns
  the same unfiltered five-element array.
- Endpoint registration is in `Endpoints/EmployeeEndpoints.cs`, uses the injected interface, has a
  name and OpenAPI metadata, and is invoked once from `Program.cs` after HTTPS redirection.
- Development Swagger lists the named `/employees` operation and can return the five records.
- `backendDemo.http` contains the employee request with `Accept: application/json` and the existing
  weather request remains present and unchanged.
- `/weatherforecast` still returns its five-element array and `WeatherForecast` remains declared in
  `Program.cs`.
- `backendDemo.csproj` still contains exactly the original `Microsoft.AspNetCore.OpenApi` and
  `Swashbuckle.AspNetCore` package references, with no new dependencies or test project.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

## Notes
- The source specification is fully resolved and has no open questions or external dependencies.
- The repository has no `README.md`; direct inspection of the project files and `.app_config.yaml`
  supplied the available conventions and validation commands.
- Runtime HTTP and Swagger checks are acceptance checks for the implementation/test workflow and are
  intentionally not included as validation commands because this backend-only plan does not create a
  UI or E2E artifact.
