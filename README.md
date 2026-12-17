# e-Running Chart

## Requirements

- .NET 10 SDK.
- Oracle Database with the imported `MONICA` schema.

## Setup

From the repository root, configure the Oracle connection string as a local user secret:

```powershell
dotnet user-secrets set "ConnectionStrings:Oracle" "<your Oracle connection string>" --project .\slt_e_running_chart.csproj
```

Set the allowed frontend origins in `appsettings.Development.json` under `Cors:AllowedOrigins` when calling the API from a separate frontend. Do not commit credentials.

Run the API from the repository root:

```powershell
dotnet run --project .\slt_e_running_chart.csproj --launch-profile http
```

The API listens at `http://localhost:5129`.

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

## Manual trip information

The manual-trip endpoints require an authenticated `ADMIN` or `SUPER_ADMIN` session.
They provide data for the manual-trip workflow:

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/api/v1/manual-trip-info` | Load eligible vehicles for the selector |
| POST | `/api/v1/manual-trip-info/search` | Search a vehicle's manual mileage records and the newest record's trip details; body: `{"vehicleNo":"..."}` |
| POST | `/api/v1/manual-trip-info/new-entry-form` | Load insert-form data and purpose choices; body: `{"vehicleNo":"...","eventDate":"2025-01-31T00:00:00"}` (`eventDate` is optional) |
| POST | `/api/v1/manual-trip-info/entries` | Save a manual trip entry; returns `201 Created` |
| GET | `/api/v1/manual-trip-info/entries/{vehicleNo}/{eventDate}` | Retrieve a saved manual trip entry |

Create a manual trip entry with a past `eventDate`, mileage between `1` and `9999.999`, `startLocation`, and `tripInfo` (letters, digits, commas, spaces, and hyphens only). Non-hired vehicles also require `driverName`. Optional fields are `driverServiceNo`, `remarks`, and `purpose`.

These endpoints return JSON. Invalid requests are rejected with `400`, unavailable vehicles return `404`, duplicate entries or approved monthly summaries return `409`, and unexpected database failures are returned through the API's Problem Details error handling.
