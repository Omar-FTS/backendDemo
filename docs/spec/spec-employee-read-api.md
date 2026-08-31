# Employee Read API

## Metadata
date: `2026-09-01`

## Overview
Adds an `Employee` domain model and a single read-only HTTP endpoint, `GET /employees`, to the
`backendDemo` ASP.NET Core 8 minimal API. Data is served from a fixed in-memory seed list behind an
injected service. This is the first real domain model in a project that currently contains only the
stock `WeatherForecast` template endpoint, so it also establishes the folder and wiring conventions
(`Models/`, `Services/`, `Endpoints/`) that later models are expected to follow.

## Problem Statement
The project is an unmodified ASP.NET Core minimal API template: `Program.cs` holds a single
`/weatherforecast` endpoint and an inline `WeatherForecast` record, with no folders, no domain
models, no persistence, and no service layer. Consumers (e.g. the sibling Flutter client) have no
realistic resource to read against, and there is no established pattern for adding one. Delivering a
narrow, read-only employee resource gives consumers a stable endpoint to integrate with and sets the
structural precedent for subsequent models at minimal cost and risk.

## User Stories
- As an API consumer, I want to call `GET /employees` and receive the full list of employees as JSON, so that I can display or process employee data without needing any other endpoint.
- As a developer on this project, I want a worked example of a model, service, and endpoint in separate folders, so that I can add the next domain model by following an existing pattern instead of inventing one.

## Functional Requirements

### Employee Model
- [ ] FR-1: An `Employee` type exists in `Models/Employee.cs` under namespace `backendDemo.Models`, exposing exactly five members: `Id` (`int`), `FirstName` (`string`), `LastName` (`string`), `Email` (`string`), and `JobTitle` (`string`).
- [ ] FR-2: All five members are non-nullable; the project has `<Nullable>enable</Nullable>`, so the type must compile without nullable warnings.
- [ ] FR-3: No members beyond the five in FR-1 are added — no computed properties, no `Department`, `HireDate`, `Salary`, or `PhoneNumber`.

### Data Source
- [ ] FR-4: An `IEmployeeService` interface in `Services/IEmployeeService.cs` declares a single member that returns the full employee collection as a read-only sequence of `Employee`.
- [ ] FR-5: `EmployeeService` in `Services/EmployeeService.cs` implements `IEmployeeService` and holds the seed data in a `readonly` in-memory collection initialized once at construction. It performs no I/O and touches no database.
- [ ] FR-6: The seed collection contains exactly these five records, with these exact values:

  | Id | FirstName | LastName | Email | JobTitle |
  |----|-----------|----------|-------|----------|
  | 1 | Ada | Lovelace | ada.lovelace@example.com | Software Engineer |
  | 2 | Grace | Hopper | grace.hopper@example.com | Engineering Manager |
  | 3 | Alan | Turing | alan.turing@example.com | Principal Engineer |
  | 4 | Katherine | Johnson | katherine.johnson@example.com | Data Analyst |
  | 5 | Linus | Torvalds | linus.torvalds@example.com | Platform Engineer |

- [ ] FR-7: `IEmployeeService` is registered in `Program.cs` with a **singleton** lifetime.

### Read Endpoint
- [ ] FR-8: A `GET /employees` endpoint exists and returns HTTP `200 OK` with a JSON body on every successful call.
- [ ] FR-9: The response body is a bare JSON array of employee objects — not wrapped in a `data`, `items`, or `count` envelope.
- [ ] FR-10: Array elements are ordered by `Id` ascending (1, 2, 3, 4, 5).
- [ ] FR-11: JSON property names are camelCase (`id`, `firstName`, `lastName`, `email`, `jobTitle`), which is ASP.NET Core's default serialization and matches how `/weatherforecast` already serializes.
- [ ] FR-12: The endpoint resolves its data through the injected `IEmployeeService`; it does not reference `EmployeeService` concretely and does not hold its own copy of the seed data.
- [ ] FR-13: The endpoint accepts no query string, route, header, or body parameters. Unrecognized query string values are ignored and do not change the response.
- [ ] FR-14: The endpoint is anonymous — no authentication or authorization is applied.
- [ ] FR-15: Endpoint registration lives in `Endpoints/EmployeeEndpoints.cs` as an extension method (e.g. `MapEmployeeEndpoints`) on the app builder type, invoked from `Program.cs` with a single call. The handler body is not written inline in `Program.cs`.
- [ ] FR-16: The endpoint is annotated with `.WithName(...)` and `.WithOpenApi()`, matching the existing `GetWeatherForecast` registration, so it appears in the Development Swagger UI.

### Developer Affordances
- [ ] FR-17: `backendDemo.http` gains a request block for `GET {{backendDemo_HostAddress}}/employees` with `Accept: application/json`, following the file's existing format and `###` separator.
- [ ] FR-18: The existing `/weatherforecast` endpoint and `WeatherForecast` record remain untouched and continue to work.

## Decisions

### Business Decisions
- BD-1: The `Employee` model carries exactly five fields — `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`. Alternatives considered: an extended nine-field shape adding `Department`, `HireDate`, `Salary`, `PhoneNumber`; and the same extended shape minus `Salary`. Chosen because five fields are enough to be a believable employee record and to render a list, while `Salary` in particular would drag a compensation-visibility authorization question into an endpoint deliberately kept anonymous.
- BD-2: `GET /employees` is anonymous — no API key, no JWT, no `[Authorize]`. Alternatives considered: a shared-secret API key header; full JWT bearer auth. Chosen because the project has no authentication infrastructure of any kind today, the seed data is fabricated and contains no real person's PII, and standing up auth is a larger piece of work that belongs in its own spec.
- BD-3: Seed data is exactly five records with the verbatim values in FR-6. Alternatives considered: five records with content left to the implementer; ~20 records for fuller output. Chosen so the endpoint is fully deterministic and acceptance criteria can assert exact field values rather than only shape and count.
- BD-4: There are no input validation rules, because the endpoint takes no input (FR-13). There are no write-path business rules, state transitions, or concurrency concerns, because the data is immutable and read-only.
- BD-5: The empty-list case is unreachable by construction — the seed set is fixed at five records and cannot be mutated at runtime. No empty-state handling is required. Should the collection ever be empty, the correct response is still `200` with `[]`, never `404`.

### Architecture Decisions

#### AD-1: Data source is a fixed in-memory seeded list
- **Options considered:**
  - A: In-memory seeded list — zero new dependencies, matches the current demo nature of the project, ships immediately; data resets on restart and is not writable.
  - B: EF Core + SQLite — real persistence and a realistic query path, but adds ~3 packages, a `DbContext`, a migration, and a deploy/migration story to a currently zero-dependency template.
  - C: EF Core InMemory provider — the real EF programming model without a database file, making a later provider swap cheap; heavier than a plain list.
  - D: External API / existing HR system proxy — requires naming the upstream system, its auth, and its schema before anything else can be decided.
- **Decision:** A. The endpoint is read-only, so persistence buys nothing here, and keeping the dependency set empty keeps the change reviewable. AD-5's interface boundary is what preserves the option to move to B or C later.

#### AD-2: A single list-all endpoint, `GET /employees`
- **Options considered:**
  - A: `GET /employees` returning the full collection — response is an array, the only edge case is the empty list, no `404` path.
  - B: `GET /employees/{id}` returning one record — needs a `404` path and an id-format decision, and is less useful alone since a consumer cannot discover valid ids without a list.
  - C: `GET /employees` with an optional `?id=` filter — technically one endpoint, but conflates two semantics in one handler and makes the response contract ambiguous (array vs single object).
- **Decision:** A. It is the most useful single endpoint for a consumer, it mirrors the existing `GET /weatherforecast` which also returns an array, and it keeps the response contract unambiguous.

#### AD-3: Layered folder structure — `Models/`, `Services/`, `Endpoints/`
- **Options considered:**
  - A: Full separation — `Models/Employee.cs`, `Services/EmployeeService.cs`, `Endpoints/EmployeeEndpoints.cs` with a `MapEmployeeEndpoints()` extension called from `Program.cs`.
  - B: `Models/` folder only, with the seed list and `MapGet` inline in `Program.cs`, exactly mirroring how `WeatherForecast` is done today.
  - C: Everything appended inline to `Program.cs`.
- **Decision:** A. This is the project's first domain model, so the structure it establishes is the structure every later model inherits; B and C both make `Program.cs` grow with each addition. The extra ceremony is a few small files and is accepted deliberately.

#### AD-4: Bare array response, ordered by `Id` ascending
- **Options considered:**
  - A: Bare array with a deterministic `Id`-ascending order — stable and testable, mirrors `/weatherforecast`.
  - B: Bare array in unspecified seed-insertion order — simpler, but makes acceptance checks order-fragile.
  - C: Wrapped envelope `{ "data": [...], "count": n }` — leaves room for paging metadata later without a breaking change, but diverges from the existing endpoint's style and forces consumers to unwrap for no present benefit.
- **Decision:** A. Ordering is stated explicitly so acceptance criteria can assert positions; no pagination is included because the seed set is fixed and tiny (see Out of Scope).

#### AD-5: `IEmployeeService` interface, registered as a singleton
- **Options considered:**
  - A: `IEmployeeService` interface with a singleton `EmployeeService` implementation — endpoint depends on the abstraction, so an EF-backed implementation later is a one-line DI change.
  - B: Concrete `EmployeeService`, no interface, singleton — one less file, but couples the endpoint to the in-memory implementation so a database swap touches the endpoint.
  - C: Static class (`EmployeeStore.All`) referenced directly — minimal code, but untestable in isolation and inconsistent with ASP.NET Core wiring conventions.
- **Decision:** A. Singleton is the correct lifetime for immutable in-memory data — the collection is built once and shared, with no per-request allocation and no thread-safety concern since nothing mutates it.

### Design Decisions
- DD-1: **N/A — no UI in scope.** `.app_config.yaml` declares `app_type: backend-only`, `frontend: null`, and `has_web_ui: false`. There are no screens, layouts, interaction states, responsive behavior, or accessibility surfaces to specify, so no mockups or playground were produced. The only human-facing surface is the auto-generated Swagger UI in Development, which is covered by FR-16 and requires no custom design.

### Infrastructure Decisions
- ID-1: No automated test project is added; acceptance is verified manually by running the app and calling `GET /employees` via the Development Swagger UI or `backendDemo.http`. Alternative considered: a new xUnit + `WebApplicationFactory` integration test project asserting status, count, ordering, and exact field values. Rejected for now because `backendDemo.sln` contains no test project at all, so creating one is net-new infrastructure roughly as large as the feature itself and deserves its own spec. Note: `.app_config.yaml` declares `test: dotnet test backendDemo.sln --nologo`, which currently passes vacuously — this spec does not change that.
- ID-2: No caching layer is added. The data is already resident in memory in a singleton; an HTTP or in-process cache in front of an in-memory list would add invalidation complexity for no measurable gain.
- ID-3: No custom error handling, retry logic, or fallback behavior. The handler has no I/O, no external calls, and no failure mode short of a process-level fault, so there is no error path to design. Default ASP.NET Core exception behavior is sufficient.
- ID-4: No custom logging, metrics, or alerts beyond the framework defaults already configured in `appsettings.json` (`Default: Information`, `Microsoft.AspNetCore: Warning`).
- ID-5: No database migration, feature flag, or rollback plan is needed. The change is additive — new files plus two lines in `Program.cs` and one block in `backendDemo.http` — and rolls back by reverting those edits.

## Non-Functional Requirements
- **Performance:** The handler serves five records from memory with no I/O; response time is expected to be sub-millisecond of application work, and payload size well under 1 KB. No specific throughput target applies to this demo endpoint.
- **Security:** The endpoint is intentionally anonymous (BD-2). Seed data is fabricated and must contain no real person's PII — the `example.com` email domain in FR-6 is reserved for exactly this purpose and must be preserved.
- **Accessibility:** N/A — no UI (DD-1).
- **Compatibility:** Must build clean against `net8.0` with `Nullable` and `ImplicitUsings` enabled, adding no new NuGet package references to `backendDemo.csproj`.

## Out of Scope
- Create, update, and delete operations — the user specified one read operation only.
- `GET /employees/{id}` or any second endpoint (AD-2).
- Pagination, filtering, sorting, or search query parameters (FR-13, AD-4).
- Any database, ORM, EF Core, or persistence across restarts (AD-1).
- Authentication or authorization of any kind (BD-2).
- An automated test project (ID-1).
- Any Flutter or client-side consumption of the endpoint.
- Refactoring the existing `/weatherforecast` endpoint or moving `WeatherForecast` into `Models/` (FR-18).

## Do's and Don'ts

### Do
- Follow the existing `Program.cs` registration style: chain `.WithName(...).WithOpenApi()` on the mapped endpoint, as `GetWeatherForecast` does.
- Keep `Program.cs` changes to two lines: the DI registration (FR-7) and the `MapEmployeeEndpoints()` call (FR-15).
- Use the exact seed values in FR-6, including the `example.com` email domain.
- Rely on ASP.NET Core's default camelCase JSON serialization rather than adding serializer configuration.
- Place the endpoint mapping call after `app.UseHttpsRedirection()`, consistent with the existing endpoint's position.

### Don't
- Don't add NuGet packages. The feature requires none.
- Don't add `[ApiController]` classes or controllers — this is a minimal API project and must stay one.
- Don't write the handler body inline in `Program.cs` (FR-15).
- Don't make the seed collection mutable or expose a setter that would let callers modify it.
- Don't introduce a repository/unit-of-work abstraction on top of `IEmployeeService`; one interface is the full extent of the indirection this warrants.
- Don't return `404`, an envelope, or a null body for an empty collection (BD-5, FR-9).
- Don't modify or "improve" the `/weatherforecast` endpoint while in the file.

## Acceptance Criteria
- [ ] AC-1: `dotnet build backendDemo.csproj --nologo` succeeds with no errors and no new warnings. *(covers FR-2, NFR compatibility)*
- [ ] AC-2: The files `Models/Employee.cs`, `Services/IEmployeeService.cs`, `Services/EmployeeService.cs`, and `Endpoints/EmployeeEndpoints.cs` all exist, and `Employee` exposes exactly the five members `Id`, `FirstName`, `LastName`, `Email`, `JobTitle`. *(covers FR-1, FR-3, FR-4, FR-5, AD-3)*
- [ ] AC-3: With the app running, `GET http://localhost:5013/employees` returns HTTP `200` with `Content-Type: application/json`. *(covers FR-8)*
- [ ] AC-4: The response body is a bare JSON array — the top-level token is `[`, not `{` — containing exactly 5 elements. *(covers FR-9, FR-6)*
- [ ] AC-5: The `id` values in the response read `1, 2, 3, 4, 5` in that positional order. *(covers FR-10)*
- [ ] AC-6: Every element has exactly the keys `id`, `firstName`, `lastName`, `email`, `jobTitle`, all lowercase-first. *(covers FR-11, FR-3)*
- [ ] AC-7: The five elements match the FR-6 table value-for-value, e.g. element 0 is `{"id":1,"firstName":"Ada","lastName":"Lovelace","email":"ada.lovelace@example.com","jobTitle":"Software Engineer"}`. *(covers FR-6, BD-3)*
- [ ] AC-8: The endpoint returns the same 5 records when called with no headers and no credentials — no `401` or `403` is ever produced. *(covers FR-14, BD-2)*
- [ ] AC-9: Calling `GET /employees?id=3&foo=bar` returns the same unfiltered 5-element array as `GET /employees`. *(covers FR-13)*
- [ ] AC-10: `Program.cs` contains a singleton registration of `IEmployeeService` and a single `MapEmployeeEndpoints()`-style call, and contains no employee handler body or seed data. *(covers FR-7, FR-12, FR-15, AD-5)*
- [ ] AC-11: The Development Swagger UI at `http://localhost:5013/swagger` lists the `/employees` operation with its named operation id, and "Try it out" returns the 5 records. *(covers FR-16)*
- [ ] AC-12: `backendDemo.http` contains a `GET {{backendDemo_HostAddress}}/employees` block with `Accept: application/json`, and executing it returns the 5 records. *(covers FR-17)*
- [ ] AC-13: `GET http://localhost:5013/weatherforecast` still returns HTTP `200` with a 5-element forecast array, and `WeatherForecast` remains declared in `Program.cs`. *(covers FR-18)*
- [ ] AC-14: `backendDemo.csproj` `<ItemGroup>` still contains exactly the two original `PackageReference` entries — `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore`. *(covers AD-1, NFR compatibility)*

## Dependencies
- None. The feature builds on the existing .NET 8 minimal API host and the already-referenced `Microsoft.AspNetCore.OpenApi` and `Swashbuckle.AspNetCore` packages. No new packages, no database, no upstream service, and no prior spec must land first.

## Open Questions
- None. All five decision domains were resolved during Q&A; Design/UX is explicitly N/A per DD-1.
