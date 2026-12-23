# Week 2: Employee CRUD Web API

This is a separate ASP.NET Core Web API project. It uses the employee fields already practised in Week 1: ID, name, department, and salary. Week 1 projects are not referenced or changed.

## Project files

- `EmployeeManagement.Api/Controllers` and `EmployeeManagement.Api/Middleware`: HTTP endpoints and request logging.
- `EmployeeManagement.Api/Application`: request/response DTOs, validation, employee and department entities, service, and repository interface.
- `EmployeeManagement.Api/Infrastructure/Data`: EF Core context and repository implementation.
- `EmployeeManagement.Api.Tests`: service behavior and DTO validation tests.
- `EmployeeManagement.Api/EmployeeManagement.http`: sample success and failure requests.

## Architecture and request flow

```mermaid
flowchart LR
    Client --> API
    API --> RequestLoggingMiddleware
    RequestLoggingMiddleware --> Controller
    Controller --> ApplicationService
    ApplicationService --> IEmployeeRepository
    InfrastructureRepository -. implements .-> IEmployeeRepository
    InfrastructureRepository --> EmployeeDbContext
    EmployeeDbContext --> PostgreSQL
    API -. registers services .-> ApplicationService
    API -. registers services .-> InfrastructureRepository
```

Week 2 is one ASP.NET Core API project organized into API, Application, and Infrastructure folders. The API handles HTTP and maps request DTOs to the Application service. Application owns validation DTOs, business rules, and the `IEmployeeRepository` interface. Infrastructure implements that interface with EF Core and PostgreSQL. `Program.cs` is the composition root that registers and connects the service and repository implementations through dependency injection.

The request middleware creates a request ID, measures the request time, and logs the HTTP method, path, status code, duration, application name, environment, and request ID. It also returns the ID in the `X-Request-Id` response header. It does not log request or response bodies, query strings, or headers, where private values could appear. The exception handler returns a safe Problem Details response, and the middleware logs the final status code.

## Validation and error responses

`CreateEmployeeRequest` and `UpdateEmployeeRequest` are DTOs. Their data-annotation rules are checked automatically by `[ApiController]`. Invalid input returns HTTP 400 with a validation Problem Details body. Not-found and duplicate-ID cases also use Problem Details instead of unrelated response formats.

Invalid request example (400):

```json
{
    "title": "One or more validation errors occurred.",
    "status": 400,
    "errors": {
        "Name": ["The Name field is required."],
        "Salary": ["The field Salary must be between 0.01 and 999999999."]
    }
}
```

Employee not found example (404):

```json
{
    "title": "Employee not found",
    "status": 404,
    "detail": "No employee exists with ID 9999."
}
```

Duplicate employee ID example (409):

```json
{
    "title": "Employee ID already exists",
    "status": 409,
    "detail": "An employee with ID 101 already exists."
}
```

The services are registered in `Program.cs`:

| Lifetime | Service | Why it uses this lifetime |
|---|---|---|
| Scoped | `IEmployeeService` | It uses `EmployeeDbContext`, which is created once per web request. |
| Scoped | `EmployeeDbContext` | `AddDbContext` registers it as scoped by default, so it is shared during one request and disposed afterward. |
| Singleton | `IApplicationInfo` | Its application name and environment do not change while the API is running. |
| Transient | `IRequestIdGenerator` | A new small generator is provided for each request. The middleware resolves it through `InvokeAsync`. |

Settings are loaded from `appsettings.json` plus the matching environment-specific file. Development uses `appsettings.Development.json`; Production uses `appsettings.Production.json`. The API also loads the ignored `.env` file from `EmployeeManagement.Api` before building configuration. `ConnectionStrings__EmployeeDatabase` supplies the local PostgreSQL connection string, and operating-system environment variables take precedence over values in `.env`. Development logs EF Core commands at Information level; Production uses Warning as its default log level.

```powershell
$env:ASPNETCORE_ENVIRONMENT = "Development"
dotnet run --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj
```

For production, provide `ConnectionStrings__EmployeeDatabase` through deployment environment variables or a secret store. Do not commit credentials or tokens.

## 1. Create a PostgreSQL database

Create the database using pgAdmin or `psql`. For the configured database name, a SQL command is:

```sql
CREATE DATABASE "EmployeeRelationalDb";
```

The API does not create the database when it starts. EF Core migrations create the `Departments` and `Employees` tables and seed the sample departments. If you already created the database, skip this step.

## 2. Configure the local connection string

Create or update `Week2/EmployeeManagement.Api/.env` (this file is ignored by Git) with the connection string for your PostgreSQL instance:

```dotenv
ConnectionStrings__EmployeeDatabase=Host=localhost;Port=5434;Database=EmployeeRelationalDb;Username=postgres;Password=<YOUR_PASSWORD>
```

The application loads `.env` through `DotNetEnv` before creating the ASP.NET Core builder. Make sure the host, port, database name, username, and password match your local PostgreSQL setup. Keep the actual password out of source control.

## 3. Apply the PostgreSQL migration

The PostgreSQL initial migration is under `EmployeeManagement.Api/Infrastructure/Data/Migrations`. The project uses EF Core 10.0.15; install or update the global EF command-line tool to the matching version if needed:

```powershell
dotnet tool update --global dotnet-ef --version 10.0.15
```

If the tool is not installed yet, use `dotnet tool install --global dotnet-ef --version 10.0.15` instead. From the repository root, apply the migration with:

```powershell
dotnet ef database update --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj --startup-project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj
```

This applies the migration to the database selected by the connection string, creating the schema and sample departments. Check the target database before running the command. To generate a later migration after changing the model, use:

```powershell
dotnet ef migrations add YourMigrationName --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj --startup-project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj
```

To inspect the generated SQL without applying it:

```powershell
dotnet ef migrations script --idempotent --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj --startup-project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj
```

## 4. Run the API

From the repository root in the VS Code terminal:

```powershell
dotnet restore .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj
dotnet run --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj
```

The API listens at `http://localhost:5080`. The OpenAPI specification is available at:

`http://localhost:5080/openapi/v1.json`

Swagger UI is available at:

`http://localhost:5080/swagger/index.html`

Database-backed requests require PostgreSQL to be running, the database to exist, and `.env` to contain a valid connection string.

## 5. Run unit tests

Tests validate the employee input rules and do not require a database connection:

```powershell
dotnet test .\Week2\EmployeeManagement.Api.Tests\EmployeeManagement.Api.Tests.csproj
```

## Filtering, sorting, and pagination

`GET /api/employees` accepts `departmentId`, `minimumSalary`, `sortBy` (`id`, `name`, or `salary`), `descending`, `page`, and `pageSize` (1 to 100). The response contains `items`, `page`, `pageSize`, `totalCount`, and `totalPages`.

The repository builds filters and sorting as an `IQueryable`, then runs `CountAsync`, followed by `Skip`, `Take`, and `ToListAsync`; EF Core's PostgreSQL provider translates these operations into SQL. `Include` loads the related Department name. List and detail reads use `AsNoTracking` because they are read-only; update and delete use a tracked lookup so `SaveChangesAsync` can persist changes. Development logs EF Core database commands at Information level. Sensitive parameter values are not logged because sensitive-data logging is disabled.

## Authentication and authorization

Authentication checks who sent the request. This API validates bearer JWTs with the configured issuer, audience, signature, and lifetime. Authorization checks what the authenticated user is allowed to do. The `ReadEmployees` policy allows the `EmployeeReader` and `EmployeeManager` roles; `ManageEmployees` allows only `EmployeeManager`. Employee GET endpoints use the read policy, while POST, PUT, and DELETE require the manage policy.

| Request case | Response |
|---|---|
| No token, invalid token, or expired token | `401 Unauthorized` |
| Valid reader token to a manager-only endpoint | `403 Forbidden` |
| Valid reader token to a read endpoint | `200 OK` |
| Valid manager token to a manager endpoint | `200 OK` |

The `/api/authorization-demo/read` and `/api/authorization-demo/manage` endpoints demonstrate these results without accessing the database. The `.http` file contains all four cases, and `EmployeeAuthorizationTests` checks the reader and manager policies.

### Create local development tokens

The project has a `UserSecretsId`. The `dotnet user-jwts` tool stores its signing key in your local user-secrets store, not in this repository. From the repository root, issue short-lived reader and manager tokens:

```powershell
$readerToken = dotnet user-jwts create --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj --role EmployeeReader --audience http://localhost:5080 --valid-for 1h --output token
$managerToken = dotnet user-jwts create --project .\Week2\EmployeeManagement.Api\EmployeeManagement.Api.csproj --role EmployeeManager --audience http://localhost:5080 --valid-for 1h --output token
@"
EMPLOYEE_READER_TOKEN=$readerToken
EMPLOYEE_MANAGER_TOKEN=$managerToken
"@
```

Add or update the two token assignments in `Week2/EmployeeManagement.Api/.env`; do not overwrite the file because it also contains the database connection string. The repository `.gitignore` excludes `.env`. Do not paste tokens into source files, commit `.env`, or share the generated token output. The requests use the REST Client extension's `{{$dotenv ...}}` variables to read tokens locally.

For production, do not use `dotnet user-jwts`. Configure bearer validation for your identity provider using deployment environment settings or a secret store. Keep signing keys, client secrets, and real access tokens out of `appsettings*.json`, `.http` files, and source control.

## CRUD endpoints and status codes

| Method | Route | Success status | Failure status |
|---|---|---:|---|
| GET | `/api/employees` | 200 OK | 500 if the database is unavailable |
| GET | `/api/employees/{id}` | 200 OK | 404 Not Found |
| POST | `/api/employees` | 201 Created | 400 Bad Request, 409 Conflict |
| PUT | `/api/employees/{id}` | 204 No Content | 400 Bad Request, 404 Not Found |
| DELETE | `/api/employees/{id}` | 204 No Content | 404 Not Found |

`[ApiController]` returns 400 for invalid model values. The POST endpoint returns 409 when the employee ID already exists. The `.http` file includes sample requests for these success and failure cases.
