<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SummaryNotApproved.aspx.cs" Inherits="Reports_SummaryNotApproved" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="row">
            <%--<div class="col-md-12">--%>
                <div class="alert alert-info" id="msgdiv" runat="server">
                    <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>
                </div>
            <%--</div>--%>
        </div>
        <div class="row well well-sm">
            <div class="row">
                <div class="form-group col-md-2">
                    <h5><asp:Label ID="Label22" runat="server" ForeColor="Black" Text="SELECT YEAR & MONTH"></asp:Label></h5>
                </div>
                <div class="form-group col-md-2">
                    <asp:DropDownList ID="ddlyear" class="form-control" runat="server" AppendDataBoundItems="True" ValidationGroup="search">
                    </asp:DropDownList>
                </div>
                <div class="form-group col-md-2">
                    <asp:DropDownList ID="ddlmonth" class="form-control" runat="server" AppendDataBoundItems="True" ValidationGroup="search">
                        <asp:ListItem Value="1">JANUARY</asp:ListItem>
                        <asp:ListItem Value="2">FEBRUARY</asp:ListItem>
                        <asp:ListItem Value="3">MARCH</asp:ListItem>
                        <asp:ListItem Value="4">APRIL</asp:ListItem>
                        <asp:ListItem Value="5">MAY</asp:ListItem>
                        <asp:ListItem Value="6">JUNE</asp:ListItem>
                        <asp:ListItem Value="7">JULY</asp:ListItem>
                        <asp:ListItem Value="8">AUGUST</asp:ListItem>
                        <asp:ListItem Value="9">SEPTEMBER</asp:ListItem>
                        <asp:ListItem Value="10">OCTOBER</asp:ListItem>
                        <asp:ListItem Value="11">NOVEMBER</asp:ListItem>
                        <asp:ListItem Value="12">DECEMBER</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <div class="row">
                <div class="form-group col-md-2">
                    <h5>
                        <asp:Label ID="Label1" runat="server" ForeColor="Black" Text="REGION"></asp:Label></h5>
                </div>
                <div class="form-group col-md-4">
                    <asp:DropDownList ID="ddlregion" class="form-control TwoCols" runat="server" DataSourceID="RegionsDS" DataTextField="REGION_TEXT" DataValueField="REGION">
                    </asp:DropDownList>
                </div>
                <div class="form-group col-md-2">
                    <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-large" runat="server" CausesValidation="True" ValidationGroup="search" OnClick="btnSearch_Click">
                        <span class="glyphicon glyphicon-list-alt"></span> View
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="loginuser" runat="server" />

    <asp:SqlDataSource ID="RegionsDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT REGION, RPAD(REGION, 10, '-') || REGION_HEAD_NAME AS REGION_TEXT FROM RUN_REGIONS ORDER BY REGION">
    </asp:SqlDataSource>
</asp:Content>

