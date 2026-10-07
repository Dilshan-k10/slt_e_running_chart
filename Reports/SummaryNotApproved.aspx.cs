using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OracleClient;
using System.Data;
using System.IO;
using System.Text;

public partial class Reports_SummaryNotApproved : System.Web.UI.Page
{
    protected DataTable ReportTable;
    protected string filename = "";
    protected string title = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //if (Session["UserID"] != null)
            //loginuser.Value = Session["UserID"].ToString();

            CurrentUser CU = new CurrentUser(true);
            loginuser.Value = CU.UserID;

            int ncuryear = DateTime.Today.Year;
            int ncurmonth = DateTime.Today.Month;
            int nselyear = ncuryear;
            int nselmonth = ncurmonth;

            if (ncurmonth == 1)
            {
                nselmonth = 12;
                nselyear = ncuryear - 1;
            }
            else
            {
                nselmonth = ncurmonth - 1;
            }


            ddlyear.Items.Add(new ListItem(ncuryear.ToString(), ncuryear.ToString()));
            ddlyear.Items.Add(new ListItem((ncuryear - 1).ToString(), (ncuryear - 1).ToString()));

            ddlyear.Items.FindByValue(nselyear.ToString()).Selected = true;
            ddlmonth.Items.FindByValue(nselmonth.ToString()).Selected = true;

            int i;
            //for (i = nselmonth; i<12; i++)
            //    ddlmonth.Items[i].Enabled = false;

            if (CU.Region != string.Empty)
            {
                ddlregion.SelectedIndex = -1;
                ddlregion.DataBind();
                ddlregion.Items.FindByValue(CU.Region).Selected = true;
                ddlregion.Enabled = false;
                ddlregion.CssClass = "form-control";
            }
        }
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        int nyear = Convert.ToInt16(ddlyear.SelectedValue.ToString());
        int nmonth = Convert.ToInt16(ddlmonth.SelectedValue.ToString());
        string region = ddlregion.SelectedValue.ToString();

        title = "Monthly Summary Not Approved List for - " + region + " - " + nyear.ToString() + "/" + nmonth.ToString().PadLeft(2, '0');
        filename = "MONSUM_NT_APRVD_" + region + "_" + nyear.ToString() + nmonth.ToString().PadLeft(2, '0') + ".xls";

        ReportsFn RP = new ReportsFn();
        ReportTable = RP.Get_NotApproved_For_Region(nyear, nmonth, region);

        ShowReport();
    }


    private void ShowReport()
    {
        Session["DataSource"] = ReportTable;

        StringBuilder st = new StringBuilder();
        st.Append("<script language='javascript'>");
        st.Append("var w = window.open('ExcelView.aspx?Title=" + title + "&FileName=" + filename + "'");
        st.Append(",'_blank','Report View','width=800,height=600,top=0,left=0,scrollbars=1,menubar=1,titlebar=1,resizable=yes,zoominherit=1');");//opens the pop up
        st.Append("w.resizeTo(screen.width,screen.height);");
        st.Append("w.moveTo(0,0);");
        st.Append("w.focus();");//sets the focus on to the pop up
        st.Append("</script>");
        Page.ClientScript.RegisterStartupScript(this.GetType(), "PopUpwindowOpen", st.ToString());
    }
}