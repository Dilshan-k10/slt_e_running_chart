<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="MonthlySummary.aspx.cs" Inherits="MonthlySummary" %>
<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .form-control.input-mini {
            height: 30px;
            padding: 4px;
        }

        .alert {
            height: 35px;
            padding-top: 5px;
            text-align: left;
            font-size: 10pt;    
         }

    </style>

<%--    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js" ></script>--%>

    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="CSS/bootstrap-toggle.min.css" rel="stylesheet" />
    <script src="scripts/bootstrap-toggle.min.js"></script>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div class="row">
            <%--<div class="col-md-12">--%>
                <div class="alert alert-info" id="msgdiv" runat="server">
                    <asp:Label ID="lblMsg" runat="server" Text="Click on each summary row to toggle between APPROVAL status and finally Press APPROVE & SAVE CHANGES button"></asp:Label>
                </div>
            <%--</div>--%>
        </div>
        <div class="row well well-sm">
            <div class="form-group col-md-3">
                <h5><asp:Label ID="Label22" runat="server" ForeColor="Black" Text="SELECT YEAR & MONTH"></asp:Label></h5>
            </div>
            <div class="form-group col-md-2">
                <asp:DropDownList ID="ddlyear" class="form-control" runat="server" AppendDataBoundItems="True" ValidationGroup="search" >
                </asp:DropDownList>
            </div>
            <div class="form-group col-md-2">
                <asp:DropDownList ID="ddlmonth" class="form-control" runat="server" AppendDataBoundItems="True" ValidationGroup="search" >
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
            <div class="form-group col-md-2">
                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-large" runat="server" CausesValidation="True" ValidationGroup="search" OnClick="btnSearch_Click">
                        <span class="glyphicon glyphicon-search"></span> Search
                </asp:LinkButton>
            </div>
            <div>
<%--                <asp:LinkButton ID="btnHistory" CssClass="btn btn-default btn-large" runat="server" CausesValidation="false" PostBackUrl="~/SummaryHistory.aspx">
                        <span class="glyphicon glyphicon-time"></span> View Last Approved Summary Months
                </asp:LinkButton>--%>
                <asp:HyperLink ID="HyperLink2" CssClass="btn btn-default btn-large" runat="server" NavigateUrl="~/SummaryHistory.aspx" Target="_blank">View Last Approved Summary Months</asp:HyperLink>
            </div>
        </div>
    </div>


    <div class="container">
        <div class="row">
            <asp:DetailsView ID="DetailsView1" CssClass="table table-bordered table-condensed table-responsive" runat="server" Width="100%" OnDataBound="DetailsView1_DataBound">
            </asp:DetailsView>
        </div>
    </div>

    <asp:HiddenField ID="loginuser" runat="server" />

    <div class="container">
        <div class="row well well-sm" id="approvebtndiv" runat="server">
            <asp:LinkButton ID="btnapprove" CssClass="btn btn-primary btn-md" runat="server" OnClick="btnapprove_Click" OnClientClick="">
                        <span class="glyphicon glyphicon-ok"></span> APPROVE & SAVE CHANGES
            </asp:LinkButton>
         </div>
    </div>

    <div class="container">
        <div class="row">
            <%--<div class="col-md-12">--%>
            <%--<div class="alert alert-info" id="Div1" runat="server">--%>
                <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Resources/Monthly Summary Approval Help.pdf" Target="_blank" Font-Size="Medium" CssClass="btn btn-default">Click Here For Help</asp:HyperLink>
            <%--</div>--%>
            <%--</div>--%>
        </div>
    </div>

    <br />

    <div class="container">
        <div class="row">
            <asp:GridView ID="GridView1" runat="server" CssClass="table table-bordered table-hover table-condensed table-responsive" Width="100%" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                <Columns>
                    <asp:TemplateField HeaderText="APPROVED">
                        <ItemTemplate>
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                <ContentTemplate>
                                    <asp:CheckBox ID="chkok" runat="server" />
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:ButtonField ButtonType="Button" CommandName="Select" Text="Select" ControlStyle-CssClass="btn btn-primary btn-sm">
                        <ControlStyle CssClass="btn btn-primary btn-sm"></ControlStyle>
                    </asp:ButtonField>
                    <asp:TemplateField HeaderText="ACTUAL KM RUN">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("ACTUAL_KMRUN") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <ItemTemplate>
                            <asp:TextBox ID="txtactual" runat="server" Text='<%# Bind("ACTUAL_KMRUN") %>' class="form-control input-mini" Width="100" MaxLength="8"></asp:TextBox>
                            <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="RangeValidator" MaximumValue="99999.99" MinimumValue="0" Font-Bold="True" ForeColor="#CC3300" ControlToValidate="txtactual" Type="Double" Display="Dynamic" Text="Invalid Value"></asp:RangeValidator>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" Font-Bold="False" VerticalAlign="Middle" Font-Size="Small" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E6EEFF" />
            </asp:GridView>
        </div>
    </div>

    <script>
        $(function () {
            $("input[type=checkbox]").addClass("toggle");
            //$(".switch").bootstrapSwitch();
            $(".toggle").bootstrapToggle({
                on: 'YES',
                off: 'NO',
                onstyle: 'success', offstyle: 'default', size: 'small'
            });
        });
    </script>

</asp:Content>

