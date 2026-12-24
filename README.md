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

The default HTTP address is `http://localhost:5129`.
