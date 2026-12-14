# e-Running Chart

## Requirements

- .NET 10 SDK.
- Visual Studio with ASP.NET and web development support for the legacy site.
- Oracle Database with the imported `MONICA` schema.

## Setup

From the repository root, configure the Oracle connection string as a local user secret:

```powershell
dotnet user-secrets set "ConnectionStrings:Oracle" "<your Oracle connection string>" --project .\slt_e_running_chart.csproj
```

Set the allowed frontend origins in `appsettings.Development.json` under `Cors:AllowedOrigins` when calling the API from a separate frontend. Do not commit credentials.

The checked-in legacy Web Forms configuration leaves AD and Oracle credentials empty. Configure them locally as needed. Geocoding keys are read from the `GoogleMapsApiKey` and `MapQuestApiKey` app settings. Do not commit real credential values.

Run the API from the repository root:

```powershell
dotnet run --project .\slt_e_running_chart.csproj --launch-profile http
```

The API listens at `http://localhost:5129`.

## Run the existing website

The original ASP.NET Web Forms site is preserved in `legacy-webforms/` and targets .NET Framework 4.8. In Visual Studio, use **File > Open > Web Site...**, select that folder, then run it with IIS Express.

Start the API first using the command above. The website's login form calls the API at `http://localhost:5129`, configured by `AuthApiBaseUrl` in `legacy-webforms/Web.config`.

## Authentication

The login endpoint validates the username and password against the Oracle `USERS` and `USER_ROLES` tables, then issues an HTTP-only cookie session:

| Method | URL | Purpose |
| --- | --- | --- |
| POST | `/api/v1/auth/login` | Sign in with a JSON `username` and `password` |
| POST | `/api/v1/auth/logout` | Sign out and clear the session cookie |

The password stored in `USERS.PASSWORD_HASH` must use the ASP.NET Core Identity password-hasher format. Protected role-check endpoints are available under `/api/v1/role-test/`.

## Other endpoints

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/api/v1/health` | Check that the API is running |
| GET | `/weatherforecast` | Sample forecast endpoint |
