# E2E Test: Employee Read API

## Metadata
adw_id: `ec3d9d99`
spec: `docs/spec/spec-employee-read-api.md`
plan: `docs/tasks/employee-read-api-ec3d9d99/plan-employee-read-api-ec3d9d99.md`
covers: AC-3, AC-4, AC-5, AC-6, AC-7, AC-8, AC-9, AC-11, AC-12, AC-13
base_url: `http://localhost:5013` (launch profile `http`, `ASPNETCORE_ENVIRONMENT=Development`)
assets_dir: `docs/tasks/employee-read-api-ec3d9d99/assets/`

## User Story

- As an API consumer, I call `GET /employees` and receive all five employees as a bare JSON
  array so I can display employee data without any other endpoint.
- As a developer on this project, I want a worked example of a model, service, and endpoint in
  separate folders (`Models/`, `Services/`, `Endpoints/`), so that I can add the next domain
  model by following an existing pattern instead of inventing one.

## Test Steps

### 1. Start the backend

Run from the repository root:

```bash
dotnet run --project backendDemo.csproj
```

- The `http` launch profile applies: the app listens on `http://localhost:5013` with
  `ASPNETCORE_ENVIRONMENT=Development` (so the Swagger UI is enabled).
- Wait until the process logs `Now listening on: http://localhost:5013` and the port accepts
  connections before proceeding.
- Use the plain-HTTP profile, **not** `https`. `app.UseHttpsRedirection()` is a no-op under this
  profile because no HTTPS port is configured, exactly as it already is for `/weatherforecast`.

### 2. `GET /employees` — status and content type (AC-3)

```bash
curl -i http://localhost:5013/employees
```

Expected:
- HTTP status is exactly `200`.
- The `Content-Type` response header contains `application/json`.

### 3. Bare array of exactly 5 elements (AC-4)

Using the response body from step 2:
- The first non-whitespace character of the body is `[` — **not** `{`. There is no `data`,
  `items`, or `count` envelope.
- The array length is exactly `5`.

### 4. Positional `id` ordering (AC-5)

- Reading the array positionally, the `id` values are exactly `1, 2, 3, 4, 5` in that order.

### 5. Exact key set on every element (AC-6)

- Every one of the 5 elements has exactly the key set `{id, firstName, lastName, email, jobTitle}`
  — five keys, no more, no fewer.
- Every key is lowercase-first camelCase. There must be no `Id`, `FirstName`, `LastName`,
  `Email`, or `JobTitle` (PascalCase) key, and no sixth key such as `fullName`, `department`,
  `hireDate`, `salary`, or `phoneNumber`.

### 6. Value-for-value match against the FR-6 seed table (AC-7)

The body must deserialize value-for-value to these five objects, in this order:

- element 0: `{"id":1,"firstName":"Ada","lastName":"Lovelace","email":"ada.lovelace@example.com","jobTitle":"Software Engineer"}`
- element 1: `{"id":2,"firstName":"Grace","lastName":"Hopper","email":"grace.hopper@example.com","jobTitle":"Engineering Manager"}`
- element 2: `{"id":3,"firstName":"Alan","lastName":"Turing","email":"alan.turing@example.com","jobTitle":"Principal Engineer"}`
- element 3: `{"id":4,"firstName":"Katherine","lastName":"Johnson","email":"katherine.johnson@example.com","jobTitle":"Data Analyst"}`
- element 4: `{"id":5,"firstName":"Linus","lastName":"Torvalds","email":"linus.torvalds@example.com","jobTitle":"Platform Engineer"}`

Every email must use the reserved `example.com` documentation domain.

### 7. Anonymous access — no credentials of any kind (AC-8)

```bash
curl -i -H 'Authorization:' http://localhost:5013/employees
```

Repeat the request with **no** `Authorization` header, no cookie, no API key, and no other
credential. Expected:
- HTTP status is `200`, and the same 5 records as step 6 are returned.
- The status is never `401` and never `403`.

### 8. Unrecognized query string is ignored (AC-9)

```bash
curl -s http://localhost:5013/employees?id=3&foo=bar
```

Expected:
- The response body is byte-identical to the unfiltered body from step 2/step 3.
- The array still has exactly 5 elements — no filtering to a single record, no `404`.

### 9. Swagger UI operation and "Try it out" (AC-11)

Using `playwright-cli`:
1. Navigate to `http://localhost:5013/swagger`.
2. Assert the operation list shows a `GET /employees` entry, exposed with operation id
   `GetEmployees`.
3. **Screenshot capture point (a)** — capture the operation list showing both `/employees` and
   `/weatherforecast`. Save to `docs/tasks/employee-read-api-ec3d9d99/assets/`.
4. Expand the `GET /employees` operation, click **"Try it out"**, then click **"Execute"**.
5. Assert the response panel shows status `200` and a response body containing all five records
   from step 6.
6. **Screenshot capture point (b)** — capture the expanded `/employees` operation after
   "Execute", showing the `200` response body with all five employees. Save to
   `docs/tasks/employee-read-api-ec3d9d99/assets/`.

### 10. `backendDemo.http` request block executes (AC-12)

- Confirm `backendDemo.http` contains a `GET {{backendDemo_HostAddress}}/employees` block with
  `Accept: application/json`, reusing the existing
  `@backendDemo_HostAddress = http://localhost:5013` variable (no hardcoded URL, no
  redeclaration).
- Execute that block against the running app and assert it returns the same 5 records as step 6.

### 11. No `/weatherforecast` regression (AC-13)

```bash
curl -i http://localhost:5013/weatherforecast
```

Expected:
- HTTP status is `200`.
- The body is a 5-element forecast array with `date`, `temperatureC`, `temperatureF`, and
  `summary` keys.
- `WeatherForecast` is still declared in `Program.cs` (static check: `grep -n 'internal record
  WeatherForecast' Program.cs` returns a match).

## Success Criteria

- Every assertion in **Test Steps** 2 through 11 passes.
- Both screenshots (a) and (b) are captured and saved under
  `docs/tasks/employee-read-api-ec3d9d99/assets/`.
- The backend process is still running at the end of the run, and its output contains **no**
  unhandled-exception entries (no `Unhandled exception`, no stack traces, no
  `System.*Exception`).

## Screenshot Capture Points

- **(a)** The Swagger UI operation list at `http://localhost:5013/swagger`, showing both the
  `/employees` and `/weatherforecast` operations.
- **(b)** The expanded `GET /employees` operation after clicking "Execute", showing the `200`
  response body with all five employees.
