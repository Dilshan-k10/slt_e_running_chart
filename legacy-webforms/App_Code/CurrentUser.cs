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
/// Summary description for CurrentUser
/// </summary>
public class CurrentUser
{
    public string UserID = "";
    public string GroupID = "";
    public string FullName = "";
    public string Region = "";
    public bool isUserValid = false;

	public CurrentUser()
	{
		//
		// TODO: Add constructor logic here
		//
        if (System.Web.HttpContext.Current.Session["UserID"] != null)
        {
            UserID = System.Web.HttpContext.Current.Session["UserID"].ToString();
            FullName = System.Web.HttpContext.Current.Session["UserName"].ToString();
        }        
	}

    public CurrentUser(bool WithGroup)
    {
        if (System.Web.HttpContext.Current.Session["UserID"] != null)
        {
            UserID = System.Web.HttpContext.Current.Session["UserID"].ToString();
            FullName = System.Web.HttpContext.Current.Session["UserName"].ToString();

            if (System.Web.HttpContext.Current.Session["GroupID"] != null)
            {
                GroupID = System.Web.HttpContext.Current.Session["GroupID"].ToString();
                isUserValid = true;
            }
            else
            {
                GetGroupID(UserID.ToUpper());
            }
        }
    }

    void GetGroupID(string ServiceNo)
    {
        string strSQL = "SELECT GROUPID FROM RUN_USERS WHERE UPPER(USERID) = '" + ServiceNo + "' AND ACTIVE_STATUS = 'ACTIVE'";

        Routines Con = new Routines();
        if (Con.OpenConnection())
        {
            OracleCommand Com = new OracleCommand(strSQL, Con.myConnection);
            OracleDataReader Rdr = Com.ExecuteReader();

            if (Rdr.HasRows)
            {
                Rdr.Read();

                if (!Rdr.IsDBNull(0))
                {
                    GroupID = Rdr["GROUPID"].ToString();
                    isUserValid = true;
                }
            }
            else
            {
                strSQL = "SELECT REGION FROM RUN_REGIONS WHERE UPPER(REGION_HEAD_SVCNO) = '" + ServiceNo + "'";

                Com = new OracleCommand(strSQL, Con.myConnection);
                Rdr = Com.ExecuteReader();

                if (Rdr.HasRows)
                {
                    Rdr.Read();

                    if (!Rdr.IsDBNull(0))
                    {
                        Region = Rdr["REGION"].ToString();
                        GroupID = "GM";
                        isUserValid = true;
                    }
                }
            }

            Con.CloseConnection();
        }
    }
}
