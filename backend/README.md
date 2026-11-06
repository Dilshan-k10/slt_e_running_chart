# e-Running Chart API

## .NET version

- .NET SDK: **10.0.100 or a later stable 10.0 SDK**.
- ASP.NET Core: **10**.
- Target framework: `net10.0`.
- SDK selection is configured in `global.json`; prerelease SDKs are disabled.

## Setup

Install the .NET 10 SDK, then run from the repository root:

```powershell
cd backend
dotnet restore ERunningChart.sln
dotnet build ERunningChart.sln
dotnet run --project src/ERunningChart.Api --launch-profile http
```

## Settings

| Setting | Default | Configuration file |
| --- | --- | --- |
| Environment | `Development` | `src/ERunningChart.Api/Properties/launchSettings.json` |
| API URL | `http://localhost:5180` | `src/ERunningChart.Api/Properties/launchSettings.json` |
| Development frontend origins | `http://localhost:5173`, `http://localhost:3000` | `src/ERunningChart.Api/appsettings.Development.json` |
| Frontend origins in other environments | None | `src/ERunningChart.Api/appsettings.json` |
| Logging levels | `Information`; `Microsoft.AspNetCore`: `Warning` | `src/ERunningChart.Api/appsettings.json` |

Update `Cors:AllowedOrigins` to match the frontend URL. An environment variable can also set an allowed origin:

```powershell
$env:Cors__AllowedOrigins__0 = 'https://frontend.example.com'
```
