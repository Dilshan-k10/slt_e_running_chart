<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="Approvers.aspx.cs" Inherits="Approvers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="row">
            <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered table-hover table-condensed table-responsive" Width="100%" AutoGenerateColumns="False">
                <Columns>
                    <asp:BoundField DataField="VEHICLENO" HeaderText="VEHICLENO" />
                    <asp:BoundField DataField="RC_APPR1_SVCNO" HeaderText="DAILY APPROVING OFFICER" />
                    <asp:BoundField DataField="RC_APPR2_SVCNO" HeaderText="MONTHLY APPROVING OFFICER" />
                    <asp:BoundField DataField="EXOFFSVCNO" HeaderText="EXECUTIVE OFFICER" />
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" Font-Bold="False" VerticalAlign="Middle" Font-Size="Small" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E6EEFF" />
            </asp:GridView>
        </div>
    </div>
    <div class="container">
        <div class="row" style="font-size: 15px">
            <ul>
                <li>Daily approving officer, Monthly approving officer and Executive officer - all three can do any function in the e-running chart</li>
                <li>Executive officer can remove existing daily trips in case that trip details are wrong or need to overwrite with a manual entry</li>
                <li>Executive officer can remove already approved monthly summaries in case such summaries need to be revised or need to start all over due to long gap between lastly approved summary month and current month</li>
            </ul>
        </div>
    </div>
</asp:Content>

