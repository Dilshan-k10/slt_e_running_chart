using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Approvers : System.Web.UI.Page
{
    string userid = "";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            if (Session["UserID"] != null)
                userid = Session["UserID"].ToString();
            else
            {
                CurrentUser CU = new CurrentUser();
                userid = CU.UserID;
            }

            CommonFn CF = new CommonFn();
            DataTable summarytbl = CF.Get_Vehicle_Approvers(userid);

            GridView1.DataSource = summarytbl;
            GridView1.DataBind();
        }
    }
}