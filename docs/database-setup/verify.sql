-- Run as SYSTEM connected to XEPDB1, using SQL Developer F5 or SQL*Plus @verify.sql.
-- This file reads metadata and row counts; it does not change application data.
SET LINESIZE 200
SET PAGESIZE 100
COLUMN object_name FORMAT A35
COLUMN name FORMAT A35
COLUMN text FORMAT A100

PROMPT === Connected user and database ===
SELECT SYS_CONTEXT('USERENV', 'SESSION_USER') AS login_user, SYS_CONTEXT('USERENV', 'CON_NAME') AS database_name FROM dual;

PROMPT === Imported object counts ===
SELECT object_type, status, COUNT(*) AS object_count FROM dba_objects WHERE owner = 'MONICA' GROUP BY object_type, status ORDER BY object_type, status;

PROMPT === Actual table/view row counts ===
SELECT COUNT(*) AS journey_rows FROM MONICA.RUN_MILEAGEINFO;
SELECT COUNT(*) AS vehicle_rows FROM MONICA.VDB_ALLVEHICLES;
SELECT COUNT(*) AS tank_rows FROM MONICA.RUN_TANKBALANCE;

PROMPT === Sample journeys ===
SELECT * FROM MONICA.RUN_MILEAGEINFO FETCH FIRST 20 ROWS ONLY;

PROMPT === Object compilation errors ===
SELECT name, type, line, text FROM dba_errors WHERE owner = 'MONICA' ORDER BY name, sequence;

PROMPT === Application procedures and fuel sequence; expect three objects if complete ===
SELECT object_name, object_type, status FROM dba_objects WHERE owner = 'MONICA' AND object_name IN ('RUN_DELETE_MILEAGE_TRIPINFO', 'RUN_DELETE_MONTHLY_SUMMARY', 'RUN_FUELPUMP_SEQ') ORDER BY object_name;

PROMPT === Current vehicle allocations ===
SELECT COUNT(*) AS current_allocations FROM MONICA.VDB_ALLOCATIONS WHERE ALLOCATION_ENDDATE IS NULL;
SELECT COUNT(*) AS current_vehicle_rows FROM MONICA.VDB_ALLCURALLO;
