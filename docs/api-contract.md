# API contract: Approve Daily Trips, Approve Monthly Trips, Manual Trip Info, Approving Officers, Remove Monthly Summary and Monthly Summary Not Approved report

Written for the .NET backend team. Describes what the frontend (`src/services/dailyTripService.ts`, `src/services/monthlyTripService.ts`) calls and expects. In dev mode the frontend uses mock data (`src/mocks/mockDailyTrips.ts`, `src/mocks/mockMonthlyTrips.ts`) that follows this contract. The general rules below apply to both pages; the [Approve Monthly Trips](#approve-monthly-trips) section is at the end.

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
  "costCentreName": "OPMC_Panadura",
  "category": "CAR",
  "owner": "SLT",
  "hired": false,
  "allocationDate": "2025-03-15"
}
```

| Field | Source (old system) | Notes |
|---|---|---|
| `costCentre` | `VDB_ALLCURALLO.COSTCENTRE`, mapped via `VDB_OLD_ERP_CC` if it is an old 8+ character code | |
| `costCentreName` | `VDB_CC.COSTCENTRENAME`, else `VDB_COSTCENTRES.USERSECTION`, else HR API | `null` if not found; the UI then shows `costCentre` |
| `category` | `VDB_ALLVEHICLES.CATEGORY` | nullable |
| `owner` | unknown, see open questions | nullable; the UI hides it when `null` |
| `hired` | unknown, to be confirmed | `true` for hired vehicles. Used by Manual Trip Info: the driver is not required for hired vehicles |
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
      "startLocation": "Galle Road, Panadura",
      "endTime": "10:02:05",
      "endLocation": "Main Street, Kalutara",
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

---

# Approve Monthly Trips

Page: `/dashboard/approve-running-chart/monthly-trips`. Open to users with `approveMonthlyTrips` (can change the YES/NO toggles) or `removeMonthlySummary` (view-only). The same [general rules](#general-rules) apply.

## Endpoints

### `GET /api/monthly-summaries?year={yyyy}&month={1-12}`

One summary per vehicle of the signed-in user for that month, sorted by `vehicleNo`. Returns `[]` when there is nothing for the month.

- For an approved month, return the stored `RUN_MONTHLY_SUMMARY` row.
- For a month that is not approved yet there is no row, so calculate the summary (same fields) from the month's daily data, with `status: null`, `approvedBy: null`, `approvedOn: null`.

```json
[
  {
    "vehicleNo": "TST-1001",
    "vehicleType": "Owned",
    "actualKmRun": 562.14,
    "approvedKmRun": 550.9,
    "notApprovedKmRun": 11.24,
    "totalFuelPumps": 61,
    "tankBalanceBom": 10,
    "totalFuelConsumed": 57.99,
    "tankBalanceEom": 13.01,
    "kmpl": 9.5,
    "approvedBy": "990004",
    "approvedOn": "2026-10-03",
    "summaryYear": 2026,
    "summaryMonth": 9,
    "yearMon": "2026-09",
    "remarks": "Monthly summary checked",
    "status": "APPROVED",
    "approvable": true,
    "blockReason": null
  },
  {
    "vehicleNo": "TST-1002",
    "vehicleType": "Hired",
    "actualKmRun": 1320.04,
    "approvedKmRun": 1082.43,
    "notApprovedKmRun": 237.61,
    "totalFuelPumps": 120,
    "tankBalanceBom": 12,
    "totalFuelConsumed": 113.94,
    "tankBalanceEom": 18.06,
    "kmpl": 9.5,
    "approvedBy": null,
    "approvedOn": null,
    "summaryYear": 2026,
    "summaryMonth": 11,
    "yearMon": "2026-11",
    "remarks": null,
    "status": null,
    "approvable": false,
    "blockReason": "Not all daily journeys for the month are approved for the vehicle"
  }
]
```

- `approvable`: `false` when mandatory data is missing (for example, not every daily journey of the month is approved, or the end-of-month tank balance is missing). The UI disables the YES toggle and shows `blockReason` in Remarks and as a tooltip.
- `blockReason`: required when `approvable` is `false`, otherwise `null`. At most 100 characters (it is shown in the Remarks column).

### `GET /api/monthly-summaries/last-approved`

The latest approved month for each of the user's vehicles. Shown in the "View Last Approved Summary Months" dialog.

```json
[
  {
    "vehicleNo": "TST-1001",
    "vehicleType": "Owned",
    "summaryYear": 2026,
    "summaryMonth": 10,
    "yearMon": "2026-10",
    "approvedBy": "990004",
    "approvedOn": "2026-11-03"
  }
]
```

### `POST /api/monthly-summaries/{year}/{month}/approval`

Called by the "Approved & Save Changes" button after the user confirms. The request lists only the vehicles whose YES/NO toggle the user changed; vehicles that are not listed keep their current state. `approved: false` sets an approved vehicle back to not approved (see open question 4). Blocked vehicles (`approvable: false`) are never sent by the UI.

Request:

```json
{
  "approvals": [
    { "vehicleNo": "TST-1001", "approved": true },
    { "vehicleNo": "TST-2001", "approved": true },
    { "vehicleNo": "TST-3002", "approved": false }
  ]
}
```

Response `200`: the month's summaries after saving (same shape as `GET /api/monthly-summaries`).

Rules the backend must enforce:

- `403` if the user does not have `approveMonthlyTrips` or the vehicle is not theirs.
- `422` if `approvals` is empty, a vehicle is listed more than once, a listed vehicle has no summary for the month, or a listed vehicle has `approvable: false`.
- `approved: true`: insert or update the `RUN_MONTHLY_SUMMARY` row with `STATUS = 'APPROVED'`, `APPROVEDBY` = the user's service number and `APPROVEDON` = today.
- `approved: false`: the vehicle's month is no longer approved, so the next `GET` returns it with `status: null`, `approvedBy: null` and `approvedOn: null`. How to store this (delete the row, or keep it with another `STATUS`) depends on open question 4.
- Apply all changes in one transaction: if one vehicle fails, save none.

## Column mapping (`RUN_MONTHLY_SUMMARY`)

| Field | Column | Notes |
|---|---|---|
| `vehicleNo` | `VEHICLENO` | |
| `vehicleType` | `VEHICLETYPE` | nullable |
| `actualKmRun` | `ACTUAL_KMRUN` | |
| `approvedKmRun` | `APPROVED_KMRUN` | |
| `notApprovedKmRun` | `NOT_APPROVED_KMRUN` | |
| `totalFuelPumps` | `TOTAL_FUEL_PUMPS` | shown as "Total Fuel Pumped" in the table |
| `tankBalanceBom` | `TANK_BALANCE_BOM` | |
| `totalFuelConsumed` | `TOTAL_FUEL_CONSUMED` | |
| `tankBalanceEom` | `TANK_BALANCE_EOM` | |
| `kmpl` | `KMPL` | one decimal |
| `approvedBy` | `APPROVEDBY` | service number |
| `approvedOn` | `APPROVEDON` | `YYYY-MM-DD` |
| `summaryYear` | `SUMMARY_YEAR` | |
| `summaryMonth` | `SUMMARY_MONTH` | 1–12 |
| `yearMon` | `YEARMON` | `YYYY-MM` |
| `remarks` | `REMARKS` | max 100 characters |
| `status` | `STATUS` | only `'APPROVED'` exists; `null` when no row is stored yet. Shown as "Already Done" ("Approved") |
| `approvable` | — | calculated by the backend. Shown as "Status" (True/False) for now |
| `blockReason` | — | calculated by the backend |

## Open questions for the BA

1. **Saving.** The design has no save button. The frontend added an "Approved & Save Changes" button at the top right of the results table (only for users with `approveMonthlyTrips`, and only when there are results). It saves every changed toggle of the month at once after a confirmation. Confirm this is the intended flow.
2. **"Already Done" and "Status (True/False)".** What does each column mean? For now "Already Done" shows "Approved" when the month is stored as `APPROVED`, and "Status" shows whether the vehicle can be approved (`approvable`).
3. **Blocked vehicles.** Can a vehicle with missing mandatory data (for example, "Not all daily journeys for the month are approved for the vehicle") ever be set to YES, or is it always blocked? The UI blocks it for now. Also: can an already approved month be set back to NO?
4. **"View Last Approved Summary Months".** What should this show (columns, which vehicles, how many months)? For now it lists the latest approved month for each of the user's vehicles.

# Manual Trip Info

Frontend: `src/services/manualTripService.ts`, mock data in `src/mocks/mockManualTrips.ts`. The rules that are not confirmed yet are in `src/config/manualTripConfig.ts`. The general rules at the top of this document apply. The page also uses `GET /api/vehicles/approvable?type=daily` (vehicle list), `GET /api/vehicles/{vehicleNo}` (`hired`), `GET /api/trip-purposes` and `GET /api/employees/{serviceNo}` (driver check).

Manual trips are rows in `RUN_CONSOLIDATED_TRIPINFO` with `ENTRYTYPE = 'MANUAL'` (GPS trips have an empty `ENTRYTYPE`). The table has no ID column, so a trip is identified by `VEHICLENO` + `EVENT_DATE` + `ORDER_NO`.

## Endpoints

### `GET /api/manual-trips?vehicleNo={vehicleNo}`

Manual trips of the vehicle, newest first.

```json
[
  {
    "vehicleNo": "TST-1001",
    "eventDate": "2026-10-05",
    "orderNo": 1,
    "mileageKm": 23.56,
    "startLocation": "Galle Road, Panadura",
    "tripInfo": "Panadura, Kalutara, Beruwala",
    "purpose": "Field Visit",
    "driverServiceNo": "880001",
    "driverName": "Test Driver One",
    "remarks": null,
    "approvalStatus": "APPROVED",
    "approvedBy": "889001",
    "approvedOn": "2026-10-07",
    "entryType": "MANUAL"
  }
]
```

- `403` if the user may not see the vehicle, `404` if the vehicle is unknown.

### `POST /api/manual-trips`

Needs the `manualTrips` permission.

```json
{
  "vehicleNo": "TST-1001",
  "eventDate": "2026-12-01",
  "mileageKm": 12.5,
  "startLocation": "Galle Road, Panadura",
  "tripInfo": "Panadura, Kalutara",
  "purpose": "Field Visit",
  "driverServiceNo": "880001",
  "remarks": null
}
```

Returns the saved trip (same shape as in the list) with `201` or `200`.

Rules the backend must enforce:

- `403` if the user does not have `manualTrips` or the vehicle is not theirs.
- `422` if:
  - `eventDate` is missing or in the future
  - `mileageKm` is not more than 0, or has more than 3 decimal places (`MILEAGE` is `NUMBER(10,3)`)
  - `startLocation` or `tripInfo` is longer than 200 characters
  - `purpose` is not in `RUN_TRIP_PURPOSE`
  - `remarks` is longer than 100 characters
  - `driverServiceNo` is missing for a non-hired vehicle, or the HR system doesn't know it
- Insert with `ENTRYTYPE = 'MANUAL'`, `APPROVAL_STATUS = 'PENDING'` and `ORDER_NO` = the next number for that vehicle and date.

### `DELETE /api/manual-trips/{vehicleNo}/{eventDate}/{orderNo}`

`eventDate` is `YYYY-MM-DD`. Returns `204`.

- `403` if the user does not have `removeTripData` (the executive officer, per the BRD use case diagram).
- `404` if no manual trip has this key. Only rows with `ENTRYTYPE = 'MANUAL'` may be deleted.
- `409` if the trip is approved (assumed for now, see open questions).

## Column mapping (`RUN_CONSOLIDATED_TRIPINFO`)

| Field | Column | Notes |
|---|---|---|
| `vehicleNo` | `VEHICLENO` | part of the key |
| `eventDate` | `EVENT_DATE` | part of the key, `YYYY-MM-DD` |
| `orderNo` | `ORDER_NO` | part of the key |
| `mileageKm` | `MILEAGE` | shown as "Run (Km)" / "Total Run (Km)" |
| `startLocation` | `START_LOCATION` | max 200 characters |
| `tripInfo` | `END_LOCATION` | to be confirmed. Places separated by commas, max 200 characters |
| `purpose` | `PURPOSE` | the purpose text from `RUN_TRIP_PURPOSE`, max 50 characters |
| `remarks` | `COMMENTS` | max 100 characters |
| `approvalStatus` | `APPROVAL_STATUS` | |
| `approvedBy` | `APPROVEDBY` | service number |
| `approvedOn` | `APPROVEDON` | `YYYY-MM-DD` |
| `entryType` | `ENTRYTYPE` | always `"MANUAL"` here |
| `driverServiceNo` | not in this table | see open questions. For daily trips the driver is stored per day in `RUN_MILEAGEINFO` |
| `driverName` | HR system | looked up from `driverServiceNo` |

## Open questions for the backend team and BA

1. **Driver.** Where is the driver of a manual trip stored? `RUN_CONSOLIDATED_TRIPINFO` has no driver column. For daily trips the driver is stored per day in `RUN_MILEAGEINFO`.
2. **Trip Info.** Is Trip Info stored in `END_LOCATION`?
3. **Delete.** Who can delete manual trips (the frontend uses `removeTripData`), and can approved trips be deleted (the frontend says no)?
4. **Purpose.** Is Purpose a list from `RUN_TRIP_PURPOSE` (the frontend uses a list) or free text?
5. **Driver check.** Does the driver check need a button, or is it enough to check when the field loses focus (the frontend checks on blur)?
6. **Vehicle list.** Should this page use the same vehicle list as Approve Daily Trips (`/api/vehicles/approvable?type=daily`) or a different one?
7. **Hired vehicles.** Which column says that a vehicle is hired (`hired` in `GET /api/vehicles/{vehicleNo}`)?

# Approving Officers

Frontend: `src/services/approvingOfficerService.ts`, mock data in `src/mocks/mockApprovingOfficers.ts`. The general rules at the top of this document apply. Every user with `viewApprovingOfficers` can open the page (BRD SCR-05, use case "View Approving Officers").

## Endpoints

### `GET /api/vehicles/approving-officers`

Returns the daily approving officer, monthly approving officer and executive officer of each vehicle the current user is linked to (as an approving officer, executive officer or viewer). Super users get all vehicles. The backend decides which vehicles to return; the frontend shows the list as it is. An empty list shows "No vehicles assigned to you".

An officer that is not set is `null` (the frontend shows "Not assigned").

```json
[
  {
    "vehicleNo": "TST-1001",
    "dailyOfficer": { "serviceNo": "990003", "name": "Mr. T.D. Approver" },
    "monthlyOfficer": { "serviceNo": "990004", "name": "Mr. T.M. Approver" },
    "executiveOfficer": { "serviceNo": "990005", "name": "Mr. T.E. Officer" }
  },
  {
    "vehicleNo": "TST-2001",
    "dailyOfficer": { "serviceNo": "889101", "name": "Ms. T.O. Approver" },
    "monthlyOfficer": null,
    "executiveOfficer": { "serviceNo": "990005", "name": "Mr. T.E. Officer" }
  }
]
```

## Column mapping (`VDB_ALLCURALLO`)

| Field | Column | Notes |
|---|---|---|
| `vehicleNo` | `VEHICLENO` | |
| `dailyOfficer.serviceNo` | `RC_APPR1_SVCNO` | `dailyOfficer` is `null` when this is empty |
| `dailyOfficer.name` | `RC_APPR1_NAME` | |
| `monthlyOfficer.serviceNo` | `RC_APPR2_SVCNO` | `monthlyOfficer` is `null` when this is empty |
| `monthlyOfficer.name` | `RC_APPR2_NAME` | |
| `executiveOfficer.serviceNo` | `EXOFFSVCNO` | `executiveOfficer` is `null` when this is empty |
| `executiveOfficer.name` | `EXOFFNAME` | |

## Open questions for the BA

1. **Officer functions.** The first note says all three officers can do any function. Does that mean a daily approving officer can also approve monthly summaries for that vehicle, and a monthly approving officer can approve daily trips?

# Remove Monthly Summary

Frontend: `src/services/monthlySummaryRemovalService.ts`, mock data in `src/mocks/mockSummaryRemoval.ts`. The rules that are not confirmed yet are in `src/config/monthlySummaryRemovalConfig.ts`. The general rules at the top of this document apply. The page also uses `GET /api/vehicles/approvable?type=daily` for the vehicle list.

The executive officer (`removeMonthlySummary`) removes approved monthly summaries of a vehicle when they need to be revised, or to start over after a long gap since the last approved month. Approved summaries are rows in `RUN_MONTHLY_SUMMARY` with `STATUS = 'APPROVED'`.

## Endpoints

### `GET /api/monthly-summaries/approved?vehicleNo={vehicleNo}`

The approved monthly summaries of the vehicle, latest month first. An empty array if there are none.

```json
[
  {
    "vehicleNo": "TST-1001",
    "eventDate": "2026-12-02",
    "orderNo": 1,
    "purpose": "Others",
    "startTime": "14:17:55",
    "endTime": "14:50:31",
    "startLocation": "Nivasipura Road, Kotugoda Junction, Croose Watta",
    "endLocation": "Nivasipura Road, Kotugoda Junction, Croose Watta",
    "mileageKm": 10.84,
    "approvedBy": "889001",
    "driverName": "Test Driver One"
  }
]
```

- Only trips with `APPROVAL_STATUS = 'APPROVED'` are returned (assumed for now, see open questions). The response has no approval status, because the filter is applied on the server.
- `403` if the user may not view the vehicle, `404` if the vehicle is unknown.
- `422` if a date is missing or invalid, `from` is after `to`, a date is in the future, or `from` and `to` are in different calendar months (both dates must be in the same month and year). The frontend checks the same rules before calling.

## Column mapping (`RUN_CONSOLIDATED_TRIPINFO`)

| Field | Column | Column on screen | Notes |
|---|---|---|---|
| `vehicleNo` | `VEHICLENO` | | part of the key |
| `eventDate` | `EVENT_DATE` | Date | part of the key, `YYYY-MM-DD`; shown as DD/MM/YYYY |
| `orderNo` | `ORDER_NO` | | part of the key, used for sorting |
| `purpose` | `PURPOSE` | Purpose | |
| `startTime` | `START_TIME` | Start Time | `hh:mm:ss` |
| `endTime` | `END_TIME` | End Time | `hh:mm:ss` |
| `startLocation` | `START_LOCATION` | Start Location | |
| `endLocation` | `END_LOCATION` | End Location | |
| `mileageKm` | `MILEAGE` | (Km) Run | shown with 2 decimals |
| `approvedBy` | `APPROVEDBY` | Aprvd.By | service number |
| `driverName` | not in this table | Driver Name | the driver is stored per day in `RUN_MILEAGEINFO` (daily approval); the name comes from the HR system |

## Open questions for the BA

1. **Approved trips only.** Should only approved trips be shown, or all trips? (The frontend assumes approved only.)
2. **Date range within one month.** Must the range be within one calendar month? (The frontend assumes yes: `from` and `to` must be in the same month and year.)
3. **Vehicles.** Which vehicles can a user view here: only those where they are an approving officer, or viewers (`LEVEL1_VIEWER`) too? (The frontend assumes viewers too.)
    "approvedKmRun": 850.35,
    "summaryYear": 2026,
    "summaryMonth": 10,
    "yearMon": "2026-10",
    "approvedBy": "990004",
    "approvedOn": "2026-11-04"
  }
]
```

- `403` if the user does not have `removeMonthlySummary` or the vehicle is not theirs.
- `404` if the vehicle is unknown.

### `DELETE /api/monthly-summaries/{vehicleNo}/{year}/{month}`

Removes one approved month. `month` is 1–12. Returns `204`.

- `403` if the user does not have `removeMonthlySummary` or the vehicle is not theirs.
- `404` if the vehicle has no approved summary for that month.
- `409` if a later approved month exists for the vehicle (summaries are removed sequentially, latest first; see open question 1).

### `DELETE /api/monthly-summaries/{vehicleNo}`

Removes every approved month of the vehicle in one transaction. Returns `200`:

```json
{ "removedCount": 5 }
```

- `403` if the user does not have `removeMonthlySummary` or the vehicle is not theirs.
- `404` if the vehicle is unknown. A vehicle with no approved months returns `{ "removedCount": 0 }`.

## Column mapping (`RUN_MONTHLY_SUMMARY`, rows with `STATUS = 'APPROVED'`)

| Field | Column | Notes |
|---|---|---|
| `vehicleNo` | `VEHICLENO` | |
| `approvedKmRun` | `APPROVED_KMRUN` | shown as "Approved Km" |
| `summaryYear` | `SUMMARY_YEAR` | |
| `summaryMonth` | `SUMMARY_MONTH` | 1–12, shown with 2 digits |
| `yearMon` | `YEARMON` | `YYYY-MM`, used for sorting (latest first) |
| `approvedBy` | `APPROVEDBY` | service number |
| `approvedOn` | `APPROVEDON` | `YYYY-MM-DD`, shown as `YYYY/MM/DD` |

## Open questions for the BA

1. **Sequential removal.** Does "sequentially" mean only the latest approved month can be removed? The UI enables Remove only for the latest month for now (`sequentialRemoval` in the config).
2. **Remove All.** Does Remove All remove every approved month for the vehicle, or only from a chosen month onwards? For now it removes every approved month.
3. **Daily approvals.** After removing a month, do the daily approvals for that month stay approved?

# Monthly Summary Not Approved report

Frontend: `src/services/monthlySummaryReportService.ts`, mock data in `src/mocks/mockMonthlySummaryReport.ts`. The rules that are not confirmed yet are in `src/config/monthlySummaryReportConfig.ts`. The general rules at the top of this document apply. Every user with `viewReports` can open the page (BRD SCR-10).

The user picks a month and, optionally, a region and presses View to see the vehicles whose monthly summary for that month is not approved yet. Export to Excel is done in the browser from the rows already loaded, so there is no export endpoint.

## Endpoints

### `GET /api/regions`

The regions for the Region dropdown, sorted by name.

```json
[
  { "code": "TST-CENTRAL", "name": "Test Region Central" },
  { "code": "TST-NORTH", "name": "Test Region North" }
]
```

`code` is `RUN_REGIONS.REGION`. `name` is the text shown in the dropdown; if `RUN_REGIONS` has no description column, return `REGION` in both fields.

### `GET /api/reports/monthly-summary-not-approved?month={YYYY-MM}&region={code}`

`region` is optional. When it is left out, return vehicles from all regions (see open question 1). The rows are sorted by `vehicleNo`; an empty array means every monthly summary for that month is approved.

A vehicle is "not approved" for the month when it has no `RUN_MONTHLY_SUMMARY` row for that `YEARMON`, or its row has `STATUS` other than `'APPROVED'` (see open question 2). Only vehicles the user may see are returned (see the general rules).

```json
[
  {
    "vehicleNo": "TST-3002",
    "vehicleType": "Owned",
    "dailyApproverName": "Test Officer One",
    "monthlyApproverName": "Test Officer Two",
    "userDivision": null,
    "userSection": "Test Section A",
    "region": "TST-NORTH"
  }
]
```

Empty values are `null`. The page shows them as "—"; the Excel file leaves the cell empty.

- `400` if `month` is not a valid `YYYY-MM` or is in the future.
- `403` if the user does not have `viewReports`.
- `404` if `region` is unknown.

## Column mapping

| Field | Column | Shown as |
|---|---|---|
| `vehicleNo` | `VDB_ALLCURALLO.VEHICLENO` | Vehicle No |
| `vehicleType` | `VDB_ALLCURALLO.VEHICLETYPE` | Vehicle Type |
| `dailyApproverName` | `VDB_ALLCURALLO.RC_APPR1_NAME` | Daily Approver Name |
| `monthlyApproverName` | `VDB_ALLCURALLO.RC_APPR2_NAME` | Monthly Approver Name |
| `userDivision` | `VDB_ALLCURALLO.USERDIVISION` | User Division (see open question 3) |
| `userSection` | `VDB_ALLCURALLO.USERSECTION` | User Section |
| `region` | `VDB_COSTCENTRES.REGION` | used for the filter, not shown |

The month filter uses `RUN_MONTHLY_SUMMARY.YEARMON` (`YYYY-MM`) and `RUN_MONTHLY_SUMMARY.STATUS`, joined on `VEHICLENO`.

Region link (from the BRD ER diagram): `VDB_ALLCURALLO.COSTCENTRE` → `VDB_COSTCENTRES.COSTCENTRE`, `VDB_COSTCENTRES.REGION` → `RUN_REGIONS.REGION` (`RUN_REGIONS` has `REGION` and `REGION_HEAD_SVCNO`).

## Decided

- **Column headers.** The page and the Excel file show "Daily Approver Name" and "Monthly Approver Name" instead of the design's "RC_APPR1_NAME" and "RC_APPR2_NAME". The API fields and DB columns stay as in the column mapping.

## Open questions for the BA

1. **Region.** Is region required, or can the report show all regions? For now it is optional and empty means all regions (`regionRequired` in the config).
2. **Not approved.** Which vehicles count as "not approved": those with no summary for the month yet, those whose summary `STATUS` is not `APPROVED`, or both? For now both (`notApproved` in the config).
3. **User Division.** Where does User Division come from? It is mapped to `VDB_ALLCURALLO.USERDIVISION` for now, and it is empty in the design.
4. **Excel title row.** Should the Excel file have a title row (report name, month, region, generated date) above the headers? For now it starts with the header row.
5. **Region link.** Please confirm that a vehicle's region is found through `VDB_ALLCURALLO.COSTCENTRE` → `VDB_COSTCENTRES.REGION` → `RUN_REGIONS`. The `VDB_COSTCENTRES` structure we were given (`design-reference/db/costcentres.txt`) only has `COSTCENTRE` and `USERSECTION`, without `REGION`.
