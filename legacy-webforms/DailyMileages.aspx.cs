using System;
using System.Collections.Generic;
//using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class DailyMileages : System.Web.UI.Page
{
    const string Original_GridDS_SQL = "SELECT VEHICLENO, EVENT_DATE, EVENT_DATE || ' | ' || TO_CHAR(EVENT_DATE, 'DAY') AS EVENT_DATE_NAME, TO_CHAR(EVENT_DATE,'DD/MM/YYYY') AS EVENT_DATE_CHAR, DRIVING_DURATION, ROUND(MILEAGE,2) AS MILEAGE, APPROVAL_STATUS FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) AND (MILEAGE > 0) AND (EXTRACT(YEAR FROM EVENT_DATE) >= 2020) ORDER BY EVENT_DATE DESC";
    protected void Page_Load(object sender, EventArgs e)
    {
        lblMsg.Text = "";

        if (Session["UserID"] != null)
            loginuser.Value = Session["UserID"].ToString();

        if (!Page.IsPostBack)
        {
            string groupid = "";
            if (Session["GroupID"] != null)
                groupid = Session["GroupID"].ToString();

            CommonFn CF = new CommonFn();

            DataTable dt = CF.Get_Eligible_VehicleList(loginuser.Value, groupid);

            ddlsearchby.DataSource = dt;
            ddlsearchby.DataTextField = "VEHICLEDESC";
            ddlsearchby.DataValueField = "VEHICLENO";
            ddlsearchby.DataBind();
        }

        //Response.AppendHeader("Refresh", "60"); //seconds
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        //GridDS.DataBind();
        //GridView1.SelectedIndex = 0;
        //GridView1.DataBind();

        //lblballoonmsg.Text = "Click on TRIP INFO to view and approve individual trips for the day";
        if (ddlsearchby.SelectedValue != null)
        {
            CommonFn CF = new CommonFn();

            string vehicleno = ddlsearchby.SelectedValue.ToString();
            string owner = "SLT";

            lblcc.Text = "Cost Centre: " + CF.Get_VehicleCC(vehicleno);

            string[] VehData = CF.Get_VehicleData(vehicleno);
            lblcc.Text = lblcc.Text + "<br />"  + " Category: " + VehData[1];

            if (VehData[0] != null && VehData[0].ToString() == "HIRED")
                owner = VehData[2];

            lblcc.Text = lblcc.Text + "<br />" + " Owner: " + owner;

            if (VehData[3] != null)
                lblcc.Text = lblcc.Text + "<br />" + " Date of Allocation: " + VehData[3].ToString();

            GridDataBind();

            hdexofficer.Value = CF.Get_Vehicle_ExOfficer(vehicleno);

            if (hdexofficer.Value == loginuser.Value)
                GridView1.Columns[0].Visible = true; //remove trip data button column
            else
                GridView1.Columns[0].Visible = false;
        }

    }

    protected void GridDataBind()
    {
        if (txtyearmonth.Text != "")
        {
            try
            {
                int nyear = int.Parse(txtyearmonth.Text.Substring(0, 4));
                int nmonth = int.Parse(txtyearmonth.Text.Substring(5, 2));

                //GridDS.FilterExpression = "TRUNC(EVENT_DATE, 'YYYY') = " + nyear + " AND TRUNC(EVENT_DATE, 'MM') = " + nmonth;
                GridDS.SelectCommand = "SELECT VEHICLENO, EVENT_DATE, EVENT_DATE || ' | ' || TO_CHAR(EVENT_DATE, 'DAY') AS EVENT_DATE_NAME, TO_CHAR(EVENT_DATE,'DD/MM/YYYY') AS EVENT_DATE_CHAR, DRIVING_DURATION, ROUND(MILEAGE,2) AS MILEAGE, APPROVAL_STATUS FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) AND (MILEAGE > 0) AND (EXTRACT(YEAR FROM EVENT_DATE) = :NYEAR AND EXTRACT(MONTH FROM EVENT_DATE) = :NMONTH) ORDER BY EVENT_DATE DESC";
                GridDS.SelectParameters.Clear();
                GridDS.SelectParameters.Add("VEHICLENO", ddlsearchby.SelectedValue.ToString());
                GridDS.SelectParameters.Add("NYEAR", DbType.Int16, nyear.ToString());
                GridDS.SelectParameters.Add("NMONTH", DbType.Int16, nmonth.ToString());
                GridDS.DataBind();
                //GridView1.DataBind();
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Invalid Year/Month selected";
            }
        }
        else
        {
            GridDS.SelectCommand = Original_GridDS_SQL;
            GridDS.SelectParameters.Clear();
            GridDS.SelectParameters.Add("VEHICLENO", ddlsearchby.SelectedValue.ToString());
            GridDS.DataBind();
            GridView1.SelectedIndex = 0;
            GridView1.DataBind();
        }
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (GridView1.SelectedDataKey != null)
        //{
        //    DateTime eventdate = Convert.ToDateTime(GridView1.SelectedDataKey[0].ToString());

        //    CommonFn CF = new CommonFn();
        //    CF.Delete_Mileage_TripInfo(ddlsearchby.SelectedValue.ToString(), eventdate, loginuser.Value, txtreason.Text);
        //    lblMsg.Text = "Trip Details for " + eventdate.ToShortDateString() + " deleted successfully";
        //    GridDataBind();
        //}
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (hdexofficer.Value == loginuser.Value)
        //{
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (e.Row.Cells[4].Text == "" || e.Row.Cells[4].Text == "&nbsp;")
                {
                    Button btn = (Button)e.Row.Cells[0].FindControl("btnremove");
                    if (btn != null)
                        btn.Visible = true;
                }
            }
        //}
    }

    protected void btndummy_Click(object sender, EventArgs e)
    {
        if (hdeventdate.Value != "")
        {
            string streventdate = hdeventdate.Value;

            streventdate = streventdate.Substring(0, 9);

            DateTime eventdate = DateTime.ParseExact(streventdate, "dd-MMM-yy", System.Globalization.CultureInfo.CurrentUICulture.DateTimeFormat);

            CommonFn CF = new CommonFn();
            CF.Delete_Mileage_TripInfo(ddlsearchby.SelectedValue.ToString(), eventdate, loginuser.Value, hdreason.Value);
            lblMsg.Text = "Trip Details for " + eventdate.ToShortDateString() + " deleted successfully";
            GridDataBind();
            txtreason.Text = "";
            hdreason.Value = "";
            hdeventdate.Value = "";
        }
    }
}