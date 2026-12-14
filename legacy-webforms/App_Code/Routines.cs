using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Data.OracleClient;

/// <summary>
/// Summary description for Routines
/// </summary>
public class Routines
{
    public OracleConnection myConnection = new OracleConnection();

	public Routines()
	{
		//
		// TODO: Add constructor logic here
		//
	}

    public bool OpenConnection()
    {
        if (myConnection.State == ConnectionState.Closed)
        {
            ConnectionStringSettings connectionString =
                ConfigurationManager.ConnectionStrings["ConnOracle"];
            if (connectionString == null)
                throw new ConfigurationErrorsException(
                    "The Oracle connection string 'ConnOracle' is not configured.");

            myConnection.ConnectionString = connectionString.ConnectionString;
            myConnection.Open();
        }
        return true;
    }

    public void CloseConnection()
    {
        if (myConnection.State != ConnectionState.Closed)
        {
            //myConnection.ConnectionString = ConfigurationManager.ConnectionStrings["ConnOracle"].ConnectionString;

            try
            {
                myConnection.Close();
                myConnection.Dispose();
            }
            catch (Exception s)
            {
                //lblError.Text = s.ToString();
            }
        }
    }
   
}
