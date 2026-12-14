using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Data.OracleClient;
using System.Data;

/// <summary>
/// Summary description for ReportsFn
/// </summary>
public class ReportsFn
{
	public ReportsFn()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public DataTable Get_NotApproved_For_Region(int nyear, int nmonth, string region)
    {
        DataTable ReportTable = new DataTable();
        string region_head = "";
        string strSQL = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            //get the region head service no
            strSQL = "SELECT REGION_HEAD_SVCNO FROM RUN_REGIONS WHERE REGION = :REGION";

            OracleCommand Com;

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("REGION", OracleType.VarChar)).Value = region;

            region_head = Com.ExecuteScalar().ToString();

            //get not approved vehiclenos belong to region head
            strSQL = "SELECT VEHICLENO, VEHICLETYPE, RC_APPR1_NAME, RC_APPR2_NAME, USERDIVISION, USERSECTION FROM VDB_ALLCURALLO WHERE VEHICLETYPE != 'LEASED' " +
                     "AND LEVEL1_VIEWER = :LEVEL1_VIEWER AND VEHICLENO NOT IN (SELECT VEHICLENO FROM RUN_MONTHLY_SUMMARY WHERE SUMMARY_YEAR = :SUMMARY_YEAR AND SUMMARY_MONTH = :SUMMARY_MONTH) ORDER BY VEHICLETYPE DESC";

            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("LEVEL1_VIEWER", OracleType.VarChar)).Value = region_head;
            Com.Parameters.Add(new OracleParameter("SUMMARY_YEAR", OracleType.Int16)).Value = nyear;
            Com.Parameters.Add(new OracleParameter("SUMMARY_MONTH", OracleType.Int16)).Value = nmonth;

            OracleDataAdapter Ad;

            Ad = new OracleDataAdapter(Com);

            Ad.Fill(ReportTable);

            Con.CloseConnection();
        }

        return ReportTable;
    }
}