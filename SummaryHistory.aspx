<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="SummaryHistory.aspx.cs" Inherits="SummaryHistory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="row">
            <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered table-hover table-condensed table-responsive" Width="50%">
                <HeaderStyle BackColor="#CCCCCC" Font-Bold="False" VerticalAlign="Middle" Font-Size="Small" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E6EEFF" />
            </asp:GridView>
        </div>
    </div>
</asp:Content>

