<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="RemoveMonthlySummary.aspx.cs" Inherits="RemoveMonthlySummary" enableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">

    <style>
        .alert {
            height: 30px;
            padding-top: 5px;
            text-align: left;
            font-size: 10pt;    
         }

        .no-close .ui-dialog-titlebar-close {
            display: none;
        }

        .ui-dialog-titlebar-close {
            visibility: hidden;
        }
    </style>
    
    <script src="scripts/jquery-ui.min.js"></script>
    <link href="CSS/jquery-ui.css" rel="stylesheet" />

<%--    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/base/jquery-ui.css" rel="stylesheet" type="text/css"/>--%>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="col-md-12">
            <div class="alert alert-danger" id="msgdiv" runat="server">
                <asp:Label ID="lblMsg" runat="server" Text="Summary approvals can be removed sequentially. If all records need to be removed at once, press Remove All button. Once removed, records cannot be recovered."></asp:Label>
            </div>
        </div>

        <div class="row well well-sm">
            <div class="row">
                <div class="form-group col-md-2">
                    <h5>
                        <asp:Label ID="Label22" runat="server" ForeColor="Black" Text="SELECT VEHICLE NO"></asp:Label></h5>
                </div>
                <div class="form-group col-md-3">
                    <asp:DropDownList ID="ddlsearchby" class="form-control" runat="server" AppendDataBoundItems="True" Width="200">
                        <asp:ListItem Selected="True"></asp:ListItem>
                    </asp:DropDownList>

                    <a href="#" id="mytooltip" class="tooltip-large" data-toggle="tooltip" data-placement="bottom" title="Please select a vehicle number"></a>
                </div>
                <div class="col-md-3">
                    <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-large" runat="server" OnClick="btnSearch_Click">
                            <span class="glyphicon glyphicon-search"></span> Search
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

    <asp:SqlDataSource ID="GridDS" runat="server" ConnectionString="<%$ ConnectionStrings:ConnOracle %>" ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>"
        SelectCommand="SELECT VEHICLENO, APPROVED_KMRUN, SUMMARY_YEAR, SUMMARY_MONTH, APPROVEDBY, APPROVEDON, YEARMON FROM RUN_MONTHLY_SUMMARY WHERE (VEHICLENO = :VEHICLENO) ORDER BY YEARMON DESC">
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlsearchby" Name="VEHICLENO" PropertyName="SelectedValue" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:HiddenField ID="loginuser" runat="server" />
    <asp:HiddenField ID="hdyearmon" runat="server" />
    <asp:HiddenField ID="hdreason" runat="server" />

    <div id="dialog" title="Confirm Removal" style="display:none">
        <div id="dialogdiv">Please enter the reason for removing the monthly summary</div>
        <asp:TextBox ID="txtreason" class="form-control" runat="server" Width="350" MaxLength="100"></asp:TextBox>
    </div>

    <asp:Button ID="btndummy" runat="server" Text="Button" style="display:none" OnClick="btndummy_Click"/>

    <div class="container">
        <div class="row">
            <asp:LinkButton ID="btnremoveall" runat="server" style="float:right" CssClass="btn btn-danger btn-md" Text="REMOVE ALL"/>
        </div>
        <div class="row"></div>
        <div class="row">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover table-condensed table-responsive" Width="100%" DataKeyNames="VEHICLENO,SUMMARY_YEAR,SUMMARY_MONTH" DataSourceID="GridDS" OnRowDataBound="GridView1_RowDataBound">
                <Columns>
                    <asp:TemplateField ShowHeader="False" HeaderText="REMOVE SUMMARY" ItemStyle-Width="150">
                        <ItemTemplate>
                            <asp:Button ID="btnremove" runat="server" CausesValidation="false" CommandName="Select" Text="REMOVE" Visible="False" />
                        </ItemTemplate>
                        <ControlStyle CssClass="btn btn-danger btn-xs" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="VEHICLENO" HeaderText="VEHICLE NO" ReadOnly="True" SortExpression="VEHICLENO" />
                    <asp:BoundField DataField="APPROVED_KMRUN" HeaderText="APPROVED KM" SortExpression="APPROVED_KMRUN" />
                    <asp:BoundField DataField="SUMMARY_YEAR" HeaderText="SUMMARY YEAR" ReadOnly="True" SortExpression="SUMMARY_YEAR" />
                    <asp:BoundField DataField="SUMMARY_MONTH" HeaderText="SUMMARY MONTH" ReadOnly="True" SortExpression="SUMMARY_MONTH" />
                    <asp:BoundField DataField="APPROVEDBY" HeaderText="APPROVED BY" SortExpression="APPROVEDBY" />
                    <asp:BoundField DataField="APPROVEDON" DataFormatString="{0:d}" HeaderText="APPROVED ON" SortExpression="APPROVEDON" />
                    <asp:BoundField DataField="YEARMON" HeaderText="YEAR-MONTH" ReadOnly="True" SortExpression="YEARMON" />
                </Columns>
            </asp:GridView>
        </div>
    </div>


    <script>
        $('.btn-danger').tooltip({ title: "Remove monthly summary" });
        $('[data-toggle="tooltip"]').tooltip();

        $('select').change(function () {

            if ($("select option:selected").index() > 0) {
                $('#mytooltip').tooltip('hide');
            }
        });

        $("#ContentPlaceHolder1_btnSearch").click(function () {
            //alert("p");
            if ($("select option:selected").index() <= 0) {
                //alert($("select option:selected").index());
                //$('#ContentPlaceHolder1_ddlsearchby').tooltip({ title: "test title" })
                //$('#mytooltip').tooltip('show');

                $('#mytooltip').tooltip({ delay: { show: 0, hide: 2000 } }).tooltip('show');
                //$('#mytooltip').unbind();
                $('select').first().focus();

                return false;
            }
        });        

        function CallBack(result) {
            $('#dialog').dialog("close");
            //alert($("#ContentPlaceHolder1_txtreason").val());
            if (result)
            {
                $("#ContentPlaceHolder1_hdreason").val($("#ContentPlaceHolder1_txtreason").val());
                javascript: __doPostBack("ctl00$ContentPlaceHolder1$btndummy", $("#ContentPlaceHolder1_txtreason").val());
            }
            //return result;
        }

        $(document).ready(function () {
            $(function () {
                $("[id*=GridView1]").find("[id*=btnremove]").click(function () {
                    event.preventDefault();
                    //Reference the GridView Row.
                    var row = $(this).closest("tr");
                    var rowindex = row[0].rowIndex - 1;
                    var yearmon = row.find("td").eq(7).html();
                    $("#ContentPlaceHolder1_hdyearmon").val(yearmon);
                    //var btnid = "ContentPlaceHolder1_GridView1_btnremove_" + rowindex;
                    //alert(rowindex);
                    //$("#ContentPlaceHolder1_hdrowid").val(rowindex);
                    $("#dialogdiv").html("Please enter the reason for removing the monthly summary <br>" + yearmon);
                    $("#dialog").dialog("open");
                    //return false;
                });
            });

            
            $("#ContentPlaceHolder1_btnremoveall").click(function () {
                event.preventDefault();
                $("#ContentPlaceHolder1_hdyearmon").val("ALL");
                $("#dialogdiv").html("Please enter the reason for removing all monthly summaries");
                $("#dialog").dialog("open");
                return false;
            });
            

            $(function () {
                $("#dialog").dialog({
                    autoOpen: false,
                    modal: true,
                    width: 400,
                    closeOnEscape: false,
                    resizable: false,
                    buttons:
                        [
                            {
                                text: "OK",
                                icon: "ui-icon-check",
                                click: function () {
                                    if ($("#ContentPlaceHolder1_txtreason").val().trim().length <= 5) {
                                        event.preventDefault();
                                    }
                                    else {
                                        CallBack(true);
                                    }
                                }
                            },

                            {
                                text: "CANCEL",
                                icon: "ui-icon-cancel",
                                click: function () {
                                    CallBack(false);
                                }
                            },
                        ]
                });
            });

        });

    </script>
</asp:Content>

