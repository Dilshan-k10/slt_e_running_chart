using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.OracleClient;

public partial class SummaryHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!Page.IsPostBack)
        {
            //if (Session["UserID"] != null)
            //loginuser.Value = Session["UserID"].ToString();

            CurrentUser CU = new CurrentUser();
            CommonFn CF = new CommonFn();
            DataTable summarytbl = CF.Get_Summary_History(CU.UserID);

            GridView1.DataSource = summarytbl;
            GridView1.DataBind();
        }
    }
}