# feature: Add Health Endpoint

## Metadata
adw_id: `1e7692ea`
document_description: `Add a GET /health endpoint to the ASP.NET Core API. Return HTTP 200 with JSON status healthy and preserve the existing employee and weatherforecast endpoints.`

## Description
Add an anonymous `GET /health` endpoint to the existing ASP.NET Core 8 minimal API. The endpoint must respond successfully with HTTP `200 OK` and a JSON object whose `status` property is exactly `healthy`. The change is additive and must not alter the behavior or registration of the existing employee and weatherforecast endpoints.

The current checkout contains the template `/weatherforecast` endpoint but does not contain an employee endpoint. Employee API implementation is not part of this task; employee preservation remains a non-regression constraint for the intended baseline or any concurrent employee work.

## Objective
Provide a lightweight health probe at `GET /health` that returns a deterministic JSON status response while keeping the API's existing endpoints and .NET 8 build configuration unchanged.

## Problem Statement
The API has no standard health URL that a caller or deployment monitor can request to determine whether the application process is responding. Consumers need a stable, unauthenticated endpoint with a simple machine-readable response.

## Solution Statement
Register one minimal-API `MapGet` route for `/health` in the existing application startup flow. Return an HTTP 200 result with the exact payload `{ "status": "healthy" }`, relying on ASP.NET Core's built-in JSON serialization and the existing anonymous pipeline. Leave existing endpoint mappings, middleware, package references, and domain behavior unchanged.

## Code Patterns to Follow
Reference implementations:
- `Program.cs:24-37` — existing minimal-API `MapGet` registration and endpoint metadata chaining.
- `Program.cs:10-17` — current HTTP pipeline ordering; add the health mapping without refactoring existing middleware.
- `backendDemo.csproj:1-14` — retain the existing `net8.0`, nullable, and package configuration with no new dependencies.

## Relevant Files
Use these files to complete the task:

- `Program.cs` — add the `/health` route at the existing endpoint-registration boundary; preserve `/weatherforecast`, `WeatherForecast`, and any employee registration present in the implementation baseline.
- `backendDemo.csproj` — confirm the endpoint requires no package or target-framework changes.
- `backendDemo.sln` — use the solution's existing test/build scope for validation; do not add test infrastructure unless implementation discovers an established test project.
- `.app_config.yaml` — provides the configured build and test commands: `dotnet build backendDemo.csproj --nologo` and `dotnet test backendDemo.sln --nologo`.

## Implementation Plan
### Phase 1: Foundation
- Confirm the existing minimal-API startup and middleware order in `Program.cs`.
- Define the exact response contract: anonymous `GET /health`, HTTP 200, `Content-Type: application/json`, and a single JSON property `status` with value `healthy`.
- Keep the implementation dependency-free and compatible with nullable-enabled .NET 8.

### Phase 2: Core Implementation
- Add one `MapGet("/health", ...)` registration in `Program.cs` using the existing minimal-API style.
- Return a JSON object with exactly `status: "healthy"`; do not add request parameters, authentication, persistence, diagnostics side effects, or extra response fields.
- Add endpoint metadata only if needed to match the existing route conventions, using the already configured OpenAPI services and no new package references.

### Phase 3: Integration
- Verify the new route is reachable through the existing pipeline and does not change middleware or endpoint ordering in a way that affects other routes.
- Verify `/weatherforecast` remains registered and operational.
- Verify an existing `/employees` route, if supplied by the target baseline or concurrent work, remains registered and operational; do not create or modify employee functionality as part of this task.
- Run the configured build and solution test commands.

## Step by Step Tasks
IMPORTANT: Execute every step in order, top to bottom.

### 1. Inspect the Existing Startup Contract
- Reconfirm `Program.cs`'s current middleware and route-registration order before editing.
- Record the existing `/weatherforecast` mapping and any `/employees` mapping as protected non-regression behavior.
- Confirm no authentication or authorization middleware requires special health-route configuration.

### 2. Add the Health Route
- Add a single anonymous `GET /health` minimal-API mapping in `Program.cs`.
- Return HTTP 200 with the exact JSON payload `{ "status": "healthy" }` and no additional fields or inputs.
- Do not refactor the weatherforecast endpoint, move `WeatherForecast`, alter employee behavior, change package references, or add persistence.

### 3. Add or Update Automated Coverage Only If Infrastructure Exists
- Inspect the solution for an existing test project before adding tests.
- If an established API test project exists, add a focused test asserting status 200, JSON content type, exact `status` value, and absence of authentication requirements; also assert protected existing routes as appropriate.
- If no test project exists, do not introduce a new test framework or project for this small additive endpoint; rely on the configured build/test checks and implementation-time endpoint verification.

### 4. Run Validation Commands
- Execute every command in the `Validation Commands` section.
- Confirm the implementation compiles cleanly and the configured solution test command completes without errors.
- Verify the final diff is limited to the health endpoint and any narrowly scoped established-test or developer-request changes.

## Testing Strategy
### Unit Tests
- No new unit-test project is planned because `backendDemo.sln` currently contains no test project and the endpoint has no standalone business logic.
- Where an existing API test harness is available, cover the exact HTTP status, JSON content type, exact payload, anonymous access, and preservation of existing route registrations.

### Edge Cases
- `GET /health` with no headers or credentials must still return 200 rather than 401 or 403.
- Unsupported query values such as `/health?probe=full` must not change the response because the route has no declared inputs.
- The response must remain a JSON object with lowercase `status` and value `healthy`; no text/plain response, null body, wrapper, or extra fields.
- Existing `/weatherforecast` behavior must remain available after the new mapping is added.
- Any existing `/employees` behavior must remain available after the new mapping is added; this checkout currently lacks that route, so implementation must not claim to add it under this task.

## Acceptance Criteria
- `GET /health` exists and is anonymous.
- A successful `GET /health` returns HTTP `200 OK`.
- The response has a JSON content type and the exact body `{ "status": "healthy" }` (property order and insignificant JSON whitespace do not affect correctness).
- The endpoint accepts no required route, query, header, or body parameters, and extra query values do not alter the healthy response.
- `GET /weatherforecast` remains registered and continues returning its existing forecast response without unrelated changes.
- An existing `GET /employees` endpoint, when present in the target baseline, remains registered and unchanged; no employee implementation is added to satisfy this health endpoint task.
- `backendDemo.csproj` remains targeted at `net8.0`, keeps nullable and implicit usings enabled, and gains no package references.
- `dotnet build backendDemo.csproj --nologo` completes successfully with no errors.
- `dotnet test backendDemo.sln --nologo` completes successfully.

## Validation Commands
Execute every command to validate the work is complete with zero regressions.

- `dotnet build backendDemo.csproj --nologo`
- `dotnet test backendDemo.sln --nologo`

No browser, Playwright, or E2E validation is required because `.app_config.yaml` identifies this repository as `backend-only` with `has_web_ui: false`.

## Notes
- `README.md`, `AGENTS.md`, `CLAUDE.md`, and `docs/tasks/conditional_docs.md` are not present in the inspected repository, so no additional repository-specific instructions or conditional documentation requirements apply.
- The task document refers to an existing employee endpoint, but the current checkout contains only `/weatherforecast`. Preserve any employee route supplied by the intended implementation baseline without broadening this plan into employee API work.
