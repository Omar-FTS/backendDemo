# feature: employee-read-api

## Metadata
adw_id: `ac441cf1`
document_description: `Employee Read API task document from C:\Users\Omar Taladeh\.adw\projects\backendDemo-2de27c3c\agents\ac441cf1\start-task.json (source spec: C:\Users\Omar Taladeh\Desktop\flutter-test\backend\backendDemo\docs\spec\spec-employee-read-api.md)`

## Description
Implement a first real domain slice for this ASP.NET Core 8 minimal API by adding an `Employee` model, a singleton-backed in-memory service, and a dedicated endpoint module exposing `GET /employees`. The endpoint must return a bare JSON array with exactly five seeded employee records in deterministic `Id` order, using default camelCase serialization. The implementation must establish the project pattern for future domain work (`Models/`, `Services/`, `Endpoints/`), preserve the existing `/weatherforecast` behavior unchanged, and update `backendDemo.http` with an employee request block.

Complexity assessment: `medium` (new domain slice across multiple files with explicit contract requirements and integration constraints).

## Objective
Deliver a clean, additive, read-only employee API that is immediately consumable by clients, compiles cleanly under nullable reference rules, appears in Swagger, and sets a reusable structure for subsequent domain endpoints without adding infrastructure or dependencies.

## Problem Statement
The codebase is currently the default minimal API template with all logic in `Program.cs` and no domain/service modularity. Consumers do not have a realistic business endpoint, and developers lack an established implementation pattern for adding real resources.

## Solution Statement
Create a minimal but production-shaped vertical path: define `Employee` in `Models`, expose employee retrieval through `IEmployeeService` + `EmployeeService` in `Services`, register the service as singleton in DI, map `GET /employees` from an `Endpoints/EmployeeEndpoints.cs` extension method, and wire that extension from `Program.cs`. Keep output deterministic, anonymous, and unwrapped; keep all existing template behavior intact.

## Code Patterns to Follow
Reference implementations:
- `Program.cs` current minimal API style for endpoint mapping (`MapGet(...).WithName(...).WithOpenApi()`) and pipeline ordering (`UseHttpsRedirection()` before endpoint mapping).
- `backendDemo.http` existing request block format using `@backendDemo_HostAddress` and `###` separators.
- `backendDemo.csproj` constraints (`net8.0`, nullable enabled, no new package references for this task).

## Relevant Files
Use these files to complete the task:

- `docs/spec/spec-employee-read-api.md` - Primary source of FRs, architecture decisions, and acceptance criteria that implementation must satisfy.
- `Program.cs` - Add DI registration and endpoint wiring only; keep `/weatherforecast` and `WeatherForecast` unchanged.
- `backendDemo.http` - Add the new employee request block in existing style.
- `backendDemo.csproj` - Verify no dependency additions or target/runtime setting drift.
- `.app_config.yaml` - Source of validation commands (`build`, `test`) to run at completion.

### New Files
- `Models/Employee.cs` - Employee domain model with exactly five non-nullable members.
- `Services/IEmployeeService.cs` - Service abstraction exposing read-only employee retrieval.
- `Services/EmployeeService.cs` - Singleton in-memory seeded implementation with exact required records.
- `Endpoints/EmployeeEndpoints.cs` - Endpoint extension method that maps `GET /employees`.

## Implementation Plan
### Phase 1: Foundation
Define the domain contract and service abstraction structure so endpoint code depends on interfaces and project folder conventions are established.

### Phase 2: Core Implementation
Implement deterministic in-memory employee seed data and the `GET /employees` endpoint module that returns the exact contract-required payload and metadata.

### Phase 3: Integration
Wire service registration and endpoint mapping in `Program.cs`, update developer request tooling (`backendDemo.http`), and run configured validation commands to confirm no regressions.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Create the employee domain model
- Add `Models/Employee.cs` in namespace `backendDemo.Models`.
- Implement exactly five public non-nullable properties: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- Avoid adding any extra fields or computed properties to preserve API contract strictness.

### 2. Add service contract and seeded implementation
- Add `Services/IEmployeeService.cs` with one member returning a read-only employee sequence (e.g., `IReadOnlyList<Employee>` or equivalent read-only enumerable contract).
- Add `Services/EmployeeService.cs` implementing `IEmployeeService` with a constructor-initialized `readonly` in-memory collection.
- Seed exactly five records with exact FR values and ensure retrieval is deterministic in ascending `Id` order.

### 3. Add endpoint extension module
- Add `Endpoints/EmployeeEndpoints.cs` with an extension method (e.g., `MapEmployeeEndpoints`) on the app builder type used by minimal APIs.
- Map `GET /employees` through injected `IEmployeeService` (no direct `EmployeeService` dependency, no inline duplicated seed data).
- Return `Results.Ok(...)` (or equivalent) with a bare JSON array and annotate with `.WithName(...)` + `.WithOpenApi()`.

### 4. Integrate endpoint and DI in Program.cs
- Register `IEmployeeService` to `EmployeeService` with singleton lifetime.
- Invoke the employee endpoint extension from `Program.cs` with a single mapping call after `app.UseHttpsRedirection()`.
- Keep existing `/weatherforecast` endpoint and `WeatherForecast` declaration untouched.

### 5. Update API request examples
- Append a new `GET {{backendDemo_HostAddress}}/employees` block to `backendDemo.http`.
- Include `Accept: application/json` and preserve file separator/format conventions.

### 6. Run validation commands and complete regression checks
- Execute all commands listed in `## Validation Commands` and resolve any failures.
- Confirm no unintended `backendDemo.csproj` dependency changes and no edits beyond planned files.

## Testing Strategy
### Unit Tests
- Do not add a new test project in this task (explicitly out of scope in the source spec).
- Rely on repository validation commands to ensure the code compiles and existing test invocation still passes.
- Verify endpoint contract behavior during implementation with targeted local API checks (outside this plan's validation command list).

### Edge Cases
- `GET /employees` with unexpected query parameters (e.g., `?id=3&foo=bar`) still returns the same full 5-item array.
- Endpoint remains anonymous and never requires auth headers (`401`/`403` are not introduced).
- Response remains a top-level array with camelCase keys, not an envelope object.
- Output ordering remains `Id` ascending and values remain exact even if internal storage order changes later.

## Acceptance Criteria
- `Employee` model exists with exactly `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`, all non-nullable where applicable.
- `IEmployeeService` + `EmployeeService` exist, with singleton registration and exact five-record seeded in-memory data set.
- `GET /employees` returns HTTP 200 and a bare JSON array with five employees matching required values and ascending `id` order.
- Endpoint uses `IEmployeeService` abstraction, has `.WithName(...)` and `.WithOpenApi()`, and is declared outside `Program.cs` in endpoint extension form.
- `backendDemo.http` includes the employee GET request block in existing style.
- `/weatherforecast` behavior and `WeatherForecast` declaration remain intact.
- No new NuGet packages are added and project still builds/tests successfully via configured commands.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

Use validation commands from `.app_config.yaml` if available:
- Run `commands.build` from .app_config.yaml (if set) - build check
- Run `commands.test` from .app_config.yaml (if set) - run tests
- Run `commands.lint` from .app_config.yaml (if set) - code quality
- Run `commands.type_check` from .app_config.yaml (if set) - type check
- If no .app_config.yaml, discover validation commands from the app's project files
- IMPORTANT: No browser commands here - Playwright/`playwright-cli`/HTTP probes against the running app belong to `test_e2e`.

## Notes
- `README.md` was not present in this repository tree; planning was based on `docs/spec/spec-employee-read-api.md`, existing source files, and `.app_config.yaml`.
- The task document had no attachments (`attachments: null`), so no external artifacts were required for planning.
