# SLT e-Running Chart
## Proposed API Specification and Migration Scope

Version: 1.0 - Consolidated API proposal  
Prepared: 5 November 2026 (Asia/Colombo)  
Sources reviewed: current repository, branch `dinushka`; bundled help guides; supplied `E-Running_Chart_System.pdf` (13 pages)  
Audience: business owners, project managers, backend developers, frontend developers, QA, and integration teams

This document consolidates 37 proposed API operations for a separate frontend and backend: the original 35 workflow/integration operations plus two read-only operations for the existing Help and troubleshooting documents. The API does not exist yet. Routes, JSON names, status codes, and response structures below are proposed contracts. Descriptions of legacy behavior are based on application source, bundled guides, and visual inspection of all screenshot pages in the supplied UI document, not on a live production verification.

The objective is to preserve the agreed business rules and operational flow while replacing Web Forms postbacks with HTTP API calls. This is the consolidated documentation baseline for sharing and implementation planning; it does not represent approval of unresolved business decisions. Database routines, background-program source, and some deployment settings are unavailable; the confirmation items in section 13 must be resolved before this becomes an implementation contract.

The supplied PDF establishes visible screens, labels, fields, and user actions. Source code establishes the implemented handlers and queries. Where screenshot guidance and executable code differ, both are recorded explicitly so the project owner can decide the intended behavior before implementation.

## 1. Scope and intended architecture

The frontend will display vehicles, journeys, fuel transactions, approvals, and reports. The backend will authenticate callers, check operation-specific access, execute business rules, access Oracle, and call external services. Oracle can remain the existing system of record.

The workflow remains: select a vehicle; review daily journeys; authorize individual trips; record driver and purpose information; reconcile fuel; approve monthly summaries; produce reports. Manual entries and correction workflows remain available under their existing eligibility conditions.

The API includes identity and vehicle access, daily reviews, manual journeys, fuel settings and purchases, monthly approval and removal, lookup lists, reporting, Help documents, and equivalents of the two existing ASMX services. It does not introduce vehicle registration, allocation maintenance, HR administration, approver reassignment, arbitrary trip editing, or a new dashboard calculation. Those functions are outside the reviewed application workflows. The supplied Home screenshot is a navigation shell, not evidence of a dashboard.

The existing compiled schedules can be retained during migration. Their scheduling, extraction algorithms, and complete interfaces are not defined by this proposal.

## 2. Contract conventions

### 2.1 Addressing, dates, and values

- All routes in this document are relative to `/api/v1`. The deployment hostname is to be assigned.
- `vehicleNo` is an existing vehicle identifier, encoded as a URL path segment. Example identifiers throughout this document are illustrative.
- `date` is a business calendar date in `YYYY-MM-DD` form. `month` is a period in `YYYY-MM` form.
- Timestamp values include an offset, for example `2026-10-28T09:30:00+05:30`. Interpret business-day and month boundaries in Asia/Colombo; confirm conversion of existing Oracle date values during migration.
- Service numbers are strings, preserving leading zeroes. Record identifiers are exposed as strings to avoid numeric precision assumptions in the frontend. Trip order numbers are integers scoped to a vehicle and day.
- JSON field names use camelCase. Distances are kilometres, fuel quantities are litres, consumption rates are km/l, and purchase values are LKR. Use JSON numbers for numeric values and preserve existing database precision and rounding.
- Examples contain no production credentials or real employee details. A purpose value must come from the existing purpose lookup; examples using an empty purpose preserve the current optional selection.

### 2.2 Reads, writes, and list responses

`GET` operations do not change approval or accounting data. A summary preview is calculated when read, not saved. `POST` performs a business command or creates a record; `PUT` saves the combined fuel settings; `PATCH` updates explicitly permitted metadata; `DELETE` removes an eligible manual journey.

List operations accept `page` and `pageSize` where relevant, proposed defaults 1 and 25 and proposed maximum size 100. Supported sorting fields must be enumerated by the implementation; never accept raw SQL expressions. Apply filters before pagination. Lists should include `totalCount`. Dashboard totals must not be calculated from a single page of results.

Proposed success envelopes:

```json
{
  "data": [],
  "meta": { "page": 1, "pageSize": 25, "totalCount": 0 }
}
```

```json
{
  "data": {
    "vehicleNo": "WPAB-1234",
    "allowedActions": { "reviewDay": true, "removeDay": false },
    "blockingReasons": []
  }
}
```

`allowedActions` and `blockingReasons` describe the current resource and caller. They help the frontend explain unavailable actions, but are not authorization tokens. The backend checks access and eligibility again on every write.

### 2.3 Errors and result codes

| HTTP status | Proposed meaning |
| --- | --- |
| 200 | Read or command succeeded; inspect per-item results for a batch |
| 201 | A new manual journey or fuel transaction was created |
| 204 | Eligible manual journey deletion completed; no response body |
| 400 | Invalid JSON, invalid date/period, unsupported field, or input validation failure |
| 401 | Caller is not authenticated |
| 403 | Authenticated caller lacks permission for the operation or scope |
| 404 | Requested accessible resource does not exist |
| 409 | State prevents the action: approved month, duplicate daily record, stale review, or removal-order conflict |
| 502 / 503 | Required upstream service failed or a dependency is unavailable |
| 500 | Unexpected server failure; return a reference identifier, not SQL or credentials |

An empty accessible collection returns 200 with an empty list. A missing fuel baseline returns 200 with null baseline fields so the frontend can offer creation if permitted. Repeated approval of an already-approved month returns an unchanged result and does not insert another summary. Audit-removal commands can report `alreadyRemoved` without repeating their history operation.

```json
{
  "error": {
    "code": "MONTH_ALREADY_APPROVED",
    "message": "The monthly summary has already been approved.",
    "details": { "vehicleNo": "WPAB-1234", "month": "2026-10" },
    "traceId": "example-reference"
  }
}
```

Business reason codes proposed for the frontend include `MONTH_NOT_ENDED`, `DAILY_REVIEW_PENDING`, `NO_JOURNEY_DATA`, `TANK_BALANCE_REQUIRED`, `CONSUMPTION_RATE_REQUIRED`, `PREVIOUS_SUMMARY_REQUIRED`, `APPROVAL_WINDOW_EXCEEDED`, `MANUAL_TRIP_EXISTS`, `LATEST_SUMMARY_ONLY`, and `DATE_NOT_ALLOWED`. Final code names can change before contract approval.

## 3. Identity, permissions, and state

Retaining Windows/domain authentication is a possible deployment choice and preserves the current user-facing sign-in approach. This document does not assume JWT, a custom password database, a login endpoint, or refresh tokens. Identity transport, cross-origin deployment, and session/cookie settings require an infrastructure decision.

The backend derives the employee identity, group, approval/update timestamps, source type, and generated record IDs. A browser must not supply authoritative `approvedBy`, `updatedBy`, `groupId`, or calculation totals. Driver identity is a separate business input and must not be confused with the approving user.

Use capability names for communication, not as invented replacements for legacy group codes:

| Capability label | Meaning and current source |
| --- | --- |
| Vehicle reader | Can access vehicles under the relevant current allocation/viewing query |
| Journey operator | Can review a day or enter an eligible manual journey under the agreed authority matrix |
| Fuel operator | Can maintain permitted fuel settings and manual purchase information |
| Summary approver | Can approve summaries for vehicles assigned through the applicable approver fields |
| Removal operator | Can use the existing executive-officer/group-based removal workflow |
| Regional report reader | Can access the permitted management report and region scope |
| Integration caller | Authorized external fuel producer; distinct from a browser user |
| Internal operator | Restricted maintenance process for location refreshes |

`Get_Eligible_VehicleList` gives group `0` broader vehicle visibility. Other users can be included through first/second approver, level-one viewer, or executive-officer allocation fields. New monthly candidates are selected using the first/second approver fields, while saved-summary visibility also considers the executive officer. Summary removal uses a separate executive-officer/group query. These scopes are not interchangeable.

The current reports menu recognizes groups `0`, `1`, `3`, and `GM`; a region head can receive `GM` status. Menu visibility alone does not establish the full backend permission matrix. Read access, approval authority, and removal authority must be agreed separately and enforced on the server.

The Approving Officers screen on PDF page 8, also present in `Approvers.aspx`, describes broad operational access for the daily approving officer, monthly approving officer, and executive officer, with daily-data and approved-summary removal responsibilities stated specifically for the executive officer. This is business guidance in the UI. It is not fully consistent with every query: for example, creation of new monthly-summary candidates selects the first and second approver fields, not the executive-officer field. Keep these daily/monthly/executive labels in the frontend and preserve the existing query scopes until the owner resolves the discrepancy. Do not conclude that the three roles have identical API permissions from the explanatory text alone.

Temporary comments and selections can remain in frontend editing state until a save command. No persistent draft API is proposed, because the current session-based editing does not establish a durable draft workflow.

## 4. Endpoint directory

All paths below have the `/api/v1` prefix. IDs are stable references within this proposal.

| ID | Method | Path |
| --- | --- | --- |
| U01 | GET | `/me` |
| U02 | GET | `/me/photo` |
| V01 | GET | `/vehicles` |
| V02 | GET | `/vehicles/{vehicleNo}` |
| V03 | GET | `/vehicles/{vehicleNo}/approvers` |
| D01 | GET | `/vehicles/{vehicleNo}/days` |
| D02 | GET | `/vehicles/{vehicleNo}/days/{date}` |
| D03 | POST | `/vehicles/{vehicleNo}/days/{date}/review` |
| D04 | POST | `/vehicles/{vehicleNo}/days/{date}/disapprove-all` |
| D05 | POST | `/vehicles/{vehicleNo}/days/{date}/removal` |
| T01 | GET | `/vehicles/{vehicleNo}/manual-trips` |
| T02 | GET | `/vehicles/{vehicleNo}/manual-trip-eligibility` |
| T03 | POST | `/vehicles/{vehicleNo}/manual-trips` |
| T04 | DELETE | `/vehicles/{vehicleNo}/manual-trips/{date}` |
| F01 | GET | `/vehicles/{vehicleNo}/fuel-settings` |
| F02 | PUT | `/vehicles/{vehicleNo}/fuel-settings` |
| F03 | GET | `/vehicles/{vehicleNo}/fuel-transactions` |
| F04 | GET | `/fuel-transactions/{recordId}` |
| F05 | POST | `/vehicles/{vehicleNo}/fuel-transactions` |
| F06 | PATCH | `/fuel-transactions/{recordId}` |
| M01 | GET | `/monthly-summaries` |
| M02 | GET | `/vehicles/{vehicleNo}/monthly-summaries/{month}` |
| M03 | POST | `/monthly-summary-approvals` |
| M04 | GET | `/monthly-summary-history` |
| M05 | GET | `/vehicles/{vehicleNo}/monthly-summaries` |
| M06 | POST | `/vehicles/{vehicleNo}/monthly-summaries/{month}/removal` |
| M07 | POST | `/vehicles/{vehicleNo}/monthly-summaries/removal-all` |
| R01 | GET | `/reports/running-chart` |
| R02 | GET | `/reports/fuel-slip/{recordId}` |
| R03 | GET | `/reports/unapproved-monthly-summaries` |
| L01 | GET | `/lookups/trip-purposes` |
| L02 | GET | `/lookups/regions` |
| L03 | GET | `/drivers/{serviceNo}` |
| H01 | GET | `/help-resources` |
| H02 | GET | `/help-resources/{resourceId}/content` |
| I01 | POST | `/integrations/fuel-transactions` |
| I02 | POST | `/internal/location-refreshes` |

## 5. User and vehicle operations

### U01 - Current user

`GET /me`

Purpose: populate the user display and frontend navigation using the authenticated identity. Access: authenticated user. Input: no body. Output: `userId`, `displayName`, `groupId`, `region`, `capabilities`, and `photoUrl`; allow null region/photo where unavailable. Return 200. Display-name/photo failure should follow the agreed legacy fallback rather than changing the employee identity. The Home/navigation view in PDF page 3 needs U01 and frontend navigation, not a new dashboard-data operation. Source: `Default.aspx.cs`, `CurrentUser.cs`, `MasterPage.master.cs`.

### U02 - Current user photo

`GET /me/photo`

Purpose: retrieve the profile image currently loaded from Active Directory. Access: authenticated user, own photo only. Output: image bytes with the actual image content type; 404 if no photo is available, allowing the frontend to show its standard fallback. This route does not provide an employee-directory photo browser. Source: `Default.aspx.cs`, `MasterPage.master.cs`.

### V01 - Accessible vehicles

`GET /vehicles`

Purpose: populate vehicle selection and approver screens. Access: vehicle reader. Query: optional `search`, `vehicleType`, `context`, `include=approvers`, `page`, `pageSize`. Proposed context values are `journey`, `fuel`, `summary`, and `summaryRemoval`; context selects the corresponding existing scope, never grants permission. Output: vehicle number/description, type, and relevant allowed actions; optionally include approvers to avoid one request per row. The API must preserve each workflow's query differences, including where disposed vehicles are excluded. Source: `CommonFn.Get_Eligible_VehicleList`, `Get_ExOfficer_VehicleList`, and monthly candidate queries.

### V02 - Vehicle details

`GET /vehicles/{vehicleNo}`

Purpose: display the selected vehicle's context. Access: vehicle reader for that vehicle. Output: `vehicleNo`, `vehicleType`, `category`, `owner`, `allocationStartDate`, cost-centre code/name, and relevant capabilities. Preserve the current SLT-owned versus hired-owner presentation and cost-centre lookup/fallback behavior. Return 200 or 404. No vehicle master-data write is provided. Source: `CommonFn.Get_VehicleData`, `Get_VehicleType`, `Get_VehicleCC`, `DailyMileages.aspx.cs`.

### V03 - Vehicle officers

`GET /vehicles/{vehicleNo}/approvers`

Purpose: show the existing first approver, second approver, and executive officer. Access: the applicable officer-list/vehicle scope. Output: `dailyApprovingOfficer`, `monthlyApprovingOfficer`, and `executiveOfficer`, each with service number and name; null values where unassigned. These labels map to the first/second/executive columns, without assuming those column labels define mutually exclusive permissions. Read only: assigning officers belongs to the upstream allocation system. V01 with `include=approvers` supports a multi-vehicle table without one call per vehicle. Return 200. The explanatory notes are visible on PDF page 8; the officer grid and labels are confirmed in source. Source: `Approvers.aspx`, `Approvers.aspx.cs`, `CommonFn.Get_Vehicle_Approvers`, `VDB_ALLCURALLO`.

## 6. Daily journey operations

### D01 - Daily mileage list

`GET /vehicles/{vehicleNo}/days?month=2026-10`

Purpose: replace the daily-mileage grid. Access: vehicle reader. Query: optional month, pagination; descending event date is the legacy default. Output per day: date/day name, mileage, duration, raw daily approval status, reviewed/processed interpretation, driver summary, and allowed actions. The current unfiltered screen uses mileage greater than zero and year at least 2020; its selected-month query has different filtering. Preserve those distinctions until the date-range policy is agreed. Return 200, including an empty list when appropriate. Source: `DailyMileages.aspx`, `DailyMileages.aspx.cs`.

### D02 - Daily journey detail

`GET /vehicles/{vehicleNo}/days/{date}`

Purpose: replace the trip-info view. Access: vehicle reader. Output: day mileage, driver data, vehicle type, monthly lock state, trip list, comments, and capabilities. Each trip includes `orderNo`, start/end times, start/end addresses, mileage, duration, purpose, raw approval status, authorization interpretation, entry type, and available start/end coordinates. The frontend's REACH TIME and REACH LOCATION labels map to the stored end-time/end-location fields. Coordinates support the existing Google Maps links; clicking an address does not need a new backend map or geocoding endpoint. Preserve the screen's positive-mileage trip filtering and start-time ordering. Trip identity is the tuple vehicle/date/order number. Return 200 or 404. PDF evidence: page 5. Source: `TripInfo.aspx`, `TripInfo.aspx.cs`, `CommonFn.Get_Comments`, `Get_DriverInfo`.

### D03 - Save daily review

`POST /vehicles/{vehicleNo}/days/{date}/review`

Purpose: save authorization selections, purposes, comments, and driver data in one command. Access: journey operator for the vehicle/day. Body: `driverServiceNo`, optional `driverName` only for the current permitted manual-name workflow, and the complete displayed `trips` array containing `orderNo`, `authorized`, `purpose`, and `comments`. Include both selected and unselected rows; this is not a partial toggle API.

Behavior: persist each selection; authorized trips receive the existing approved representation, and unchecked trips retain the legacy null/empty representation. When at least one trip is authorized, update the daily record to processed/approved with the caller and timestamp. Do not calculate daily reviewed state solely by counting authorized trips: the all-disapproved path also completes review. The legacy save-with-no-selected-trips behavior and stale-state cases need confirmation in section 13. No monthly-locked change is permitted. Output: updated day/trip review state, counts, and allowed actions. Return 200; 400 for invalid rows/purpose/driver input; 409 for locked or conflicting state. Source: `TripInfo.btnapprove_Click`, `Update_Daily_Approval_Status`.

PDF page 5 and the source header controls confirm select-all and bulk-purpose interactions. These change the local editing state; the frontend submits the expanded complete per-trip array to D03 when Approve & Save Changes is pressed. The comment popup also edits local state; enforce the current 100-character comment limit after reconciling the database length. Closing a popup or changing a selection does not independently commit an approval. There are no separate endpoints for checkbox toggles, copying a purpose, opening a popup, or cancelling an unsaved edit.

```json
{
  "driverServiceNo": "012345",
  "trips": [
    { "orderNo": 1, "authorized": true, "purpose": "", "comments": "Visited assigned site" },
    { "orderNo": 2, "authorized": false, "purpose": "", "comments": "" }
  ]
}
```

### D04 - Disapprove all journeys

`POST /vehicles/{vehicleNo}/days/{date}/disapprove-all`

Purpose: reproduce the dedicated Disapprove All action. Access: journey operator; the current screen disables it under particular existing-approval and missing-trip conditions. Body: `trips`, containing every currently displayed `orderNo` and `authorized: false`, plus driver inputs where applicable. The command must reject a submitted selected trip. It must not silently convert saved authorized journeys into unauthorized journeys: the current handler updates the daily record, not every trip row.

Behavior: update the daily record with approval metadata and the remark `DISAPPROVE ALL`, using the existing APPROVED daily status to mean reviewed. Preserve individual-trip representations. Output: the day marked reviewed with the remark. Return 200; 409 when current approved-trip/day or monthly-lock state makes the action unavailable. The exact legacy UI eligibility branches must be characterized before implementation. Source: `TripInfo.btndisapporve_click`, `Check_GirdRows_Status`, `GridView1_RowDataBound`, `Page_Load`.

### D05 - Remove a day's mileage and trips

`POST /vehicles/{vehicleNo}/days/{date}/removal`

Purpose: reproduce the daily data-removal action with deletion history. Access: the current executive-officer removal responsibility; do not infer this authority from read access. Body: `{ "reason": "Explanation for removing this daily record" }`. Recheck the screen's eligibility rules, including its approval-status restriction, on the server. Execute the existing `RUN_DELETE_MILEAGE_TRIPINFO` history routine before removing consolidated trips and mileage. Verify routine effects and transaction boundaries with the DBA. Output: vehicle/date and removal result; 200 or 409. This command is distinct from deleting a manual entry. Source: `DailyMileages.btndummy_Click`, `CommonFn.Delete_Mileage_TripInfo`.

## 7. Manual journey operations

### T01 - List manual journeys

`GET /vehicles/{vehicleNo}/manual-trips`

Purpose: show manually entered daily records. Access: vehicle reader. Query: optional month, page, pageSize. Output: date, mileage, driver, remarks, entry type, associated start location/route description/purpose, `approvalStatus`, `approvedBy`, `approvedOn`, and delete eligibility. These fields support the selected-record detail shown on PDF page 7; the frontend can use D02 when it needs fresh full day/trip detail. Only manual entries appear; default ordering is newest first. New and Cancel are frontend form-state actions; Insert uses T03 and Delete uses T04. Return 200. Source: `ManualTripInfo.aspx`, `Get_ManualTripInfo`.

### T02 - Check manual-entry eligibility

`GET /vehicles/{vehicleNo}/manual-trip-eligibility?date=2026-10-28`

Purpose: explain whether the user may add a manual record. Access: journey operator for the vehicle. Output: `eligible`, blocking reasons, and current condition such as `noRecords`, `zeroMileage`, or `missingTripInfo`. Return 200 for a legitimate eligibility check even when ineligible. Existing checks reject an approved summary and an existing nonzero daily record with trip information. Dates must also satisfy the manual-entry date rule. This is advisory; T03 repeats the checks. Source: `CommonFn.Check_ManualTripInfo_Eligibility`, `ManualTripInfo.DetailsView1_ItemInserting`.

### T03 - Create a manual journey

`POST /vehicles/{vehicleNo}/manual-trips`

Purpose: create a manual daily record and its consolidated trip together. Access: journey operator. Body fields: `eventDate`, `mileageKm`, `startLocation`, `tripDescription`, optional `purpose`, driver service number/name under the existing driver workflow, and optional `remarks`.

Current screen validation includes a past date, mileage 1 through 9999.999, required start location and trip description, 200-character location/description limits, and the existing route-text validator. Driver requirements differ for hired vehicles. Final field limits must also respect Oracle columns. Handle eligible zero-mileage/missing-trip cases using the existing replacement behavior. Save both records with entry type MANUAL, approved metadata, and consolidated order number 1. Output: the created manual day and trip; 201. Reject duplicates or approved months with 409. Source: `ManualTripInfo.aspx`, insertion events, `CommonFn.Update_ManualTripInfo`.

```json
{
  "eventDate": "2026-10-28",
  "mileageKm": 42.5,
  "startLocation": "Colombo office",
  "tripDescription": "Fort, Borella, Colombo office",
  "purpose": "",
  "driverServiceNo": "012345",
  "remarks": "Automatic journey details unavailable"
}
```

### T04 - Delete a manual journey

`DELETE /vehicles/{vehicleNo}/manual-trips/{date}`

Purpose: remove the manual mileage record and associated consolidated trip. Access: permitted manual-entry operator for the vehicle. No body. Confirm that the target is manual and that the selected month is not approved. Return 204, 404 if absent, or 409 if locked. The legacy manual-delete path does not invoke the separate audited daily-removal routine; additional history requirements would be an explicitly agreed change. No general manual-trip PATCH is proposed because the current workflow does not provide equivalent editing. Source: `ManualTripInfo.DetailsView1_ItemDeleted`, `CommonFn.Delete_ManualTripInfo`.

## 8. Fuel operations

### F01 - Read fuel settings

`GET /vehicles/{vehicleNo}/fuel-settings`

Purpose: display the initial tank balance and prevailing consumption rate. Access: permitted vehicle/fuel reader. Output: `asAtDate`, `balanceLitres`, `consumptionRateKmpl`, `updatedBy`, `updatedOn`, whether any monthly summary exists, and edit eligibility. Return 200 with null fields if no baseline exists. Preserve existing edit locking after any summary has been saved; do not offer an independent consumption-rate edit that bypasses the screen restriction. The balance screen on PDF page 10 includes guidance about an end-of-day baseline and first-week entry; keep this guidance visible while resolving the exact accounting cutoff in section 13. Source: `UpdateTankBalance.aspx.cs`, `Get_Fuel_Consumption_Rate`.

### F02 - Save fuel settings

`PUT /vehicles/{vehicleNo}/fuel-settings`

Purpose: create or replace the editable baseline and rate in a combined operation matching the current screen. Access: fuel operator where edit eligibility permits. Body: `asAtDate`, `balanceLitres`, `consumptionRateKmpl`. Validate the existing required fields and the screen's integer consumption-rate range 1 through 100, unless a different legacy database rule is agreed. Do not invent a mandatory first-week date restriction from the help label alone. Reject editing once existing summaries make the baseline locked. Update `RUN_TANKBALANCE` and the applicable owned-vehicle rate together. Output: saved settings, 200; locked state 409. Source: `UpdateTankBalance.aspx`, insert/update handlers, `CommonFn.Update_Fuel_Consumption_Rate`.

```json
{ "asAtDate": "2026-10-01", "balanceLitres": 20, "consumptionRateKmpl": 10 }
```

### F03 - List fuel transactions

`GET /vehicles/{vehicleNo}/fuel-transactions?month=2026-10`

Purpose: show manual and imported transactions. Access: vehicle/fuel reader. Query: optional month, source, pagination. Output: record ID, vehicle, pumped date/time, litres, LKR value, fuel type, source, supplier, invoice, and allowed metadata-edit/slip actions. Default sort is pumped date descending. Negative adjustments must remain visible and included in applicable totals. Return 200. Source: `ManualFuelPumps.aspx`.

### F04 - Fuel transaction detail

`GET /fuel-transactions/{recordId}`

Purpose: open the selected transaction. Access: verify the caller's rights to the transaction's vehicle. Output: full transaction and update metadata, including `infoSource`, `updatedBy`, `updatedOn`, and permitted actions. Nullable metadata stays null for imported rows where the source/database has not supplied it; do not invent a user or time. The FUELCARD detail on PDF page 11 offers New but no Edit; the list's PRINT SLIP column has no slip action for those rows. Return 200 or 404. A record ID alone is not authorization. Source: `ManualFuelPumps.aspx` detail datasource.

### F05 - Create a manual fuel transaction

`POST /vehicles/{vehicleNo}/fuel-transactions`

Purpose: record a purchase or an adjusting transaction. Access: fuel operator. Body: `pumpedOn` timestamp, `pumpedLitres`, `pumpedValueLkr`, `fuelType`, optional `supplier` and `invoiceNo`. Preserve signed numeric inputs with up to two decimals for both quantity and value. Existing manual fuel choices are PETROL, DIESEL, PETROL 92, and PETROL 95. The supplier limit is 50 characters; other limits must be reconciled with the datasource controls and schema.

Apply the existing manual-date check and approved-month restriction; see the midnight-comparison issue in section 13. Generate the record ID from the existing sequence, set source MANUAL and caller/time metadata, and preserve the current uppercase handling of supplier/invoice on creation. Output: created transaction, 201. Return 409 for a locked month. Do not impose the browser's manual restrictions on I01 without checking the existing import contract. Source: `ManualFuelPumps.DetViewDS_Inserting` and datasource SQL.

```json
{
  "pumpedOn": "2026-10-28T00:00:00+05:30",
  "pumpedLitres": 40.5,
  "pumpedValueLkr": 14580,
  "fuelType": "DIESEL",
  "supplier": "Example filling station",
  "invoiceNo": "INV-001"
}
```

### F06 - Update fuel transaction metadata

`PATCH /fuel-transactions/{recordId}`

Purpose: edit only the invoice number and supplier. Access: fuel operator for the transaction's vehicle and source. Body: one or both of `invoiceNo`, `supplier`; reject additional mutable fields. Current FUELCARD rows do not expose editing. Existing code does not explicitly apply the new-entry monthly lock to metadata updates; confirm the desired preserved policy rather than silently adding one. Output: updated transaction, 200. Source: `ManualFuelPumps.DetailsView1_DataBound`, `DetViewDS_Updating`, datasource UPDATE.

Quantity, amount, fuel type, and pumped date are not editable through F06. Corrections follow the documented negative reversal plus corrected-entry workflow through F05. There is no general fuel-transaction DELETE endpoint in this proposal, even though unused datasource delete SQL exists.

## 9. Monthly summary operations

### M01 - Monthly summary worklist

`GET /monthly-summaries?month=2026-10`

Purpose: show saved approvals and calculated candidates visible under the current user's monthly-summary scope. Access: summary reader/approver under the applicable query. Required query: month; optional pagination. Output per vehicle: type, approved and nonapproved kilometres, optional actual kilometres, fuel purchases, opening balance, estimated consumption, closing balance, km/l, approval metadata, saved-versus-calculated marker, eligibility, and reasons. Already-saved summaries remain distinguishable from previews. Return 200; an out-of-window preview should return a meaningful blocking reason rather than a fabricated persisted record. Source: `CommonFn.Create_Monthly_Summary_Table`, `MonthlySummary.Fill_Grid`.

### M02 - Monthly summary detail and eligibility

`GET /vehicles/{vehicleNo}/monthly-summaries/{month}`

Purpose: provide the complete saved summary or an eligible-scope calculated preview for one vehicle. Access: the corresponding monthly-summary scope, which may differ for existing and new entries. Output: the M01 fields, `persisted`, `status`, `eligible`, `blockingReasons`, and allowed approval/removal actions. Return 200 for an ineligible preview with reasons; use 404 when the vehicle/resource is absent, and 403 when access is denied. The frontend must not assume all visible saved summaries can be newly approved by the same caller. Source: monthly summary generation and eligibility methods.

### M03 - Approve selected monthly summaries

`POST /monthly-summary-approvals`

Purpose: replace the multi-row Approve and Save Changes action; a one-item request handles a single vehicle. Access: summary approver for every submitted candidate. Body: `month` and `items`, each containing `vehicleNo` and optional `actualKmRun`. The API recalculates preview totals and repeats eligibility checks at save time; it does not accept browser-calculated fuel figures or approver identity.

Proposed batch outcome policy: evaluate each authorized item and return `approved`, `alreadyApproved`, or `rejected`, with reasons. An inaccessible item is rejected without disclosing its data. Commit each vehicle's summary consistently and report partial outcomes explicitly. This per-item reporting is a proposed transport behavior requiring agreement; legacy write failure handling does not establish a reliable batch contract. Return 200 for a valid batch with per-item outcomes; 400 for an invalid batch structure. Never overwrite an already-approved record with new actual mileage on retry. Source: `MonthlySummary.btnapprove_Click`, `CommonFn.Update_Monthly_Summary_Table`.

```json
{
  "month": "2026-10",
  "items": [
    { "vehicleNo": "WPAB-1234", "actualKmRun": 625 },
    { "vehicleNo": "WPXY-5678" }
  ]
}
```

```json
{
  "data": {
    "month": "2026-10",
    "results": [
      { "vehicleNo": "WPAB-1234", "outcome": "approved" },
      { "vehicleNo": "WPXY-5678", "outcome": "rejected", "reasonCode": "DAILY_REVIEW_PENDING" }
    ]
  }
}
```

### M04 - Last approved month by vehicle

`GET /monthly-summary-history`

Purpose: reproduce the summary-history overview. Access: first/second approver or executive-officer scope used by the existing history query. Query: optional search and pagination. Output per vehicle: `vehicleNo` and `lastApprovedMonth`. Return 200. This is a latest-month overview, not a new general audit-log browser. Source: `SummaryHistory.aspx.cs`, `CommonFn.Get_Summary_History`.

### M05 - Saved summaries for one vehicle

`GET /vehicles/{vehicleNo}/monthly-summaries`

Purpose: list persisted monthly approvals for inspection and the removal workflow. Access: saved-summary reader; removal capabilities require the separate removal scope. Query: optional year and pagination. Output: month, approved/actual kilometres, approver/time, saved totals where requested, and allowed removal action. Default ordering is latest month first. Return 200. Source: `RemoveMonthlySummary.aspx` and summary queries.

### M06 - Remove the latest eligible summary

`POST /vehicles/{vehicleNo}/monthly-summaries/{month}/removal`

Purpose: reproduce sequential summary removal. Access: removal operator under the executive-officer/group query. Body: a nonempty `reason`. Check that the requested record is the latest removable summary; the current screen exposes removal only on the first row of a descending-month list. Invoke `RUN_DELETE_MONTHLY_SUMMARY` with vehicle, month, authenticated user, and reason, then perform the current delete behavior. Confirm stored-procedure side effects with the DBA. Return 200 with the result and next removable month, or 409 for wrong order. Source: `RemoveMonthlySummary.aspx.cs`, `CommonFn.Delete_Monthly_Summary`.

### M07 - Remove all saved summaries

`POST /vehicles/{vehicleNo}/monthly-summaries/removal-all`

Purpose: reproduce the existing Remove All operation. Access: removal operator. Body: nonempty `reason`; the scope is all persisted summaries currently applicable to that vehicle, not just the current frontend page. Process the records in the required descending order and preserve the current history operation for each record. Return 200 with removed months and any explicitly reported failures. Transaction/recovery policy needs agreement before implementation. This is a removal command; it does not promise recoverability, soft deletion, or automatic re-extraction. Source: `RemoveMonthlySummary.btndummy_Click`.

## 10. Reports and lookup operations

### R01 - Approved running chart

`GET /reports/running-chart?vehicleNo=WPAB-1234&from=2026-10-01&to=2026-10-31&format=pdf`

Purpose: replace running-chart selection and viewer delivery. Access: current running-chart vehicle scope. Required query: vehicleNo, from, to; proposed format: `pdf` or `json`. JSON returns approved trip rows and report header fields for frontend preview. PDF returns a downloadable report; confirm the renderer and output parity before committing to that delivery format. Preserve approved-trip filtering, driver joins, purposes/comments, cost-centre header, and the intended within-one-month range. Reject reversed ranges explicitly; this input clarification is subject to agreement in section 13. Source: `Reports/ViewRunningChart.aspx.cs`, `Running_Chart.rdlc`.

### R02 - Manual fuel slip

`GET /reports/fuel-slip/{recordId}?format=pdf`

Purpose: generate the current manual fuel filling slip. Access: the fuel transaction's vehicle scope and manual-slip eligibility. Proposed formats: pdf or json; JSON returns the slip fields and reference, while PDF returns the report file. Preserve the reference convention `FP` followed by the record ID padded to eight characters. Imported FUELCARD rows do not offer manual slip printing. Return 200; 409 if the transaction is not eligible for a manual slip. Source: `Reports/PrintFuelSlip.aspx.cs`, `FuelSlip.rdlc`, fuel-grid visibility rules.

### R03 - Monthly summaries not approved

`GET /reports/unapproved-monthly-summaries?month=2026-10&region=REGION_CODE&format=json`

Purpose: provide the regional management report and its spreadsheet download. Access: regional report reader; region heads remain limited to their assigned region. Query: required month and permitted region; format `json` or `xls`. JSON can be paginated; the download contains the full authorized result. Preserve the existing exclusion of LEASED vehicles, regional level-one-viewer mapping, and saved-summary existence test. Output: vehicle, type, first/second approver names, division, and section. The existing XLS route is HTML served as an Excel-compatible file; genuine XLSX would be a separately agreed output improvement. Source: `ReportsFn.Get_NotApproved_For_Region`, `SummaryNotApproved.aspx.cs`, `ExcelView.aspx.cs`.

### L01 - Journey purposes

`GET /lookups/trip-purposes`

Purpose: populate purpose dropdowns. Access: authenticated relevant application user. Output: `purpose` and `orderNo`, in the current purpose ordering; the frontend can offer the existing blank selection. Return 200. No purpose-maintenance writes are included. Source: `RUN_TRIP_PURPOSE` datasources.

### L02 - Accessible regions

`GET /lookups/regions`

Purpose: populate the management report's region selection. Access: regional report reader. Output: region code/name, region-head display information, and whether the region selection is fixed for this caller. Return only authorized regions; do not assume that a disabled dropdown is sufficient enforcement. Return 200. Source: `Reports/SummaryNotApproved.aspx`, `CurrentUser.GetGroupID`.

### L03 - Driver lookup

`GET /drivers/{serviceNo}?context=dailyReview`

Purpose: check the driver through existing mileage records first and the HR service where required. Access: authenticated journey operator in the relevant workflow. Proposed context values: `dailyReview`, `manualTrip`, because current normalization differs between those paths. Preserve leading zeroes, uppercase handling, the HR CW prefix handling for applicable 07 numbers, and the TF temporary-driver manual-name workflow. Do not silently apply one path's five-digit padding to every workflow.

Output: normalized service number, driver name if resolved, source (`history`, `hr`, or `manual`), and `manualNameAllowed`. Return 200 for a supported manual-name workflow even if no name was found, 404 for an ordinary unresolved driver, or 502/503 for an upstream failure. Limit output to driver lookup needs rather than exposing full HR records. Source: driver-check handlers and `EmpDet.FindDriver`, `FindEmp`.

### H01 - List existing Help resources

`GET /help-resources?context=dailyTrips`

Purpose: provide the existing Help dropdown and contextual troubleshooting links to a separately hosted frontend. Access: authenticated application user. Optional query `context`: `all` (default), `dailyTrips`, `monthlySummary`, `fuelTransactions`, or `restart`. Output: stable resource ID, title, contexts, display order, `contentType`, and a backend content URL. No document upload, authoring, or maintenance endpoint is included.

The initial catalog contains five existing documents: Process Summary, Vehicle Trip Details, Fuel Pumps, Monthly Summary, and Restart e-Running Chart process after a lapse. The daily screen's Checklist if NO/WRONG Trip Details reuses Vehicle Trip Details; the monthly Click Here For Help reuses Monthly Summary; fuel's How to edit? reuses Fuel Pumps. A separate endpoint for each button would duplicate the same document. Return 200. Evidence: PDF pages 4-6, 10-11, and 13; `MasterPage.master`, `DailyMileages.aspx`, `MonthlySummary.aspx`, `ManualFuelPumps.aspx`.

### H02 - Read a Help document

`GET /help-resources/{resourceId}/content`

Purpose: display or download an existing approved Help PDF. Access: authenticated application user. Resolve a fixed catalog ID to its known resource file and return PDF bytes with `application/pdf` and a suitable inline/download filename. Unknown catalog ID or missing file returns 404. Callers cannot submit arbitrary filesystem paths. Opening a Help document has no approval, correction, or restart side effect; the restart guide is guidance, not an executable restart command. Evidence: the Help dropdown on PDF page 13 and the five resource links in `MasterPage.master`.

```json
{
  "data": [
    {
      "resourceId": "vehicle-trip-details",
      "title": "Vehicle Trip Details",
      "contexts": ["dailyTrips"],
      "displayOrder": 2,
      "contentType": "application/pdf",
      "contentUrl": "/api/v1/help-resources/vehicle-trip-details/content"
    }
  ]
}
```

H01/H02 are transport wrappers for existing static content; they do not add business functionality. Serving those same fixed PDFs as authenticated static resources is an implementation alternative, provided all documented frontend links continue working.

## 11. Integration and maintenance operations

### I01 - Receive a fuel transaction

`POST /integrations/fuel-transactions`

Purpose: provide a REST equivalent of `Reports/FuelPumpUpdate.asmx` / `UpdateFuelInfo`. Access: authenticated integration caller using an agreed service identity; not a general browser endpoint. Body: `vehicleNo`, `pumpedLitres`, `pumpedValueLkr`, `fuelType`, `pumpedOn`; optional external transaction reference only if the source system can provide one.

Preserve the current vehicle-number normalization, numeric/date interpretation, fuel-type uppercase handling, generated record ID, and insertion mapping. The current importer does not explicitly enforce the browser's approved-month/manual-date rules or set every source/audit column. Confirm database defaults and provider expectations before defining source mapping or adding restrictions. Output: structured success/failure and created record ID, 201 on creation. Duplicate prevention using an external reference requires an agreed producer key and storage; it is not an existing guaranteed behavior. Source: `App_Code/FuelPumpUpdate.cs`.

Keep the existing ASMX route available through a compatibility adapter until the external producer migrates. Its existing payload and response behavior must not change without coordination. Do not place integration secrets in browser requests or this document.

### I02 - Refresh missing trip addresses

`POST /internal/location-refreshes`

Purpose: offer a restricted equivalent of the address-update web service. Access: internal operator only. Body: `vehicleNo`, `eventDate`, and `locationFields` containing `start`, `end`, or both. The backend maps those values to an approved table/column list; callers do not provide database table names or SQL identifiers.

Process the records eligible under the existing missing/failed-address filters, reuse coordinate/address behavior where appropriate, and handle provider rejection or quota failures. Proposed synchronous result: counts processed/updated/failed, provider-status summary, and 200; dependency failure uses 502/503, reporting any partial progress. Transaction and partial-update behavior require review. No new job queue or job-status endpoint is assumed. Source: `App_Code/Update_Geo_Locations.cs`, `GeoCoding.cs`; table scope must be confirmed with the scheduled callers.

## 12. Business rules and behavior to preserve

### 12.1 Daily authorization and manual records

The raw daily `APPROVED` value can indicate that a day's review was completed, including Disapprove All. It must not be displayed as proof that every individual journey is authorized. Individual-trip approval determines the approved journey mileage.

The monthly eligibility query checks daily records with mileage greater than 0.5, whereas the daily screen and trip list use positive-mileage filtering. Preserve or explicitly resolve this difference. The trip-info screen also has a greater-than-1.0 missing-trip branch affecting the Disapprove All action. These thresholds are not interchangeable.

Manual entry is intended for past dates and eligible missing/incomplete data. The existing code permits no-record, zero-mileage, and mileage-without-consolidated-trip cases under its detailed checks. Manual creation writes an approved daily record and an approved consolidated entry. Monthly-approved periods prevent manual additions and expose delete restrictions in the UI.

### 12.2 Monthly eligibility and calculations

The selected month's final date must be before today. Relevant daily reviews must be complete, and the monthly eligibility query must find applicable journey data. Owned vehicles require a tank baseline and a consumption rate; hired vehicles skip those owned-fuel prerequisites. The existing continuity checks consider previous summaries and certain months with no daily trips.

The generation code uses a 120-day grace period measured from the selected month's 25th. Saved old summaries can still be retrieved under its existing branches. Do not replace this with a generic 120 days after month end. Current month/year dropdowns also limit selection to current and previous years; exposing a wider range through the API is a business decision.

Conceptual owned-vehicle formulas:

```text
Estimated fuel consumed = approved kilometres / consumption rate (km/l)
Closing tank balance = opening tank balance + qualifying fuel purchases - estimated consumption
```

The implementation includes additional conditions: a rate or approved mileage of zero does not enter the division branch, the latest available summary supplies the carry-forward baseline, a zero balance can trigger fallback to the initial baseline, purchases are summed only under the current nonzero-balance branch, and qualifying transactions/trips use the as-at cutoff. Preserve exact date filtering and rounding through characterization checks; the formulas alone are not a complete rewrite specification.

PDF page 10 says fuel purchases and running kilometres on the AS AT DATE are not considered and asks users to enter an end-of-day balance. However, the source filters with `PUMPED_ON > ASAT_DATE` and `EVENT_DATE > ASAT_DATE`. A purchase later on the same calendar day can satisfy a greater-than-midnight timestamp comparison. This is a specific UI-versus-code accounting discrepancy: the API must not silently redefine the cutoff as end of day or midnight. Agree the intended boundary and test both timestamped purchases and daily mileage before cutover. The screenshot also shows an AS AT DATE outside the first seven days despite the first-week instruction; treat that instruction as guidance, not evidence of an enforced validator.

`actualKmRun` is separately stored during approval. Existing estimated fuel calculations use approved trip mileage, not the optional actual mileage. Do not substitute actual mileage in the formula without business approval.

### 12.3 Fuel corrections and summary removal

Negative fuel quantities and values are supported by the manual screen and documented correction process. Incorrect quantities are reversed with an adjustment and re-entered correctly. Metadata edits only change supplier and invoice. Imported records have separate edit/slip restrictions.

The fuel baseline becomes noneditable through the current screen once any summary exists. Summary removal works from latest to older records, or all records through the dedicated action. Removal invokes existing history routines. A deletion endpoint must not be labelled an approval reversal if it physically removes the saved record.

## 13. Decisions and evidence required before implementation

| Item | Observed evidence / uncertainty | Required decision or evidence |
| --- | --- | --- |
| Oracle behavior | Schema DDL, triggers, defaults, and deletion-routine definitions are absent | DBA supplies definitions, constraints, side effects, and test fixtures |
| Scheduled processing | Compiled extraction/address/reminder executables are present without their source | Confirm inputs, tables, schedules, identities, and whether to retain them initially |
| Permission matrix | PDF page 8 and Approvers.aspx say the three officer types have broad operational access, while monthly-candidate and removal queries use different scopes | Business owner confirms executive-officer approval rights and per-operation authority; retain source query behavior until an explicit correction is agreed |
| UI-only restrictions | Several legacy handlers rely on disabled/hidden controls | Record the intended restrictions and enforce them consistently in the API |
| Daily all-unchecked save | Normal review save does not mark the day processed when zero trips are selected; earlier daily status can remain | Agree whether to reproduce this behavior exactly or correct it; keep Disapprove All distinct |
| Disapprove All persistence | Existing handler validates selections then changes the daily record, not all trip rows | Define stale-state handling and no-trip branches from characterization cases |
| Manual event-date storage | Handler rejects today/future DateTimes, but database operations use exact event-date equality | Confirm date-only normalization and treatment of existing non-midnight event-date values |
| Manual fuel time boundary | Handler compares pumped DateTime to `DateTime.Today`, so later times today can be rejected | Decide whether to preserve the midnight comparison or fix it explicitly |
| Fuel calculation edge cases | Zero-baseline fallback and the nonzero-balance purchase gate affect totals | Compare old/new results for zero, negative, missing, carry-forward, and no-trip cases |
| AS AT DATE accounting cutoff | PDF page 10 says same-day purchases/mileage are excluded; source compares full values strictly greater than ASAT_DATE | Confirm intended end-of-day/midnight treatment and fixture same-day timestamped purchases before changing calculations |
| Approval history window | Source uses 120 days from the 25th; older help documents describe different deadlines | Confirm current source behavior and update business documentation |
| Metadata edits after approval | Fuel-create handler checks month lock; metadata-update handler does not explicitly do so | Agree whether the legacy metadata edit remains available |
| Historical date ranges | Current/default daily filters and summary year dropdowns differ | Agree equivalent frontend options and API date boundaries |
| Batch writes | Existing summary update swallows exceptions; removal loops do not define reliable recovery | Approve per-item outcomes, transaction boundaries, retry behavior, and failure reporting |
| Authentication deployment | Windows authentication exists; separate frontend hosting is undecided | Confirm user identity transport, service identities, and deployment origins |
| External fuel producer | Import defaults, duplicate keys, and source mappings depend on unavailable details | Agree provider contract and ASMX coexistence; do not introduce silent import rejections |
| Address maintenance | Current service accepts table/column identifiers; scheduled targets are not established | Confirm supported targets and map them internally without exposing arbitrary identifiers |
| Reporting | RDLC templates exist; output delivery and some range validation need adaptation | Confirm PDF renderer, XLS parity, JSON preview, and approved range validation |
| Input schemas | UI checks do not reveal all Oracle lengths/precision/nullability | Finalize request limits using both controls and database constraints |

The endpoint inventory and UI coverage are consolidated for planning. This is not an assertion that the decision register has already been approved or resolved. Technical improvements such as atomic writes, stale-state detection, retry protection, and explicit errors should be recorded separately from business-rule changes. The screenshot PDF supplies no missing database definitions, background-program source, or production runtime evidence.

## 14. Traceability to the existing application

| Existing area | Proposed operations | Main source |
| --- | --- | --- |
| Windows sign-in and user header | U01-U02 | Default.aspx.cs; CurrentUser.cs; MasterPage.master.cs |
| Vehicle dropdowns and officers | V01-V03 | CommonFn.cs; Approvers.aspx.cs |
| Daily mileages and trip review | D01-D05 | DailyMileages.aspx/.cs; TripInfo.aspx/.cs |
| Manual journey entry | T01-T04 | ManualTripInfo.aspx/.cs; CommonFn.cs |
| Tank balance and km/l | F01-F02 | UpdateTankBalance.aspx/.cs; CommonFn.cs |
| Fuel purchases and metadata | F03-F06 | ManualFuelPumps.aspx/.cs |
| Monthly approval and history | M01-M05 | MonthlySummary.aspx.cs; SummaryHistory.aspx.cs; CommonFn.cs |
| Monthly removal | M06-M07 | RemoveMonthlySummary.aspx/.cs; CommonFn.cs |
| Running charts and fuel slips | R01-R02 | Reports/ViewRunningChart.aspx.cs; PrintFuelSlip.aspx.cs; ReportFormats/*.rdlc |
| Regional missing approvals | R03; L02 | Reports/SummaryNotApproved.aspx/.cs; ReportsFn.cs; ExcelView.aspx.cs |
| Purpose and driver lookup | L01; L03 | RUN_TRIP_PURPOSE datasources; EmpDet.cs; driver-check handlers |
| Help and contextual troubleshooting | H01-H02 | MasterPage.master; Resources/*.pdf; contextual links in daily/monthly/fuel pages |
| Fuel import | I01 | Reports/FuelPumpUpdate.asmx; App_Code/FuelPumpUpdate.cs |
| Address refresh | I02 | Reports/Update_Geo_Locations.asmx; App_Code/Update_Geo_Locations.cs; GeoCoding.cs |

Core Oracle objects referenced: RUN_MILEAGEINFO, RUN_CONSOLIDATED_TRIPINFO, RUN_MONTHLY_SUMMARY, RUN_FUELPUMPINFO, RUN_TANKBALANCE, RUN_USERS, RUN_REGIONS, RUN_TRIP_PURPOSE, VDB_ALLCURALLO, VDB_ALLVEHICLES, VDB_OWNEDVEHICLES, cost-centre lookup objects, and the two deletion-history stored procedures. This is a source-derived inventory, not a database schema specification.

## 15. Migration acceptance and delivery plan

First approve the behavior baseline and resolve the decision register. Then define the machine-readable API contract and implement backend services independently of Web Forms controls/session state. Introduce the frontend one workflow at a time and retain compatible integrations during transition.

Before replacing a workflow, verify equivalent results with representative inputs:

- Vehicle visibility and write authority for approvers, viewers, executive officers, group 0, and region heads.
- Fully authorized, partially authorized, all-disapproved, no-trip, and missing-address days; include the small-mileage thresholds.
- Owned/hired and permanent/temporary driver lookup and manual-name paths.
- Manual creation into empty, zero-mileage, missing-trip, duplicate, today/future, and monthly-locked cases.
- Fuel baselines, signed adjustments, imported-source restrictions, month-boundary timestamps, zero/negative carry-forward, and missing-rate cases.
- Monthly continuity across year boundaries and no-trip months; approval-window limits; actual-mileage separation; saved and unsaved summary visibility.
- Latest-only and remove-all history operations, including dependency failures and retries.
- Running-chart rows, headers, fuel-slip references, and regional missing-approval export totals and access scope.
- All five Help documents and three contextual Help links; no write request for New/Cancel, check-all, bulk purpose, popup editing, or map navigation before an explicit save.
- End-of-day versus timestamp as-at comparisons, including purchases later on the baseline date, and the confirmed officer-permission interpretation from PDF page 8.

Expected follow-on artifacts are an approved authority matrix, finalized request/response schemas and OpenAPI specification, database/procedure inventory, representative comparison fixtures, and a migration/cutover plan. This document provides the full proposed endpoint set for the reviewed application scope; it does not implement those artifacts or change the running system.

## 16. Supplied UI document: screen-to-API coverage

Source: `E-Running_Chart_System.pdf`, 13 pages, supplied by the project owner. Page references below use the PDF's physical page numbers, including its title and contents pages. Screenshots were visually inspected; embedded headings alone were not treated as proof of a control's behavior. The source file is not copied into the application repository by this update. Its SHA-256 fingerprint is `78ABB647D5369861746D22CED5E86E735A0D2D1908B8B466B242A5B607384691`.

| PDF page(s) | Screen or visible action | API / frontend mapping | Evidence boundary |
| --- | --- | --- | --- |
| 1-2 | Title and contents | Document context only | No additional runtime features |
| 3 | Home shell and Approve Running Chart menu | U01-U02; frontend routes to daily, monthly, manual, officers, and removal workflows | No dashboard or custom login form shown |
| 4-5 | Select vehicle, optional year/month, Search, daily grid, vehicle ownership/category/cost-centre/allocation details | V01-V02; D01-D02 | Search/selection are reads, not separate command endpoints |
| 4-5 | Checklist if NO/WRONG Trip Details | H01-H02 with vehicle-trip-details | The guide is a document, not an automated checklist processor |
| 5 | Driver SN Check; trip YES/NO, purpose, time/location, mileage, duration, comments, Approve & Save Changes, Disapprove All | L01; L03; D02-D04; local editing state | Code supplies checkbox-all, bulk-purpose, popup, and map-link details |
| 6 | Monthly year/month Search, View Last Approved Summary Months, Click Here For Help | M01-M04; H01-H02 | Screenshot shows search controls, not populated calculation or approval rows; source provides those details |
| 6-7 | Manual trip selection, record detail, New/Delete, Insert/Cancel, driver Check | V01; T01-T04; D02; L01; L03 | New/Cancel are local; Insert/Delete modify records |
| 8 | Approving Officers explanatory notes | V01 with include=approvers; V03; frontend explanation | Officer grid exists in source although no populated grid is visible here; broad-rights statement needs reconciliation |
| 8 | View Running Chart vehicle/date-range form | V01; R01 | Report generation and actual report layout are source-backed, not shown in this screenshot |
| 9 | Fuel Reconcile dropdown; Balance in Tank entry point | V01; F01-F02 | One screenshot repeats a generic selection view; detailed balance evidence is on page 10 |
| 10 | Tank balance record, as-at guidance, km/l, update metadata, Edit | F01-F02 | Screen guidance and source timestamp predicate differ; register the accounting decision |
| 10-11 | Fuel Pumps entry point and How to edit? | V01; F03-F05; H01-H02 | The caption New Add does not prove an insert form is visible; manual-create fields are confirmed in source |
| 11 | Selected FUELCARD record, source, update metadata, New; paged list and PRINT SLIP column | F03-F06; R02 | This source type shows no Edit/slip action; do not enable them from a generic CRUD screen |
| 12 | Reports menu and Monthly Summary Not Approved year/month/region View | L02; R03 | Spreadsheet export behavior is source-backed; exported results are not shown |
| 13 | Help dropdown with five existing guides | H01-H02 | All five remain discoverable; the restart guide does not invoke a server restart |

The screenshot set shows Remove Monthly Summary as a menu item, but does not show its removal form, reasons, or result. M05-M07 and daily removal D05 remain in scope because they are implemented in source. Integration I01/I02 and user/group scope are also source-backed rather than directly visible in screenshots. None of these should be removed from the API plan merely because the PDF does not illustrate them.

## 17. Frontend interaction and Help-resource handoff

Frontend behavior should preserve the screen-to-operation mapping while improving presentation. The design can change navigation, layout, and feedback without introducing new approval states.

- Preserve vehicle labels containing number and type; show category, owner, allocation date, and cost centre with the selected vehicle.
- Present a day's reviewed state separately from individual-trip YES/NO authorization. Keep driver Check, per-trip purpose/comments, and the explicit Approve & Save Changes action.
- Support check-all and apply-purpose-to-all locally. Submit the full displayed trip set to D03. A future paginated trip-detail design must not silently save only a visible subset; full-day review scope remains explicit.
- Show start/reach locations as readable addresses with map navigation when coordinates exist. Map navigation must not change approval data or trigger maintenance I02.
- Keep the manual-entry route description as the existing comma-separated trip information. Converting that input into a new independently editable multi-stop trip model would change the existing workflow.
- Keep manual-record approval metadata visible. Render New/Insert/Cancel/Delete according to the existing creation/deletion flow, not unrestricted generic editing.
- Show fuel source and only its allowed Edit/Print Slip actions. Keep negative corrections and the How to edit? guidance; keep blank imported update metadata blank.
- Preserve monthly eligibility reasons, actual-mileage separation, and access to last-approved-month history. A refresh must not save or approve a preview.
- Keep report filters and report downloads distinct from approval operations. Help documents and correction guidance must remain reachable from the relevant task.
- Preserve first-week/end-of-day baseline guidance as guidance pending the decision register. Do not imply an unverified new validation or accounting rule in frontend messages.

Initial H01/H02 catalog mapping:

| resourceId | User-facing title and context | Existing resource file |
| --- | --- | --- |
| process-summary | Process Summary; Help menu | Resources/e-Running_Chart_Help-V1.pdf |
| vehicle-trip-details | Vehicle Trip Details; daily no/wrong-trip checklist | Resources/Vehicle Trip Details Help.pdf |
| fuel-pumps | Fuel Pumps; fuel How to edit? | Resources/Fuel Pumps Help.pdf |
| monthly-summary | Monthly Summary; Click Here For Help | Resources/Monthly Summary Approval Help.pdf |
| restart-after-lapse | Restart e-Running Chart process after a lapse; Help menu | Resources/Restart e-Running Chart process after a lapse.pdf |

Do not copy screenshot employee identities, vehicle histories, or transaction amounts into application examples or default seed data. The API examples in this document remain illustrative.

## 18. Revision record and consolidated scope

| Version | Basis | Change |
| --- | --- | --- |
| 0.1 | Repository and bundled guides | Initial 35-operation proposal and code-derived business-rule register |
| 1.0 | Repository, bundled guides, and supplied 13-page UI PDF | Consolidated 37-operation inventory; added Help catalog/content; mapped every screenshot workflow; specified local bulk/comment/map interactions; aligned response fields with visible labels; recorded officer-rights and AS AT DATE discrepancies |

The consolidated scope is 35 browser-workflow/support operations and 2 restricted integration/maintenance operations. Endpoint IDs from version 0.1 remain stable; H01 and H02 are added. No application code, database data, approval state, scheduled task, or external integration was changed while preparing this document. The next step is implementation-contract approval of the decisions in section 13.
