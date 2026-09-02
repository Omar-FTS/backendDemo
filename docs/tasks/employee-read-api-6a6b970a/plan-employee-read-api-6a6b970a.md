# feature: employee-read-api

## Metadata
adw_id: `6a6b970a`
document_description: `Employee Read API`

## Description
This task introduces the first non-template domain slice in the ASP.NET Core minimal API by adding an Employee read endpoint backed by an in-memory singleton service. The current app only exposes `/weatherforecast` inline in `Program.cs`; this change establishes the project structure for future features (`Models/`, `Services/`, `Endpoints/`) while delivering a deterministic `GET /employees` contract for API consumers.

Complexity: `medium` (new model, service abstraction, endpoint module, DI wiring, and contract-level response constraints).

## Objective
Deliver a production-quality, read-only `GET /employees` endpoint that returns a deterministic bare JSON array of five seeded employees, implemented through dependency injection and endpoint extension wiring, while preserving existing `/weatherforecast` behavior and current project dependencies.

## Problem Statement
The project is still at template state with all behavior in `Program.cs`, no domain folders, and no reusable API pattern. Consumers have no realistic resource to integrate with, and developers have no reference implementation for adding domain slices consistently.

## Solution Statement
Add a minimal but complete vertical path for Employees: define a strict `Employee` model, introduce `IEmployeeService` + `EmployeeService` with immutable seed data, expose `GET /employees` through `MapEmployeeEndpoints()`, register the service as singleton in `Program.cs`, and add a request block in `backendDemo.http`. Keep JSON serialization defaults and preserve existing endpoints untouched.

## Code Patterns to Follow
Reference implementations:
- `Program.cs`: follow existing minimal API mapping style with `.WithName(...).WithOpenApi()` and keep top-level bootstrapping concise.
- `Program.cs`: keep endpoint registration in one call site from startup (same shape as existing weather endpoint registration location after `UseHttpsRedirection`).
- `backendDemo.http`: follow existing HTTP request block format and `###` separators.
- `docs/spec/spec-employee-read-api.md`: treat FR-1..FR-18 and AC-1..AC-14 as authoritative contract and verification scope.

## Relevant Files
Use these files to complete the task:

- `docs/spec/spec-employee-read-api.md` - Source requirements, architecture decisions, and acceptance criteria that implementation must satisfy exactly.
- `Program.cs` - Add DI registration for `IEmployeeService` and invoke `MapEmployeeEndpoints()` without inlining employee handler logic.
- `backendDemo.http` - Add a new `GET /employees` request block in existing format.
- `backendDemo.csproj` - Verify no package/dependency changes are introduced.
- `backendDemo.sln` - Used by the existing test command (`dotnet test backendDemo.sln --nologo`).
- `.app_config.yaml` - Source of validation commands for build and test checks.

### New Files
- `Models/Employee.cs` - Employee model with exactly five non-nullable properties.
- `Services/IEmployeeService.cs` - Service abstraction exposing read-only employee collection retrieval.
- `Services/EmployeeService.cs` - Singleton in-memory implementation containing exact five-record seed data.
- `Endpoints/EmployeeEndpoints.cs` - Endpoint extension method that maps `GET /employees` with OpenAPI metadata.

## Implementation Plan
### Phase 1: Foundation
- Create folders/files for model and service abstractions.
- Define strict `Employee` shape (only required properties, non-nullable, no extras).
- Implement service contract and immutable in-memory seed list with exact values from FR-6.

### Phase 2: Core Implementation
- Add endpoint extension module in `Endpoints/EmployeeEndpoints.cs`.
- Map `GET /employees` to resolve `IEmployeeService` from DI and return `Results.Ok(...)` with bare array semantics.
- Ensure operation metadata is present via `.WithName("GetEmployees")` and `.WithOpenApi()`.

### Phase 3: Integration
- Register `IEmployeeService` as singleton in startup.
- Wire endpoint registration from `Program.cs` with a single extension call.
- Add `.http` request block and run project validation commands from `.app_config.yaml`.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Validate scope and baseline constraints
- Confirm `docs/spec/spec-employee-read-api.md` FR/AC list is the implementation contract and no out-of-scope expansion is included.
- Confirm repository has no README/agent-rule files to apply beyond existing codebase conventions.
- Keep scope additive only; do not refactor `/weatherforecast` or introduce new dependencies.

### 2. Add Employee domain model
- Create `Models/Employee.cs` under namespace `backendDemo.Models`.
- Define exactly five non-nullable members: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- Ensure no additional properties/computed fields are added.

### 3. Add Employee service abstraction and implementation
- Create `Services/IEmployeeService.cs` with one read method returning a read-only sequence of `Employee`.
- Create `Services/EmployeeService.cs` implementing `IEmployeeService` with a readonly in-memory collection initialized once.
- Seed exactly five records with exact FR-6 values and preserve deterministic `Id` ascending order.

### 4. Add endpoint extension for employees
- Create `Endpoints/EmployeeEndpoints.cs` with an extension method (for example, `MapEmployeeEndpoints`) on the route builder/app type used by the project.
- Map `GET /employees` with no route/query/body inputs and resolve data via injected `IEmployeeService` only.
- Return `200 OK` and a bare JSON array in camelCase property names (default serializer behavior), then apply `.WithName(...)` and `.WithOpenApi()`.

### 5. Integrate endpoint and DI wiring in startup
- Update `Program.cs` to register `IEmployeeService` as singleton.
- Add one call to map employee endpoints (no inline handler, no local seed data in startup).
- Keep `/weatherforecast` endpoint and `WeatherForecast` record behavior unchanged.

### 6. Update developer affordance and requirement traceability
- Add `GET {{backendDemo_HostAddress}}/employees` request block with `Accept: application/json` in `backendDemo.http`, using existing separator format.
- Perform a spec traceability pass to confirm FR-1..FR-18 and AC-1..AC-14 are represented by implemented changes.
- Preserve package references in `backendDemo.csproj` unchanged.

### 7. Run validation commands
- Execute all required validation commands listed in `## Validation Commands` and confirm they pass without errors.

## Testing Strategy
### Unit Tests
- Do not add a new test project in this task (explicitly out of scope in the source spec).
- If an existing test project is already present in the implementation branch, add/adjust tests for service output shape and endpoint contract; otherwise rely on existing repository validation commands.

### Edge Cases
- `GET /employees` with unknown query parameters (for example `?id=3&foo=bar`) still returns the same full unfiltered array.
- Endpoint remains anonymous (no `401`/`403` behavior introduced by accidental auth middleware changes).
- Response stays a top-level array (not wrapped object), with deterministic ordering `1..5`.
- Existing `/weatherforecast` endpoint remains functional and unmodified.

## Acceptance Criteria
- AC-1: `dotnet build backendDemo.csproj --nologo` succeeds with no errors and no new warnings.
- AC-2: `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist and follow required responsibilities.
- AC-3: Employee model has exactly five members: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`, all non-nullable where applicable.
- AC-4: `IEmployeeService` is registered as singleton in `Program.cs`.
- AC-5: `GET /employees` exists and returns HTTP 200 with JSON body.
- AC-6: Response is a bare JSON array (no wrapper envelope) ordered by `id` ascending `1,2,3,4,5`.
- AC-7: Each item contains camelCase keys `id`, `firstName`, `lastName`, `email`, `jobTitle` and values matching the exact seed table.
- AC-8: Endpoint resolves data through `IEmployeeService` abstraction (no direct concrete/new seed list inside endpoint handler/startup).
- AC-9: Endpoint accepts no required inputs; unknown query parameters do not alter output.
- AC-10: Endpoint registration lives in `Endpoints/EmployeeEndpoints.cs`, includes `.WithName(...)` and `.WithOpenApi()`, and is invoked from `Program.cs` via one mapping call.
- AC-11: `backendDemo.http` contains the new employees request block in existing format.
- AC-12: Existing `/weatherforecast` endpoint and inline `WeatherForecast` record remain working and unchanged in intent.
- AC-13: No new NuGet package references are added to `backendDemo.csproj`.
- AC-14: `dotnet test backendDemo.sln --nologo` completes successfully.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

```bash
dotnet build backendDemo.csproj --nologo
dotnet test backendDemo.sln --nologo
```

Use validation commands from `.app_config.yaml` if available:
- Run `commands.build` from .app_config.yaml (if set) - build check
- Run `commands.test` from .app_config.yaml (if set) - run tests
- Run `commands.lint` from .app_config.yaml (if set) - code quality
- Run `commands.type_check` from .app_config.yaml (if set) - type check
- If no .app_config.yaml, discover validation commands from the app's project files
- IMPORTANT: No browser commands here - Playwright/`playwright-cli`/HTTP probes against the running app belong to `test_e2e`.

## Notes
- README is not present in this repository, so planning relied on the task document, spec file, and current codebase state.
- No attachments were provided in the task document (`attachments: null`).
