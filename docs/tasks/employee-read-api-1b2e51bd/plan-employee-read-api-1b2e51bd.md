# feature: employee-read-api

## Metadata
adw_id: `1b2e51bd`
document_description: `Employee Read API task document from C:\Users\Omar Taladeh\.adw\projects\backendDemo-2de27c3c\agents\1b2e51bd\start-task.json (source ref: docs/spec/spec-employee-read-api.md)`

## Description
Implement the first real domain slice in this ASP.NET Core 8 minimal API by adding an `Employee` model, an in-memory singleton-backed `IEmployeeService`, and a `GET /employees` endpoint mapped through an endpoint extension file instead of inline `Program.cs` code. The endpoint must return a deterministic, bare JSON array of exactly five seeded employees in ascending `Id` order, anonymous access, OpenAPI metadata, and no dependency additions.

Complexity assessment: `medium` (new domain structure and endpoint wiring across multiple files, but no persistence/auth/test-infrastructure changes).

## Objective
Deliver a production-like read-only employee endpoint and folder conventions (`Models/`, `Services/`, `Endpoints/`) that satisfy FR-1 through FR-18 and AC-1 through AC-14, while preserving existing `/weatherforecast` behavior and keeping the implementation dependency-free.

## Problem Statement
The project currently exposes only the template `/weatherforecast` endpoint with no reusable domain/service/endpoint structure, so consumers cannot integrate against a realistic resource and developers lack a pattern for future models.

## Solution Statement
Add a minimal layered implementation: define a strict `Employee` model, expose seed data through `IEmployeeService`/`EmployeeService` (singleton), map `GET /employees` in `Endpoints/EmployeeEndpoints.cs` with `.WithName(...).WithOpenApi()`, wire everything from `Program.cs`, and update `backendDemo.http` for local verification.

## Code Patterns to Follow
Reference implementations:
- `Program.cs` existing minimal API mapping pattern (`MapGet(...).WithName(...).WithOpenApi()`) should be mirrored for the employees endpoint.
- `Program.cs` existing startup flow order (service registration before `builder.Build()`, endpoint mapping after `app.UseHttpsRedirection()`) should be preserved.
- `backendDemo.http` existing request-block format (`@host` variable + `GET` + `Accept` + `###`) should be reused for the new employee request block.

## Relevant Files
Use these files to complete the task:

- `docs/spec/spec-employee-read-api.md` - Source requirements and acceptance criteria to implement verbatim.
- `Program.cs` - Add DI registration for `IEmployeeService` and call endpoint extension; keep weather endpoint behavior unchanged.
- `backendDemo.http` - Add `GET /employees` request block in existing style.
- `backendDemo.csproj` - Ensure no new package references are introduced.
- `.app_config.yaml` - Use configured validation commands (`build` and `test`) for final verification.

### New Files
- `Models/Employee.cs` - Defines the 5-field employee model with non-nullable members only.
- `Services/IEmployeeService.cs` - Defines abstraction for returning the full employee collection.
- `Services/EmployeeService.cs` - Provides immutable in-memory seed data and list retrieval.
- `Endpoints/EmployeeEndpoints.cs` - Holds `MapEmployeeEndpoints` extension and `GET /employees` mapping.

## Implementation Plan
### Phase 1: Foundation
Create the domain model and service abstraction/implementation, including exact seed values and immutable in-memory storage, to establish the new folder conventions and data contract.

### Phase 2: Core Implementation
Create endpoint extension mapping for `GET /employees`, inject `IEmployeeService` into the handler, return `Results.Ok(...)` with a bare array ordered by `Id`, and apply `.WithName(...)` plus `.WithOpenApi()`.

### Phase 3: Integration
Wire DI and endpoint registration in `Program.cs`, update `backendDemo.http` request affordance, and verify no regressions to weather endpoint/package footprint.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Reconfirm requirements and invariants from spec
- Re-read `docs/spec/spec-employee-read-api.md` and extract implementation checklist for FR-1..FR-18 and AC-1..AC-14.
- Lock non-goals before coding: no auth, no DB/EF, no extra endpoint, no package additions, no weather refactor.

### 2. Add employee domain model
- Create `Models/Employee.cs` under namespace `backendDemo.Models`.
- Define only `Id`, `FirstName`, `LastName`, `Email`, and `JobTitle` with non-nullable types and no extra members.

### 3. Add service contract and deterministic seed implementation
- Create `Services/IEmployeeService.cs` with one method returning a read-only employee sequence.
- Create `Services/EmployeeService.cs` implementing `IEmployeeService` and initialize a readonly in-memory collection containing the exact 5 FR-6 records.
- Ensure service performs no I/O and no mutation after initialization.

### 4. Add endpoint extension for employee reads
- Create `Endpoints/EmployeeEndpoints.cs` with a `MapEmployeeEndpoints` extension for the app builder type.
- Map `GET /employees` handler that resolves data via injected `IEmployeeService` (not concrete service), returns HTTP 200 with bare JSON array, and keeps deterministic `Id` ascending order.
- Keep endpoint parameterless (ignores unrecognized query string values naturally) and anonymous.
- Annotate route with `.WithName(...)` and `.WithOpenApi()` matching existing weather endpoint conventions.

### 5. Wire startup and developer request file
- In `Program.cs`, register `IEmployeeService` with singleton lifetime and invoke `MapEmployeeEndpoints()` once after HTTPS redirection.
- Do not inline employee handler or seed data in `Program.cs`.
- Update `backendDemo.http` with a new `GET {{backendDemo_HostAddress}}/employees` block and `Accept: application/json` using existing separator formatting.

### 6. Regression guardrails and requirement traceability checks
- Confirm `/weatherforecast` route mapping and `WeatherForecast` record remain present and functionally unchanged.
- Confirm `backendDemo.csproj` package references remain exactly `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore`.
- Perform a quick FR/AC trace review to ensure each functional requirement is represented by code or configuration edits.

### 7. Run validation commands
- Execute the commands in the Validation Commands section and ensure all pass without errors.

## Testing Strategy
### Unit Tests
- Run existing solution test command (`dotnet test backendDemo.sln --nologo`) to ensure no regressions in current pipeline expectations.
- Because no test project exists yet, rely on build/test command pass plus code-level traceability against FR/AC for this scoped feature.

### Edge Cases
- Verify endpoint response remains a bare array even when extra query parameters are provided (e.g., `?id=3&foo=bar`) because filtering is out of scope.
- Verify serialized property casing is camelCase by using ASP.NET Core defaults and avoiding custom JSON options.
- Verify deterministic ordering remains `1..5` and data values exactly match FR-6 table.
- Verify anonymous access behavior remains (no auth middleware/policies introduced).

## Acceptance Criteria
- `Employee` model exists with exactly five non-nullable members (`Id`, `FirstName`, `LastName`, `Email`, `JobTitle`) and no extras.
- `IEmployeeService` + singleton `EmployeeService` exist, with immutable in-memory seed data exactly matching the five specified records.
- `GET /employees` is implemented via endpoint extension file, returns `200` and a bare JSON array ordered by `id` 1..5.
- Endpoint uses injected `IEmployeeService`, remains anonymous, and includes `.WithName(...)` and `.WithOpenApi()`.
- `Program.cs` contains only integration wiring for this feature (singleton registration + extension call) and no employee handler/seed logic.
- `backendDemo.http` contains the new employees request block in existing format.
- `/weatherforecast` endpoint and inline `WeatherForecast` record remain intact.
- `backendDemo.csproj` package list is unchanged (no new dependencies).
- Build and test validation commands complete successfully.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

## Notes
- `README.md` is not present in this repository root, so planning relied on the task document/spec plus current source files.
- `.app_config.yaml` was used as the source of truth for validation command selection.
