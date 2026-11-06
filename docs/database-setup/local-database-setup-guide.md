# SLT e-Running Chart
## Local Database Setup Guide - Starting at Step 0

Version: 1.0 - Team setup guide  
Prepared: 6 November 2026 (Asia/Colombo)  
Platform: Windows with Oracle Database 21c Express Edition (XE) and Oracle SQL Developer

Purpose: restore the supplied Oracle dump on a developer's computer, connect through SQL Developer, and check the imported objects. This procedure follows the connection and import method that worked on the reference machine.

The database server stores the data. SQL Developer is the application used to connect, browse tables, and run queries. The dump restores the MONICA application schema into an installed Oracle database.

## Step 0 - Collect the files and software

You need a Windows computer with installation/admin access, the supplied `EXPDAT01-04_30_49.DMP`, Oracle Database 21c XE for Windows, and Oracle SQL Developer. Choose the SQL Developer Windows package with its required JDK included where available.

Download the software from Oracle:

- Oracle XE: https://www.oracle.com/database/technologies/xe-downloads.html
- SQL Developer: https://www.oracle.com/database/sqldeveloper/technologies/download/

Save the dump in your Downloads folder. Extract the accompanying `erunchart-db-setup.zip` into a folder named `erunchart-db-setup` under Downloads. Its files should be directly inside that folder. The setup ZIP includes this guide, a connection alias, separate preview/import settings, and verification queries. The dump itself is supplied separately.

Use the standalone guide without the ZIP by creating the three configuration files from the appendix. The examples below assume the dump and extracted folder are in Downloads; adjust those locations if you saved them elsewhere.

## Step 1 - Install Oracle XE and SQL Developer

If Oracle XE is already installed and its XE database is running, use that installation and continue to Step 2. Existing SQL Developer connection profiles can be retained.

For a new installation, extract the Oracle XE download and run `setup.exe` as administrator. Complete the installer, record the resulting Oracle Home path and listener port, and keep the SYSTEM password you choose. The reference installation uses Oracle Home `C:\Oracle\dbhomeXE`, port `1521`, and application service `XEPDB1`. Other installations can use a different Oracle Home or port; update the guide's settings accordingly. The steps below target Oracle 21c XE, not a different Oracle edition's service names. [Oracle installation instructions](https://docs.oracle.com/en/database/oracle/oracle-database/21/xeinw/installing-oracle-database-xe.html)

Extract/open SQL Developer using its package instructions. It connects to the database installed by Oracle XE; installing SQL Developer alone does not create that database.

## Step 2 - Prepare the dump folder

Open PowerShell as administrator. Run commands in the order shown. Commands labelled PowerShell belong at a `PS ...>` prompt. Later SQL commands belong at a `SQL>` prompt. Copy each complete command separately, especially SQL*Plus commands such as SHOW or EXIT.

Set the Oracle Home for your installation:

```powershell
$oracleHome = 'C:\Oracle\dbhomeXE'
```

Create the destination before copying any files:

```powershell
New-Item -ItemType Directory -Path 'C:\OracleImports\erunchart' -Force
```

Copy the dump:

```powershell
Copy-Item -LiteralPath "$env:USERPROFILE\Downloads\EXPDAT01-04_30_49.DMP" -Destination 'C:\OracleImports\erunchart'
```

Copy the supplied configuration and verification files. Adjust `$kitFolder` if necessary. If you are creating the files manually from the appendix, save them directly into the destination and skip these two configuration-copy commands:

```powershell
$kitFolder = Join-Path $env:USERPROFILE 'Downloads\erunchart-db-setup'
```

```powershell
Copy-Item -LiteralPath (Join-Path $kitFolder 'tnsnames.ora'), (Join-Path $kitFolder 'preview.par'), (Join-Path $kitFolder 'import.par'), (Join-Path $kitFolder 'verify.sql') -Destination 'C:\OracleImports\erunchart'
```

For the reference installation's Oracle service account, grant access to this folder:

```powershell
icacls 'C:\OracleImports\erunchart' /grant 'NT SERVICE\OracleServiceXE:(OI)(CI)M'
```

If your OracleServiceXE service runs under another account, use that account in the permission command. Check it in Windows Services: OracleServiceXE > Properties > Log On. Oracle needs filesystem access as well as a database directory object. [Oracle directory requirements](https://docs.oracle.com/en/database/oracle/oracle-database/21/sqlrf/CREATE-DIRECTORY.html)

## Step 3 - Connect to the local application database

Still in PowerShell, set the connection-file folder and working folder:

```powershell
$env:TNS_ADMIN = 'C:\OracleImports\erunchart'
```

```powershell
Set-Location 'C:\OracleImports\erunchart'
```

The supplied `tnsnames.ora` defines `ERUNCHART_LOCAL` as localhost, port 1521, service XEPDB1. Edit it if your installation uses a different port/service. A named connection avoids the command-line connection-string problems encountered during the reference setup. [Oracle Data Pump connections](https://docs.oracle.com/en/database/oracle/oracle-database/21/sutil/oracle-datapump-import-utility.html)

Connect with SQL*Plus:

```powershell
& "$oracleHome\bin\sqlplus.exe" -L 'system@ERUNCHART_LOCAL'
```

At `Enter password:`, type the local SYSTEM password chosen during installation. Characters remain invisible while typing. At `SQL>`, run:

```sql
SHOW CON_NAME
```

Expected result: `XEPDB1`. Continue only when connected to that application database. If the connection fails, use the troubleshooting table before importing.

## Step 4 - Register the folder and prepare MONICA

At `SQL>`, register the physical folder with Oracle:

```sql
CREATE OR REPLACE DIRECTORY ERUNCHART_DUMP_DIR AS 'C:\OracleImports\erunchart';
```

SYSTEM creates this directory object and receives its directory privileges automatically. No additional grant to SYSTEM itself is needed. This SQL statement does not create the Windows folder; Step 2 does that.

Check whether the application user exists:

```sql
SELECT username FROM dba_users WHERE username = 'MONICA';
```

If the result is `no rows selected`, replace `CHOOSE_YOUR_LOCAL_PASSWORD` below with your chosen local application password and run:

```sql
CREATE USER MONICA IDENTIFIED BY "CHOOSE_YOUR_LOCAL_PASSWORD" DEFAULT TABLESPACE USERS TEMPORARY TABLESPACE TEMP QUOTA UNLIMITED ON USERS;
```

```sql
GRANT CREATE SESSION TO MONICA;
```

If MONICA already exists, keep the user and check its existing objects before proceeding:

```sql
SELECT object_type, COUNT(*) AS object_count FROM dba_objects WHERE owner = 'MONICA' GROUP BY object_type ORDER BY object_type;
```

The supplied import settings preserve existing tables and their rows. Those tables will not be refreshed from the dump. Review any existing data if you require an exact copy of the dump. On the reference machine, RUN_TANKBALANCE already contained 81 rows and was intentionally preserved.

Exit to PowerShell:

```sql
EXIT;
```

## Step 5 - Preview the import

At the PowerShell prompt, run:

```powershell
& "$oracleHome\bin\impdp.exe" 'system@ERUNCHART_LOCAL' 'PARFILE=preview.par'
```

Enter the same local SYSTEM password. The preview generates the application definitions in `C:\OracleImports\erunchart\erunchart_preview.sql` and a log named `erunchart_preview.log`; it does not execute the application DDL or load its table data.

Look for a successful completion message and review the generated SQL/log. Resolve reported failures before Step 6. The preview file deliberately omits TABLE_EXISTS_ACTION: Oracle rejected that option for SQLFILE jobs during the reference setup. [Oracle SQLFILE reference](https://docs.oracle.com/en/database/oracle/oracle-database/21/sutil/oracle-datapump-import-utility.html)

## Step 6 - Import the schema

At the same PowerShell prompt, run:

```powershell
& "$oracleHome\bin\impdp.exe" 'system@ERUNCHART_LOCAL' 'PARFILE=import.par'
```

Enter the SYSTEM password. Review `C:\OracleImports\erunchart\erunchart_import.log` after completion.

The settings select MONICA rather than restoring unrelated system schemas. EXCLUDE=USER retains the locally created account. TRANSFORM=SEGMENT_ATTRIBUTES:N removes source storage/tablespace clauses so imported objects use local defaults. TABLE_EXISTS_ACTION=SKIP preserves any existing table and skips that table's imported data and dependent metadata. A skipped-table message is expected when a table already exists. [Oracle import options](https://docs.oracle.com/en/database/oracle/oracle-database/21/sutil/oracle-datapump-import-utility.html)

Keep the log as the record of what was imported, skipped, or failed. A successful connection alone does not prove that all objects are usable.

## Step 7 - Open the database in SQL Developer

Click the green plus in Connections and create this connection:

| Field | Value |
| --- | --- |
| Connection Name | ERUNCHART_LOCAL_ADMIN |
| Username | SYSTEM |
| Password | Local SYSTEM password chosen at installation |
| Connection Type | Basic |
| Role | Default |
| Hostname | localhost |
| Port | 1521, or your configured listener port |
| Service name | XEPDB1; select Service name rather than SID |

Click Test. When it shows Success, click Save and Connect. This Basic connection uses the host/port/service directly; it does not require the PowerShell TNS_ADMIN setting.

Expand the connection, then Other Users > MONICA > Tables. Open a table: Columns shows structure, Data shows rows, and Constraints shows its keys/checks. A SYSTEM connection's own Tables list is not the MONICA table list.

To connect as the application owner on a fresh installation, create a second Basic connection with username MONICA, the local password chosen in Step 4, and the same host/port/service. Its own Tables list contains the imported application tables. Use a known existing MONICA password when retaining an existing account; this guide does not reset it.

## Step 8 - Verify the result

Open a SQL Worksheet on ERUNCHART_LOCAL_ADMIN. Run each statement below separately using Ctrl+Enter. The accompanying `verify.sql` contains the same checks and can also be opened and run as a script using F5.

Confirm the user and database:

```sql
SELECT SYS_CONTEXT('USERENV', 'SESSION_USER') AS login_user, SYS_CONTEXT('USERENV', 'CON_NAME') AS database_name FROM dual;
```

Expected for the admin connection: SYSTEM and XEPDB1.

Check object counts:

```sql
SELECT object_type, status, COUNT(*) AS object_count FROM dba_objects WHERE owner = 'MONICA' GROUP BY object_type, status ORDER BY object_type, status;
```

Check actual imported data:

```sql
SELECT COUNT(*) AS journey_rows FROM MONICA.RUN_MILEAGEINFO;
```

```sql
SELECT COUNT(*) AS vehicle_rows FROM MONICA.VDB_ALLVEHICLES;
```

```sql
SELECT COUNT(*) AS tank_rows FROM MONICA.RUN_TANKBALANCE;
```

View example rows:

```sql
SELECT * FROM MONICA.RUN_MILEAGEINFO FETCH FIRST 20 ROWS ONLY;
```

Check compilation errors and required application objects:

```sql
SELECT name, type, line, text FROM dba_errors WHERE owner = 'MONICA' ORDER BY name, sequence;
```

```sql
SELECT object_name, object_type, status FROM dba_objects WHERE owner = 'MONICA' AND object_name IN ('RUN_DELETE_MILEAGE_TRIPINFO', 'RUN_DELETE_MONTHLY_SUMMARY', 'RUN_FUELPUMP_SEQ') ORDER BY object_name;
```

Check whether the supplied data contains current vehicle allocations:

```sql
SELECT COUNT(*) AS current_allocations FROM MONICA.VDB_ALLOCATIONS WHERE ALLOCATION_ENDDATE IS NULL;
```

```sql
SELECT COUNT(*) AS current_vehicle_rows FROM MONICA.VDB_ALLCURALLO;
```

Connection success, imported rows, and import-log results establish the restore status. Resolve object errors and missing dependencies before declaring all application workflows ready.

## Step 9 - Understand this dump's known limitations

The following results were observed on 6 November 2026 using the supplied file. They describe the reference setup; a pre-existing schema or a different export can produce different results.

| Observed result | Meaning / next action |
| --- | --- |
| MONICA.RUN_MILEAGEINFO imported 80 rows | The table data was loaded; many other tables also contain 80 rows, suggesting a limited development sample |
| VDB_ALLVEHICLES returns 161 vehicles, including 49 ACTIVE | Vehicle data is present |
| No VDB_ALLOCATIONS rows have a null ALLOCATION_ENDDATE | The sample has no current allocations; VDB_ALLCURALLO returns 0, so application vehicle dropdowns/worklists remain empty |
| RUN_TANKBALANCE still has 81 rows | These rows existed before import and were preserved; this is not a required count for a fresh import |
| RUN_FUELPUMP_SEQ is VALID | The application's fuel sequence is present |
| RUN_DELETE_MILEAGE_TRIPINFO and RUN_DELETE_MONTHLY_SUMMARY are absent | Obtain the original procedures and their dependencies from the database owner; removal workflows need them |
| TEMP_ITEMCOST_VIEW and VDB_JB_RP_CC have ORA-39082/ORA-00942 warnings | Their definitions reference INT_ISSUEDETAIL and TIM_TIRE_VIEW, which appear absent; obtain the required objects to resolve compilation |

The two invalid views are not directly referenced by the reviewed e-Running Chart application code. Their warnings still remain part of the restore report. Oracle describes ORA-39082 as creation with compilation errors and advises addressing the object before use. [Oracle warning reference](https://docs.oracle.com/en/error-help/db/ora-39082/)

Request a consistent development dataset with current allocations linked to active vehicles and approving officers, plus the original missing procedure definitions. Do not change the current-allocation filter or manufacture procedure logic to make the checks pass. Website setup also needs its local database connection settings, Windows authentication, and external-service configuration.

## Reconnect after closing PowerShell

Open a new PowerShell window and run these separately, using your installation's Oracle Home:

```powershell
$oracleHome = 'C:\Oracle\dbhomeXE'
```

```powershell
$env:TNS_ADMIN = 'C:\OracleImports\erunchart'
```

```powershell
& "$oracleHome\bin\sqlplus.exe" -L 'system@ERUNCHART_LOCAL'
```

Enter the SYSTEM password. Closing a terminal does not undo the import. Saved SQL Developer Basic connections can simply be reopened.

## Troubleshooting

| Symptom | What to do |
| --- | --- |
| Windows cannot find the dump folder | Run New-Item before Copy-Item and icacls; check the dump's source location |
| Oracle executable cannot be found | Correct the oracleHome value to the actual installation path |
| ORA-12154 | Verify TNS_ADMIN and that tnsnames.ora contains ERUNCHART_LOCAL, without an added .txt extension |
| ORA-12514 / ORA-12541 | Check OracleServiceXE/listener services and the configured port/service; if XEPDB1 is closed, have the local administrator open it |
| UDI-00002 / ORA-01017 | Test the same account with SQL*Plus using the supplied alias; enter the local SYSTEM password. If SQL*Plus works, investigate the Data Pump invocation before resetting passwords |
| ORA-00922 after pasting SQL | Run each complete command separately. Keep spaces between keywords, especially directory name and AS |
| ORA-39208 about TABLE_EXISTS_ACTION | That option belongs in import.par, not preview.par when SQLFILE is set |
| ORA-39070 / ORA-29283 / dump file cannot be opened | Check the database directory path, Windows file presence, Oracle service-account permissions, and that the directory object was created in XEPDB1 |
| Existing table is skipped | Expected with SKIP; its current rows are preserved instead of loaded from the dump |
| Job completes with compilation warnings | Inspect the import log and DBA_ERRORS; a warning on a view is not evidence that all table data failed |

## Appendix - Configuration file contents

These files are included in the setup ZIP. For manual creation, save each in `C:\OracleImports\erunchart` using Notepad's All Files option and the exact filename. Preserve the separate lines in parameter files. They contain no passwords.

### tnsnames.ora

```text
ERUNCHART_LOCAL =
  (DESCRIPTION =
    (ADDRESS = (PROTOCOL = TCP)(HOST = localhost)(PORT = 1521))
    (CONNECT_DATA = (SERVICE_NAME = XEPDB1))
  )
```

### preview.par - Metadata preview only

```text
DIRECTORY=ERUNCHART_DUMP_DIR
DUMPFILE=EXPDAT01-04_30_49.DMP
SCHEMAS=MONICA
EXCLUDE=USER
TRANSFORM=SEGMENT_ATTRIBUTES:N
SQLFILE=erunchart_preview.sql
LOGFILE=erunchart_preview.log
```

### import.par - Actual import, preserving existing tables

```text
DIRECTORY=ERUNCHART_DUMP_DIR
DUMPFILE=EXPDAT01-04_30_49.DMP
SCHEMAS=MONICA
EXCLUDE=USER
TABLE_EXISTS_ACTION=SKIP
TRANSFORM=SEGMENT_ATTRIBUTES:N
LOGFILE=erunchart_import.log
```

Oracle references throughout this guide support the installation, connection, directory, and Data Pump options. The named-alias login, separate preview/import files, and reference results were exercised during this project's local setup. This guide itself does not run an import or alter any database.
