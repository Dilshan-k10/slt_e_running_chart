# API contract: Approve Daily Trips

Written for the .NET backend team. Describes what the frontend (`src/services/dailyTripService.ts`) calls and expects. In dev mode the frontend uses mock data (`src/mocks/mockDailyTrips.ts`) that follows this contract.

## General rules

- All endpoints need the Entra ID bearer token (`Authorization: Bearer …`), as in [backend-auth-requirements.md](backend-auth-requirements.md).
- JSON property names are **camelCase**.
- Dates are `YYYY-MM-DD` strings, months are `YYYY-MM`, clock times and durations are `hh:mm:ss` strings.
- Approval status is always one of `"APPROVED"`, `"PENDING"`, `"DISAPPROVED"`.
- Errors: return a status code plus a ProblemDetails body (`{ "title": "...", "detail": "..." }`). The frontend shows `detail`, else `title`, to the user.
  - `403`: the user may not see or approve this vehicle
  - `404`: unknown vehicle, day or employee
  - `409`: the day is locked
  - `422`: validation failed (see the save endpoint)
- Check permissions on the server for every call, not only in the UI. A vehicle belongs to the user if their service number is in `RC_APPR1_SVCNO`, `RC_APPR2_SVCNO`, `LEVEL1_VIEWER` or `EXOFFSVCNO` of `VDB_ALLCURALLO` (super users see all non-disposed vehicles). Only the daily approving officer (`RC_APPR1_SVCNO`) and super users may approve. See [old-system-roles.md](../design-reference/db/old-system-roles.md).

## Endpoints

### `GET /api/vehicles/approvable?type=daily`

Vehicles the signed-in user can open on the Approve Daily Trips page.

```json
[
  { "vehicleNo": "TST-1001", "canApprove": true },
  { "vehicleNo": "TST-2001", "canApprove": false }
]
```

- `canApprove`: the user may approve daily trips for this vehicle. `false` means view-only (for example, a viewer or executive officer only).

### `GET /api/vehicles/{vehicleNo}`

```json
{
  "vehicleNo": "TST-1001",
  "costCentre": "CC-TEST-01",
  "costCentreName": "OPMC_Testville",
  "category": "CAR",
  "owner": "SLT",
  "allocationDate": "2025-03-15"
}
```

| Field | Source (old system) | Notes |
|---|---|---|
| `costCentre` | `VDB_ALLCURALLO.COSTCENTRE`, mapped via `VDB_OLD_ERP_CC` if it is an old 8+ character code | |
| `costCentreName` | `VDB_CC.COSTCENTRENAME`, else `VDB_COSTCENTRES.USERSECTION`, else HR API | `null` if not found; the UI then shows `costCentre` |
| `category` | `VDB_ALLVEHICLES.CATEGORY` | nullable |
| `owner` | unknown, see open questions | nullable; the UI hides it when `null` |
| `allocationDate` | `VDB_ALLCURALLO.ALLOCATION_STARTDATE` | nullable |

### `GET /api/daily-trips?vehicleNo={vehicleNo}&month={YYYY-MM}`

One row per day that has trips in the month, sorted by date ascending. Returns `[]` for a month with no trips.

```json
[
  {
    "vehicleNo": "TST-1001",
    "eventDate": "2026-11-12",
    "drivingDuration": "01:25:04",
    "mileageKm": 23.56,
    "approvalStatus": "APPROVED",
    "approvedBy": "990003",
    "approvedOn": "2026-11-13",
    "driverServiceNo": "880001",
    "driverName": "Test Driver One",
    "remarks": null,
    "locked": false
  }
]
```

| Field | Source (old system) | Notes |
|---|---|---|
| `drivingDuration`, `mileageKm` | Totals of the day's trips (`RUN_MILEAGEINFO.DRIVING_DURATION` / `MILEAGE` once approved) | |
| `approvalStatus` | See "Approval status" below | |
| `approvedBy`, `approvedOn` | `RUN_MILEAGEINFO.APPROVEDBY` / `APPROVEDON` | `null` while pending |
| `driverServiceNo`, `driverName` | `RUN_MILEAGEINFO.DRIVER_SVCNO` / `DRIVER_NAME` | `null` while pending |
| `remarks` | `RUN_MILEAGEINFO.REMARKS` | |
| `locked` | New. `true` when the day can no longer be changed, for example because the monthly summary for that month is approved | When `true` the Trip Information page is view-only |

### `GET /api/daily-trips/{vehicleNo}/{date}/trips`

The day summary (same shape as above) plus its trips, sorted by start time. `404` if the vehicle has no trips that day.

```json
{
  "summary": { "...": "same shape as one item of GET /api/daily-trips" },
  "trips": [
    {
      "tripId": 1,
      "startTime": "08:49:45",
      "startLocation": "Sample Road, Testville",
      "endTime": "10:02:05",
      "endLocation": "Demo Junction, Mockford",
      "mileageKm": 12.06,
      "drivingDuration": "00:32:05",
      "approvalStatus": "PENDING",
      "purpose": null,
      "remark": null,
      "outOfHours": false
    }
  ]
}
```

| Field | Source (old system) | Notes |
|---|---|---|
| `tripId` | `ORDER_NO` (unique per vehicle and day) | Sent back when saving |
| `startTime`, `startLocation`, `endTime`, `endLocation` | `START_TIME`, `START_LOCATION`, `END_TIME`, `END_LOCATION` | |
| `mileageKm`, `drivingDuration` | `MILEAGE`, `DRIVING_DURATION` | |
| `approvalStatus` | `RUN_CONSOLIDATED_TRIPINFO.APPROVAL_STATUS` | See "Approval status" |
| `purpose` | `PURPOSE` (text, matches `RUN_TRIP_PURPOSE.PURPOSE`) | nullable |
| `remark` | `COMMENTS` (max 100 characters) | nullable |
| `outOfHours` | New, calculated by the backend | `true` if the trip is outside official hours. The UI shows an "Out of hours" marker and requires a remark when such a trip is set to NO |

Trips must come from `RUN_CONSOLIDATED_TRIPINFO` (GPS + manual trips), not `RUN_RUNNING_TRIPINFO`.

### `GET /api/trip-purposes`

```json
[
  { "id": "Official Duty", "label": "Official Duty", "order": 1 },
  { "id": "Field Visit", "label": "Field Visit", "order": 2 }
]
```

`RUN_TRIP_PURPOSE` has no ID column (only `PURPOSE`, `ORDERNO`), so `id` is the purpose text. `order` is `ORDERNO`.

### `GET /api/employees/{serviceNo}`

Driver check. The backend looks the employee up in the HR system.

```json
{ "serviceNo": "880001", "name": "Test Driver One" }
```

`404` if there is no such employee.

### `POST /api/daily-trips/{vehicleNo}/{date}/approval`

Saves the approval for every trip of the day. Used by both "Approved & Save Changes" and "Disapprove All" (all `approved: false`).

Request:

```json
{
  "driverServiceNo": "880001",
  "trips": [
    { "tripId": 1, "approved": true, "purposeId": "Official Duty", "remark": null },
    { "tripId": 2, "approved": false, "purposeId": null, "remark": "Not an official trip." }
  ]
}
```

Response `200`: the updated day summary (same shape as one item of `GET /api/daily-trips`).

Rules the backend must enforce:

- `403` if the user cannot approve this vehicle (`canApprove` would be `false`).
- `409` if the day is `locked`.
- `422` if:
  - `trips` doesn't contain every trip of the day exactly once
  - at least one trip has `approved: true` and `driverServiceNo` is missing or not a valid employee (a driver is not needed when every trip is disapproved)
  - an `outOfHours` trip has `approved: false` and no `remark`
  - a `remark` is longer than 100 characters
- Set `approvedBy` to the signed-in user's service number and `approvedOn` to today.
- Store `driverServiceNo` and the HR name on the day.

## Approval status

Agreed rule (the frontend mock follows it in `src/utils/approvalStatus.ts`):

- Trip: `approved: true` → `APPROVED`, `approved: false` → `DISAPPROVED`. Never-saved trips are `PENDING`.
- Day: `PENDING` until saved. After saving, `APPROVED` if at least one trip is approved, `DISAPPROVED` if all trips are not approved.

What the old database holds:

- `RUN_RUNNING_TRIPINFO` (raw GPS trips): `APPROVAL_STATUS` is always empty, so approval is not stored there.
- `RUN_CONSOLIDATED_TRIPINFO` (GPS + manual trips): `APPROVAL_STATUS` is `'APPROVED'` for approved trips and empty otherwise. This is where trip approval is stored.
- `RUN_MILEAGEINFO` (daily mileage): only has rows with `'APPROVED'`. A day with no row there is still pending.
- There is no `DISAPPROVED` value anywhere in the old data.

## Open questions for the backend team

1. **Storing DISAPPROVED.** The frontend needs `APPROVED`, `PENDING` and `DISAPPROVED`, but the old data only has `'APPROVED'` or empty. Decide how to store `DISAPPROVED` (for trips in `RUN_CONSOLIDATED_TRIPINFO`, and for days, which today only get a `RUN_MILEAGEINFO` row when approved) and how to map the old values (empty = `PENDING`?). Old rows that were rejected cannot be told apart from never-reviewed ones.
2. **Owner.** `VDB_ALLCURALLO` has no owner column (only `VEHICLETYPE`: `LEASED`, `HIRED`, …). Where does "Owner: SLT" come from? Until this is known, return `owner: null` and the UI will hide it.
3. **Out of hours.** Which hours count as official (the mock uses 07:00–19:00), and do weekends or public holidays count as out of hours?
4. **Locked.** Confirm when a day becomes `locked`. The frontend assumes: once the monthly summary for that vehicle and month is approved (`RUN_MONTHLY_SUMMARY`).
5. **Day totals when trips are disapproved.** Should `RUN_MILEAGEINFO.MILEAGE` / `DRIVING_DURATION` include only approved trips, or all trips?
6. **Purpose ID.** `RUN_TRIP_PURPOSE` has no key, so the purpose text is used as `id`. Add a real ID column if purposes can be renamed.
