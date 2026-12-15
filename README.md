# e-Running Chart API

## Requirements

- .NET 10 SDK
- An Oracle database with the `MONICA` schema

## Local setup

From the project root, create local settings if they do not already exist:

```powershell
Copy-Item appsettings.Local.example.json appsettings.Local.json
```

Set the local Oracle connection string and test user in `appsettings.Local.json`. This file is ignored by Git and loaded only in Development.

Run the project from the root:

```powershell
dotnet run
```

The default HTTP address is `http://localhost:5129`.
