<%@ Application Language="C#" %>
<%@ Import Namespace="System.Net.Mail" %>

<script runat="server">


    void Application_Error(object sender, EventArgs e)
    {
        // Get the error details
        HttpException lastErrorWrapper = Server.GetLastError() as HttpException;

        //if (lastErrorWrapper.WebEventCode == System.Web.Management.WebEventCodes.RuntimeErrorPostTooLarge)
        //{
        //    //handle the error
        //    Response.Write("You're trying to upload a file that is too big. Keep it less than 1MB"); //for example
        //}
        
        Exception lastError = lastErrorWrapper;
        if (lastErrorWrapper.InnerException != null)
            lastError = lastErrorWrapper.InnerException;

        string lastErrorTypeName = lastError.GetType().ToString();
        string lastErrorMessage = lastError.Message;
        string lastErrorStackTrace = lastError.StackTrace;

        string ToAddress = "monica@slt.com.lk";
        string FromAddress = System.Configuration.ConfigurationManager.AppSettings["System_Mail_Address"].ToString();
        string Subject = "An Error Has Occurred!";

        CurrentUser CU = new CurrentUser();

        // Create the MailMessage object
        MailMessage mm = new MailMessage(FromAddress, ToAddress);
        mm.Subject = Subject;
        mm.IsBodyHtml = true;
        mm.Priority = MailPriority.High;
        mm.Body = string.Format(@"
        <html>
        <body>
          <h1>An Error Has Occurred!</h1>
          <table cellpadding=""5"" cellspacing=""0"" border=""1"">
          <tr>
          <tdtext-align: right;font-weight: bold"">URL:</td>
          <td>{0}</td>
          </tr>
          <tr>
          <tdtext-align: right;font-weight: bold"">User:</td>
          <td>{1}</td>
          </tr>
          <tr>
          <tdtext-align: right;font-weight: bold"">Exception Type:</td>
          <td>{2}</td>
          </tr>
          <tr>
          <tdtext-align: right;font-weight: bold"">Message:</td>
          <td>{3}</td>
          </tr>
          <tr>
          <tdtext-align: right;font-weight: bold"">Stack Trace:</td>
          <td>{4}</td>
          </tr> 
          </table>
        </body>
        </html>",
            Request.RawUrl,
            CU.UserID.ToUpper(),
            lastErrorTypeName,
            lastErrorMessage,
            lastErrorStackTrace.Replace(Environment.NewLine, "<br />"));

        // Attach the Yellow Screen of Death for this error   
        string YSODmarkup = lastErrorWrapper.GetHtmlErrorMessage();
        if (!string.IsNullOrEmpty(YSODmarkup))
        {
            Attachment YSOD = Attachment.CreateAttachmentFromString(YSODmarkup, "YSOD.htm");
            mm.Attachments.Add(YSOD);
        }

        //Send the email -- uncomment following in production
        SmtpClient smtp = new SmtpClient();
        smtp.Host = System.Configuration.ConfigurationManager.AppSettings["mailServer"].ToString();
        smtp.Timeout = 5000;
        try
        {
            smtp.Send(mm);
        }
        catch (SmtpException emailException)
        {
            System.Diagnostics.Trace.TraceError(
                "Failed to send the ASP.NET error notification: {0}",
                emailException);
        }
        finally
        {
            mm.Dispose();
            smtp.Dispose();
        }
    }
     
</script>
