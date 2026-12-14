using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;

public partial class MonthlySummary : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //if (Session["UserID"] != null)
            //loginuser.Value = Session["UserID"].ToString();

            CurrentUser CU = new CurrentUser();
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
                

            ddlyear.Items.Add(new ListItem(ncuryear.ToString(),ncuryear.ToString()));
            ddlyear.Items.Add(new ListItem((ncuryear-1).ToString(), (ncuryear-1).ToString()));
            
            ddlyear.Items.FindByValue(nselyear.ToString()).Selected = true;
            ddlmonth.Items.FindByValue(nselmonth.ToString()).Selected = true;

            approvebtndiv.Visible = false;
        }
    }


    void Fill_Grid()
    {
        int nyear = Convert.ToInt16(ddlyear.SelectedValue.ToString());
        int nmonth = Convert.ToInt16(ddlmonth.SelectedValue.ToString());

        if (nyear == DateTime.Today.Year && nmonth > DateTime.Today.Month)
        {
            lblMsg.Text = "Future months data not available";
            msgdiv.Attributes["class"] = "alert alert-warning";

            return;
        }

        CommonFn CF = new CommonFn();
        DataTable summarytbl = CF.Create_Monthly_Summary_Table(loginuser.Value, nyear, nmonth);

        Session["SummaryTable"] = null;
        Session["SummaryTable"] = summarytbl;

        DataTable summarytbl_clone = summarytbl.Copy();

        summarytbl_clone.Columns.Remove("TANK_BALANCE_BOM");
        summarytbl_clone.Columns.Remove("TANK_BALANCE_EOM");
        summarytbl_clone.Columns.Remove("NOT_APPROVED_KMRUN");
        summarytbl_clone.Columns.Remove("TOTAL_FUEL_CONSUMED");
        summarytbl_clone.Columns.Remove("KMPL");
        summarytbl_clone.Columns.Remove("SUMMARY_YEAR");
        summarytbl_clone.Columns.Remove("SUMMARY_MONTH");
        summarytbl_clone.Columns.Remove("YEARMON");

        summarytbl_clone.AcceptChanges();

        string[] arr = {"VEHICLENO"};

        GridView1.DataSource = summarytbl_clone;
        GridView1.DataKeyNames = arr;
        GridView1.DataBind();

        if (GridView1.Rows.Count > 0)
            approvebtndiv.Visible = true;
        else
            approvebtndiv.Visible = false;

    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        Fill_Grid();
    }


    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.Header)
        {
            for (int i = 0; i < e.Row.Cells.Count; i++)
            {
                e.Row.Cells[i].Text = e.Row.Cells[i].Text.Replace("_", " ");
            }

            e.Row.Cells[6].Visible = false;
        }


        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Cells[6].Visible = false;

            //If status is false OR already approved dont allow to approve 
            string status = e.Row.Cells[e.Row.Cells.Count - 1].Text;
            if (status == "False" || status == "APPROVED")
            {
                CheckBox chk = (CheckBox)e.Row.FindControl("chkok");
                if (chk != null)
                {
                    chk.Enabled = false;
                    if (status == "APPROVED")
                        chk.Checked = true;
                }

                TextBox txt = (TextBox)e.Row.FindControl("txtactual");
                if (txt != null)
                {
                    txt.Enabled = false;
                    txt.CssClass = "form-control input-mini Disabled_White";
                }
            }
        }   
    }


    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable temp = (DataTable)Session["SummaryTable"];
        DataTable dt;

        string vehicleno = GridView1.SelectedDataKey["VEHICLENO"].ToString();

        DataRow[] dr = temp.Select("VEHICLENO = '" + vehicleno + "'");
        if (dr.Length > 0)
        {
            dt = dr.CopyToDataTable();
            DetailsView1.DataSource = dt;
            DetailsView1.DataBind();
        }
    }


    protected void btnapprove_Click(object sender, EventArgs e)
    {
        DataTable temp = (DataTable)Session["SummaryTable"];
        CheckBox chb;
        TextBox txt;
        string vehicleno = "";
        int rec = 0;

        foreach (GridViewRow gvr in GridView1.Rows)
        {
            if (gvr.HasControls() == true)
            {
                chb = (CheckBox)gvr.FindControl("chkok");
                txt = (TextBox)gvr.FindControl("txtactual");

                if (chb.Checked)
                {
                    vehicleno = GridView1.DataKeys[gvr.RowIndex][0].ToString();
                    DataRow[] dr = temp.Select("VEHICLENO = '" + vehicleno + "'");
                    if (dr.Length > 0)
                    {
                        if (dr[0]["ALREADY_DONE"].ToString() != "YES")
                        {
                            dr[0]["STATUS"] = "APPROVED";
                            dr[0]["APPROVEDBY"] = loginuser.Value;
                            dr[0]["APPROVEDON"] = DateTime.Now;

                            if (txt != null && txt.Text != string.Empty)
                            {
                                double actual = 0;
                                if (double.TryParse(txt.Text, out actual))
                                    dr[0]["ACTUAL_KMRUN"] = actual;
                            }

                            temp.AcceptChanges();
                            rec++;
                        }
                    }
                }
            }
        }

        if (rec > 0)
        {
            CommonFn CF = new CommonFn();
            int nyear = Convert.ToInt16(ddlyear.SelectedValue.ToString());
            int nmonth = Convert.ToInt16(ddlmonth.SelectedValue.ToString());

            CF.Update_Monthly_Summary_Table(temp, nmonth, nyear);

            lblMsg.Text = "Records saved successfully";
            msgdiv.Attributes["class"] = "alert alert-success";
            btnapprove.CssClass = "btn btn-success btn-large";
        }
        else
        {
            lblMsg.Text = "Nothing is changed";
            msgdiv.Attributes["class"] = "alert alert-warning";
            btnapprove.CssClass = "btn btn-warning btn-large";
        }
    }


    protected void DetailsView1_DataBound(object sender, EventArgs e)
    {
        foreach (DetailsViewRow dvr in DetailsView1.Rows)
        {
            dvr.Cells[0].Text = dvr.Cells[0].Text.Replace("_", " ");
        }
    }

}