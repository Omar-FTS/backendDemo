# feature: employee-read-api

## Metadata
adw_id: `e24af5a4`
document_description: `Employee Read API`

## Description
Implement the first non-template domain slice for this backend-only ASP.NET Core 8 minimal API by adding an `Employee` model, a seeded in-memory employee service behind an interface, and a new anonymous `GET /employees` endpoint mapped through an endpoint extension file instead of inline `Program.cs` logic. The endpoint must return a deterministic, bare JSON array of exactly five seeded employees in `Id` ascending order, while preserving the existing `/weatherforecast` behavior and project dependency footprint.

Complexity assessment: `medium` (new folder conventions, DI wiring, endpoint extraction, deterministic response contract).

## Objective
Deliver a stable read-only employee API contract (`GET /employees`) and establish reusable project structure conventions (`Models/`, `Services/`, `Endpoints/`) without adding new dependencies, auth, persistence, or extra endpoints.

## Problem Statement
The codebase is still the stock minimal API template and has no real domain resource, no service abstraction, and no folder organization for feature growth. Consumers cannot integrate with a realistic resource, and developers have no established implementation pattern for adding future models.

## Solution Statement
Introduce a minimal but production-shaped slice: a strict `Employee` domain model, singleton `IEmployeeService`/`EmployeeService` seeded in memory with exact values, and a dedicated endpoint registration extension that maps `GET /employees` with OpenAPI metadata. Keep behavior deterministic, anonymous, and array-only while keeping `Program.cs` changes constrained to DI registration and endpoint registration call.

## Code Patterns to Follow
Reference implementations:
- `Program.cs`: follow the existing minimal API mapping style used by `/weatherforecast`, especially chaining `.WithName(...)` and `.WithOpenApi()`.
- `Program.cs`: follow current DI registration and startup flow placement (`app.UseHttpsRedirection()` before endpoint mapping).
- `backendDemo.http`: follow existing request block formatting and `###` section separator style.
- `docs/spec/spec-employee-read-api.md`: treat FR-1..FR-18 and AC-1..AC-14 as the source of truth for exact fields, values, endpoint behavior, and non-goals.

## Relevant Files
Use these files to complete the task:

- `Program.cs` - add singleton DI registration and a single endpoint-extension mapping call; preserve existing weather endpoint.
- `backendDemo.http` - add the employee GET request block in existing format.
- `backendDemo.csproj` - verify package references remain unchanged and nullable settings remain satisfied.
- `.app_config.yaml` - use configured validation commands (`build`, `test`) and backend-only constraints.
- `docs/spec/spec-employee-read-api.md` - primary requirements and acceptance criteria to map implementation steps against.

### New Files
- `Models/Employee.cs` - define the five-field non-nullable employee model.
- `Services/IEmployeeService.cs` - define read-only service contract for retrieving employee collection.
- `Services/EmployeeService.cs` - implement immutable in-memory seed data and retrieval logic.
- `Endpoints/EmployeeEndpoints.cs` - define `MapEmployeeEndpoints` extension and `GET /employees` mapping.

## Implementation Plan
### Phase 1: Foundation
Create the new folder layout and domain contract files (`Models`, `Services`, `Endpoints`) and define the strict `Employee` type and service interface to lock in shape and nullability constraints before wiring.

### Phase 2: Core Implementation
Implement `EmployeeService` with a readonly, constructor-initialized seed collection of exactly five rows from the spec, and map `GET /employees` in `EmployeeEndpoints` to resolve data through `IEmployeeService` and return a bare ordered array with OpenAPI metadata.

### Phase 3: Integration
Register `IEmployeeService` as singleton and call `MapEmployeeEndpoints()` from `Program.cs`, update `backendDemo.http`, and verify existing `/weatherforecast` behavior and package references remain unchanged.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Baseline alignment and file scaffolding
- Confirm baseline constraints from `docs/spec/spec-employee-read-api.md` (FR-1..FR-18 and AC-1..AC-14) and backend-only constraints from `.app_config.yaml`.
- Create `Models/`, `Services/`, and `Endpoints/` directories with the four new source files listed in Relevant Files.

### 2. Implement the domain model and service contract
- Add `Employee` in `Models/Employee.cs` under `backendDemo.Models` with exactly five non-nullable members: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- Add `IEmployeeService` in `Services/IEmployeeService.cs` with one read-only retrieval member returning employees as a read-only sequence.
- Ensure model/contract choices compile cleanly under nullable enabled settings and do not introduce extra fields.

### 3. Implement seeded in-memory service behavior
- Implement `EmployeeService` in `Services/EmployeeService.cs` that satisfies `IEmployeeService` and initializes a readonly in-memory collection once.
- Seed exactly five employees using the exact FR-6 values, preserving deterministic `Id` ascending order.
- Ensure implementation performs no I/O, has no mutable external state, and exposes data only via the interface contract.

### 4. Implement endpoint extension and API contract
- Add `MapEmployeeEndpoints` extension in `Endpoints/EmployeeEndpoints.cs` to map `GET /employees` on the app builder type.
- Resolve data via injected `IEmployeeService` (no concrete `EmployeeService` dependency in handler).
- Return `200 OK` with a bare JSON array, keep endpoint anonymous, ignore extraneous query parameters by not binding any inputs, and apply `.WithName(...)` + `.WithOpenApi()`.

### 5. Wire application startup and developer affordance
- Update `Program.cs` to register `IEmployeeService` with singleton lifetime and call `MapEmployeeEndpoints()` once after HTTPS redirection.
- Keep `/weatherforecast` and `WeatherForecast` unchanged.
- Add the new `GET {{backendDemo_HostAddress}}/employees` block with `Accept: application/json` to `backendDemo.http` using the existing separator format.

### 6. Requirement-to-implementation verification pass
- Cross-check each FR (FR-1..FR-18) and AC (AC-1..AC-14) from `docs/spec/spec-employee-read-api.md` against concrete code locations before final validation.
- Verify no out-of-scope behavior was introduced (no auth, no persistence, no additional endpoints, no package additions).

### 7. Run validation commands
- Execute all commands in the Validation Commands section and confirm zero errors/regressions.

## Testing Strategy
### Unit Tests
- No dedicated test project currently exists in the solution; keep scope aligned with spec (no new test infrastructure in this task).
- Use deterministic implementation checks plus existing solution test command to ensure no regressions in current test baseline.
- During implementation review, validate endpoint contract determinism against FR-6/FR-10/FR-11/FR-13 through code-level assertions (fixed seed, fixed order, no bound inputs).

### Edge Cases
- `GET /employees` with extra query string parameters (for example `?id=3&foo=bar`) still returns the full unfiltered five-item array.
- Endpoint remains anonymous (no `401`/`403` behavior introduced by accidental auth attributes/middleware changes).
- Response remains a top-level JSON array, never an object envelope.
- Existing `/weatherforecast` response path remains operational and unchanged.
- Project dependencies remain exactly the same in `backendDemo.csproj`.

## Acceptance Criteria
- `Employee` model exists at `Models/Employee.cs` with exactly five non-nullable members: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- `IEmployeeService` and `EmployeeService` exist under `Services/` with a read-only retrieval contract and in-memory seeded implementation.
- Seed data matches exactly the five specified employee rows and values from FR-6.
- `IEmployeeService` is registered as singleton in `Program.cs`.
- `GET /employees` is mapped from `Endpoints/EmployeeEndpoints.cs` (not inline in `Program.cs`) and resolves data through `IEmployeeService`.
- Endpoint returns `200 OK` with a bare JSON array ordered by `Id` ascending and camelCase JSON keys.
- Endpoint remains anonymous and unaffected by unknown query string parameters.
- Endpoint registration includes `.WithName(...)` and `.WithOpenApi()` so it appears in Swagger.
- `backendDemo.http` contains a request block for `GET {{backendDemo_HostAddress}}/employees` with `Accept: application/json`.
- Existing `/weatherforecast` endpoint and `WeatherForecast` record remain intact and functional.
- `backendDemo.csproj` package references remain unchanged (`Microsoft.AspNetCore.OpenApi`, `Swashbuckle.AspNetCore`).

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

## Notes
- `README.md` was not present in this repository tree, so planning was based on `.app_config.yaml`, current source files, and `docs/spec/spec-employee-read-api.md`.
- No task attachments were present in the task document (`attachments: null`).
- `AGENTS.md`, `CLAUDE.md`, and `docs/tasks/conditional_docs.md` were not found in this repo, so no additional project-specific implementation policy files were added.
