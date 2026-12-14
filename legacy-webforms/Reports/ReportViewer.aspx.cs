using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;

public partial class Reports_ReportViewer : System.Web.UI.Page
{
    ReportsDS ds = new ReportsDS(); 


    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string reportname = Request.QueryString["ReportName"].ToString();
            string title = "";
            string viewtype = "";
            string datasetname = "";
            DataTable dt;
            DataTable dtpara;

            if (Request.QueryString["Title"] != null)
                title = Request.QueryString["Title"].ToString();

            if (Request.QueryString["ViewType"] != null)
                viewtype = Request.QueryString["ViewType"].ToString();

            if (Request.QueryString["DataSetName"] != null)
                datasetname = Request.QueryString["DataSetName"].ToString();


            ReportViewer1.ProcessingMode = ProcessingMode.Local;

            ReportViewer1.LocalReport.ReportPath = Server.MapPath("~/ReportFormats/" + reportname);

            if (Session["DataSource"] != null)
                dt = (DataTable)Session["DataSource"];
            else
                dt = (DataTable)Cache["DataSource"];


            if (Session["DSRepoPara"] != null)
                dtpara = (DataTable)Session["DSRepoPara"];
            else
                dtpara = null;

            //Add Report Parameters
            ReportParameter rpara = new ReportParameter("title", title);
            ReportViewer1.LocalReport.SetParameters(rpara);


            //Add ReportDataSource - this will add the table with actual data (dt) to the datasetname in the ReportsDS.xsd
            ReportDataSource rds = new ReportDataSource(datasetname, dt);

            ReportViewer1.LocalReport.DataSources.Clear();
                
            ReportViewer1.LocalReport.DataSources.Add(rds);

            //add report parameter table if available
            if (dtpara != null)
            {
                ReportDataSource rdspara = new ReportDataSource("RPT_PARA", dtpara);
                ReportViewer1.LocalReport.DataSources.Add(rdspara);
            }

            ReportViewer1.LocalReport.Refresh();
        }
    }
}