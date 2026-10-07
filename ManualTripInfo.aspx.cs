using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class ManualTripInfo : System.Web.UI.Page
{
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

        if (!Page.IsPostBack)
        {
            div_detview.Visible = false;
            div_girdview.Visible = false;

            GridView1.DataBind();
            GridView1.SelectedIndex = 0;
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

            msgdiv.Visible = false;

            if (Request.QueryString.Count > 0)
            {
                string vehicleno = Request.QueryString["VEHICLENO"].ToString();
                string eventdate = Request.QueryString["EVENTDATE"].ToString();

                hdeventdate.Value = eventdate;

                ddlsearchby.SelectedIndex = -1;

                ListItem selectedListItem = ddlsearchby.Items.FindByValue(vehicleno);

                if (selectedListItem != null)
                {
                    selectedListItem.Selected = true;
                    ddlsearchby_SelectedIndexChanged(sender, e);
                }
            }
        }
        else
        {
            div_detview.Visible = true;
            div_girdview.Visible = true;
        }

    }


    protected void DetailsView1_DataBound(object sender, EventArgs e)
    {
        if (DetailsView1.CurrentMode == DetailsViewMode.Insert)
        {
            TextBox txt = (TextBox)DetailsView1.FindControl("txtvehicleno");
            if (txt != null)
                txt.Text = ddlsearchby.SelectedValue.ToString();

            txt = (TextBox)DetailsView1.FindControl("txteventdate");
            if (txt != null && hdeventdate.Value != string.Empty && !Page.IsPostBack)
                txt.Text = hdeventdate.Value;

            if (vehicletype.Value.Contains("HIRED"))
            {
                RequiredFieldValidator rq = (RequiredFieldValidator)DetailsView1.FindControl("requireddrivername");
                if (rq != null)
                    rq.Enabled = false;

                txt = (TextBox)DetailsView1.FindControl("txtdriversvcno");
                if (txt != null)
                    txt.ReadOnly = true;

                Button btn = (Button)DetailsView1.FindControl("btndriverchk");
                if (btn != null)
                {
                    btn.Enabled = false;
                    btn.CssClass = "btn btn-sm btn-default";
                }

            }
        }

        if (DetailsView1.CurrentMode == DetailsViewMode.ReadOnly)
        {
            if (GridView1.SelectedDataKey != null)
            {
                CommonFn CF = new CommonFn();
                
                string vehicleno = GridView1.SelectedDataKey["VEHICLENO"].ToString();
                DateTime eventdate = Convert.ToDateTime(GridView1.SelectedDataKey["EVENT_DATE"].ToString());
                
                string[] TripInfo = CF.Get_ManualTripInfo(vehicleno, eventdate);

                Label lbl = (Label)DetailsView1.FindControl("lblstartlocation");
                lbl.Text = TripInfo[0];

                lbl = (Label)DetailsView1.FindControl("lbltripinfo");
                lbl.Text = TripInfo[1];

                lbl = (Label)DetailsView1.FindControl("lblpurpose");
                lbl.Text = TripInfo[2];

                //remove the delete button if monthly summary already approved
                if (CF.isMonthly_Summary_Approved(vehicleno, eventdate.Month, eventdate.Year))
                {
                    Button btn = (Button)DetailsView1.FindControl("btndelete");
                    if (btn != null)
                        btn.Visible = false;
                }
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
            DetailsView1_DataBound(sender, e);
        }

        string ddltext = ddlsearchby.SelectedItem.Text;

        if (ddltext != string.Empty)
            vehicletype.Value= ddltext.Substring(ddltext.LastIndexOf("-")+2,5).Trim();            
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


    protected void btndriverchk_Click(object sender, EventArgs e)
    {
        EmpDet Emp = new EmpDet();

        TextBox txtdriver = (TextBox)DetailsView1.FindControl("txtdriversvcno");
        TextBox txtdrivername = (TextBox)DetailsView1.FindControl("txtdrivername");

        string driversvcno = txtdriver.Text.ToUpper();
        string drivername = "";

        txtdriver.Text = driversvcno;
        drivername = Emp.FindDriver(driversvcno);
        txtdrivername.Text = drivername;

        if (drivername == string.Empty)
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(driversvcno, @"^TF\d{4}"))
            {
                txtdrivername.ReadOnly = false;
                txtdrivername.Enabled = true;
                txtdriver.CssClass = "form-control";
                txtdriver.Enabled = false;
            }
            else
            {
                Emp.FindEmp(driversvcno);
                txtdrivername.Text = Emp.Employee_Name.Trim();
                if (Emp.Employee_Name != string.Empty)
                {
                    txtdriver.Enabled = false;
                    txtdriver.CssClass = "form-control";
                }
            }
        }
        //if (txt.Text.Length == 6)
        //{
        //    Emp.FindEmp(txt.Text);

        //    txt = (TextBox)DetailsView1.FindControl("txtdrivername");

        //    txt.Text = Emp.Employee_Name.Trim();
        //}
    }


    protected void DetViewDS_Inserting(object sender, SqlDataSourceCommandEventArgs e)
    {
        //CurrentUser CU = new CurrentUser();

        //e.Command.Parameters["APPROVEDBY"].Value = CU.UserID;
        //e.Command.Parameters["APPROVEDON"].Value = DateTime.Now;

    }


    protected void DetailsView1_ItemInserted(object sender, DetailsViewInsertedEventArgs e)
    {
        if (e.Exception == null)
        {
             //update the tripinfo table
            string vehicleno = ((TextBox)DetailsView1.FindControl("txtvehicleno")).Text;
            string eventdate = ((TextBox)DetailsView1.FindControl("txteventdate")).Text;
            string startlocation = ((TextBox)DetailsView1.FindControl("txtstartlocation")).Text;
            string tripinfo = ((TextBox)DetailsView1.FindControl("txttripinfo")).Text;
            string mileage = ((TextBox)DetailsView1.FindControl("txtmileage")).Text;
            string comments = ((TextBox)DetailsView1.FindControl("txtremarks")).Text;
            string purpose = ((DropDownList)DetailsView1.FindControl("ddlpurpose")).SelectedValue.ToString();


            CommonFn CF = new CommonFn();
            CF.Update_ManualTripInfo(vehicleno, Convert.ToDateTime(eventdate), double.Parse(mileage), startlocation, tripinfo, loginuser.Value, comments, purpose);
            GridView1.DataBind();

        }
        else
        {
            //if (e.Exception.Message.Contains("unique constraint"))
            //    lblMsg.Text = "Trip Info for this date already exists";
            //else
            //    lblMsg.Text = e.Exception.Message;

            //msgdiv.Visible = true;
            //msgdiv.Attributes["class"] = "alert alert-danger";

            e.ExceptionHandled = true;
            e.KeepInInsertMode = true;
            return;
        }
    }


    protected void DetailsView1_ItemInserting(object sender, DetailsViewInsertEventArgs e)
    {
        string status = "";
        string vehicleno = ((TextBox)DetailsView1.FindControl("txtvehicleno")).Text;
        string eventdate = ((TextBox)DetailsView1.FindControl("txteventdate")).Text;
        string tripinfo = ((TextBox)DetailsView1.FindControl("txttripinfo")).Text;

        //check whether event date is a future date
        CommonFn CF = new CommonFn();

        int x = DateTime.Compare(DateTime.Today.Date, Convert.ToDateTime(eventdate));

        if (x < 0 || x == 0)
        {
            lblMsg.Text = "Today or Future dates are not allowed";
            msgdiv.Visible = true;
            msgdiv.Attributes["class"] = "alert alert-danger";

            e.Cancel = true;
            return;
        }

        //check for malicious inputs in tripinfo textbox
        //string msg = CF.Detect_Malicious_Inputs(tripinfo);
        //if (msg != "")
        //{
        //    lblMsg.Text = msg;
        //    e.Cancel = true;
        //    return;
        //}

        //check whether mileage is 0 in the existing record and no trip info. if yes delete that and enable the new insert

        if (CF.Check_ManualTripInfo_Eligibility(vehicleno, Convert.ToDateTime(eventdate), out status))
        {
            if (status == "zeromileage" || status == "notrips")
                CF.Delete_ZeroMileageInfo(vehicleno, Convert.ToDateTime(eventdate));

            e.Values["APPROVEDBY"] = loginuser.Value;
            e.Values["APPROVEDON"] = DateTime.Now;
        }
        else
        {
            lblMsg.Text = status;
            msgdiv.Visible = true;
            msgdiv.Attributes["class"] = "alert alert-danger";

            e.Cancel = true;
        }
    }


    protected void DetailsView1_ItemDeleted(object sender, DetailsViewDeletedEventArgs e)
    {
        CommonFn CF = new CommonFn();
        CF.Delete_ManualTripInfo(e.Keys["VEHICLENO"].ToString(), Convert.ToDateTime(e.Keys["EVENT_DATE"].ToString()));
        GridView1.DataBind();
    }
}