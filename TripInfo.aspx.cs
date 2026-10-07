using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OracleClient;
using System.Collections;
using System.Data;

public partial class TripInfo : System.Web.UI.Page
{
    DataTable tblcomments;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack && Request.QueryString != null)
        {
            txtvehicleno.Text = Request.QueryString["vehicleno"].ToString();
            txteventdate.Text = Request.QueryString["eventdate"].ToString();
            apprvstatus.Value = Request.QueryString["apprvstatus"].ToString();

            notripsdiv.Visible = false;

            double mileage = 0;
            try
            {
                double.TryParse(Request.QueryString["mileage"].ToString(), out mileage);
            }
            catch
            {

            }

            //Update_Geo_Locations UPDGEO = new Update_Geo_Locations();
            //UPDGEO.Update_Location_Address("RUN_RUNNING_TRIPINFO", "START_LOCATION", "START_LOCATION_LATITUDE", "START_LOCATION_LONGITUDE", txtvehicleno.Text, Convert.ToDateTime(txteventdate.Text));
            //UPDGEO.Update_Location_Address("RUN_RUNNING_TRIPINFO", "END_LOCATION", "END_LOCATION_LATITUDE", "END_LOCATION_LONGITUDE", txtvehicleno.Text, Convert.ToDateTime(txteventdate.Text));

            CommonFn CF = new CommonFn();
            Session["comments_table"] = CF.Get_Comments(txtvehicleno.Text, Convert.ToDateTime(txteventdate.Text));

            vehicletype.Value= CF.Get_VehicleType(txtvehicleno.Text);

            if (vehicletype.Value == "HIRED")
            {
                txtdriver.Enabled = false;
                txtdriver.CssClass = "form-control";
                btndriverchk.Enabled = false;
                btndriverchk.CssClass = "btn btn-default";
            }
            else
            {
                string[] driverinfo = CF.Get_DriverInfo(txtvehicleno.Text, Convert.ToDateTime(txteventdate.Text));
                txtdriver.Text = driverinfo[0];
                txtdrivername.Text = driverinfo[1];
            }

            //check whether monthly summary approved for the vehicle for the selected date(month n year)
            DateTime eventdate = Convert.ToDateTime(txteventdate.Text);

            GridView1.DataBind();

            if (GridView1.Rows.Count <= 0)
            {
                DisableLinkButton(btnapprove);
                if (mileage > 1.0)
                {
                    DisableLinkButton(btndisapprove);
                    notripsdiv.Visible = true;
                }
            }
            else if (CF.isMonthly_Summary_Approved(txtvehicleno.Text, eventdate.Month, eventdate.Year))
            {
                DisableLinkButton(btnapprove);
                DisableLinkButton(btndisapprove);
            }

        }        
    }

    void DisableLinkButton(LinkButton linkButton)
    {
        linkButton.Attributes.Remove("href");
        linkButton.Attributes.CssStyle[HtmlTextWriterStyle.BackgroundColor] = "lightgrey";
        linkButton.Attributes.CssStyle[HtmlTextWriterStyle.BorderColor] = "lightgrey";
        linkButton.Attributes.CssStyle[HtmlTextWriterStyle.Cursor] = "default";
        if (linkButton.Enabled != false)
        {
            linkButton.Enabled = false;
        }

        if (linkButton.OnClientClick != null)
        {
            linkButton.OnClientClick = null;
        }
    }

    protected void btndisapporve_click(object sender, EventArgs e)
    {
        //check whether grid rows are all set to NO
        if (Check_GirdRows_Status())
        {

            CurrentUser CU = new CurrentUser();
            string userid = CU.UserID;
            string vehicleno = txtvehicleno.Text;
            DateTime eventdate = DateTime.Parse(txteventdate.Text);
            string remarks = "DISAPPROVE ALL";

            Update_Daily_Approval_Status(vehicleno, eventdate, remarks, userid);

            lblMsg.Text = "Records saved successfully";
            msgdiv.Attributes["class"] = "alert alert-success";
            btndisapprove.CssClass = "btn btn-success btn-large";
        }
        else
        {
            lblMsg.Text = "Please check approval status to NO for all trips";
            msgdiv.Attributes["class"] = "alert alert-warning";
            btndisapprove.CssClass = "btn btn-warning btn-large";
        }
    }

    bool Check_GirdRows_Status()
    {
        //bool isOk = true;
        CheckBox chb; 

        foreach (GridViewRow gvr in GridView1.Rows)
        {
            if (gvr.HasControls() == true)
            {
                chb = (CheckBox)gvr.FindControl("chkok");
                if (chb.Checked)
                {
                    return false;
                }
            }
        }

        return true;
    }

    void Update_Daily_Approval_Status(string vehicleno, DateTime eventdate, string remarks, string userid)
    {
        OracleCommand Com;
        string strSQL;

        if (txtdrivername.Text == "")
            txtdriver.Text = "";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            strSQL = "UPDATE RUN_MILEAGEINFO SET APPROVEDON = :APPROVEDON, APPROVEDBY = :APPROVEDBY, APPROVAL_STATUS = :STATUS, DRIVER_SVCNO = :DRIVER_SVCNO, DRIVER_NAME = :DRIVER_NAME, REMARKS = :REMARKS WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE";
            Com = new OracleCommand(strSQL, Con.myConnection);
            Com.CommandType = CommandType.Text;

            Com.Parameters.Add(new OracleParameter("APPROVEDON", OracleType.DateTime)).Value = DateTime.Now;
            Com.Parameters.Add(new OracleParameter("APPROVEDBY", OracleType.VarChar)).Value = userid;
            Com.Parameters.Add(new OracleParameter("STATUS", OracleType.VarChar)).Value = "APPROVED";
            Com.Parameters.Add(new OracleParameter("DRIVER_SVCNO", OracleType.VarChar)).Value = txtdriver.Text.ToUpper();
            Com.Parameters.Add(new OracleParameter("DRIVER_NAME", OracleType.VarChar)).Value = txtdrivername.Text;
            Com.Parameters.Add(new OracleParameter("REMARKS", OracleType.VarChar)).Value = remarks;
            Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
            Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;

            Com.ExecuteNonQuery();

            Con.CloseConnection();
        }

    }

    protected void btnapprove_Click(object sender, EventArgs e)
    {
        CheckBox chb;
        string orderno;
        string vehicleno = txtvehicleno.Text;
        DateTime eventdate = DateTime.Parse(txteventdate.Text);
        string strSQL;
        OracleCommand Com;
        string ApprStatus = "APPROVED";
        string curstatus = "";
        string purpose = "";
        string comments = "";
        int apprcount = 0;
        int ntapprcount = 0;
        int totsaved = 0;

        CurrentUser CU = new CurrentUser();
        string userid = CU.UserID;

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            DataTable temp_table = (DataTable)Session["comments_table"];

            foreach (GridViewRow gvr in GridView1.Rows)
            {
                if (gvr.HasControls() == true)
                {
                    chb = (CheckBox)gvr.FindControl("chkok");
                    orderno = GridView1.DataKeys[gvr.RowIndex][0].ToString();
                    curstatus = GridView1.DataKeys[gvr.RowIndex][1].ToString();
                    purpose = ((DropDownList)gvr.FindControl("ddlpurpose")).SelectedValue.ToString();
                    comments = "";

                    if (chb.Checked)
                    {
                        ApprStatus = "APPROVED";
                        apprcount++;
                    }
                    else
                    {
                        ApprStatus = "";
                        ntapprcount++;
                    }

                    //get comments
                    if (temp_table != null)
                    {
                        DataRow[] DR = temp_table.Select("ORDERNO = '" + orderno + "'");

                        if (DR.Length > 0)
                        {
                            comments = DR[0]["COMMENTS"].ToString();
                        }
                    }

                    //update only if curstatus has been changed
                    //if (curstatus != ApprStatus)
                    //{
                        strSQL = "UPDATE RUN_CONSOLIDATED_TRIPINFO SET APPROVEDON = :APPROVEDON, APPROVEDBY = :APPROVEDBY, APPROVAL_STATUS = :STATUS, PURPOSE = :PURPOSE, COMMENTS = :COMMENTS WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE AND ORDER_NO = :ORDER_NO";
                        Com = new OracleCommand(strSQL, Con.myConnection);
                        Com.CommandType = CommandType.Text;

                        Com.Parameters.Add(new OracleParameter("APPROVEDON", OracleType.DateTime)).Value = DateTime.Now;
                        Com.Parameters.Add(new OracleParameter("APPROVEDBY", OracleType.VarChar)).Value = userid;
                        Com.Parameters.Add(new OracleParameter("STATUS", OracleType.VarChar)).Value = ApprStatus;
                        Com.Parameters.Add(new OracleParameter("PURPOSE", OracleType.VarChar)).Value = purpose;
                        Com.Parameters.Add(new OracleParameter("COMMENTS", OracleType.VarChar)).Value = comments;

                        Com.Parameters.Add(new OracleParameter("VEHICLENO", OracleType.VarChar)).Value = vehicleno;
                        Com.Parameters.Add(new OracleParameter("EVENT_DATE", OracleType.DateTime)).Value = eventdate;
                        Com.Parameters.Add(new OracleParameter("ORDER_NO", OracleType.Int16)).Value = int.Parse(orderno);

                        Com.ExecuteNonQuery();
                        totsaved++;
                    //}
                }
            }

            Con.CloseConnection();

            if (apprcount > 0)
            {
                Update_Daily_Approval_Status(vehicleno, eventdate, "", userid);
            }
        }

        if (totsaved > 0)
        {
            lblMsg.Text = "Records saved successfully";
            msgdiv.Attributes["class"] = "alert alert-success";
            btnapprove.CssClass = "btn btn-success btn-large";
            txtdrivername.ReadOnly = true;
        }
        else
        {
            lblMsg.Text = "Nothing is changed";
            msgdiv.Attributes["class"] = "alert alert-warning";
            btnapprove.CssClass = "btn btn-warning btn-large";
        }


        //GridView1.DataBind();
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        string status = "";
        string address = "";
        int apprvcount = 0;

        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            status = GridView1.DataKeys[e.Row.RowIndex][1].ToString(); //approval status

            CheckBox chk = (CheckBox)e.Row.FindControl("chkok"); //control id which is in gridview     
            if (chk != null)
                if (status == "APPROVED") //check status values
                {
                    chk.Checked = true;
                    apprvcount++;
                }
                else
                    chk.Checked = false;

            //address = DataBinder.Eval(e.Row.DataItem, "START_LOCATION").ToString();
            //if (address.Trim() == "")
            //{
            //    GeoCoding Geo = new GeoCoding();
            //    string lat = DataBinder.Eval(e.Row.DataItem, "START_LOCATION_LATITUDE").ToString();
            //    string lon = DataBinder.Eval(e.Row.DataItem, "START_LOCATION_LONGITUDE").ToString();

            //    address = Geo.ReverseGeoLoc_GoogleMaps(lat, lon);

            //    e.Row.Cells[5].Text = address;
            //}

            if (apprvcount > 0 || apprvstatus.Value == "APPROVED")
                DisableLinkButton(btndisapprove);

        } 

    }

    protected void btnok_Click(object sender, EventArgs e)
    {
        string orderno = hdnorderno.Value;
        string comments = txtcomment.Text;

        DataTable temp_table = (DataTable)Session["comments_table"];
        DataRow[] DR = temp_table.Select("ORDERNO = '" + orderno + "'");

        if (DR.Length > 0)
            DR[0]["COMMENTS"] = comments;
        else
        {
            DataRow tempdr = temp_table.NewRow();
            tempdr["ORDERNO"] = orderno;
            tempdr["COMMENTS"] = comments;

            temp_table.Rows.Add(tempdr);
        }

        Session["comments_table"] = temp_table;

        commentsbox.Hide();
    }

    protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
    {
        GridViewRow gvr = GridView1.SelectedRow;
        hdnorderno.Value = GridView1.DataKeys[gvr.RowIndex][0].ToString();

        DataTable temp_table = (DataTable)Session["comments_table"];
        DataRow[] DR = temp_table.Select("ORDERNO = '" + hdnorderno.Value + "'");

        if (DR.Length > 0)
            txtcomment.Text = DR[0]["COMMENTS"].ToString();
        else
            txtcomment.Text = "";

        commentsbox.Show();
    }

    protected void ddlpurpose_SelectedIndexChanged(object sender, EventArgs e)
    {
        //if (((DropDownList)sender).SelectedValue.ToString() == "OTHERS")
        //    GridView1_SelectedIndexChanged(sender, e);
        //GridViewRow gvr = GridView1.Rows[0];
        //CheckBox chk = (CheckBox)gvr.FindControl("chkok");
        //chk.Checked = true;
    }

    protected void btndriverchk_Click(object sender, EventArgs e)
    {
        EmpDet Emp = new EmpDet();

        string driversvcno = txtdriver.Text.ToUpper();

        if (driversvcno.Length == 5)
        {
            driversvcno = "0" + driversvcno;
        }

        txtdriver.Text = driversvcno;
        txtdrivername.Text = Emp.FindDriver(driversvcno);

        if (txtdrivername.Text != string.Empty)
        {
            txtdriver.Enabled = false;
            txtdriver.ReadOnly = true;
            txtdriver.CssClass = "form-control";
        }
        else
        {
            if (System.Text.RegularExpressions.Regex.IsMatch(driversvcno, @"^TF\d{4}"))
            {
                txtdrivername.ReadOnly = false;
                txtdrivername.Enabled = true;
                txtdriver.CssClass = "form-control";
                txtdriver.Enabled = false;
                txtdriver.ReadOnly = true;
            }
            else
            {
                Emp.FindEmp(driversvcno);
                txtdrivername.Text = Emp.Employee_Name.Trim();
                if (Emp.Employee_Name != string.Empty)
                {
                    txtdriver.Enabled = false;
                    txtdriver.ReadOnly = true;
                    txtdriver.CssClass = "form-control";
                }
            }
        }
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string address = "";
        ImageButton bt = (ImageButton)e.CommandSource;
        if (bt.ID == "btnaddress")
        {
            int index = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = GridView1.Rows[index];

            address = row.Cells[5].Text;
            if (address.Trim() == "")
            {
                GeoCoding Geo = new GeoCoding();
                //string lat = DataBinder.Eval(row.DataItem, "START_LOCATION_LATITUDE").ToString();
                //string lon = DataBinder.Eval(row.DataItem, "START_LOCATION_LONGITUDE").ToString();

                address = Geo.ReverseGeoLoc_GoogleMaps("6.96285", "79.88402");

                row.Cells[5].Text = address;
            }
        }
    }

    protected void btnmanualtrip_click(object sender, EventArgs e)
    {
        Response.Redirect("ManualTripInfo.aspx?VEHICLENO=" + txtvehicleno.Text + "&EVENTDATE=" + txteventdate.Text);
    }
}