using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class ManualFuelPumps : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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

        if (!Page.IsPostBack)
        {
            div_detview.Visible = false;
            div_girdview.Visible = false;

            GridView1.SelectedIndex = 0;
            GridView1.DataBind();
            DetailsView1.DataBind();

            if (GridView1.Rows.Count > 0)
            {
                div_detview.Visible = true;
                div_girdview.Visible = true;
            }
            else
            {
                div_detview.Visible = false;
                div_girdview.Visible = false;
            }
        }
        else
        {
            div_detview.Visible = true;
            div_girdview.Visible = true;
        }

        msgdiv.Visible = false;
    }

    protected void DetailsView1_DataBound(object sender, EventArgs e)
    {
        if (DetailsView1.CurrentMode == DetailsViewMode.Insert)
        {
            TextBox txt = (TextBox)DetailsView1.FindControl("txtvehicleno");
            if (txt != null)
                txt.Text = ddlsearchby.SelectedValue.ToString();

            txt = (TextBox)DetailsView1.FindControl("txtpumpedon");
            if (txt != null)
                txt.Text = DateTime.Today.ToShortDateString();
        }

        if (DetailsView1.CurrentMode == DetailsViewMode.ReadOnly && DetailsView1.Rows.Count > 0)
        {
            if (DetailsView1.Rows[7].Cells[1].Text == "FUELCARD")
            {
                Button btn = (Button)DetailsView1.FindControl("btnedit");
                if (btn != null)
                    btn.Visible = false;
            }
        }
    }

    protected void ddlsearchby_SelectedIndexChanged(object sender, EventArgs e)
    {
        div_detview.Visible = true;
        //div_girdview.Visible = true;

        GridView1.DataBind();

        if (GridView1.Rows.Count == 0)
        {
            DetailsView1.ChangeMode(DetailsViewMode.Insert);
            DetailsView1_ModeChanged(sender, e);
        }
    }

    protected void DetViewDS_Inserting(object sender, SqlDataSourceCommandEventArgs e)
    {
        CommonFn CF = new CommonFn();

        TextBox txt = (TextBox)DetailsView1.FindControl("txtpumpedon");
        DateTime dt = Convert.ToDateTime(txt.Text);

        txt = (TextBox)DetailsView1.FindControl("txtvehicleno");

        if (dt > DateTime.Today) //modified on 15/02/2019
        {
            e.Cancel = true;
            lblMsg.Text = "Fuel Pumped Date cannot be a future date.";
            msgdiv.Visible = true;
        }

        if (CF.isMonthly_Summary_Approved(txt.Text, dt.Month, dt.Year))
        {
            e.Cancel = true;
            lblMsg.Text = "Monthly Summary for the Selected Month has been already apporved. Cannot allow new Fuel Pumps for this date.";
            msgdiv.Visible = true;
        }

        CurrentUser CU = new CurrentUser();

        e.Command.Parameters["UPDATEDBY"].Value = CU.UserID;
        e.Command.Parameters["UPDATEDON"].Value = DateTime.Now;
        e.Command.Parameters["INFO_SOURCE"].Value = "MANUAL";
        e.Command.Parameters["RECID"].Value = CF.GetNextVal("RUN_FUELPUMP_SEQ");
    }


    protected void DetailsView1_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
    {
        GridView1.SelectedIndex = 0;
        GridView1.DataBind();
    }


    protected void DetailsView1_ModeChanged(object sender, EventArgs e)
    {
        if (DetailsView1.CurrentMode == DetailsViewMode.Insert || DetailsView1.CurrentMode == DetailsViewMode.Edit)
        {
            ddlsearchby.Enabled = false;
            ddlsearchby.CssClass = "form-control";
            GridView1.Enabled = false;
        }
        else
        {
            ddlsearchby.Enabled = true;
            GridView1.Enabled = true;
        }
    }


    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if(e.Row.RowType==DataControlRowType.DataRow)   
        {   
            //If info source is manual only dispaly fuel slip print 
            if(e.Row.Cells[5].Text == "FUELCARD")   
            {
                HyperLink lnk = (HyperLink)e.Row.FindControl("HyperLink1");
                if (lnk != null)
                    lnk.Visible = false;

                //HyperLink lnk = (HyperLink)e.Row.FindControl("HyperLink1");
                //if (lnk != null)
                //    lnk.ImageUrl = "~/images/right.png";
            }   
        }   
    }


    protected void DetViewDS_Updating(object sender, SqlDataSourceCommandEventArgs e)
    {
        CurrentUser CU = new CurrentUser();

        e.Command.Parameters["UPDATEDBY"].Value = CU.UserID;
        e.Command.Parameters["UPDATEDON"].Value = DateTime.Now;
    }
}