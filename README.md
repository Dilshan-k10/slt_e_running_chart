# e-Running chart backed

## Requirements

- .NET 10 SDK.
- Oracle Database with the imported `MONICA` schema.

## Setup

From the repository root:

```powershell
cd backend
```

On first setup, create the local settings file. Skip this step if it already exists:

```powershell
Copy-Item appsettings.Local.example.json appsettings.Local.json
```

Edit `ConnectionStrings:Oracle` in `backend/appsettings.Local.json` with your database username, password, and service address. This file is ignored by Git and loaded only in Development.

Start the API from `backend`:

```powershell
dotnet run
```

The API runs at `http://localhost:5180`.

## Test endpoints

| Method | URL | Purpose |
| --- | --- | --- |

| GET | `http://localhost:5129/api/monthly-summary` |

| POST | `http://localhost:5129/api/monthly-summary/approve` |
| POST | `http://localhost:5129/api/monthly-summary/search` |



| GET | `http://localhost:5129/api/monthly-summary/help` |




