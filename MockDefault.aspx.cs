using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MockDefault : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        //Response.Redirect("http://172.25.36.252/RunningChart/default.aspx");

        if (!Page.IsPostBack)
        {
            string user = Request.ServerVariables["LOGON_USER"];

            if (user.Length == 0) // They haven't provided credentials yet
            {
                Response.StatusCode = 401;
                Response.StatusDescription = "Unauthorized";
                Response.End();
            }
            else // They have
            {

                string strSN = "";
                string[] split = HttpContext.Current.User.Identity.Name.Split(new Char[] { '\\' });
                strSN = split[1].ToString();
                Session["UserName"] = "";
                Session["UserID"] = strSN; //"006716"; //"INTRANET\\" + ;

                try
                {
                    ActiveDirectory.ADUser _AdUser = new ActiveDirectory.ADUser();
                    //UserExists = ActiveDirectory.ADManager.IsUserValid(strSN, strPWD);
                    _AdUser = ActiveDirectory.ADManager.Instance.LoadUser(strSN);

                    Session["UserName"] = _AdUser.FirstName + " " + _AdUser.LastName;
                    //Session["UserName"] = _AdUser.DisplayName;
                }
                catch (Exception exc)
                {
                    Session["UserName"] = strSN;
                }

                CurrentUser CU = new CurrentUser(true);

                Session["GroupID"] = CU.GroupID;

                //if (! CU.isUserValid)
                //    Response.Redirect("InvalidUser.html");

            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        Session["UserID"] = TextBox1.Text;

        CurrentUser CU = new CurrentUser(true);
        Session["GroupID"] = CU.GroupID;

        //Session["GroupID"] = "";
    }
}