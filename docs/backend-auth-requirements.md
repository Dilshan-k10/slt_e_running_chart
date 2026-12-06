# e-Running Chart: backend requirements for sign-in and permissions

The new e-Running Chart frontend (React SPA) signs users in with **Microsoft Entra ID (Azure)** using MSAL and the
redirect flow. Azure only proves *who* the user is. **What the user may do comes from the .NET backend**, through
`GET /api/users/me`, using the same rules as the old ASP.NET system.

This document lists what the backend team needs to set up. All service numbers and names in the examples are fake.

---

## 1. Azure app registrations

| Registration | Settings |
|---|---|
| **SPA (frontend)** | Platform **Single-page application** (auth code flow with PKCE). Redirect URIs: `http://localhost:5173/login` (development) and `https://<production-host>/login`. Front-channel logout URL: the site root. No client secret. |
| **API (backend)** | **Expose an API** with a delegated scope, for example `api://<api-client-id>/access_as_user`. |
| **API permission** | Give the SPA the delegated permission to that scope and grant **admin consent** for the tenant. |

Please send the frontend team these values. They are not secrets, but keep them out of public places.

| Frontend setting | Value |
|---|---|
| `VITE_AZURE_TENANT_ID` | Directory (tenant) ID |
| `VITE_AZURE_CLIENT_ID` | Application (client) ID of the SPA registration |
| `VITE_AZURE_API_SCOPE` | The full scope string, e.g. `api://<api-client-id>/access_as_user` |
| `VITE_AZURE_REDIRECT_URI` | The redirect URI registered for each environment |

## 2. Token validation (.NET)

The SPA sends `Authorization: Bearer <access token>` on every API request.

- Use **Microsoft.Identity.Web** (`AddMicrosoftIdentityWebApi`).
- Accept tokens **only from our tenant**: check the issuer and tenant ID.
- Check that the **audience** is the API registration.
- Check that the **`scp` claim** contains `access_as_user`.
- Put `[Authorize]` on every controller or endpoint. Use a fallback policy that requires a signed-in user.
- Never trust a service number, role or permission sent in a request body, query string or header. Always work them
  out on the server from the validated token.

## 3. Finding the user's service number (decision needed)

The old system got the service number from the Windows login (`DOMAIN\<serviceNo>`). The backend team needs to choose
which **Entra claim** holds it, for example:

- `employeeId` or `onPremisesSamAccountName`, added to the access token as **optional claims**, or
- the part of the UPN before `@intranet.slt.lk`.

Whatever is chosen, it must come from the validated token.

## 4. `GET /api/users/me`

### Response (200), JSON in camelCase

```json
{
  "serviceNumber": "990003",
  "name": "Test Daily Approver",
  "accessLevel": "normalUser",
  "permissions": [
    "approveDailyTrips",
    "manualTrips",
    "fuelReconcile",
    "viewRunningChart",
    "viewApprovingOfficers",
    "viewHelp"
  ]
}
```

| Field | Source |
|---|---|
| `serviceNumber` | From the token (see section 3). |
| `name` | The token's `name` claim. `RUN_USERS` has no name column. |
| `accessLevel` | From `RUN_USERS.GROUPID` (row with `ACTIVE_STATUS = 'ACTIVE'`): `0` → `superUser`, `1` → `administrator`, `3` → `viewOnly`. `2`, or no row → `normalUser`. |
| `permissions` | Everything from the user's access level, **plus** everything from their vehicle roles (see section 5). No duplicates. |

### Status codes

| Status | When |
|---|---|
| **200** | Signed in and allowed. This includes users with no vehicles: they get `["viewHelp"]`. |
| **401** | Token missing, expired or invalid. The frontend asks the user to sign in again. |
| **403** | The account is blocked, e.g. `RUN_USERS.GROUPID = -1` (INACTIVE). The frontend shows "no access" and offers sign-out. |

Send errors as **ProblemDetails** (`title`, `detail`). The frontend shows `detail` or `title` to the user.

## 5. Permission mapping

These are the permission strings the frontend understands:

| Permission | Allows |
|---|---|
| `approveDailyTrips` | Approve daily trips |
| `approveMonthlyTrips` | Approve the monthly summary |
| `manualTrips` | Manual trip info |
| `removeTripData` | Remove a day's trip data |
| `removeMonthlySummary` | Remove a monthly summary |
| `fuelReconcile` | Balance in tank, fuel pumps |
| `viewRunningChart` | View the running chart |
| `viewApprovingOfficers` | View the approving officers for the user's vehicles |
| `viewReports` | Monthly Summary Not Approved report |
| `statusReport` | Status report |
| `manageUsers` | Manage special users (`RUN_USERS`) |
| `viewHelp` | Help pages |

### From `RUN_USERS.GROUPID` (via `VDB_USERGROUPS`)

| GROUPID | Access level | Permissions |
|---|---|---|
| `0` SUPER USER | `superUser` | All 12 permissions |
| `3` VIEW ONLY USER | `viewOnly` | `viewRunningChart`, `viewReports`, `statusReport`, `viewApprovingOfficers`, `viewHelp` |
| `1` ADMINISTRATOR | `administrator` | **To be confirmed.** Suggestion: everything except `manageUsers`. |
| `2` NORMAL USER / no row | `normalUser` | Only what the vehicle roles give, plus `viewHelp` |
| `-1` INACTIVE | — | Return **403** |

### From vehicle roles in `VDB_ALLCURALLO` (vehicles with `STATUS != 'DISPOSED'`)

A user can hold different roles on different vehicles. Give them every permission from every role they hold.

| Column matching the service number | Role | Permissions |
|---|---|---|
| `RC_APPR1_SVCNO` | Daily approver | `approveDailyTrips`, `manualTrips`, `fuelReconcile`, `viewRunningChart`, `viewApprovingOfficers`, `viewHelp` |
| `RC_APPR2_SVCNO` | Monthly approver | `approveMonthlyTrips`, `manualTrips`, `fuelReconcile`, `viewRunningChart`, `viewApprovingOfficers`, `viewHelp` |
| `EXOFFSVCNO` | Executive officer | `approveDailyTrips`, `approveMonthlyTrips`, `manualTrips`, `removeTripData`, `removeMonthlySummary`, `fuelReconcile`, `viewRunningChart`, `viewApprovingOfficers`, `viewHelp` |
| `LEVEL1_VIEWER` | Viewer | **To be confirmed.** Suggestion: `viewRunningChart`, `viewHelp`, limited to their vehicles |

### Test users the frontend uses in development

The backend can use these to compare results. They are fake.

| Mock user | Service no. | Access level | Permissions |
|---|---|---|---|
| Super user | 990001 | `superUser` | All 12 |
| View-only user | 990002 | `viewOnly` | `viewRunningChart`, `viewReports`, `statusReport`, `viewApprovingOfficers`, `viewHelp` |
| Daily approver | 990003 | `normalUser` | `approveDailyTrips`, `manualTrips`, `fuelReconcile`, `viewRunningChart`, `viewApprovingOfficers`, `viewHelp` |
| Monthly approver | 990004 | `normalUser` | `approveMonthlyTrips`, `manualTrips`, `fuelReconcile`, `viewRunningChart`, `viewApprovingOfficers`, `viewHelp` |
| Executive officer | 990005 | `normalUser` | `approveDailyTrips`, `approveMonthlyTrips`, `manualTrips`, `removeTripData`, `removeMonthlySummary`, `fuelReconcile`, `viewRunningChart`, `viewApprovingOfficers`, `viewHelp` |
| No special access | 990006 | `normalUser` | `viewHelp` |

## 6. Checks on every other endpoint

The frontend hides menu items and blocks pages, but that is **not** security. Every endpoint must:

1. Check the permission on the server, e.g. approving daily trips needs `approveDailyTrips`.
2. Check the **vehicle**. The user must hold the right role on that vehicle in `VDB_ALLCURALLO`, unless they are a
   super user. For example, a daily approver may only approve trips for vehicles where they are `RC_APPR1_SVCNO` (or
   `EXOFFSVCNO`).
3. Use parameterised SQL. The old system built some queries by joining strings.

Vehicle drop-downs should be filtered on the server the same way. Super users see every vehicle that isn't disposed.

## 7. CORS

| Setting | Value |
|---|---|
| Allowed origins | `http://localhost:5173` and the production frontend origin |
| Allowed headers | `Authorization`, `Content-Type` |
| Allowed methods | `GET`, `POST`, `PUT`, `DELETE` |
| Credentials | Not needed (the token is sent as a Bearer header, not a cookie) |

Make sure preflight (`OPTIONS`) requests succeed without a token.

## 8. Open questions

1. Which Entra claim holds the service number (section 3)?
2. What should ADMINISTRATOR (`GROUPID = 1`) be allowed to do?
3. What should a `LEVEL1_VIEWER` be allowed to do?
4. Should users with no vehicles and no `RUN_USERS` row get in (with Help only), or be refused with 403?
