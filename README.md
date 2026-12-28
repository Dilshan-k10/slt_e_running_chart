# e-Running Chart API

## Requirements

- .NET 10 SDK
- An Oracle database with the application schema

## Local setup

From the project root, create local settings if they do not already exist:

```powershell
Copy-Item appsettings.Local.example.json appsettings.Local.json
```

Set the Oracle connection string in `appsettings.Local.json` using an account that owns the application tables or has the required synonyms and permissions. This file is ignored by Git and loaded only in Development.

For vehicle-specific access, the login username is currently treated as the employee service number.

Run the project from the root:

```powershell
dotnet run
```

Set `ConnectionStrings:Oracle` and `LocalTesting:UserId` in `appsettings.Local.json`. Never commit the populated local file or credentials. Set allowed frontend origins in `appsettings.Development.json` under `Cors:AllowedOrigins` when using a separate frontend.

Run the API from the repository root:

```powershell
dotnet run --project .\slt_e_running_chart.csproj --launch-profile http
```

The API listens at `http://localhost:5129`.

## Authentication

The login endpoint validates the username and password against the Oracle `ERUN_USERS` and `ERUN_USER_ROLES` tables, then issues an HTTP-only cookie session:

| Method | URL | Purpose |
| --- | --- | --- |
| POST | `/api/auth/login` | Sign in with a JSON `username` and `password` |
| POST | `/api/auth/logout` | Sign out and clear the session cookie |

The password stored in `ERUN_USERS.PASSWORD_HASH` must use the ASP.NET Core Identity password-hasher format. Protected role-check endpoints are available under `/api/role-test/`.

## Other endpoints

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/api/health` | Check that the API is running |
| GET | `/weatherforecast` | Sample forecast endpoint |

The `/api/lookups/fuel-types` route is not implemented in the current API.

## Monthly summary and approval

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/e-RunningChart/Approvers` | Load approvers available to the current user |
| GET | `/e-RunningChart/Approvers/all-vehicles` | Load approver assignments for all vehicles |
| GET | `/e-RunningChart/RemoveMonthlySummary` | Load vehicles eligible for monthly-summary removal |
| POST | `/e-RunningChart/RemoveMonthlySummary` | Search monthly summaries for a selected vehicle |

## Manual trip information

The manual-trip endpoints require an authenticated `ADMIN` or `SUPER_ADMIN` session.
They provide data for the manual-trip workflow:

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/api/manual-trip-info` | Load eligible vehicles for the selector |
| POST | `/api/manual-trip-info/search` | Search a vehicle's manual mileage records and the newest record's trip details; body: `{"vehicleNo":"..."}` |
| POST | `/api/manual-trip-info/new-entry-form` | Load insert-form data and purpose choices; body: `{"vehicleNo":"...","eventDate":"2025-01-31T00:00:00"}` (`eventDate` is optional) |
| POST | `/api/manual-trip-info/entries` | Save a manual trip entry; returns `201 Created` |
| GET | `/api/manual-trip-info/entries/{vehicleNo}/{eventDate}` | Retrieve a saved manual trip entry |

Create a manual trip entry with a past `eventDate`, mileage between `1` and `9999.999`, `startLocation`, and `tripInfo` (letters, digits, commas, spaces, and hyphens only). Non-hired vehicles also require `driverName`. Optional fields are `driverServiceNo`, `remarks`, and `purpose`.

These endpoints return JSON. Invalid requests are rejected with `400`, unavailable vehicles return `404`, duplicate entries or approved monthly summaries return `409`, and unexpected database failures are returned through the API's Problem Details error handling.

## Tank balance

Tank-balance endpoints require a user whose group and vehicle assignments allow access. They use the legacy vehicle eligibility rules and return JSON:

| Method | URL | Purpose |
| --- | --- | --- |
| GET | `/api/tank-balances/vehicles` | Load vehicles available to the current user |
| GET | `/api/vehicles/{vehicleNo}/tank-balance` | Read tank balance, as-at date, fuel-consumption rate, and update audit fields |
| PUT | `/api/vehicles/{vehicleNo}/tank-balance` | Create or update the tank balance and fuel-consumption rate |

The PUT body requires `asAtDate`, `balanceLiters` (0.01-999.99), and `fuelConsumptionRate` (1-100). An existing balance cannot be changed once a monthly summary exists for the vehicle. A vehicle without an owned-vehicle record cannot save a fuel-consumption rate.

The default HTTP address is `http://localhost:5129`.
