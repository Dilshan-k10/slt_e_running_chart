# slt_e_running_chart

The existing ASP.NET Web Forms application is in the repository root. The new standalone API backend is under [`backend`](backend/README.md).

To run the API with the .NET 10 SDK:

```powershell
cd backend
dotnet run --project src/ERunningChart.Api --launch-profile http
```

API liveness: `http://localhost:5180/api/v1/health`.

See the [backend setup guide](backend/README.md) for restore, build, tests, OpenAPI, and frontend configuration.
