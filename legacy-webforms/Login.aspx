<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Login.aspx.cs" Inherits="_Login" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Sign in - e-Running Chart</title>
    <link rel="stylesheet" href="scripts/css/bootstrap.min.css" />
    <link rel="stylesheet" href="CSS/General.css" />
</head>
<body>
    <form id="form1" runat="server" class="container" style="max-width: 420px; margin-top: 60px;">
        <h2>e-Running Chart</h2>
        <p>Sign in with your application account.</p>
        <div class="form-group">
            <label for="<%= txtUsername.ClientID %>">Username</label>
            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" autocomplete="username" />
        </div>
        <div class="form-group">
            <label for="<%= txtPassword.ClientID %>">Password</label>
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" autocomplete="current-password" />
        </div>
        <asp:Button ID="btnLogin" runat="server" Text="Sign in" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
        <p>
            <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false" />
        </p>
    </form>
</body>
</html>
