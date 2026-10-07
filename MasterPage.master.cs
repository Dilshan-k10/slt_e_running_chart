using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public partial class MasterPage : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string groupid;

        try
        {
            if (Session["Photo"] != null)
            {
                Bitmap bitmap = (Bitmap)Session["Photo"];

                MemoryStream ms = new MemoryStream();
                bitmap.Save(ms, ImageFormat.Jpeg);
                var base64Data = Convert.ToBase64String(ms.ToArray());
                imgCtrl.Src = "data:image/gif;base64," + base64Data;
            }
        }
        catch { }

        if (Session["UserID"] != null)
        {
            if (Session["UserName"] != null)
                lbluser.Text = Session["UserName"].ToString() + "-" + Session["UserID"].ToString();

            groupid = Session["GroupID"].ToString();

            bool ingroup = new string[] { "0", "1", "3", "GM" }.Any(s => groupid.Contains(s));

            if (ingroup)
                reports_menu.Visible = true;
            else
                reports_menu.Visible = false;
        }
        else
            Response.Redirect("~/Default.aspx");
        //Response.StatusCode = 401;
    }
}
