# e-Running Chart API

## Requirements

- .NET 10 SDK
- An Oracle database with the `MONICA` schema

## Local setup

From the project root, create local settings if they do not already exist:

```powershell
Copy-Item appsettings.Local.example.json appsettings.Local.json
```

Set the local Oracle connection string in `appsettings.Local.json`. This file is ignored by Git and loaded only in Development.

The APIs require an authenticated user identity whose `Identity.Name` contains the employee service number (or `DOMAIN\serviceNumber`). Login and authentication middleware must be configured separately.

Run the project from the root:

```powershell
dotnet run
```

The default HTTP address is `http://localhost:5129`.
