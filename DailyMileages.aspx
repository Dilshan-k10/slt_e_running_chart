<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="DailyMileages.aspx.cs" Inherits="DailyMileages" enableEventValidation="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        /*.header_label {
            padding:10px;
            background-color: aliceblue;
            -moz-border-radius: 5px;
            -webkit-border-radius: 5px;
            border-radius: 5px;
            height: 50px;
            line-height: 45px;
        }*/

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

    <link href="CSS/bootstrap-select.min.css" rel="stylesheet" />
<%--    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">--%>
    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="CSS/GridPager.css" />

    <script src="scripts/jquery-ui.min.js"></script>
    <link href="CSS/jquery-ui.css" rel="stylesheet" />

<%--    <script src="http://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/jquery-ui.min.js"></script>
    <link href="http://ajax.googleapis.com/ajax/libs/jqueryui/1.12.1/themes/base/jquery-ui.css" rel="stylesheet" type="text/css"/>--%>

    <!-- Bootstrap Date-Picker Plugin -->
<%--    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/js/bootstrap-datepicker.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/css/bootstrap-datepicker3.css" />--%>
    
    <script src="scripts/bootstrap-datepicker.min.js"></script>
    <link href="CSS/bootstrap-datepicker3.css" rel="stylesheet" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        
        <div class="col-md-12">
            <div class="alert alert-info" id="msgdiv" runat="server">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>
            </div>
        </div>
        
        <div class="row well well-sm">
            <div class="row">
                <div class="form-group col-md-2">
                    <h5><asp:Label ID="Label22" runat="server" ForeColor="Black" Text="SELECT VEHICLE NO"></asp:Label></h5>
                </div>
                <div class="form-group col-md-3">
                    <asp:DropDownList ID="ddlsearchby" class="form-control" runat="server" AppendDataBoundItems="True" Width="200">
                        <asp:ListItem Selected="True"></asp:ListItem>
                    </asp:DropDownList>
                    <a href="#" id="mytooltip" class="tooltip-large" data-toggle="tooltip" data-placement="bottom" title="Please select a vehicle number" ></a>
                </div>
                <div class="col-md-3">
                    <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-large" runat="server" OnClick="btnSearch_Click">
                            <span class="glyphicon glyphicon-search"></span> Search
                    </asp:LinkButton>
                </div>
                <div class="col-md-4">
                    <asp:Label ID="lblcc" runat="server" Text=""></asp:Label>
                </div>
            </div>
            <div class="row">
                <div class="form-group col-md-2">
                    <h5><asp:Label ID="Label1" runat="server" ForeColor="Black" Text="YEAR / MONTH "></asp:Label></h5>
                </div>
                <div class="form-group col-md-2">
                    <div class="input-group">
                        <asp:TextBox ID="txtyearmonth" class="form-control" runat="server"></asp:TextBox>
                        <span class="input-group-addon"><i class="glyphicon glyphicon-calendar"></i>
                        </span>
                    </div>
                </div>
                <div class="col-md-3">
                    <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Resources/Vehicle Trip Details Help.pdf" Target="_blank" Font-Size="Medium" CssClass="btn boxhyperlink">Checklist if NO/WRONG Trip Details</asp:HyperLink>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="loginuser" runat="server" />
    <asp:HiddenField ID="hdeventdate" runat="server" />
    <asp:HiddenField ID="hdexofficer" runat="server" />
    <asp:HiddenField ID="hdreason" runat="server" />

    <%--<asp:Timer ID="Timer1" runat="server" ontick="Timer1_Tick" Interval="5000">
    </asp:Timer>--%>
    
    
    <asp:SqlDataSource ID="GridDS" runat="server" ConnectionString="<%$ ConnectionStrings:ConnOracle %>" ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT VEHICLENO, EVENT_DATE, EVENT_DATE || ' | ' || TO_CHAR(EVENT_DATE, 'DAY') AS EVENT_DATE_NAME, TO_CHAR(EVENT_DATE,'DD/MM/YYYY') AS EVENT_DATE_CHAR, DRIVING_DURATION, ROUND(MILEAGE,2) AS MILEAGE, APPROVAL_STATUS FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) AND (MILEAGE > 0) AND (EXTRACT(YEAR FROM EVENT_DATE) >= 2020) ORDER BY EVENT_DATE DESC">
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlsearchby" Name="VEHICLENO" PropertyName="SelectedValue" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>

    <%--<div class="container">
        <div class="row">
            <div class="alert alert-info" runat="server" style="height:30px; padding-top:2px">
                <asp:Label ID="lblnote" runat="server" Text="Oct 18th - Oct 21st Daily Trips are not available. Please enter Manual Trip Info for any missing dates."></asp:Label>
            </div>
        </div>
    </div>--%>

    <div id="dialog" title="Confirm Removal" style="display:none">
        <div id="dialogdiv">Please enter the reason for removing the trip details</div>
        <asp:TextBox ID="txtreason" class="form-control" runat="server" Width="350" MaxLength="100"></asp:TextBox>
    </div>

    <asp:Button ID="btndummy" runat="server" Text="Button" style="display:none" OnClick="btndummy_Click"/>

    <div class="container">
        <div class="row">
            <asp:GridView ID="GridView1"  CssClass="table table-bordered table-hover table-condensed table-responsive" runat="server" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="GridDS" AllowPaging="True" PageSize="31" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowDataBound="GridView1_RowDataBound" DataKeyNames="EVENT_DATE">
                <Columns>
                    <asp:TemplateField ShowHeader="False" HeaderText="REMOVE TRIPS" ItemStyle-Width="150">
                        <ItemTemplate>
                            <asp:Button ID="btnremove" runat="server" CausesValidation="false" CommandName="Select" Text="REMOVE TRIPS" Visible="False" />
                        </ItemTemplate>
                        <ControlStyle CssClass="btn btn-danger btn-xs" />
                    </asp:TemplateField>
                    <asp:BoundField DataField="EVENT_DATE_NAME" DataFormatString="{0:d}" HeaderText="EVENT DATE" SortExpression="EVENT_DATE" />
                    <asp:BoundField DataField="DRIVING_DURATION" HeaderText="DRIVING DURATION" SortExpression="DRIVING_DURATION" />
                    <asp:BoundField DataField="MILEAGE" HeaderText="(km) RUN" SortExpression="MILEAGE" DataFormatString="{0:N}" />
                    <asp:BoundField DataField="APPROVAL_STATUS" HeaderText="APPROVAL STATUS" SortExpression="APPROVAL_STATUS" />
                    <asp:HyperLinkField HeaderText="TRIP INFO" Text="TRIP INFO" DataNavigateUrlFields="VEHICLENO,EVENT_DATE_CHAR,APPROVAL_STATUS,MILEAGE" DataNavigateUrlFormatString="TripInfo.aspx?vehicleno={0}&eventdate={1}&apprvstatus={2}&mileage={3}" target="_blank" ControlStyle-CssClass="btn btn-default btn-xs" >
                    <ControlStyle CssClass="btn btn-default btn-xs" />
                    </asp:HyperLinkField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" />
                <PagerStyle HorizontalAlign="Center" />
                <SortedAscendingCellStyle BackColor="#F7F7F7" />
                <SortedAscendingHeaderStyle BackColor="#F7F7F7" />
                <SortedDescendingCellStyle BackColor="#E5E5E5" />
                <SortedDescendingHeaderStyle BackColor="#E5E5E5" />
                <PagerStyle CssClass="GridPager" HorizontalAlign="Center"/>
            </asp:GridView>
            <%--<asp:BalloonPopupExtender ID="GridView1_BalloonPopupExtender" runat="server" 
                BalloonPopupControlID="Panel2" BalloonSize="Small" 
                BalloonStyle="Rectangle" CustomCssUrl="" 
                DynamicServicePath="" Enabled="True" 
                ExtenderControlID="" 
                Position="Auto" TargetControlID="GridView1" 
                DisplayOnMouseOver="True" DisplayOnClick="False" UseShadow="False">
            </asp:BalloonPopupExtender>--%>
            <%--<asp:Panel ID="Panel2" runat="server" Width="200px">
                <asp:Label ID="lblballoonmsg" runat="server" Font-Bold="True" Font-Size="Medium" Text=""></asp:Label>
            </asp:Panel>--%>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        </div>
    </div>

    <%--<asp:Timer ID="Timer1" runat="server" ontick="Timer1_Tick" Interval="5000">
    </asp:Timer>--%>

    <script>
        $(document).ready(function () {
            $('.btn-default').tooltip({ title: "Click on TRIP INFO to view and approve individual trips for the day" });
            $('.btn-danger').tooltip({ title: "If trip details are not valid for the day, remove them and enter manually" });
            $('[data-toggle="tooltip"]').tooltip();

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

        function validate() {
            var card = document.getElementById("ContentPlaceHolder1_ddlsearchby");
            if (card.selectedIndex == 0) {
                alert('select one answer');
                $('[data-toggle="tooltip"]').tooltip();
                return false;
            }
        }

        $("#ContentPlaceHolder1_btnSearch").click(function () {
            //alert("p");
            if ($("select option:selected").index() <= 0) {
                //alert($("select option:selected").index());
                //$('#ContentPlaceHolder1_ddlsearchby').tooltip({ title: "test title" })
                //$('#mytooltip').tooltip('show');

                $('#mytooltip').tooltip({ delay: { show: 0, hide: 2000 } } ).tooltip('show');
                //$('#mytooltip').unbind();
                $('select').first().focus();

                return false;
            }
        });
        

        $('select').change(function () {

            if ($("select option:selected").index() > 0) {
                $('#mytooltip').tooltip('hide');
            }
        });


        $(document).ready(function () {
            var date_input = $('input[name="ctl00$ContentPlaceHolder1$txtyearmonth"]'); //our date input has the name "date"
            //var container = $('.bootstrap-iso form').length > 0 ? $('.bootstrap-iso form').parent() : "body";
            var container = $(document.activeElement).parent();
            var options = {
                format: 'yyyy-mm',
                startView: "months",
                minViewMode: "months",
                todayHighlight: true,
                orientation: "top right",
                pickerPosition: "top right",
                autoclose: true,
                container: container,
            };
            date_input.datepicker(options);


            $(function () {
                $("[id*=GridView1]").find("[id*=btnremove]").click(function () {
                    event.preventDefault();
                    //Reference the GridView Row.
                    var row = $(this).closest("tr");
                    var rowindex = row[0].rowIndex - 1;
                    var eventdate = row.find("td").eq(1).html();
                    $("#ContentPlaceHolder1_hdeventdate").val(eventdate);
                    //var btnid = "ContentPlaceHolder1_GridView1_btnremove_" + rowindex;
                    //alert(rowindex);
                    //$("#ContentPlaceHolder1_hdrowid").val(rowindex);
                    $("#dialogdiv").html("Please enter the reason for removing the trip details of <br>" + eventdate);
                    $("#dialog").dialog("open");
                    //return false;
                });
            });
        });

    </script>
</asp:Content>

