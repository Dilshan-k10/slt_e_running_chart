# e-Running Chart

## Requirements

- .NET 10 SDK.
- Visual Studio with .NET Framework 4.8 and IIS Express support for the Web Forms website.
- Oracle Database with the imported `MONICA` schema.

## Setup

From the repository root, configure the Oracle connection string as a local user secret:

```powershell
dotnet user-secrets set "ConnectionStrings:Oracle" "<your Oracle connection string>" --project .\slt_e_running_chart.csproj
```

For the Web Forms data pages, place the same connection string in the ignored local file `legacy-webforms/Web.Local.config`:

```xml
<appSettings>
  <add key="OracleConnectionString" value="YOUR_ORACLE_CONNECTION_STRING" />
</appSettings>
```

Set the allowed frontend origins in `appsettings.Development.json` under `Cors:AllowedOrigins` when calling the API from a separate frontend. Do not commit credentials.

Run the API from the repository root:

```powershell
dotnet run --project .\slt_e_running_chart.csproj --launch-profile http
```

The API listens at `http://localhost:5129`.

## Run the websuite

The websuite UI remains an ASP.NET Web Forms application in `legacy-webforms/`. Its login page is C# code-behind that sends credentials to the C# API.

1. In Visual Studio, open `slt_e_running_chart.csproj`, select the `http` launch profile, and start the API. The API needs the Oracle connection string configured above.
2. In Visual Studio, choose **File > Open > Web Site...**, select `legacy-webforms/`, then run it with IIS Express.
3. Sign in through the websuite. It calls the API at `http://localhost:5129`, configured by `AuthApiBaseUrl` in `legacy-webforms/Web.config`.

The websuite currently permits `SUPER_ADMIN` and `ADMIN` roles. Its data pages use the local Oracle connection string in `legacy-webforms/Web.Local.config`; do not commit credentials.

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

The previous `dev-backend` README also listed `/api/v1/lookups/fuel-types`. That route is not implemented in the current API yet.
