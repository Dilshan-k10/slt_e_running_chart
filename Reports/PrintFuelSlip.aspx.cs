using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OracleClient;
using System.IO;
using System.Text;
using System.Data;

public partial class Reports_PrintFuelSlip : System.Web.UI.Page
{
    protected DataTable ReportTable;
    string reportname;
    string xmlfilename;
    string ViewType;
    string ReportType;
    string title;
    string datasetname;
    string recid;

    protected void Page_Load(object sender, EventArgs e)
    {
        recid = Request.QueryString["RECID"].ToString();
        Report_Selection_Process();
        ShowReport();
    }

    private void Report_Selection_Process()
    {
        string strSQL = "";

        string refno = "FP" + recid.PadLeft(8, '0');

        title = "Manual Fuel Filling Slip - Ref " + refno;

        xmlfilename = "";
        reportname = "FuelSlip.rdlc";
        datasetname = "RPT_FUELSLIP";
        OracleDataAdapter AD;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {

            strSQL = "SELECT VEHICLENO, PUMPED_LITERS, TO_CHAR(PUMPED_VALUE, '999,999.99') AS PUMPED_VALUE, FUEL_TYPE, TO_CHAR(PUMPED_ON,'DD/MM/YYYY') AS PUMPED_ON, UPDATEDBY, INVOICENO, FUEL_SUPPLIER, RECID  FROM RUN_FUELPUMPINFO WHERE RECID = '" + recid + "'";

            Create_Report_Table();

            AD = new OracleDataAdapter(strSQL, Con.myConnection);
            AD.Fill(ReportTable);

            Con.CloseConnection();
        }
    }

    void Create_Report_Table()
    {
        //Create the Report Table
        ReportTable = new DataTable();

        ReportTable.Columns.Add("VEHICLENO");
        ReportTable.Columns.Add("PUMPED_LITERS");
        ReportTable.Columns.Add("PUMPED_VALUE");
        ReportTable.Columns.Add("FUEL_TYPE");
        ReportTable.Columns.Add("PUMPED_ON");
        ReportTable.Columns.Add("INVOICENO");
        ReportTable.Columns.Add("FUEL_SUPPLIER");
        ReportTable.Columns.Add("UPDATEDBY");
    }

    private void ShowReport()
    {
        Session["DataSource"] = ReportTable;

        StringBuilder st = new StringBuilder();
        st.Append("<script language='javascript'>");
        st.Append("var w = window.open('ReportViewer.aspx?ReportName=" + reportname + "&DataSetName=" + datasetname + "&Title=" + title + "&viewtype=" + ViewType + "'");
        st.Append(",'_blank','Report View','width=800,height=600,top=0,left=0,scrollbars=1,menubar=1,titlebar=1,resizable=yes,zoominherit=1');");//opens the pop up
        st.Append("w.resizeTo(screen.width,screen.height);");
        st.Append("w.moveTo(0,0);");
        st.Append("w.focus();");//sets the focus on to the pop up
        st.Append("</script>");
        Page.ClientScript.RegisterStartupScript(this.GetType(), "PopUpwindowOpen", st.ToString());
    }
}