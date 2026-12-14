using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;
using System.Web.Security;
using System.Web.UI;

public partial class _Login : Page
{
    protected void btnLogin_Click(object sender, EventArgs e)
    {
        string username = txtUsername.Text.Trim();
        string password = txtPassword.Text;

        if (String.IsNullOrWhiteSpace(username))
        {
            lblMessage.Text = "Enter your username.";
            return;
        }

        if (String.IsNullOrEmpty(password))
        {
            lblMessage.Text = "Enter your password.";
            return;
        }

        string apiBaseUrl = ConfigurationManager.AppSettings["AuthApiBaseUrl"];
        if (String.IsNullOrWhiteSpace(apiBaseUrl))
        {
            lblMessage.Text = "The login service is not configured.";
            return;
        }

        var serializer = new JavaScriptSerializer();
        string requestBody = serializer.Serialize(new { username = username, password = password });
        byte[] requestBytes = Encoding.UTF8.GetBytes(requestBody);
        var request = (HttpWebRequest)WebRequest.Create(
            apiBaseUrl.TrimEnd('/') + "/api/v1/auth/login");
        request.Method = "POST";
        request.ContentType = "application/json";
        request.Accept = "application/json";
        request.Timeout = 10000;
        request.ReadWriteTimeout = 10000;
        request.ContentLength = requestBytes.Length;

        try
        {
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(requestBytes, 0, requestBytes.Length);
            }

            using (var response = (HttpWebResponse)request.GetResponse())
            using (var responseStream = response.GetResponseStream())
            using (var reader = new StreamReader(responseStream))
            {
                string responseBody = reader.ReadToEnd();
                IDictionary<string, object> result =
                    serializer.DeserializeObject(responseBody) as IDictionary<string, object>;

                object successValue;
                object userValue;
                if (result == null
                    || !result.TryGetValue("success", out successValue)
                    || !(successValue is bool)
                    || !(bool)successValue
                    || !result.TryGetValue("user", out userValue))
                {
                    lblMessage.Text = "The login service returned an invalid response.";
                    return;
                }

                var user = userValue as IDictionary<string, object>;
                object roleValue;
                object usernameValue;
                if (user == null
                    || !user.TryGetValue("role", out roleValue)
                    || !user.TryGetValue("username", out usernameValue))
                {
                    lblMessage.Text = "The login service returned incomplete user details.";
                    return;
                }

                string role = roleValue as string;
                string authenticatedUsername = usernameValue as string;
                if (role != "SUPER_ADMIN" && role != "ADMIN")
                {
                    lblMessage.Text = "This account's role is not enabled for the website yet.";
                    return;
                }

                if (String.IsNullOrWhiteSpace(authenticatedUsername))
                {
                    lblMessage.Text = "The login service returned an invalid username.";
                    return;
                }

                Session.Clear();
                Session["UserID"] = authenticatedUsername;
                Session["UserName"] = authenticatedUsername;
                Session["Role"] = role;
                Session["GroupID"] = "0";
                FormsAuthentication.SetAuthCookie(authenticatedUsername, false);

                Response.Redirect("~/Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }
        catch (WebException exception)
        {
            var errorResponse = exception.Response as HttpWebResponse;
            if (errorResponse == null)
            {
                lblMessage.Text = "Cannot reach the login service. Make sure the backend API is running.";
                return;
            }

            using (errorResponse)
            {
                if (errorResponse.StatusCode == HttpStatusCode.Unauthorized)
                    lblMessage.Text = "Invalid username or password.";
                else if (errorResponse.StatusCode == HttpStatusCode.Forbidden)
                    lblMessage.Text = "This account is not permitted to sign in.";
                else
                    lblMessage.Text = "The login service returned HTTP "
                        + (int)errorResponse.StatusCode + ".";
            }
        }
    }
}
