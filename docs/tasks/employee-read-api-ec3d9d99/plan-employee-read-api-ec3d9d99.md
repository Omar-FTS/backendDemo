# feature: Employee Read API

## Metadata
adw_id: `ec3d9d99`
document_description: `Employee Read API — spec at docs/spec/spec-employee-read-api.md. Add an Employee domain model and a single read-only GET /employees endpoint to the backendDemo ASP.NET Core 8 minimal API, served from a fixed in-memory seed list behind an injected IEmployeeService, establishing the Models/ + Services/ + Endpoints/ folder conventions for later domain models.`

## Description

`backendDemo` is currently an unmodified ASP.NET Core 8 minimal API template. `Program.cs` (41 lines) holds the entire app: Swagger wiring, `app.UseHttpsRedirection()`, an inline `summaries` array, a single inline `app.MapGet("/weatherforecast", ...)` handler chained with `.WithName("GetWeatherForecast").WithOpenApi()`, and an `internal record WeatherForecast` declared at the bottom of the file. There are no folders, no namespaces, no domain models, no service layer, and no persistence. `backendDemo.csproj` targets `net8.0` with `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>`, and references exactly two packages: `Microsoft.AspNetCore.OpenApi` 8.0.22 and `Swashbuckle.AspNetCore` 6.6.2.

This task adds the project's first real domain model, `Employee`, plus a single read-only endpoint `GET /employees` that returns all five seeded employees as a bare JSON array ordered by `Id` ascending. Data comes from a fixed in-memory seed list held in an `EmployeeService` registered as a **singleton** behind an `IEmployeeService` interface. Endpoint registration is extracted into an extension method in `Endpoints/EmployeeEndpoints.cs`, so `Program.cs` grows by exactly two lines.

Because this is the first domain model, the structure it establishes (`Models/`, `Services/`, `Endpoints/`, namespace `backendDemo.*`) is the precedent every subsequent model inherits. The existing `/weatherforecast` endpoint and `WeatherForecast` record must be left completely untouched.

## Objective

When this plan is complete:

1. `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` exist with the exact shapes specified below.
2. `dotnet build backendDemo.csproj --nologo` succeeds with zero errors and zero new warnings, with no new `PackageReference` entries.
3. `GET http://localhost:5013/employees` returns `200 OK`, `Content-Type: application/json`, and a bare 5-element JSON array with camelCase keys, ordered by `id` 1→5, matching the FR-6 seed table value-for-value.
4. `Program.cs` contains only two new lines (the singleton DI registration and the `MapEmployeeEndpoints()` call) and no employee handler body or seed data.
5. `backendDemo.http` contains a working `GET {{backendDemo_HostAddress}}/employees` block.
6. `/weatherforecast` still works and `WeatherForecast` is still declared in `Program.cs`.

## Problem Statement

The project is a stock minimal API template with no domain model, no service layer, and no folder structure. Two concrete problems follow:

1. **No resource to integrate against.** The only endpoint, `/weatherforecast`, returns randomized synthetic weather data regenerated on every call. A consumer (the sibling Flutter client) has no realistic, deterministic resource to read, display, or assert against.
2. **No established pattern.** There is no worked example of how a model, its data source, and its endpoint should be organized in this codebase. Every future contributor would have to invent the structure, and the natural path of least resistance — appending inline to `Program.cs` the way `WeatherForecast` does — makes `Program.cs` grow monotonically with each new model.

## Solution Statement

Add a narrow, read-only employee resource using a three-layer split that is small enough to review in one sitting and structural enough to serve as the template for later models:

- **`Models/Employee.cs`** — an `Employee` type in namespace `backendDemo.Models` with exactly five non-nullable members: `Id` (`int`), `FirstName`, `LastName`, `Email`, `JobTitle` (all `string`). A positional `record` is the natural fit: it is immutable by default, satisfies non-nullability without `required`/initializer ceremony under `<Nullable>enable</Nullable>`, and mirrors the existing `WeatherForecast` record style already in the file.
- **`Services/IEmployeeService.cs`** — `IEmployeeService` in namespace `backendDemo.Services` declaring a single member returning `IReadOnlyList<Employee>`.
- **`Services/EmployeeService.cs`** — `EmployeeService` implementing it with a `private readonly IReadOnlyList<Employee>` field initialized once at construction with the five verbatim FR-6 records in `Id` order. No I/O, no database, no mutation path.
- **`Endpoints/EmployeeEndpoints.cs`** — a static class with a `MapEmployeeEndpoints(this WebApplication app)` extension method that maps `GET /employees`, takes `IEmployeeService` as a handler parameter (DI-injected), returns the collection directly, and chains `.WithName("GetEmployees").WithOpenApi()` to match the `GetWeatherForecast` registration style.
- **`Program.cs`** — exactly two added lines: `builder.Services.AddSingleton<IEmployeeService, EmployeeService>();` in the service-registration block, and `app.MapEmployeeEndpoints();` after `app.UseHttpsRedirection()`.
- **`backendDemo.http`** — one added request block following the file's existing `###`-separated format.

Ordering by `Id` ascending is guaranteed structurally by seeding the list in `Id` order (1→5) and returning it unmodified — the seed collection is immutable, so insertion order *is* `Id` order permanently. No new NuGet packages, no serializer configuration (ASP.NET Core's default `JsonSerializerDefaults.Web` already produces camelCase, which is why `/weatherforecast` already emits `temperatureC`), no auth, no controllers.

## Code Patterns to Follow

Reference implementations, all in the existing `Program.cs`:

- **`Program.cs:26-36` — endpoint registration style.** `app.MapGet("/weatherforecast", () => {...}).WithName("GetWeatherForecast").WithOpenApi();`. The new endpoint must use the identical `.WithName(...).WithOpenApi()` chain (FR-16) so it surfaces in the Development Swagger UI with a named operation id. Note the mapping sits *after* `app.UseHttpsRedirection()` (`Program.cs:18`) — place `app.MapEmployeeEndpoints()` in the same region (FR-15, Do's).
- **`Program.cs:40-43` — record declaration style.** `internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)`. `Employee` should follow the same positional-record idiom, but `public` (it is referenced across files/folders) and with all five members non-nullable (no `?`).
- **`Program.cs:5-6` — service registration style.** `builder.Services.AddEndpointsApiExplorer(); builder.Services.AddSwaggerGen();`. Add the singleton registration in this same block, before `var app = builder.Build();`.
- **Returning a collection directly from a handler** — the `/weatherforecast` handler returns `forecast` (a `WeatherForecast[]`) directly rather than wrapping it in `Results.Ok(...)`. The employee handler should likewise return the collection directly, which yields `200` + JSON array (FR-8, FR-9).
- **Default camelCase JSON** — `/weatherforecast` already serializes as `{"date":...,"temperatureC":...,"summary":...}` with no serializer configuration. Do **not** add `JsonSerializerOptions` anywhere (FR-11, Do's).
- **`backendDemo.http` existing block** — `GET {{backendDemo_HostAddress}}/weatherforecast/` followed by `Accept: application/json`, blank line, then `###`. Mirror this exactly for the employees block (FR-17).

## Relevant Files

Use these files to complete the task:

- **`docs/spec/spec-employee-read-api.md`** — the source spec. Authoritative for the FR-6 seed table (exact values), all 18 FRs, 14 ACs, the Do's and Don'ts list, and the Out of Scope list. Read it before writing any code; the seed values must be copied verbatim, not retyped from memory.
- **`Program.cs`** — modified. Two lines added: the `AddSingleton<IEmployeeService, EmployeeService>()` registration and the `app.MapEmployeeEndpoints()` call. Everything else — the `summaries` array, the `/weatherforecast` mapping, the `WeatherForecast` record — must be byte-for-byte unchanged (FR-18, AC-13, Don'ts).
- **`backendDemo.http`** — modified. One request block appended for `GET /employees` (FR-17, AC-12).
- **`backendDemo.csproj`** — read-only reference. Confirms `net8.0`, `<Nullable>enable</Nullable>` (drives FR-2: no nullable warnings), and `<ImplicitUsings>enable</ImplicitUsings>` (so `System.Collections.Generic`, `System.Linq`, and the ASP.NET Core web usings are already in scope — do not add redundant `using` directives for them). **Must not be edited** — the `<ItemGroup>` must still contain exactly the two original `PackageReference` entries (AC-14, Don'ts).
- **`Properties/launchSettings.json`** — read-only reference. Confirms the app listens on `http://localhost:5013` under the `http` profile with `ASPNETCORE_ENVIRONMENT=Development` and `launchUrl: swagger`. Source of the URLs used in the E2E spec.
- **`.app_config.yaml`** (repo root and ADW data dir) — read-only reference. Source of the build/test validation commands and the backend port (5013). Declares `app_type: backend-only`, `has_web_ui: false`, `lint: null`, `type_check: null`.
- **`appsettings.json` / `appsettings.Development.json`** — read-only reference. Confirms default logging config; no changes needed (ID-4).

Notes on project conventions: there is **no** `README.md`, **no** `AGENTS.md`, **no** `CLAUDE.md`, and **no** `docs/tasks/conditional_docs.md` in this repository, so there are no additional project coding-rule documents to follow beyond the spec's Do's and Don'ts. Conventions must therefore be inferred from `Program.cs` as described in `Code Patterns to Follow`.

### New Files

- **`Models/Employee.cs`** — the `Employee` type, namespace `backendDemo.Models`, exactly five non-nullable members (FR-1, FR-2, FR-3).
- **`Services/IEmployeeService.cs`** — the `IEmployeeService` abstraction, namespace `backendDemo.Services`, one member returning `IReadOnlyList<Employee>` (FR-4).
- **`Services/EmployeeService.cs`** — the in-memory implementation, namespace `backendDemo.Services`, `readonly` seed collection with the five verbatim FR-6 records (FR-5, FR-6).
- **`Endpoints/EmployeeEndpoints.cs`** — static class with the `MapEmployeeEndpoints` extension method, namespace `backendDemo.Endpoints` (FR-15, FR-16).
- **`docs/tasks/employee-read-api-ec3d9d99/e2e-employee-read-api-ec3d9d99.md`** — E2E validation spec covering every runtime acceptance criterion (AC-3 through AC-13). Created by `/implement`; executed by the separate `test_e2e` pipeline step, **not** during implementation. Structure: User Story, Test Steps (HTTP probes against `http://localhost:5013` plus `playwright-cli` steps for the Swagger UI check in AC-11), Success Criteria, and screenshot capture points at the Swagger UI operation list and the "Try it out" response panel.

## Implementation Plan

### Phase 1: Foundation

Establish the folder structure and the data layer with no wiring yet — these compile standalone and are the pieces later domain models will copy:

1. Create `Models/` and add `Employee.cs`. This is the contract everything else references, so it lands first.
2. Create `Services/` and add `IEmployeeService.cs` (the abstraction the endpoint will depend on) then `EmployeeService.cs` (the in-memory implementation carrying the FR-6 seed data).

At the end of this phase the project still builds and behaves identically at runtime — the new types exist but nothing resolves them.

### Phase 2: Core Implementation

Add the HTTP surface:

3. Create `Endpoints/` and add `EmployeeEndpoints.cs` with the `MapEmployeeEndpoints(this WebApplication app)` extension method. The handler takes `IEmployeeService` as a parameter (minimal APIs resolve non-route, non-body complex parameters from DI automatically), returns `service.GetAll()` directly, and chains `.WithName("GetEmployees").WithOpenApi()`.

At the end of this phase the endpoint exists as code but is not reachable — nothing calls the extension method.

### Phase 3: Integration

Wire it into the host and expose it to developers:

4. Add the two `Program.cs` lines: the singleton DI registration in the services block, and the `app.MapEmployeeEndpoints()` call after `app.UseHttpsRedirection()`.
5. Append the `GET /employees` block to `backendDemo.http`.
6. Author the E2E validation spec, then run the static validation commands.

## Step by Step Tasks

IMPORTANT: Execute every step in order, top to bottom.

### 1. Re-read the spec and confirm the baseline

- Read `docs/spec/spec-employee-read-api.md` in full — in particular the FR-6 seed table, the Do's and Don'ts, and the Out of Scope list.
- Read `Program.cs`, `backendDemo.csproj`, and `backendDemo.http` to confirm they match the baseline described in this plan.
- Run `dotnet build backendDemo.csproj --nologo` once before changing anything and record the warning count, so "no *new* warnings" (AC-1) can be judged against a real baseline rather than assumed.

### 2. Create `Models/Employee.cs`

- Create the `Models/` directory.
- Create `Models/Employee.cs` with namespace `backendDemo.Models` and a public positional record with exactly five non-nullable members, in this order: `Id` (`int`), `FirstName` (`string`), `LastName` (`string`), `Email` (`string`), `JobTitle` (`string`).

  ```csharp
  namespace backendDemo.Models;

  public record Employee(int Id, string FirstName, string LastName, string Email, string JobTitle);
  ```

- Do **not** add any sixth member — no `FullName`, `DisplayName`, `Department`, `HireDate`, `Salary`, or `PhoneNumber` (FR-3). A computed property counts as an extra member and is prohibited.
- Do **not** mark any member nullable (`string?`) — all five are non-nullable (FR-2). The positional-record form satisfies this without warnings because the compiler-generated constructor requires every value.
- Do not add `using` directives; `ImplicitUsings` covers everything needed here.

### 3. Create `Services/IEmployeeService.cs`

- Create the `Services/` directory.
- Create `Services/IEmployeeService.cs` with namespace `backendDemo.Services` and a single-member interface (FR-4):

  ```csharp
  using backendDemo.Models;

  namespace backendDemo.Services;

  public interface IEmployeeService
  {
      IReadOnlyList<Employee> GetAll();
  }
  ```

- Use `IReadOnlyList<Employee>` as the return type: it is a read-only sequence as FR-4 requires, and unlike `IEnumerable<Employee>` it preserves the documented positional ordering (AC-5) in the contract itself rather than only by convention.
- Add no second member — no `GetById`, no `Count`, no `Add` (Out of Scope, AD-2).
- Do not layer a repository or unit-of-work abstraction underneath this interface (Don'ts).

### 4. Create `Services/EmployeeService.cs`

- Create `Services/EmployeeService.cs` with namespace `backendDemo.Services`, implementing `IEmployeeService` (FR-5).
- Hold the seed data in a `private readonly IReadOnlyList<Employee>` field initialized once at construction (a field initializer counts as "initialized once at construction"). `GetAll()` returns that field directly.

  ```csharp
  using backendDemo.Models;

  namespace backendDemo.Services;

  public class EmployeeService : IEmployeeService
  {
      private readonly IReadOnlyList<Employee> _employees = new List<Employee>
      {
          new(1, "Ada",       "Lovelace", "ada.lovelace@example.com",       "Software Engineer"),
          new(2, "Grace",     "Hopper",   "grace.hopper@example.com",       "Engineering Manager"),
          new(3, "Alan",      "Turing",   "alan.turing@example.com",        "Principal Engineer"),
          new(4, "Katherine", "Johnson",  "katherine.johnson@example.com",  "Data Analyst"),
          new(5, "Linus",     "Torvalds", "linus.torvalds@example.com",     "Platform Engineer"),
      }.AsReadOnly();

      public IReadOnlyList<Employee> GetAll() => _employees;
  }
  ```

- Copy the five records **verbatim** from the FR-6 table in the spec — every `Id`, name, email, and job title exactly as written, including the `example.com` email domain, which is a reserved documentation domain and is what keeps the seed data PII-free (NFR Security, Do's). Diff your typed values against the spec table character by character before moving on; AC-7 asserts them value-for-value.
- Seed the list in `Id` order 1→5. Because the collection is immutable and `GetAll()` returns it unmodified, insertion order *is* the response order — this is what satisfies FR-10/AC-5. Do **not** add a `.OrderBy(e => e.Id)` in the handler; ordering belongs to the seed's construction, and a sort in the hot path would be redundant work masking a mis-ordered seed rather than fixing it.
- Wrap in `.AsReadOnly()` (or return a `List<T>` typed as `IReadOnlyList<T>` — `AsReadOnly()` is preferred because it prevents a caller from casting back to `List<Employee>` and mutating the shared singleton state). Expose no setter, no `Add`, and no property returning the backing `List<Employee>` (Don'ts).
- Perform no I/O: no file reads, no `HttpClient`, no database, no config binding (FR-5, AD-1).

### 5. Create `Endpoints/EmployeeEndpoints.cs`

- Create the `Endpoints/` directory.
- Create `Endpoints/EmployeeEndpoints.cs` with namespace `backendDemo.Endpoints` (FR-15, FR-16):

  ```csharp
  using backendDemo.Services;

  namespace backendDemo.Endpoints;

  public static class EmployeeEndpoints
  {
      public static WebApplication MapEmployeeEndpoints(this WebApplication app)
      {
          app.MapGet("/employees", (IEmployeeService employeeService) => employeeService.GetAll())
              .WithName("GetEmployees")
              .WithOpenApi();

          return app;
      }
  }
  ```

- The handler parameter must be typed `IEmployeeService`, never `EmployeeService` (FR-12). Minimal APIs resolve complex-typed handler parameters from the DI container, so no `[FromServices]` attribute is needed on .NET 8.
- The handler must declare **no** other parameters — no `string? id`, no `HttpContext`, no `[FromQuery]` anything (FR-13). This is what makes `GET /employees?id=3&foo=bar` return the full unfiltered array (AC-9): unbound query string values are simply never read.
- Return the collection directly rather than `Results.Ok(...)`, matching how the `/weatherforecast` handler returns `forecast` directly. This produces `200` with a bare JSON array and no envelope (FR-8, FR-9).
- Chain `.WithName("GetEmployees")` and `.WithOpenApi()` exactly as `GetWeatherForecast` does (FR-16, AC-11).
- Apply no `.RequireAuthorization()`, no `[Authorize]`, no API-key filter (FR-14, BD-2).
- Do not create an `[ApiController]` class — this project stays a minimal API (Don'ts).

### 6. Wire into `Program.cs` — exactly two added lines

- Add `using backendDemo.Endpoints;` and `using backendDemo.Services;` at the top of the file if the compiler requires them (these are `using` directives, not part of the "two lines" budget, which refers to the two statements).
- In the service-registration block, immediately after `builder.Services.AddSwaggerGen();` and before `var app = builder.Build();`, add:

  ```csharp
  builder.Services.AddSingleton<IEmployeeService, EmployeeService>();
  ```

  Singleton, not scoped and not transient (FR-7, AD-5) — the collection is immutable and built once, so a singleton avoids per-request allocation with no thread-safety concern.
- After `app.UseHttpsRedirection();`, add:

  ```csharp
  app.MapEmployeeEndpoints();
  ```

  Position it in the same region as the existing `/weatherforecast` mapping, consistent with the existing endpoint's placement (Do's, FR-15).
- Add **no** employee handler body, **no** seed data, and **no** `Employee` type declaration to `Program.cs` (AC-10).
- Leave the `summaries` array, the `/weatherforecast` `MapGet` block, `app.Run()`, and the `internal record WeatherForecast` declaration completely unchanged. Do not reformat them, do not move `WeatherForecast` into `Models/`, and do not "improve" anything while in the file (FR-18, AC-13, Out of Scope, Don'ts).
- After editing, run `git diff Program.cs` and confirm the diff shows only the two added statements plus any required `using` lines — nothing else.

### 7. Add the request block to `backendDemo.http`

- Append a new block after the existing `###` separator, following the file's existing format (FR-17, AC-12):

  ```http
  GET {{backendDemo_HostAddress}}/employees
  Accept: application/json

  ###
  ```

- Reuse the existing `@backendDemo_HostAddress = http://localhost:5013` variable already declared at the top of the file; do not redeclare it and do not hardcode the URL.
- Leave the existing `/weatherforecast/` block unchanged.

### 8. Confirm no dependency or project-file drift

- Run `git diff backendDemo.csproj` and confirm it is empty — the `<ItemGroup>` must still contain exactly the two original `PackageReference` entries, `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` (AC-14, NFR Compatibility, Don'ts).
- Run `git status` and confirm the only changed/added tracked files are: `Program.cs`, `backendDemo.http`, `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, `Endpoints/EmployeeEndpoints.cs`, and the two files under `docs/tasks/employee-read-api-ec3d9d99/`. Nothing under `bin/` or `obj/` should be staged.

### 9. Create the E2E validation spec

- Create `docs/tasks/employee-read-api-ec3d9d99/e2e-employee-read-api-ec3d9d99.md`. **Author the file only — do not execute it.** The `test_e2e` pipeline step runs it after implementation.
- Structure the file with these four sections:

  **User Story** — "As an API consumer, I call `GET /employees` and receive all five employees as a bare JSON array so I can display employee data without any other endpoint," plus the developer-pattern story from the spec.

  **Test Steps** — numbered, each with the exact command/interaction and the exact expected value:
  1. Start the backend with `dotnet run --project backendDemo.csproj` (Development profile, `http://localhost:5013`) and wait for it to accept connections.
  2. `GET http://localhost:5013/employees` — assert HTTP status is exactly `200` and the `Content-Type` header contains `application/json` (AC-3).
  3. Assert the response body's first non-whitespace character is `[` and not `{`, and that the array length is exactly `5` (AC-4).
  4. Assert the `id` values, read positionally, are exactly `1, 2, 3, 4, 5` (AC-5).
  5. Assert every element's key set is exactly `{id, firstName, lastName, email, jobTitle}` — five keys, no more, no fewer, each lowercase-first (AC-6).
  6. Assert the body deserializes value-for-value to the FR-6 table. Spell out all five expected objects literally in the spec, e.g. element 0 is `{"id":1,"firstName":"Ada","lastName":"Lovelace","email":"ada.lovelace@example.com","jobTitle":"Software Engineer"}`, element 1 is `{"id":2,"firstName":"Grace","lastName":"Hopper","email":"grace.hopper@example.com","jobTitle":"Engineering Manager"}`, element 2 is `{"id":3,"firstName":"Alan","lastName":"Turing","email":"alan.turing@example.com","jobTitle":"Principal Engineer"}`, element 3 is `{"id":4,"firstName":"Katherine","lastName":"Johnson","email":"katherine.johnson@example.com","jobTitle":"Data Analyst"}`, element 4 is `{"id":5,"firstName":"Linus","lastName":"Torvalds","email":"linus.torvalds@example.com","jobTitle":"Platform Engineer"}` (AC-7).
  7. Repeat the request with no `Authorization` header and no credentials of any kind — assert `200` and the same 5 records; assert the status is never `401` or `403` (AC-8).
  8. `GET http://localhost:5013/employees?id=3&foo=bar` — assert the response body is byte-identical to the AC-4 unfiltered response, still 5 elements (AC-9).
  9. Using `playwright-cli`, navigate to `http://localhost:5013/swagger`, assert the operation list shows a `GET /employees` entry with operation id `GetEmployees`, expand it, click "Try it out" → "Execute", and assert the response panel shows status `200` and the 5 records (AC-11).
  10. `GET http://localhost:5013/weatherforecast` — assert HTTP `200` and a 5-element forecast array, confirming no regression (AC-13).

  **Success Criteria** — every assertion in Test Steps passes; the backend process is still running at the end with no unhandled-exception entries in its output.

  **Screenshot capture points** — (a) the Swagger UI operation list showing both `/employees` and `/weatherforecast`, (b) the expanded `/employees` operation after "Execute", showing the 200 response body with all five employees.

- Do not put any HTTP probe, browser step, or screenshot into the implementation steps of this plan — they live only in this E2E spec.

### 10. Run the validation commands

- Execute every command in the `Validation Commands` section below, in order.
- Confirm each exits zero with no errors and no new warnings relative to the Step 1 baseline.
- Do not run the E2E spec here — that is the `test_e2e` pipeline step's job.

## Testing Strategy

### Unit Tests

No automated test project is added, per **ID-1** in the spec. `backendDemo.sln` contains exactly one project (`backendDemo.csproj`) and no test project; creating an xUnit + `WebApplicationFactory` project is net-new infrastructure roughly the size of the feature itself and belongs in its own spec.

Consequences the implementer must understand:

- `.app_config.yaml` declares `test: dotnet test backendDemo.sln --nologo`. This command currently **passes vacuously** — it discovers zero test projects and reports zero tests. It is still run as a validation command to prove the solution loads and nothing broke, but a green result from it says nothing about employee behavior. Do not read it as coverage.
- All behavioral verification therefore lives in the E2E spec from Step 9. This is the intended design under ID-1, not a gap to be filled by inventing a test project (that would be out-of-scope work).
- Do **not** add a test project, a `Tests/` folder, or test-framework `PackageReference` entries — that would violate AC-14 and the Out of Scope list.

The compile-time checks that *do* carry real signal:

- `<Nullable>enable</Nullable>` means the non-nullability of all five `Employee` members (FR-2) is enforced by the compiler; any `string?` slip surfaces as a warning in `dotnet build`.
- `IReadOnlyList<Employee>` as the interface return type means an attempt to mutate the seed through the service contract is a compile error, not a runtime surprise.

### Edge Cases

- **Empty collection (BD-5)** — unreachable by construction: the seed is fixed at five records and the collection is immutable, so there is no runtime path to an empty list. No empty-state handling is written. Were it ever empty, the correct response would still be `200` with `[]` and never `404` — which the "return the collection directly" approach already produces for free.
- **Unrecognized query string (`?id=3&foo=bar`)** — the handler declares no query-bindable parameters, so ASP.NET Core never inspects the query string and the full array is returned unchanged (FR-13, AC-9). Verified in E2E step 8.
- **No credentials supplied** — no authentication or authorization middleware is registered anywhere in the pipeline, so `401`/`403` are not producible for this route (FR-14, AC-8). Verified in E2E step 7.
- **Ordering fragility** — the response order is guaranteed by the seed's insertion order plus the collection's immutability, not by a runtime sort. If a future contributor inserts a record out of `Id` order, AC-5 catches it. This is the intended failure mode: it points at the seed, which is where the bug would actually be.
- **Shared singleton and concurrency** — the singleton is safe under concurrent requests precisely because nothing mutates it. `AsReadOnly()` is what keeps that true: it denies a caller the cast-back-to-`List<Employee>` escape hatch that would let one request mutate state shared with every other.
- **HTTPS redirection** — `app.UseHttpsRedirection()` runs before the endpoint mapping. Under the `http`-only launch profile (port 5013 with no HTTPS port configured) this is a no-op and the plain-HTTP request succeeds, exactly as it already does for `/weatherforecast`. The E2E spec must therefore use the `http` profile, not `https`.
- **Nullable-context compile cleanliness** — the positional record's generated constructor requires all five values, so no `CS8618` uninitialized-non-nullable warning is possible. Using auto-properties with `{ get; set; }` and no initializer instead *would* produce that warning; that is why the record form is specified.

## Acceptance Criteria

These map one-to-one to the spec's AC-1 through AC-14.

- [ ] **AC-1:** `dotnet build backendDemo.csproj --nologo` succeeds with no errors and no new warnings versus the Step 1 baseline. *(FR-2, NFR Compatibility)*
- [ ] **AC-2:** `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` all exist, and `Employee` exposes exactly the five members `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`. *(FR-1, FR-3, FR-4, FR-5, AD-3)*
- [ ] **AC-3:** With the app running, `GET http://localhost:5013/employees` returns HTTP `200` with `Content-Type: application/json`. *(FR-8)* — verified by E2E.
- [ ] **AC-4:** The response body is a bare JSON array — top-level token `[`, not `{` — with exactly 5 elements. *(FR-9, FR-6)* — verified by E2E.
- [ ] **AC-5:** The `id` values read `1, 2, 3, 4, 5` in that positional order. *(FR-10)* — verified by E2E.
- [ ] **AC-6:** Every element has exactly the keys `id`, `firstName`, `lastName`, `email`, `jobTitle`, all lowercase-first. *(FR-11, FR-3)* — verified by E2E.
- [ ] **AC-7:** The five elements match the FR-6 table value-for-value. *(FR-6, BD-3)* — verified by E2E.
- [ ] **AC-8:** The endpoint returns the same 5 records with no headers and no credentials; no `401` or `403` is ever produced. *(FR-14, BD-2)* — verified by E2E.
- [ ] **AC-9:** `GET /employees?id=3&foo=bar` returns the same unfiltered 5-element array as `GET /employees`. *(FR-13)* — verified by E2E.
- [ ] **AC-10:** `Program.cs` contains a singleton registration of `IEmployeeService` and a single `MapEmployeeEndpoints()` call, and contains no employee handler body and no seed data. *(FR-7, FR-12, FR-15, AD-5)*
- [ ] **AC-11:** The Development Swagger UI at `http://localhost:5013/swagger` lists the `/employees` operation with operation id `GetEmployees`, and "Try it out" returns the 5 records. *(FR-16)* — verified by E2E.
- [ ] **AC-12:** `backendDemo.http` contains a `GET {{backendDemo_HostAddress}}/employees` block with `Accept: application/json`, and executing it returns the 5 records. *(FR-17)* — file content verified statically; execution verified by E2E.
- [ ] **AC-13:** `GET http://localhost:5013/weatherforecast` still returns HTTP `200` with a 5-element forecast array, and `WeatherForecast` remains declared in `Program.cs`. *(FR-18)* — declaration verified statically; response verified by E2E.
- [ ] **AC-14:** `backendDemo.csproj`'s `<ItemGroup>` still contains exactly the two original `PackageReference` entries — `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore`. *(AD-1, NFR Compatibility)*

## Validation Commands

Execute every command to validate the work is complete with zero regressions. All commands run from the repository root.

```bash
# 1. Build check — must succeed with 0 errors and 0 new warnings (AC-1)
dotnet build backendDemo.csproj --nologo

# 2. Test — solution loads and nothing broke. NOTE: passes vacuously; there is no
#    test project (ID-1). Must still exit zero.
dotnet test backendDemo.sln --nologo

# 3. AC-2 — all four new files exist
ls Models/Employee.cs Services/IEmployeeService.cs Services/EmployeeService.cs Endpoints/EmployeeEndpoints.cs

# 4. AC-14 — exactly two PackageReference entries, and the csproj is unmodified
grep -c 'PackageReference' backendDemo.csproj   # expect: 2
git diff --exit-code backendDemo.csproj          # expect: no output, exit 0

# 5. AC-10 — singleton registration and a single MapEmployeeEndpoints call in Program.cs
grep -n 'AddSingleton<IEmployeeService, EmployeeService>' Program.cs
grep -c 'MapEmployeeEndpoints()' Program.cs      # expect: 1

# 6. AC-10 — no employee seed data or handler body leaked into Program.cs
grep -c 'lovelace@example.com\|MapGet("/employees"' Program.cs   # expect: 0

# 7. AC-13 — the WeatherForecast record is still declared in Program.cs
grep -n 'internal record WeatherForecast' Program.cs

# 8. AC-12 — the employees request block exists in backendDemo.http
grep -n 'employees' backendDemo.http

# 9. AC-6/AC-7 — all five seed emails present, exactly once each, with the example.com domain
grep -c '@example.com' Services/EmployeeService.cs   # expect: 5

# 10. FR-12 — the endpoint depends on the abstraction, never the concrete class
grep -c 'EmployeeService' Endpoints/EmployeeEndpoints.cs   # expect: 1 (the IEmployeeService parameter)
```

No browser or HTTP-probe commands appear here by design — AC-3 through AC-9, AC-11, and AC-13's response check are all exercised by the E2E spec in the separate `test_e2e` pipeline step.

## Notes

- **`lint` and `type_check` are `null`** in `.app_config.yaml`, so there is nothing to run for those. `dotnet build` under `<Nullable>enable</Nullable>` is the de facto type check for this project.
- **The two-line `Program.cs` budget is a real constraint, not a stylistic preference.** It is the whole point of AD-3: every future domain model adds two lines instead of thirty. If the implementation finds itself wanting a third line in `Program.cs`, that logic belongs in `EmployeeEndpoints.cs` instead.
- **Do not add `.OrderBy(e => e.Id)` to the handler.** Ordering is a property of the immutable seed (Step 4), not of the request path. A defensive sort would be dead work on every request and would hide a mis-ordered seed rather than surface it.
- **Returning `IReadOnlyList<Employee>` serializes as a JSON array**, not an object. `System.Text.Json` handles any `IEnumerable<T>` this way, so no custom converter is needed for FR-9.
- **`ImplicitUsings` is enabled**, so `System`, `System.Collections.Generic`, `System.Linq`, `Microsoft.AspNetCore.Builder`, `Microsoft.AspNetCore.Http`, and `Microsoft.Extensions.DependencyInjection` are already in scope in every file. Only `using backendDemo.Models;` and `using backendDemo.Services;` need to be written explicitly.
- **Namespace casing:** the assembly/root namespace is `backendDemo` (lowercase `b`), matching the project name. Use `backendDemo.Models`, `backendDemo.Services`, `backendDemo.Endpoints` — do not "fix" the casing to `BackendDemo`, which would break the root-namespace convention the project already established.
- **The `example.com` email domain is load-bearing.** It is IANA-reserved for documentation and is what makes the seed data provably free of any real person's PII (NFR Security). Never swap it for a plausible-looking real domain.
- **Rollback** is a plain revert of the four new files and the two edited files (ID-5). No migration, no feature flag, no data cleanup.
- **The E2E spec must be authored but not executed during `/implement`.** The `test_e2e` pipeline step runs it afterward.
