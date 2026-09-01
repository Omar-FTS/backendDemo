# feature: employee-read-api

## Metadata
adw_id: `5557930b`
document_description: `Employee Read API`

## Description
Implement the first domain-backed API surface in this repository by introducing an `Employee` model, an in-memory employee service, and a dedicated endpoint registration module that exposes `GET /employees`. The plan preserves the existing minimal API template behavior (`/weatherforecast`) while establishing the project structure (`Models/`, `Services/`, `Endpoints/`) for future resources.

## Objective
Deliver a deterministic, read-only employee list endpoint that is wired through dependency injection, documented in the HTTP request file, and aligned with the existing minimal API/OpenAPI conventions so future domain slices can follow the same pattern.

## Problem Statement
The codebase currently exposes only the template weather endpoint and has no reusable pattern for domain models, services, or endpoint modules. API consumers cannot retrieve realistic business data, and developers lack a concrete structure to follow for additional resources.

## Solution Statement
Add a small layered implementation: define a strict `Employee` model, back it with a singleton `IEmployeeService` + `EmployeeService` using fixed seed data, map `GET /employees` in an endpoint extension class with `.WithName(...)` and `.WithOpenApi()`, and register everything from `Program.cs` with minimal, explicit changes.

## Code Patterns to Follow
Reference implementations:
- `Program.cs`: keep endpoint registration style consistent with existing `MapGet(...).WithName(...).WithOpenApi()` chaining.
- `Program.cs`: keep app bootstrap flow unchanged (`builder` setup, swagger in development, `UseHttpsRedirection`, then endpoint mappings).
- `backendDemo.http`: follow current request block formatting and `###` separator style.
- `docs/spec/spec-employee-read-api.md`: use FR/AC definitions as the source of truth for exact fields, seed values, and behavior.

## Relevant Files
Use these files to complete the task:

- `docs/spec/spec-employee-read-api.md` - authoritative requirements, decisions, and acceptance criteria that implementation must match exactly.
- `Program.cs` - add DI registration for `IEmployeeService` and call endpoint extension; keep `/weatherforecast` unchanged.
- `backendDemo.http` - add `/employees` request block in existing format.
- `backendDemo.csproj` - confirm target framework and package set remain unchanged (no new package additions).
- `.app_config.yaml` - source of validation commands (`build`, `test`) for implementation verification.

### New Files
- `Models/Employee.cs` - employee domain type with exactly five non-nullable members.
- `Services/IEmployeeService.cs` - abstraction for retrieving read-only employee collection.
- `Services/EmployeeService.cs` - singleton in-memory seeded implementation of `IEmployeeService`.
- `Endpoints/EmployeeEndpoints.cs` - endpoint mapping extension method for `GET /employees`.

## Implementation Plan
### Phase 1: Foundation
Create the domain and service contracts first so endpoint wiring is strongly typed and deterministic from the start.

### Phase 2: Core Implementation
Implement in-memory seed service and endpoint module, then wire DI and endpoint mapping in `Program.cs` with the minimum required edits.

### Phase 3: Integration
Add developer affordance request in `backendDemo.http`, verify weather endpoint remains intact, and run configured validation commands.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Establish domain model and folder structure
- Create `Models/Employee.cs` under namespace `backendDemo.Models`.
- Implement exactly five properties: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle` with non-nullable types.
- Avoid adding any extra fields or computed properties to satisfy FR-1/FR-2/FR-3 exactly.

### 2. Add service abstraction and deterministic in-memory data source
- Create `Services/IEmployeeService.cs` with one member returning a read-only employee sequence.
- Create `Services/EmployeeService.cs` implementing `IEmployeeService` and initialize a readonly in-memory collection once in constructor (or static readonly field used immutably).
- Seed exactly the five FR-6 employee rows with exact values and preserve ascending `Id` order in returned sequence.
- Ensure implementation performs no I/O, no DB access, and no mutable exposure of internal collection.

### 3. Implement endpoint module with OpenAPI metadata
- Create `Endpoints/EmployeeEndpoints.cs` with an extension method (for example `MapEmployeeEndpoints`) on the app builder type.
- Map `GET /employees` and resolve data through injected `IEmployeeService` only (no direct `EmployeeService` dependency, no inline seed duplication).
- Return `Results.Ok(...)` with a bare JSON array payload, preserving default camelCase serialization and `.WithName(...).WithOpenApi()` metadata.
- Keep endpoint anonymous and parameterless; unrecognized query string parameters must not affect behavior.

### 4. Wire DI and endpoint registration in application startup
- Update `Program.cs` to register `IEmployeeService` -> `EmployeeService` with singleton lifetime.
- Add one call to the employee endpoint extension method in the existing endpoint registration area.
- Do not refactor or alter existing `/weatherforecast` endpoint or `WeatherForecast` record.

### 5. Update developer request file and verify contract coverage
- Append a new request block in `backendDemo.http` for `GET {{backendDemo_HostAddress}}/employees` with `Accept: application/json` and `###` separator.
- Cross-check implementation against all FR-1..FR-18 and AC-1..AC-14 from `docs/spec/spec-employee-read-api.md`.
- Confirm no new NuGet packages were added and project remains `net8.0` with nullable enabled.

### 6. Run validation commands
- Execute all commands listed under `Validation Commands` and require zero errors.
- Address any compile/test regressions before considering the task complete.

## Testing Strategy
### Unit Tests
- Keep scope aligned with current project constraints (no existing test project in solution); do not introduce new test infrastructure in this task.
- Validate deterministic behavior through implementation checks: exact seed values, ordering, endpoint wiring through interface abstraction, and unchanged weather endpoint behavior.
- If a test project is introduced in a separate task later, add unit/integration coverage for `EmployeeService` output contract and `/employees` response contract.

### Edge Cases
- Requests with extra query params (for example `?id=3&foo=bar`) still return the same full 5-record array.
- Anonymous calls always return `200` (no auth challenge behavior).
- Empty collection fallback behavior remains `200` with `[]` (defensive contract expectation), though current seed is fixed at five records.
- `/weatherforecast` response contract remains unchanged after new endpoint wiring.

## Acceptance Criteria
- `Employee` model exists with exactly five required non-nullable members: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- `IEmployeeService` and `EmployeeService` exist, with singleton registration in `Program.cs` and exact five-record in-memory seed data.
- `GET /employees` returns `200 OK` with a bare JSON array ordered by `id` ascending and camelCase property names.
- Endpoint implementation uses injected `IEmployeeService` via endpoint module extension and is registered from `Program.cs` with `.WithName(...)` + `.WithOpenApi()`.
- `backendDemo.http` contains the employees request block, and existing `/weatherforecast` endpoint behavior remains intact.
- Build/test validation commands run cleanly with no regressions and no additional package dependencies.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

## Notes
- Complexity assessment: `medium` (new feature introducing first reusable domain/service/endpoint pattern).
- README check: no `README.md` exists in this repository; spec and current source files were used as the primary references.
- No `AGENTS.md`, `CLAUDE.md`, or `docs/tasks/conditional_docs.md` file exists in this repo.
- No document attachments were provided in `start-task.json` (`attachments: null`).
- Pattern scan baseline (for consistency checks): `Program.cs` (5 matches), `backendDemo.http` (1 match), `docs/spec/spec-employee-read-api.md` (12 matches) for `weatherforecast|WithOpenApi|MapGet|WeatherForecast`.
