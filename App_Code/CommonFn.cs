using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Collections;

/// <summary>
/// Summary description for CommonFn
/// </summary>
public class CommonFn
{
    public CommonFn()
    {
        //
        // TODO: Add constructor logic here
        //
    }

    public DataTable Get_Eligible_VehicleList(string userid, string groupid)
    {
        string strSQL = "";
        OracleCommand Com = new OracleCommand();
        OracleDataAdapter Ad;
        DataTable dt = new DataTable();

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            if (groupid == "0")
                strSQL = "SELECT VEHICLENO, (VEHICLENO ||' - ' || VEHICLETYPE) AS VEHICLEDESC FROM VDB_ALLCURALLO WHERE (STATUS != 'DISPOSED') ORDER BY VEHICLENO";
            else
            {
                strSQL = "SELECT VEHICLENO, (VEHICLENO ||' - ' || VEHICLETYPE) AS VEHICLEDESC FROM VDB_ALLCURALLO WHERE (RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER OR LEVEL1_VIEWER = :LOGINUSER OR EXOFFSVCNO = :LOGINUSER) AND (STATUS != 'DISPOSED') ORDER BY VEHICLENO";

                Com.Parameters.Add(new OracleParameter("LOGINUSER", OracleType.VarChar)).Value = userid;
            }

            Com.Connection = Con.myConnection;
            Com.CommandText = strSQL;
            Com.CommandType = CommandType.Text;

            Ad = new OracleDataAdapter(Com);

            Ad.Fill(dt);

            Con.CloseConnection();
        }

        return dt;
    }


    public DataTable Get_ExOfficer_VehicleList(string userid, string groupid)
    {
        string strSQL = "";
        OracleCommand Com = new OracleCommand();
        OracleDataAdapter Ad;
        DataTable dt = new DataTable();

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            if (groupid == "0")
                strSQL = "SELECT VEHICLENO, (VEHICLENO ||' - ' || VEHICLETYPE) AS VEHICLEDESC FROM VDB_ALLCURALLO WHERE (STATUS != 'DISPOSED') ORDER BY VEHICLENO";
            else
            {
                strSQL = "SELECT VEHICLENO, (VEHICLENO ||' - ' || VEHICLETYPE) AS VEHICLEDESC FROM VDB_ALLCURALLO WHERE (EXOFFSVCNO = :LOGINUSER) AND (STATUS != 'DISPOSED') ORDER BY VEHICLENO";

                Com.Parameters.Add(new OracleParameter("LOGINUSER", OracleType.VarChar)).Value = userid;
            }

            Com.Connection = Con.myConnection;
            Com.CommandText = strSQL;
            Com.CommandType = CommandType.Text;

            Ad = new OracleDataAdapter(Com);

            Ad.Fill(dt);

            Con.CloseConnection();
        }

        return dt;
    }


    public int GetNextVal(string seqname)
    {

        string strSQL = "SELECT " + seqname + ".NEXTVAL FROM DUAL";
        int nextval = 1;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);

            //if (Com.ExecuteScalar() != null)
            //{
            nextval = Convert.ToInt32(Com.ExecuteScalar());
            //}


            Con.CloseConnection();

        }

        return nextval;

    }


    public DataTable Create_Report_Para_Table()
    {
        DataTable ReportParaTable;

        //Create the Report Parameter Table
        ReportParaTable = new DataTable("ReportParaTable");

        ReportParaTable.Columns.Add("TITLE");
        ReportParaTable.Columns.Add("OFFICE");
        ReportParaTable.Columns.Add("VEHICLENO");
        ReportParaTable.Columns.Add("FROM_DATE");
        ReportParaTable.Columns.Add("TO_DATE");

        return ReportParaTable;
    }


    public DataTable Get_Comments(string vehicleno, DateTime eventdate)
    {
        DataTable tblcomments = new DataTable();
        tblcomments.Columns.Add("ORDERNO");
        tblcomments.Columns.Add("COMMENTS");

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT ORDER_NO, COMMENTS FROM RUN_CONSOLIDATED_TRIPINFO WHERE (VEHICLENO = :VEHICLENO) AND (EVENT_DATE = :EVENT_DATE) ORDER BY ORDER_NO";
            OracleCommand Com;
            OracleDataReader Rdr;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;
            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            Rdr = Com.ExecuteReader();

            while (Rdr.Read())
            {
                DataRow dr = tblcomments.NewRow();
                dr["ORDERNO"] = Rdr[0].ToString();
                dr["COMMENTS"] = Rdr[1].ToString();

                tblcomments.Rows.Add(dr);
            }

            Con.CloseConnection();
        }

        return tblcomments;

    }


    public string[] Get_DriverInfo(string vehicleno, DateTime eventdate)
    {
        string[] arrDriverInfo = new string[2];

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT DRIVER_SVCNO, DRIVER_NAME FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) AND (EVENT_DATE = :EVENT_DATE)";
            OracleCommand Com;
            OracleDataReader Rdr;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;
            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            Rdr = Com.ExecuteReader();

            if (Rdr != null && Rdr.HasRows)
            {
                Rdr.Read();
                arrDriverInfo[0] = Rdr[0].ToString();
                arrDriverInfo[1] = Rdr[1].ToString();
            }

            Con.CloseConnection();
        }

        return arrDriverInfo;

    }


    public string Get_VehicleType(string vehicleno)
    {
        string VehicleType = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT VEHICLETYPE FROM VDB_ALLCURALLO WHERE (VEHICLENO = :VEHICLENO) AND (STATUS != 'DISPOSED')";
            OracleCommand Com;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            VehicleType = Com.ExecuteScalar().ToString();

            Con.CloseConnection();
        }

        return VehicleType;
    }


    public string Get_VehicleCC(string vehicleno)
    {
        string CostCentre = "";
        string CostCentreName = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT COSTCENTRE FROM VDB_ALLCURALLO WHERE (VEHICLENO = :VEHICLENO)";
            OracleCommand Com;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            if (Com.ExecuteScalar() != null)
                CostCentre = Com.ExecuteScalar().ToString();

            //get the new cc code equivalent to older 8 character code
            if (CostCentre.Length >= 8)
            {
                strSQL = "SELECT ERP_COST_CENTRE FROM VDB_OLD_ERP_CC WHERE OLD_COST_CENTRE = :COSTCENTRE";
                Com = new OracleCommand(strSQL, Con.myConnection);
                Com.Parameters.Add(new OracleParameter("COSTCENTRE", OracleType.VarChar)).Value = CostCentre;
                if (Com.ExecuteScalar() != null)
                    CostCentre = Com.ExecuteScalar().ToString();
            }

            if (CostCentre.Length > 0)
            {
                strSQL = "SELECT COSTCENTRENAME FROM VDB_CC WHERE COSTCENTRE = :COSTCENTRE";
                Com = new OracleCommand(strSQL, Con.myConnection);
                Com.Parameters.Add(new OracleParameter("COSTCENTRE", OracleType.VarChar)).Value = CostCentre;

                if (Com.ExecuteScalar() != null)
                    CostCentreName = Com.ExecuteScalar().ToString();
                else
                {
                    strSQL = "SELECT USERSECTION FROM VDB_COSTCENTRES WHERE COSTCENTRE = :COSTCENTRE";
                    Com = new OracleCommand(strSQL, Con.myConnection);
                    Com.Parameters.Add(new OracleParameter("COSTCENTRE", OracleType.VarChar)).Value = CostCentre;
                    if (Com.ExecuteScalar() != null)
                        CostCentreName = Com.ExecuteScalar().ToString();
                    else
                        if (CostCentreName == string.Empty)
                        {
                            //HRData_Service.HRDataSoapClient HRD = new HRData_Service.HRDataSoapClient();
                            //CostCentreName = HRD.getCostCentre_Name(CostCentre);

                            EmpDet Emp = new EmpDet();
                            DataTable dt = Emp.CallHRDataAPIEx("/getCostCentreName?CostCentreCode=" + CostCentre);
                            if (dt.Rows.Count > 0)
                            {
                                DataRow Rdr = dt.Rows[0];
                                CostCentreName = Rdr[0].ToString();
                            }

                        }
                }
            }

            Con.CloseConnection();
        }

        return CostCentreName;
    }


    public string[] Get_VehicleData(string vehicleno)
    {
        string[] VehDesc = new string[4];

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT VEHICLETYPE, CATEGORY, CATEGORY_TRANSPORT FROM VDB_ALLVEHICLES WHERE (VEHICLENO = :VEHICLENO) AND (STATUS != 'DISPOSED')";
            OracleCommand Com;
            OracleDataReader Rdr;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                Rdr.Read();
                VehDesc[0] = Rdr["VEHICLETYPE"].ToString();
                VehDesc[1] = Rdr["CATEGORY"].ToString();
                VehDesc[2] = Rdr["CATEGORY_TRANSPORT"].ToString();
            }

            //vehicle allocation date
            strSQL = "SELECT TO_CHAR(ALLOCATION_STARTDATE, 'DD/MM/YYYY') AS ALLOCATION_STARTDATE FROM VDB_ALLCURALLO WHERE (VEHICLENO = :VEHICLENO)";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                Rdr.Read();
                VehDesc[3] = Rdr["ALLOCATION_STARTDATE"].ToString();
            }
            else
                VehDesc[3] = "N/A";


            Con.CloseConnection();
        }

        return VehDesc;
    }


    public void Update_Fuel_Consumption_Rate(string vehicleno, double rate)
    {

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "UPDATE VDB_OWNEDVEHICLES SET FUEL_CONSUMPTION_RATE = :RATE WHERE (VEHICLENO = :VEHICLENO)";
            OracleCommand Com;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("RATE", OracleType.Double)).Value = rate;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }
    }


    public double Get_Fuel_Consumption_Rate(string vehicleno)
    {
        double rate = 0;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT FUEL_CONSUMPTION_RATE FROM VDB_OWNEDVEHICLES WHERE (VEHICLENO = :VEHICLENO)";
            OracleCommand Com;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            if (Com.ExecuteScalar() != null && Com.ExecuteScalar() != DBNull.Value)
                rate = Convert.ToDouble(Com.ExecuteScalar());

            Con.CloseConnection();
        }

        return rate;
    }


    public void Update_Monthly_Summary_Table(DataTable summarytbl, int nmonth, int nyear)
    {
        Routines Con = new Routines();
        DataSet dsOpt = new DataSet();

        if (Con.OpenConnection())
        {
            string strSQL = "SELECT * FROM RUN_MONTHLY_SUMMARY WHERE SUMMARY_YEAR = " + nyear + " AND SUMMARY_MONTH = " + nmonth;
            OracleDataAdapter adOpt = new OracleDataAdapter(strSQL, Con.myConnection);

            OracleCommandBuilder thisBuilder = new OracleCommandBuilder(adOpt);
            adOpt.Fill(dsOpt, "MonthlySummary");

            foreach (DataRow row_temp in summarytbl.Rows)
            {
                if (row_temp["STATUS"].ToString() == "APPROVED" && row_temp["ALREADY_DONE"].ToString() == "")
                {
                    DataRow row_new = dsOpt.Tables["MonthlySummary"].NewRow();

                    foreach (DataColumn col in summarytbl.Columns)
                    {
                        if (!string.IsNullOrEmpty(row_temp[col.ColumnName].ToString()))
                            row_new[col.ColumnName] = row_temp[col.ColumnName].ToString();
                    }

                    //row_new["SUMMARY_YEAR"] = nyear;
                    //row_new["SUMMARY_MONTH"] = nmonth;

                    dsOpt.Tables["MonthlySummary"].Rows.Add(row_new);
                }
            }

            try
            {
                adOpt.Update(dsOpt, "MonthlySummary");
            }

            catch { }

            Con.CloseConnection();
        }
    }


    public DataTable Create_Monthly_Summary_Table(string userid, int nyear, int nmonth)
    {
        //Create the Report Table
        DataTable SummaryTable = new DataTable("SummaryTable");

        SummaryTable.Columns.Add("VEHICLENO");
        SummaryTable.Columns.Add("VEHICLETYPE");
        SummaryTable.Columns.Add("APPROVED_KMRUN");
        SummaryTable.Columns.Add("ACTUAL_KMRUN");
        SummaryTable.Columns.Add("NOT_APPROVED_KMRUN");
        SummaryTable.Columns.Add("TOTAL_FUEL_PUMPS");
        SummaryTable.Columns.Add("TANK_BALANCE_BOM");
        SummaryTable.Columns.Add("TOTAL_FUEL_CONSUMED");
        SummaryTable.Columns.Add("TANK_BALANCE_EOM");
        SummaryTable.Columns.Add("KMPL");
        SummaryTable.Columns.Add("REMARKS");
        SummaryTable.Columns.Add("APPROVEDBY");
        SummaryTable.Columns.Add("APPROVEDON");
        SummaryTable.Columns.Add("SUMMARY_YEAR");
        SummaryTable.Columns.Add("SUMMARY_MONTH");
        SummaryTable.Columns.Add("ALREADY_DONE");
        SummaryTable.Columns.Add("STATUS");
        SummaryTable.Columns.Add("YEARMON");

        SummaryTable.Columns["SUMMARY_YEAR"].DefaultValue = nyear;
        SummaryTable.Columns["SUMMARY_MONTH"].DefaultValue = nmonth;
        SummaryTable.Columns["YEARMON"].DefaultValue = nyear.ToString() + "-" + nmonth.ToString().PadLeft(2, '0');


        string strSQL = "";
        string vehicleno = "";
        string vehicletype = "";
        string msg = "";
        double kmpl = 0;
        double tank_balance_bom = 0;
        double total_pumps = 0;
        double approved_km = 0;
        double not_approved_km = 0;
        bool status = false;
        DateTime asat_date = DateTime.MinValue;
        DateTime x = new DateTime(nyear, nmonth, 25);
        int gracePeriod = 120;

        OracleCommand Com;
        OracleDataReader Rdr;
        OracleDataAdapter Ad;

        //first check whether requesting year and month is one month before current month, if requesting for older months it should be in the monthly summary table if not there just reject
        //saying prev month's summary approvals not done.

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            //first check in monthly_summary table in the database and retrieve already approved entries
            strSQL = "SELECT * FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO IN (SELECT VEHICLENO FROM VDB_ALLCURALLO WHERE RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER OR EXOFFSVCNO = :LOGINUSER) " +
                     "AND SUMMARY_YEAR = :SUMMARY_YEAR AND SUMMARY_MONTH = :SUMMARY_MONTH";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("LOGINUSER", OracleType.VarChar)).Value = userid;
            Com.Parameters.Add(new OracleParameter("SUMMARY_YEAR", OracleType.Int16)).Value = nyear;
            Com.Parameters.Add(new OracleParameter("SUMMARY_MONTH", OracleType.Int16)).Value = nmonth;

            Ad = new OracleDataAdapter(Com);

            Ad.Fill(SummaryTable);

            foreach (DataRow dr in SummaryTable.Rows)
            {
                dr["ALREADY_DONE"] = "YES";
            }

            //if no data in the summary table check which year/month the request is. if it is more than 60 days before time reject.
            if (SummaryTable.Rows.Count <= 0)
            {
                if ((DateTime.Today - x).TotalDays > gracePeriod) //changed to 60 days on 9/4/2019 //changed to 120 days on 17/7/2020 due to country situation and ransomeware problems allow more grace period
                {
                    DataRow row_new = SummaryTable.NewRow();

                    row_new["REMARKS"] = "Older months data cannot be retreived unless such data are already approved";
                    row_new["STATUS"] = "False";

                    SummaryTable.Rows.Add(row_new);

                    return SummaryTable;
                }
            }
            else if ((DateTime.Today - x).TotalDays > gracePeriod)
            {
                return SummaryTable;
            }

            //next create entries for rest of the vehicles
            strSQL = "SELECT VEHICLENO, VEHICLETYPE FROM VDB_ALLCURALLO WHERE RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER ORDER BY VEHICLENO";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("LOGINUSER", OracleType.VarChar)).Value = userid;

            Rdr = Com.ExecuteReader();

            while (Rdr.Read())
            {
                vehicleno = Rdr["VEHICLENO"].ToString();

                DataRow[] drext = SummaryTable.Select("VEHICLENO = '" + vehicleno + "'");
                if (drext.Length <= 0)
                {
                    DataRow row_new = SummaryTable.NewRow();

                    vehicletype = Rdr["VEHICLETYPE"].ToString();

                    row_new["VEHICLENO"] = vehicleno;
                    row_new["VEHICLETYPE"] = vehicletype;
                    row_new["YEARMON"] = nyear.ToString() + "-" + nmonth.ToString().PadLeft(2, '0');

                    status = Check_Summary_Eligibility(nyear, nmonth, vehicleno, vehicletype, out msg, out kmpl);

                    row_new["STATUS"] = status.ToString();
                    row_new["REMARKS"] = msg;

                    if (kmpl > 0)
                        row_new["KMPL"] = kmpl;
                    //else
                    //    row_new["KMPL"] = "NA";

                    total_pumps = Get_Total_FuelPumps(vehicleno, nyear, nmonth, out tank_balance_bom, out asat_date);

                    row_new["TOTAL_FUEL_PUMPS"] = Math.Round(total_pumps, 2);
                    row_new["TANK_BALANCE_BOM"] = Math.Round(tank_balance_bom, 2);

                    approved_km = Get_Total_KMRun(vehicleno, nyear, nmonth, asat_date, out approved_km, out not_approved_km);

                    row_new["APPROVED_KMRUN"] = Math.Round(approved_km, 2);
                    row_new["NOT_APPROVED_KMRUN"] = Math.Round(not_approved_km, 2);

                    double total_fuel = tank_balance_bom + total_pumps;
                    double total_consumed_fuel = 0;
                    double tank_balance_eom = total_fuel;

                    if (kmpl > 0 && approved_km > 0) // && total_fuel > 0)
                    {
                        total_consumed_fuel = approved_km / kmpl;
                        tank_balance_eom = total_fuel - total_consumed_fuel;
                    }

                    row_new["TANK_BALANCE_EOM"] = Math.Round(tank_balance_eom, 2);
                    row_new["TOTAL_FUEL_CONSUMED"] = Math.Round(total_consumed_fuel, 2);

                    SummaryTable.Rows.Add(row_new);
                }
            }

            Con.CloseConnection();
        }

        return SummaryTable;
    }


    bool Check_TankBal_Updated_Vs_Req_Month(string vehicleno, int nmonth, int nyear)
    {
        //check requested month + year same as tank balance updated date's month + year
        //if yes ok
        //else check whether summaries are approved for months afterwards from tank balance updated date
        //if yes ok
        //else ask to approve previous months
        //this condition changes in case for prev month/s vehicle has no daily trips due to either vehicle is under-repair or gps unit faults
        string strSQL = "";
        bool isok = true;

        OracleCommand Com;
        OracleDataReader Rdr;
        DateTime asat_date;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            strSQL = "SELECT ASAT_DATE FROM RUN_TANKBALANCE WHERE VEHICLENO = :VEHICLENO";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                Rdr.Read();
                asat_date = Convert.ToDateTime(Rdr["ASAT_DATE"]);

                int asat_year = asat_date.Year;
                int asat_month = asat_date.Month;

                //in case tank balance updated as at date is the last day of the prev month
                int lastday = DateTime.DaysInMonth(asat_year, asat_month);
                DateTime lastdate_ofthe_month = new DateTime(asat_year, asat_month, lastday);

                if (asat_date == lastdate_ofthe_month)
                {
                    if (asat_month == 12)
                    {
                        if (nmonth == 1 && nyear == (asat_year + 1))
                        {
                            isok = true;
                            return isok;
                        }
                    }
                    else if (asat_year == nyear && nmonth == asat_month + 1)
                    {
                        isok = true;
                        return isok;
                    }
                }

                if (asat_year == nyear && asat_month == nmonth)
                {
                    isok = true;
                    return isok;
                }
                else
                {
                    //for (int i = asat_month; i >= 1; i--) //loop for months backward n check whether monthly summaries are approved
                    //check whether only prev month summary apporved -  above checking is ignored due to unreversible records are already happened 
                    if (nmonth < asat_month && nyear <= asat_year)
                    {
                        isok = false;
                        return isok;
                    }
                    else if (nyear == asat_year)
                    {

                        DataTable dtblsummon = Get_All_SummaryMonths(vehicleno, nyear);

                        for (int i = asat_month; i < nmonth; i++)
                        {
                            isok = false;
                            //isok = isMonthly_Summary_Approved(vehicleno, i, nyear);
                            DataRow[] dr = dtblsummon.Select("SUMMARY_MONTH = " + i);
                            if (dr.Length > 0)
                                isok = true;

                            if (!isok)
                                if (!isDailyTrips_Available(vehicleno, i, nyear))
                                    isok = true;
                                else
                                    isok = false;

                            if (!isok)
                                return false;
                        }
                    }
                    else
                    {
                        if (nmonth == 1)
                        {
                            nmonth = 12;
                            nyear = nyear - 1;
                        }
                        else
                            nmonth = nmonth - 1;

                        isok = isMonthly_Summary_Approved(vehicleno, nmonth, nyear);

                        if (!isok)
                        {
                            //check whether daily trips are available for the month. if no then allow to approve next month
                            if (!isDailyTrips_Available(vehicleno, nmonth, nyear))
                                isok = true;
                        }

                        //if (!isok)
                        return isok;
                    }
                }
            }
        }

        return isok;
    }


    bool Check_Last_Summary_Approved_Month_Vs_Req_Month(string vehicleno, int nmonth, int nyear)
    {
        bool isok = false;
        int lastsum_year = 0;
        int lastsum_month = 0;
        int nextsum_month = 0;
        int nextsum_year = 0;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT VEHICLENO, SUMMARY_MONTH, SUMMARY_YEAR FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO ORDER BY SUMMARY_YEAR DESC, SUMMARY_MONTH DESC";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;
            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            OracleDataReader Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                Rdr.Read();

                lastsum_year = Convert.ToInt16(Rdr["SUMMARY_YEAR"].ToString());
                lastsum_month = Convert.ToInt16(Rdr["SUMMARY_MONTH"].ToString());

                if (lastsum_month == 12)
                {
                    nextsum_month = 1;
                    nextsum_year = lastsum_year + 1;
                }
                else
                {
                    nextsum_month = lastsum_month + 1;
                    nextsum_year = lastsum_year;
                }

                if (nyear == nextsum_year && nmonth == nextsum_month)
                {
                    isok = true;
                }
                else //check whether prev month has daily trips
                {
                    if (nmonth == 1)
                    {
                        nmonth = 12;
                        nyear = nyear - 1;
                    }
                    else
                        nmonth = nmonth - 1;

                    isok = isMonthly_Summary_Approved(vehicleno, nmonth, nyear);

                    if (!isok)
                    {
                        //check whether daily trips are available for the month. if no then allow to approve next month
                        if (!isDailyTrips_Available(vehicleno, nmonth, nyear))
                            isok = true;
                    }
                }
            }
            else
                isok = true; //first time  

            Con.CloseConnection();
        }

        return isok;
    }


    public bool isDailyTrips_Available(string vehicleno, int nmonth, int nyear)
    {
        bool isavail = false;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT COUNT(*) FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) " +
                     "AND (EXTRACT(MONTH FROM EVENT_DATE) = :MONTH) AND (EXTRACT(YEAR FROM EVENT_DATE) = :YEAR) AND (MILEAGE > 0.5) AND (REMARKS IS NULL OR REMARKS != 'DISAPPROVE ALL')";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("YEAR", OracleType.Int16)).Value = nyear;
            Com.Parameters.Add(new OracleParameter("MONTH", OracleType.Int16)).Value = nmonth;

            OracleDataReader Rdr = Com.ExecuteReader();

            if (Com.ExecuteScalar().ToString() == "0")
                isavail = false;
            else
                isavail = true;
        }

        return isavail;
    }


    public bool Check_Summary_Eligibility(int nyear, int nmonth, string vehicleno, string vehicletype, out string msg, out double kmpl)
    {
        string strSQL = "";
        bool isok = true;
        msg = "";
        kmpl = 0;

        //end of month has passed

        int lastdayofmonth = DateTime.DaysInMonth(nyear, nmonth);
        DateTime reqdate = new DateTime(nyear, nmonth, lastdayofmonth);
        if (reqdate.Date >= DateTime.Today.Date)
        {
            isok = false;
            msg = "End of Month has not passed yet";
            return isok;
        }



        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            //all daily journeys for the month are approved for the vehicle

            //strSQL = "SELECT COUNT(*) FROM RUN_MILEAGEINFO WHERE EXTRACT(MONTH FROM EVENT_DATE) = :EVENT_MONTH " +
            //"AND EXTRACT(YEAR FROM EVENT_DATE) = :EVENT_YEAR AND VEHICLENO = :VEHICLENO AND MILEAGE > 0 AND APPROVAL_STATUS IS NULL";

            strSQL = "SELECT CASE WHEN APPROVAL_STATUS IS NULL THEN 'NOT_APPROVED' ELSE 'APPROVED' END AS STATUS, COUNT(*) FROM RUN_MILEAGEINFO WHERE EXTRACT(MONTH FROM EVENT_DATE) = :EVENT_MONTH " +
                     "AND EXTRACT(YEAR FROM EVENT_DATE) = :EVENT_YEAR AND VEHICLENO = :VEHICLENO AND MILEAGE > 0.5 GROUP BY APPROVAL_STATUS";

            OracleCommand Com;
            OracleDataReader Rdr;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_MONTH", OracleType.Int16)).Value = nmonth;
            Com.Parameters.Add(new OracleParameter("EVENT_YEAR", OracleType.Int16)).Value = nyear;

            Rdr = Com.ExecuteReader();

            int apr_count = 0;
            int napr_count = 0;

            if (Rdr.HasRows)
            {
                while (Rdr.Read())
                {
                    if (Rdr["STATUS"].ToString() == "NOT_APPROVED")
                        napr_count = Convert.ToInt16(Rdr[1].ToString());

                    if (Rdr["STATUS"].ToString() == "APPROVED")
                        apr_count = Convert.ToInt16(Rdr[1].ToString());
                }
            }
            else
            {
                isok = false;
                msg = "No journey information available for the vehicle for the selected year/month";
                Con.CloseConnection();
                return isok;
            }

            if (napr_count > 0)
            {
                isok = false;
                msg = "Not all daily journeys for the month are approved for the vehicle";
                Con.CloseConnection();
                return isok;
            }

            if (vehicletype == "OWNED") //for hired vehicles fuel balancing is not neccessary
            {
                //tank balance is updated
                strSQL = "SELECT BALANCE_LITERS FROM RUN_TANKBALANCE WHERE VEHICLENO = :VEHICLENO";

                Com = new OracleCommand(strSQL, Con.myConnection);
                Com.CommandType = CommandType.Text;

                Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

                if (Com.ExecuteScalar() == null || Com.ExecuteScalar() == DBNull.Value)
                {
                    isok = false;
                    msg = "Fuel Tank Balance is not updated for the vehicle";
                    Con.CloseConnection();
                    return isok;
                }


                //fuel consumption rate updated
                strSQL = "SELECT FUEL_CONSUMPTION_RATE FROM VDB_OWNEDVEHICLES WHERE VEHICLENO = :VEHICLENO";

                Com = new OracleCommand(strSQL, Con.myConnection);
                Com.CommandType = CommandType.Text;

                Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

                if (Com.ExecuteScalar() == null || Com.ExecuteScalar() == DBNull.Value)
                {
                    isok = false;
                    msg = "Fuel Consumption Rate is not updated for the vehicle";
                    Con.CloseConnection();
                    return isok;
                }
                else
                    kmpl = Convert.ToDouble(Com.ExecuteScalar());
            }

            //check whether tank balance updated date onwards monthly summaries are approved
            if (vehicletype == "OWNED")
            {
                if (!Check_TankBal_Updated_Vs_Req_Month(vehicleno, nmonth, nyear))
                {
                    isok = false;
                    msg = "Monthly summaries for the Tank Balance Updated Month and onwards need to be approved";
                    //msg = "Previous monthly summaries need to be approved before this month";
                    Con.CloseConnection();
                    return isok;
                }
            }

            //check whether monthly summaries are approved sequentially
            if (vehicletype == "HIRED")
            {
                if (!Check_Last_Summary_Approved_Month_Vs_Req_Month(vehicleno, nmonth, nyear))
                {
                    isok = false;
                    msg = "Monthly summaries need to be approved sequentially";
                    Con.CloseConnection();
                    return isok;
                }
            }

            Con.CloseConnection();
        }

        return isok;

    }


    public double Get_Total_FuelPumps(string vehicleno, int nyear, int nmonth, out double tank_balance, out DateTime asat_date)
    {
        double total_ltrs = 0;
        tank_balance = 0;
        asat_date = DateTime.MinValue;
        string strSQL = "";

        int lastsum_month = 0;
        int lastsum_year = 0;

        //int prev_year = 0;
        //int prev_month = 0;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            OracleCommand Com;
            OracleDataReader Rdr;

            //check in the monthly summary table for tank_balance_eom for previous month
            //if (nmonth == 1)
            //{
            //    prev_year = nyear - 1;
            //    prev_month = 12;
            //}
            //else
            //{
            //    prev_year = nyear;
            //    prev_month = nmonth - 1;
            //}

            //strSQL = "SELECT TANK_BALANCE_EOM FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO AND SUMMARY_YEAR = :SUMMARY_YEAR AND SUMMARY_MONTH = :SUMMARY_MONTH";
            //above query changed due to prev_month/year can be more than 1 month before the requesting month. bcos for 1,2 months the vehicle can be under repair and no summaries approved in between
            //so we take the TANK_BALANCE_EOM of max of month/year available in the table

            //strSQL = "SELECT TANK_BALANCE_EOM, SUMMARY_YEAR, SUMMARY_MONTH FROM RUN_MONTHLY_SUMMARY WHERE SUMMARY_YEAR = (SELECT MAX(SUMMARY_YEAR) FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO) " +
            //         "AND SUMMARY_MONTH = (SELECT MAX(SUMMARY_MONTH) FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO) AND VEHICLENO = :VEHICLENO";

            strSQL = "SELECT TANK_BALANCE_EOM, SUMMARY_YEAR, SUMMARY_MONTH FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO " +
                     "AND YEARMON = (SELECT MAX(YEARMON) FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO)";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            //Com.Parameters.Add(new OracleParameter("SUMMARY_YEAR", OracleType.Int16)).Value = prev_year;
            //Com.Parameters.Add(new OracleParameter("SUMMARY_MONTH", OracleType.Int16)).Value = prev_month;

            Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                while (Rdr.Read())
                {
                    tank_balance = Convert.ToDouble(Rdr["TANK_BALANCE_EOM"]);
                    lastsum_month = Convert.ToInt16(Rdr["SUMMARY_MONTH"]);
                    lastsum_year = Convert.ToInt16(Rdr["SUMMARY_YEAR"]);

                    asat_date = new DateTime(lastsum_year, lastsum_month, 1);
                    asat_date = asat_date.AddMonths(1);
                    asat_date = asat_date.AddDays(-1);
                }
            }

            //if (Com.ExecuteScalar() != DBNull.Value)
            //{
            //    tank_balance = Convert.ToDouble(Com.ExecuteScalar());
            //    asat_date = new DateTime(nyear, nmonth, 1);
            //    asat_date = asat_date.AddDays(-1);
            //}

            if (tank_balance == 0)
            {
                //get the tank balance updated date
                strSQL = "SELECT ASAT_DATE, BALANCE_LITERS FROM RUN_TANKBALANCE WHERE VEHICLENO = :VEHICLENO";

                Com = new OracleCommand(strSQL, Con.myConnection);
                Com.CommandType = CommandType.Text;

                Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

                Rdr = Com.ExecuteReader();

                if (Rdr.HasRows)
                {
                    Rdr.Read();

                    tank_balance = Convert.ToDouble(Rdr["BALANCE_LITERS"]);
                    asat_date = Convert.ToDateTime(Rdr["ASAT_DATE"]);
                }
            }

            if (Math.Abs(tank_balance) > 0)
            {
                //get the cumulated fuel pumps after the as at date (as at date can be either next day of the last monthly summary updated month/year or tank balance updated date)
                strSQL = "SELECT SUM(PUMPED_LITERS) AS TOTAL_FUEL FROM RUN_FUELPUMPINFO WHERE EXTRACT(MONTH FROM PUMPED_ON) = :EVENT_MONTH " +
                         "AND EXTRACT(YEAR FROM PUMPED_ON) = :EVENT_YEAR AND PUMPED_ON > :ASAT_DATE AND VEHICLENO = :VEHICLENO";


                Com = new OracleCommand(strSQL, Con.myConnection);
                Com.CommandType = CommandType.Text;

                Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
                Com.Parameters.Add(new OracleParameter("EVENT_MONTH", OracleType.Int16)).Value = nmonth;
                Com.Parameters.Add(new OracleParameter("EVENT_YEAR", OracleType.Int16)).Value = nyear;
                Com.Parameters.Add(new OracleParameter("ASAT_DATE", OracleType.DateTime)).Value = asat_date;

                if (Com.ExecuteScalar() != DBNull.Value)
                    total_ltrs = Convert.ToDouble(Com.ExecuteScalar());
            }

        }

        return total_ltrs;
    }


    public double Get_Total_KMRun(string vehicleno, int nyear, int nmonth, DateTime asat_date, out double approved_km, out double not_approved_km)
    {
        //double total_kmrun = 0;
        approved_km = 0;
        not_approved_km = 0;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT CASE WHEN APPROVAL_STATUS IS NULL THEN 'NOT_APPROVED' ELSE 'APPROVED' END AS STATUS, SUM(MILEAGE) AS TOTAL_KMRUN FROM RUN_CONSOLIDATED_TRIPINFO WHERE VEHICLENO = :VEHICLENO AND EXTRACT(MONTH FROM EVENT_DATE) = :EVENT_MONTH " +
                            "AND EXTRACT(YEAR FROM EVENT_DATE) = :EVENT_YEAR AND EVENT_DATE > :ASAT_DATE GROUP BY APPROVAL_STATUS";

            OracleCommand Com;
            OracleDataReader Rdr;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_MONTH", OracleType.Int16)).Value = nmonth;
            Com.Parameters.Add(new OracleParameter("EVENT_YEAR", OracleType.Int16)).Value = nyear;
            Com.Parameters.Add(new OracleParameter("ASAT_DATE", OracleType.DateTime)).Value = asat_date;

            Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                while (Rdr.Read())
                {
                    if (Rdr["STATUS"].ToString() == "NOT_APPROVED")
                        not_approved_km = Convert.ToDouble(Rdr["TOTAL_KMRUN"].ToString());

                    if (Rdr["STATUS"].ToString() == "APPROVED")
                        approved_km = Convert.ToDouble(Rdr["TOTAL_KMRUN"].ToString());
                }
            }
        }

        return approved_km;
    }


    public bool isAnyMonthly_Summary_Approved(string vehicleno)
    {
        bool isapporved = false;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT COUNT(*) FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            if (Com.ExecuteScalar().ToString() == "0")
                isapporved = false;
            else
                isapporved = true;
        }

        return isapporved;
    }


    public bool isMonthly_Summary_Approved(string vehicleno, int nmonth, int nyear)
    {
        bool isapporved = false;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT COUNT(*) FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO " +
                     "AND SUMMARY_YEAR = :SUMMARY_YEAR AND SUMMARY_MONTH = :SUMMARY_MONTH";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("SUMMARY_YEAR", OracleType.Int16)).Value = nyear;
            Com.Parameters.Add(new OracleParameter("SUMMARY_MONTH", OracleType.Int16)).Value = nmonth;

            if (Com.ExecuteScalar().ToString() == "0")
                isapporved = false;
            else
                isapporved = true;
        }

        return isapporved;
    }


    public bool Check_ManualTripInfo_Eligibility(string vehicleno, DateTime eventdate, out string status)
    {
        bool isok = false;
        status = "";

        if (isMonthly_Summary_Approved(vehicleno, eventdate.Month, eventdate.Year))
        {
            isok = false;
            System.Globalization.DateTimeFormatInfo mfi = new System.Globalization.DateTimeFormatInfo();
            string MonthName = mfi.GetMonthName(eventdate.Month).ToString();
            status = "Monthly summary for the month " + MonthName + " already approved";
        }
        else
        {
            Routines Con = new Routines();
            if (Con.OpenConnection())
            {
                string strSQL = "SELECT * FROM RUN_MILEAGEINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

                OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
                Com.CommandType = CommandType.Text;

                Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
                Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

                OracleDataReader Rdr;

                Rdr = Com.ExecuteReader();

                if (Rdr.HasRows)
                {
                    Rdr.Read();
                    if (Rdr["MILEAGE"].ToString() == "0")
                    {
                        isok = true;
                        status = "zeromileage";
                    }
                    else //check whether trip infor available - sometimes with positive milages still no trip info
                    {
                        strSQL = "SELECT * FROM RUN_CONSOLIDATED_TRIPINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

                        Com = new OracleCommand(strSQL, Con.myConnection);
                        Com.CommandType = CommandType.Text;

                        Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
                        Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

                        Rdr = Com.ExecuteReader();

                        if (Rdr.HasRows)
                        {
                            status = "Trip Info for this date already exists";
                            isok = false;
                        }
                        else
                        {
                            isok = true;
                            status = "notrips";
                        }
                    }
                }
                else
                {
                    isok = true;
                    status = "norecords";
                }

                Con.CloseConnection();
            }
        }

        return isok;
    }


    public void Delete_ZeroMileageInfo(string vehicleno, DateTime eventdate)
    {
        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "DELETE RUN_MILEAGEINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }
    }


    public void Update_ManualTripInfo(string vehicleno, DateTime eventdate, double mileage, string startlocation, string tripinfo, string approvedby, string comments, string purpose)
    {
        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "INSERT INTO RUN_CONSOLIDATED_TRIPINFO (VEHICLENO, EVENT_DATE, START_LOCATION, END_LOCATION, MILEAGE, APPROVAL_STATUS, APPROVEDBY, APPROVEDON, PURPOSE, COMMENTS, ENTRYTYPE, ORDER_NO) VALUES(:VEHICLENO, :EVENT_DATE, :START_LOCATION, :END_LOCATION, :MILEAGE, :APPROVAL_STATUS, :APPROVEDBY, :APPROVEDON, :PURPOSE, :COMMENTS, :ENTRYTYPE, :ORDER_NO)";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;
            Com.Parameters.Add(new OracleParameter("START_LOCATION", OracleType.VarChar)).Value = startlocation;
            Com.Parameters.Add(new OracleParameter("END_LOCATION", OracleType.VarChar)).Value = tripinfo;
            Com.Parameters.Add(new OracleParameter("MILEAGE", OracleType.Double)).Value = mileage;
            Com.Parameters.Add(new OracleParameter("APPROVAL_STATUS", OracleType.VarChar)).Value = "APPROVED";
            Com.Parameters.Add(new OracleParameter("APPROVEDBY", OracleType.VarChar)).Value = approvedby;
            Com.Parameters.Add(new OracleParameter("APPROVEDON", OracleType.DateTime)).Value = DateTime.Now;
            Com.Parameters.Add(new OracleParameter("COMMENTS", OracleType.VarChar)).Value = comments;
            Com.Parameters.Add(new OracleParameter("ENTRYTYPE", OracleType.VarChar)).Value = "MANUAL";
            Com.Parameters.Add(new OracleParameter("ORDER_NO", OracleType.VarChar)).Value = "1";
            Com.Parameters.Add(new OracleParameter("PURPOSE", OracleType.VarChar)).Value = purpose;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }
    }


    public string[] Get_ManualTripInfo(string vehicleno, DateTime eventdate)
    {
        string[] TripInfo = new string[3];

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT START_LOCATION, END_LOCATION, PURPOSE FROM RUN_CONSOLIDATED_TRIPINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

            OracleDataReader Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                Rdr.Read();

                TripInfo[0] = Rdr["START_LOCATION"].ToString();
                TripInfo[1] = Rdr["END_LOCATION"].ToString();
                TripInfo[2] = Rdr["PURPOSE"].ToString();
            }

            Con.CloseConnection();
        }

        return TripInfo;
    }


    public void Delete_ManualTripInfo(string vehicleno, DateTime eventdate)
    {

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "DELETE FROM RUN_CONSOLIDATED_TRIPINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }
    }


    public string Detect_Malicious_Inputs(string text)
    {
        System.Text.RegularExpressions.Regex maliciousStringPattern = new System.Text.RegularExpressions.Regex(@"<[a-zA-Z0-9]");
        string validationMessageFormat = "Input contains potentially dangerous characters. Either remove the '<' characters, or ensure a space or puncuation character immediately follows them.";

        if (maliciousStringPattern.IsMatch(text))
            return validationMessageFormat;
        else
            return "";
    }


    public DataTable Get_Summary_History(string userid)
    {
        DataTable SummaryTable = new DataTable("SummaryTable");

        string strSQL = "SELECT VEHICLENO, MAX(YEARMON) AS LAST_APPROVED_SUMMARY_MONTH FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO IN (SELECT VEHICLENO FROM VDB_ALLCURALLO WHERE RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER OR EXOFFSVCNO = :LOGINUSER) " +
                        "GROUP BY VEHICLENO ORDER BY VEHICLENO";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("LOGINUSER", OracleType.VarChar)).Value = userid;

            OracleDataAdapter Ad = new OracleDataAdapter(Com);

            Ad.Fill(SummaryTable);

            Con.CloseConnection();
        }

        return SummaryTable;
    }


    private DataTable Get_All_SummaryMonths(string vehicleno, int nyear)
    {
        DataTable summon = new DataTable();

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT SUMMARY_MONTH FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO " +
                     "AND SUMMARY_YEAR = :SUMMARY_YEAR ORDER BY SUMMARY_MONTH";

            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("SUMMARY_YEAR", OracleType.Int16)).Value = nyear;

            OracleDataAdapter Ad = new OracleDataAdapter(Com);
            Ad.Fill(summon);

            Con.CloseConnection();
        }

        return summon;
    }


    public string Get_Vehicle_ExOfficer(string vehicleno)
    {
        string exofficer = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            string strSQL = "SELECT EXOFFSVCNO FROM VDB_ALLCURALLO WHERE VEHICLENO = :VEHICLENO";
            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;

            if (Com.ExecuteScalar() != null)
                exofficer = Com.ExecuteScalar().ToString();

            Con.CloseConnection();
        }

        return exofficer;
    }


    public void Delete_Mileage_TripInfo(string vehicleno, DateTime eventdate, string userid, string reason)
    {
        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            //first insert records to deleted history tables
            OracleCommand Com = new OracleCommand("RUN_DELETE_MILEAGE_TRIPINFO", Con.myConnection);
            Com.CommandType = CommandType.StoredProcedure;

            OracleParameter OraParam1 = new OracleParameter("P_VEHICLENO", OracleType.VarChar);
            OraParam1.Direction = ParameterDirection.Input;
            OraParam1.Value = vehicleno;

            Com.Parameters.Add(OraParam1);
            //-------

            OracleParameter OraParam2 = new OracleParameter("P_EVENTDATE", OracleType.DateTime);
            OraParam2.Direction = ParameterDirection.Input;
            OraParam2.Value = eventdate;

            Com.Parameters.Add(OraParam2);
            //-------

            OracleParameter OraParam3 = new OracleParameter("P_DELBY", OracleType.VarChar);
            OraParam3.Direction = ParameterDirection.Input;
            OraParam3.Value = userid;

            Com.Parameters.Add(OraParam3);
            //-------

            OracleParameter OraParam4 = new OracleParameter("P_REASON", OracleType.VarChar);
            OraParam4.Direction = ParameterDirection.Input;
            OraParam4.Value = reason;

            Com.Parameters.Add(OraParam4);
            //-------

            Com.ExecuteNonQuery();


            //delete running trip details
            string strSQL = "DELETE FROM RUN_CONSOLIDATED_TRIPINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

            Com.ExecuteNonQuery();


            //delete mileage info
             strSQL = "DELETE FROM RUN_MILEAGEINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }
    }


    public void Delete_Monthly_Summary(string vehicleno, string yearmon, string userid, string reason)
    {
        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            //first insert records to deleted history tables
            OracleCommand Com = new OracleCommand("RUN_DELETE_MONTHLY_SUMMARY", Con.myConnection);
            Com.CommandType = CommandType.StoredProcedure;

            OracleParameter OraParam1 = new OracleParameter("P_VEHICLENO", OracleType.VarChar);
            OraParam1.Direction = ParameterDirection.Input;
            OraParam1.Value = vehicleno;

            Com.Parameters.Add(OraParam1);
            //-------

            OracleParameter OraParam2 = new OracleParameter("P_YEARMON", OracleType.VarChar);
            OraParam2.Direction = ParameterDirection.Input;
            OraParam2.Value = yearmon;

            Com.Parameters.Add(OraParam2);
            //-------

            OracleParameter OraParam3 = new OracleParameter("P_DELBY", OracleType.VarChar);
            OraParam3.Direction = ParameterDirection.Input;
            OraParam3.Value = userid;

            Com.Parameters.Add(OraParam3);
            //-------

            OracleParameter OraParam4 = new OracleParameter("P_REASON", OracleType.VarChar);
            OraParam4.Direction = ParameterDirection.Input;
            OraParam4.Value = reason;

            Com.Parameters.Add(OraParam4);
            //-------

            Com.ExecuteNonQuery();

            //delete relevent monthly summary
            string strSQL = "DELETE FROM RUN_MONTHLY_SUMMARY WHERE VEHICLENO = :VEHICLENO AND YEARMON = :YEARMON";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("YEARMON", OracleType.VarChar)).Value = yearmon;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }
    }

    public DataTable Get_Vehicle_Approvers(string userid)
    {
        DataTable SummaryTable = new DataTable("SummaryTable");

        string strSQL = "SELECT VEHICLENO, (RC_APPR1_SVCNO || ' - ' || RC_APPR1_NAME) RC_APPR1_SVCNO, (RC_APPR2_SVCNO || ' - ' || RC_APPR2_NAME) RC_APPR2_SVCNO, (EXOFFSVCNO || ' - ' || EXOFFNAME) EXOFFSVCNO FROM VDB_ALLCURALLO WHERE RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER OR EXOFFSVCNO = :LOGINUSER ORDER BY VEHICLENO";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("LOGINUSER", OracleType.VarChar)).Value = userid;

            OracleDataAdapter Ad = new OracleDataAdapter(Com);

            Ad.Fill(SummaryTable);

            Con.CloseConnection();
        }

        return SummaryTable;
    }
}