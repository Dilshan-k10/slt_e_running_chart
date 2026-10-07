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

public partial class ViewRunningChart : System.Web.UI.Page
{
    protected DataSet DS = new DataSet();
    protected OracleDataAdapter AD;
    protected DataTable ReportTable;
    protected DataTable ReportParaTable;

    string reportname;
    string xmlfilename;
    string ViewType;
    string ReportType;
    string title;
    string datasetname;


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["UserID"] != null)
                loginuser.Value = Session["UserID"].ToString();

            string groupid = "";
            if (Session["GroupID"] != null)
                groupid = Session["GroupID"].ToString();

            CommonFn CF = new CommonFn();

            DataTable dt = CF.Get_Eligible_VehicleList(loginuser.Value, groupid);

            ddlvehicleno.DataSource = dt;
            ddlvehicleno.DataTextField = "VEHICLEDESC";
            ddlvehicleno.DataValueField = "VEHICLENO";
            ddlvehicleno.DataBind();


            int curyear = DateTime.Today.Year;
            int curmonth = DateTime.Today.Month;
            int curday = 1;

            DateTime fromdate = new DateTime(curyear, curmonth, curday);

            txtfromdate.Text = fromdate.ToShortDateString();
            txttodate.Text = DateTime.Today.ToShortDateString();

            msgdiv.Visible = false;
        }
    }


    protected void btnview_Click(object sender, EventArgs e)
    {
        if (Check_Date_Range())
        {
            Report_Selection_Process();
            Fill_Report_Para();
            ShowReport();
        }
    }


    private bool Check_Date_Range()
    {
        DateTime fdate = Convert.ToDateTime(txtfromdate.Text);
        DateTime tdate = Convert.ToDateTime(txttodate.Text);

        DateTime maxdate = new DateTime(fdate.Year, fdate.Month, DateTime.DaysInMonth(fdate.Year, fdate.Month));

        if (tdate > maxdate)
        {
            lblMsg.Text = "Please select a date range within the same month.";
            msgdiv.Visible = true;
            return false;
        }
        else
        {
            lblMsg.Text = "";
            msgdiv.Visible = false;
            return true;
        }
    }


    void Report_Selection_Process()
    {
        string strSQL = "";
        string dfrom = txtfromdate.Text;
        string dto = txttodate.Text;
        string vehicleno = ddlvehicleno.SelectedValue.ToString();
        string whereclause = "";
        string date_clause = "";

        title = "Running Chart for " + dfrom + " To " + dto;


        xmlfilename = "";
        reportname = "Running_Chart.rdlc";
        datasetname = "RPT_RUNNING_CHART";

        OracleDataReader Rdr;
        OracleCommand Com;
        OracleDataAdapter AD;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            whereclause = " T.VEHICLENO = '" + vehicleno + "' AND T.APPROVAL_STATUS = 'APPROVED'";
            date_clause = " AND TRUNC(T.EVENT_DATE) BETWEEN TO_DATE('" + dfrom + "','dd/mm/yyyy')  AND  TO_DATE('" + dto + "','dd/mm/yyyy')";

            string fldlist = "T.VEHICLENO, TO_CHAR(T.EVENT_DATE,'DD/MM/YYYY') AS EVENT_DATE, T.START_TIME, T.END_TIME, T.START_LOCATION, T.END_LOCATION, ROUND(T.MILEAGE,2) AS MILEAGE, T.DRIVING_DURATION, T.ORDER_NO, T.APPROVEDBY, T.PURPOSE, T.COMMENTS, M.DRIVER_NAME";

            strSQL = "SELECT " + fldlist + " FROM RUN_CONSOLIDATED_TRIPINFO T INNER JOIN RUN_MILEAGEINFO M ON T.VEHICLENO = M.VEHICLENO AND T.EVENT_DATE = M.EVENT_DATE WHERE " + whereclause + date_clause + " ORDER BY EVENT_DATE, ORDER_NO";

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
        ReportTable.Columns.Add("EVENT_DATE");
        ReportTable.Columns.Add("START_TIME");
        ReportTable.Columns.Add("END_TIME");
        ReportTable.Columns.Add("START_LOCATION");
        ReportTable.Columns.Add("END_LOCATION");
        ReportTable.Columns.Add("MILEAGE");
        ReportTable.Columns.Add("DRIVING_DURATION");
        ReportTable.Columns.Add("ORDER_NO", typeof(Int32));
        ReportTable.Columns.Add("APPROVEDBY");
        ReportTable.Columns.Add("DRIVER_NAME");
    }

    private void ShowReport()
    {
        Session["DataSource"] = ReportTable;
        Session["DSRepoPara"] = ReportParaTable;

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

    void Fill_Report_Para()
    {
        CommonFn CF = new CommonFn();
        ReportParaTable = CF.Create_Report_Para_Table();

        DS.Tables.Add(ReportParaTable);

        string vehicleno = ddlvehicleno.SelectedValue.ToString();

        DataRow dr = ReportParaTable.NewRow();
        dr["TITLE"] = title;
        dr["VEHICLENO"] = vehicleno;
        dr["OFFICE"] = CF.Get_VehicleCC(vehicleno); //"SLT";
        dr["FROM_DATE"] = txtfromdate.Text;
        dr["TO_DATE"] = txttodate.Text;

        ReportParaTable.Rows.Add(dr);
        ReportParaTable.AcceptChanges();

    }
}