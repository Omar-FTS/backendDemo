# feature: employee-read-api

## Metadata
adw_id: `5c63600d`
document_description: `Employee Read API` task document from `docs/spec/spec-employee-read-api.md`

## Description
Implement a first real domain slice for this ASP.NET Core 8 minimal API by introducing an `Employee` model, an in-memory employee service behind DI, and a read-only `GET /employees` endpoint. The endpoint must return a deterministic bare JSON array of five seeded employees, preserve default camelCase serialization, and follow the existing minimal API conventions already used by `/weatherforecast`.

## Objective
Deliver a clean, additive employee read API that gives consumers a stable endpoint and establishes reusable project structure conventions (`Models/`, `Services/`, `Endpoints/`) without adding dependencies, changing existing weather behavior, or introducing persistence/auth complexity.

## Problem Statement
The app is still template-level and only exposes `/weatherforecast` with inline types and endpoint logic. There is no domain model pattern, no service boundary, and no realistic resource for clients to consume.

## Solution Statement
Add a small, explicit vertical split for employees: a strict five-field `Employee` model, an `IEmployeeService` abstraction with singleton `EmployeeService` seeded in memory, and endpoint registration moved to a dedicated extension class. Wire DI + endpoint registration in `Program.cs`, keep weather untouched, and add an `.http` request block for local verification.

## Code Patterns to Follow
Reference implementations:
- `Program.cs`: existing minimal API mapping style (`MapGet(...).WithName(...).WithOpenApi()`) for consistency.
- `backendDemo.http`: existing request block and `###` separator format.
- `docs/spec/spec-employee-read-api.md`: authoritative FR/AC behavior, exact seed values, ordering, and constraints.

## Relevant Files
Use these files to complete the task:

- `docs/spec/spec-employee-read-api.md`: source requirements (FRs, ACs, architecture decisions).
- `.app_config.yaml`: canonical validation commands (`build` and `test`) and backend-only context.
- `Program.cs`: DI registration and single endpoint-extension invocation point while preserving weather endpoint behavior.
- `backendDemo.http`: add `/employees` request block in existing format.
- `backendDemo.csproj`: verify no package/dependency changes are introduced.

### New Files
- `Models/Employee.cs`: employee domain model with exactly five non-nullable members.
- `Services/IEmployeeService.cs`: service abstraction for read-only employee retrieval.
- `Services/EmployeeService.cs`: singleton in-memory seed implementation with exact five-record dataset.
- `Endpoints/EmployeeEndpoints.cs`: endpoint extension method that maps `GET /employees` using `IEmployeeService`.

## Implementation Plan
### Phase 1: Foundation
Define the domain contract and service boundary first: create `Employee` model and `IEmployeeService` so endpoint and DI wiring depend on stable abstractions, not concrete types.

### Phase 2: Core Implementation
Implement `EmployeeService` with immutable seeded records and add endpoint mapping in `EmployeeEndpoints.cs` to return deterministic ordered output (`Id` ascending) with `WithName` + `WithOpenApi` metadata.

### Phase 3: Integration
Register the service as singleton and call the employee endpoint extension from `Program.cs`, then update `backendDemo.http` and run project validation commands to confirm no regressions.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Create the employee domain model
- Add `Models/Employee.cs` under namespace `backendDemo.Models`.
- Define exactly these non-nullable properties: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- Ensure no extra fields/properties/methods are added to the model.

### 2. Introduce the employee service contract
- Add `Services/IEmployeeService.cs` with one member that returns the full employee collection as a read-only sequence of `Employee`.
- Keep the interface intentionally narrow (single list-all operation, no filters, no mutation methods).

### 3. Implement seeded singleton service
- Add `Services/EmployeeService.cs` implementing `IEmployeeService`.
- Store seed data in a readonly in-memory collection initialized once (constructor or readonly field initialization).
- Seed exactly five records with exact FR values and deterministic `Id` order 1..5.
- Return data without exposing mutable internals.

### 4. Add endpoint extension mapping
- Add `Endpoints/EmployeeEndpoints.cs` with a `MapEmployeeEndpoints(...)` extension method on the app builder/routing type used by the project.
- Map `GET /employees` with no declared inputs and resolve data via injected `IEmployeeService` only.
- Return `200 OK` JSON array directly (no envelope), preserve default camelCase serialization.
- Chain `.WithName(...)` and `.WithOpenApi()` to match existing endpoint discoverability.

### 5. Wire DI and endpoint registration in Program
- Update `Program.cs` to register `IEmployeeService` as singleton with `EmployeeService`.
- Invoke `MapEmployeeEndpoints()` with a single call after middleware setup, without inlining handler logic in `Program.cs`.
- Keep existing `/weatherforecast` endpoint and `WeatherForecast` record behavior unchanged.

### 6. Update developer request examples
- Append a new request block to `backendDemo.http` for `GET {{backendDemo_HostAddress}}/employees`.
- Include `Accept: application/json` and preserve existing file formatting conventions (`###` separator style).

### 7. Add regression checks for contract integrity
- Confirm no new NuGet dependencies were added in `backendDemo.csproj`.
- Confirm endpoint does not directly depend on concrete `EmployeeService` (abstraction-only usage).
- Confirm no broad pattern replacements/removals were performed outside the files listed in this plan.

### 8. Run validation commands
- Execute all commands listed in the `Validation Commands` section and ensure they pass without errors.

## Testing Strategy
### Unit Tests
- If an existing test project is available, add focused tests for service seed integrity (count, exact values, ordering) and endpoint response contract (status code, bare array shape).
- In this repository state, no automated test project exists and this task does not introduce new test infrastructure; rely on compile/test command regression checks already configured.

### Edge Cases
- Unrecognized query values on `/employees` (e.g., `?id=3&foo=bar`) do not alter output shape/count/order.
- Anonymous calls must not produce `401`/`403`.
- Empty collection behavior remains `200` + `[]` by contract if seed ever changes in future.
- JSON field names remain camelCase and include only `id`, `firstName`, `lastName`, `email`, `jobTitle`.

## Acceptance Criteria
- `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist with the intended responsibilities.
- `Employee` exposes exactly five non-nullable members: `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`.
- `IEmployeeService` exposes one read-only list-all member; `EmployeeService` implements it with exactly five seeded records matching spec values.
- `Program.cs` registers `IEmployeeService` as singleton and maps employee endpoints via a single extension call; no employee handler/seed is inlined there.
- `GET /employees` returns `200 OK` with a bare JSON array ordered by `id` ascending and camelCase keys.
- Endpoint behavior is unchanged by extra query parameters and remains anonymous.
- `backendDemo.http` contains a valid `/employees` request block.
- `/weatherforecast` behavior remains intact and package references remain unchanged.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

## Notes
- Complexity assessment: `medium` (new domain slice across multiple files with contract-level correctness requirements).
- `README.md` is not present in this repository; planning used `docs/spec/spec-employee-read-api.md` plus current project files as the authoritative context.
