# e-Running Chart API

ASP.NET Core 10 controller-based API foundation for the separate e-Running Chart frontend.

## Requirements

- .NET 10 SDK. `global.json` accepts stable 10.0 SDK feature bands.
- Oracle is not required to start this foundation or run its integration tests.

## Run locally

From the repository root:

```powershell
cd backend
dotnet restore ERunningChart.sln
dotnet run --project src/ERunningChart.Api --launch-profile http
```

The API listens at `http://localhost:5180` in Development. Local HTTP does not require a development certificate. HTTPS redirection is enabled outside Development; deployed hosting must configure HTTPS appropriately.

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/api/v1/health` | API liveness, independent of Oracle and HR services |
| GET | `/openapi/v1.json` | Generated OpenAPI document, available in Development |

Example health response:

```json
{
  "status": "Healthy",
  "service": "ERunningChart.Api"
}
```

Use `src/ERunningChart.Api/ERunningChart.Api.http` to try these requests. Unknown routes and unhandled errors use Problem Details with a `traceId` for diagnostics. A healthy liveness response does not assert database readiness.

## Frontend configuration

Development allows browser requests from `http://localhost:5173` and `http://localhost:3000`. Update `Cors:AllowedOrigins` for the actual frontend origin. Other environments have no allowed cross-origin origins by default. For an environment-variable override:

```powershell
$env:Cors__AllowedOrigins__0 = 'https://frontend.example.com'
```

CORS does not authenticate users or grant vehicle access. Authentication and the operation-specific permission matrix will be implemented with the business modules.

## Build and test

From `backend`:

```powershell
dotnet restore ERunningChart.sln --locked-mode
dotnet build ERunningChart.sln --configuration Release --no-restore
dotnet test ERunningChart.sln --configuration Release --no-build
```

The integration tests host the actual API and check startup/liveness, OpenAPI environment boundaries, Problem Details, and CORS. Keep the package lock files in source control; regenerate them with `dotnet restore` when intentionally changing dependencies.

## Structure and next work

```text
backend/
  ERunningChart.sln
  src/ERunningChart.Api/
    Controllers/          HTTP endpoints
    Contracts/            Request/response contracts
    Program.cs            Hosting, error handling, OpenAPI, and CORS
  tests/ERunningChart.Api.IntegrationTests/
```

The next implementation work is Oracle access, authentication, vehicle permissions, journey review, fuel reconciliation, monthly approvals, and reports. Business endpoints are not implemented in this foundation. The current legacy application continues to provide those workflows.

Use local environment variables or .NET user secrets for future database credentials; do not copy credentials from the legacy Web.config into this project. The restored development dump currently has no current vehicle allocations and is missing the two removal procedures. Those dependencies must be resolved before validating the corresponding workflows.
