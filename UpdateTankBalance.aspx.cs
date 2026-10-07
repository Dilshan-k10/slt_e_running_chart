using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class UpdateTankBalance : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["UserID"] != null)
            loginuser.Value = Session["UserID"].ToString();

        if (!Page.IsPostBack)
            div_detview.Visible = false;
        else
            div_detview.Visible = true;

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
    }


    protected void ddlsearchby_SelectedIndexChanged(object sender, EventArgs e)
    {
        div_detview.Visible = true;
        DetViewDS.DataBind();
        DetailsView1.DataBind();

        if (DetailsView1.Rows.Count == 0)
        {
            DetailsView1.ChangeMode(DetailsViewMode.Insert);
            //DetailsView1_ModeChanged(sender, e);
        }
        else
        {
            DetailsView1.ChangeMode(DetailsViewMode.ReadOnly);
            //DetailsView1_ModeChanged(sender, e);
        }

    }

    protected void DetailsView1_ModeChanged(object sender, EventArgs e)
    {
    }

    protected void DetailsView1_DataBound(object sender, EventArgs e)
    {
        string vehicleno = ddlsearchby.SelectedValue.ToString();
        Label lbl;
        CommonFn CF = new CommonFn();

        if (DetailsView1.CurrentMode == DetailsViewMode.Insert)
        {
            TextBox txt = (TextBox)DetailsView1.FindControl("txtvehicleno");
            if (txt != null)
                txt.Text = ddlsearchby.SelectedValue.ToString();

            txt = (TextBox)DetailsView1.FindControl("txtasatdate");
            if (txt != null)
                txt.Text = DateTime.Today.ToShortDateString();
        }

        if (DetailsView1.CurrentMode == DetailsViewMode.ReadOnly)
        {
            lbl = (Label)DetailsView1.FindControl("lblkmpl");
            if (lbl != null)
            {
                double rate = CF.Get_Fuel_Consumption_Rate(vehicleno);
                if (rate > 0)
                    lbl.Text = rate.ToString();
            }

            if (CF.isAnyMonthly_Summary_Approved(vehicleno) && DetailsView1.Rows.Count > 0)
            {
                DetailsView1.Rows[DetailsView1.Rows.Count - 1].Visible = false;                
            }            
        }

        if (DetailsView1.CurrentMode == DetailsViewMode.Edit)
        {
            TextBox txt = (TextBox)DetailsView1.FindControl("txtkmpl");
            if (txt != null)
            {
                double rate = CF.Get_Fuel_Consumption_Rate(vehicleno);
                if (rate > 0)
                    txt.Text = rate.ToString();
            }
        }
    }


    protected void DetViewDS_Inserting(object sender, SqlDataSourceCommandEventArgs e)
    {
        CurrentUser CU = new CurrentUser();
        e.Command.Parameters["UPDATEDBY"].Value = CU.UserID;
        e.Command.Parameters["UPDATEDON"].Value = DateTime.Now;
    }


    protected void DetailsView1_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
    {
        TextBox txt = (TextBox)DetailsView1.FindControl("txtkmpl");
        string vehicleno = ddlsearchby.SelectedValue.ToString();

        double result;

        if (txt != null && double.TryParse(txt.Text, out result))
        {
            CommonFn CF = new CommonFn();
            CF.Update_Fuel_Consumption_Rate(vehicleno, result);
        }

    }


    protected void DetViewDS_Updating(object sender, SqlDataSourceCommandEventArgs e)
    {
        CurrentUser CU = new CurrentUser();
        e.Command.Parameters["UPDATEDBY"].Value = CU.UserID;
        e.Command.Parameters["UPDATEDON"].Value = DateTime.Now;
    }


    protected void DetailsView1_ItemUpdated(object sender, DetailsViewUpdatedEventArgs e)
    {
        TextBox txt = (TextBox)DetailsView1.FindControl("txtkmpl");
        string vehicleno = ddlsearchby.SelectedValue.ToString();

        double result;

        if (txt != null && double.TryParse(txt.Text, out result))
        {
            CommonFn CF = new CommonFn();
            CF.Update_Fuel_Consumption_Rate(vehicleno, result);
        }
    }
}