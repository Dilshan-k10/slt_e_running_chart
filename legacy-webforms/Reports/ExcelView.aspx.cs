using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.OracleClient;

public partial class ExcelView : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

        if (Request.QueryString.Count > 0)
        {
            ExtractData();

            Response.ContentType = "application/vnd.ms-excel";
            //Response.AddHeader("Content-Disposition", "attachment;filename=Registered Employees.xls");
        }

    }

    private void ExtractData()
    {
        string title = "";
        string filename = "";

        if (Session["DataSource"] != null)
        {
            DataTable dt = (DataTable)Session["DataSource"];

            if (Request.QueryString["Title"] != null)
                title = Request.QueryString["Title"].ToString();

            if (Request.QueryString["Title"] != null)
                filename = Request.QueryString["FileName"].ToString();

            GridView1.GridLines = GridLines.Both;
            GridView1.DataSource = dt;
            GridView1.DataBind();
            GridView1.Caption = title;
            Response.AddHeader("Content-Disposition", "attachment;filename=" + filename);
        }
    }

}
