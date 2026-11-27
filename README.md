# e-Running Chart API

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

The default development URL is `http://localhost:5180`.
