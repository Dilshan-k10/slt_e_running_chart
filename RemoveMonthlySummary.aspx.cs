using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class RemoveMonthlySummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //lblMsg.Text = "";

        if (Session["UserID"] != null)
            loginuser.Value = Session["UserID"].ToString();

        if (!Page.IsPostBack)
        {
            string groupid = "";
            if (Session["GroupID"] != null)
                groupid = Session["GroupID"].ToString();

            CommonFn CF = new CommonFn();

            DataTable dt = CF.Get_ExOfficer_VehicleList(loginuser.Value, groupid);

            ddlsearchby.DataSource = dt;
            ddlsearchby.DataTextField = "VEHICLEDESC";
            ddlsearchby.DataValueField = "VEHICLENO";
            ddlsearchby.DataBind();
        }

        btnremoveall.Visible = false;

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GridView1.DataBind();

        if (GridView1.Rows.Count > 0)
            btnremoveall.Visible = true;
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowIndex == 0)
            {
                Button btn = (Button)e.Row.Cells[0].FindControl("btnremove");
                if (btn != null)
                    btn.Visible = true;
            }
        }
    }

    protected void btndummy_Click(object sender, EventArgs e)
    {
        string yearmon = "";
        string vehicleno = ddlsearchby.SelectedValue.ToString();
        CommonFn CF = new CommonFn();

        if (hdyearmon.Value == "ALL")
        {
            int lastcol= GridView1.Columns.Count - 1;

            for (int count = 0; count < GridView1.Rows.Count; count++)
            {
                yearmon = GridView1.Rows[count].Cells[lastcol].Text;
                CF.Delete_Monthly_Summary(vehicleno, yearmon, loginuser.Value, hdreason.Value);
            }

            lblMsg.Text = "All Monthly Summaries deleted successfully";

            btnremoveall.Visible = false;
        }
        else if (hdyearmon.Value != "")
        {
            yearmon = hdyearmon.Value;
            CF.Delete_Monthly_Summary(vehicleno, yearmon, loginuser.Value, hdreason.Value);
            lblMsg.Text = "Monthly Summary for " + yearmon + " deleted successfully";
        }

        GridView1.DataBind();
        txtreason.Text = "";
        hdreason.Value = "";
        hdyearmon.Value = "";

    }
}