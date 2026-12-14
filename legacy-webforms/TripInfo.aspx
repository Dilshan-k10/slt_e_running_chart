<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="TripInfo.aspx.cs" Inherits="TripInfo" %>

<%@ Register assembly="AjaxControlToolkit" namespace="AjaxControlToolkit" tagprefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    <style type="text/css">
        .center-div
        {
             margin: 0 auto;
             text-align:center; 
        }

        .alert {
            height: 35px;
            padding-top: 5px;
            text-align: left;
            font-size: 10pt;    
         }

        .chkstyle {
            padding: 2px;
            font-size: small;
        }

        .form-control.input-mini {
            height: 34px;
            padding: 8px;
            font-size: 10pt;
        }

        .table-condensed>thead>tr>th, .table-condensed>tbody>tr>th, .table-condensed>tfoot>tr>th, .table-condensed>thead>tr>td, .table-condensed>tbody>tr>td, .table-condensed>tfoot>tr>td{
            padding: 2px;
        }

        table {
          max-width: 100%;
          background-color: transparent;
          text-align:left;
        }
        th {
          text-align: center;
        }


        .th {
            text-align:center;
        }

        .modalBackground
        {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.4;
        }
        .modalPopup
        {
            background-color: #fff;
            border: 3px solid #ccc;
            border-radius: 5px;
            padding: 10px;
            width: 600px;
            text-align:center;
        }
        
        .table-responsive {
            text-align: center;
        }
        .table-responsive {
            text-align: left;
        }
        
    </style>

    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <link href="CSS/bootstrap-toggle.min.css" rel="stylesheet" />
    <script src="scripts/bootstrap-toggle.min.js"></script>

<%--    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-toggle/2.2.2/css/bootstrap-toggle.min.css" />
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-toggle/2.2.2/js/bootstrap-toggle.min.js" ></script>--%>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div class="row">
            <div class="col-md-12">
                <div class="alert alert-info" id="msgdiv" runat="server">
                    <asp:Label ID="lblMsg" runat="server" Text="Click on each trip to toggle between APPROVAL status and finally Press APPROVE & SAVE CHANGES button. All Un-Checked Trips will be marked as NOT-APPROVED"></asp:Label>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="form-group col-md-1">
                <div class="input-group">
                    <span class="input-group-addon" style="color: blue; border: solid blue 1px"><i class="fa fa-car"></i></span>
                    <asp:TextBox ID="txtvehicleno" class="form-control" runat="server" ReadOnly="true" BorderColor="Blue" BorderStyle="Solid" BorderWidth="1" Width="120"></asp:TextBox>
                </div>
            </div>

            <asp:HiddenField ID="vehicletype" runat="server" />

            <div class="form-group col-md-2">
                <div class="input-group">
                    <span class="input-group-addon" style="color: blue; border: solid blue 1px"><i class="fa fa-calendar"></i></span>
                    <asp:TextBox ID="txteventdate" class="form-control" runat="server" ReadOnly="true" BorderColor="Blue" BorderStyle="Solid" BorderWidth="1" Width="100"></asp:TextBox>
                </div>
            </div>

            <div class="form-group col-md-2">
                <div class="input-group">
                    <asp:TextBox ID="txtdriver" class="form-control UpperCase" runat="server" placeholder="Driver SN" required MaxLength="6" ToolTip="Type in 6 digits for SLT  Employees"></asp:TextBox>
                    <span class="input-group-btn">
                        <asp:Button ID="btndriverchk" runat="server" Text="CHECK" class="btn btn-default" OnClick="btndriverchk_Click" />
                    </span>
                    <a href="#" id="mytooltip" class="tooltip-large" data-toggle="tooltip" data-placement="bottom" title="Please enter driver's service number"></a>
                </div>
            </div>
            <div class="form-group col-md-2">
                <asp:TextBox ID="txtdrivername" class="form-control" runat="server" ReadOnly="True" MaxLength="50"></asp:TextBox>
            </div>

            <%--<div class="row">--%>
            <div class="form-group col-md-3">
                <asp:LinkButton ID="btnapprove" CssClass="btn btn-primary btn-md" runat="server" OnClick="btnapprove_Click" OnClientClick="">
                        <span class="glyphicon glyphicon-ok"></span> APPROVE & SAVE CHANGES
                </asp:LinkButton>
            </div>
            <div class="form-group col-md-2">
                <asp:LinkButton ID="btndisapprove" CssClass="btn btn-danger btn-md" runat="server" OnClick="btndisapporve_click" OnClientClick="">
                        <span class="glyphicon glyphicon-remove"></span> DISAPPROVE ALL
                </asp:LinkButton>
            </div>
            <%--</div>--%>
        </div>

        <%--<div class="row">
            <div class="col-md-12">
                <div class="alert alert-warning" id="Div1" runat="server">
                    <asp:Label ID="Label2" runat="server" Text="Some location addresses are not updated due to a backlog. Please allow few days and check."></asp:Label>
                </div>
            </div>
        </div>--%>
    </div>

    <asp:HiddenField ID="apprvstatus" runat="server" />

    <asp:SqlDataSource ID="GridDS" runat="server"
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>"
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>"
        SelectCommand="SELECT VEHICLENO, EVENT_DATE, START_TIME, START_LOCATION, END_TIME, END_LOCATION, ROUND(MILEAGE,2) AS MILEAGE, DRIVING_DURATION, ORDER_NO, APPROVAL_STATUS, START_LOCATION_LATITUDE, START_LOCATION_LONGITUDE, END_LOCATION_LATITUDE, END_LOCATION_LONGITUDE, PURPOSE FROM RUN_CONSOLIDATED_TRIPINFO WHERE (VEHICLENO = :VEHICLENO) AND (EVENT_DATE = :EVENT_DATE) AND (MILEAGE > 0) ORDER BY START_TIME" EnableCaching="False">
        <SelectParameters>
            <asp:ControlParameter ControlID="txtvehicleno" Name="VEHICLENO" PropertyName="Text" Type="String" />
            <asp:ControlParameter ControlID="txteventdate" Name="EVENT_DATE" PropertyName="Text" Type="DateTime" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="PurposeDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT PURPOSE, ORDERNO FROM RUN_TRIP_PURPOSE ORDER BY PURPOSE">
    </asp:SqlDataSource>

    <div class="container">
        <div class="row">
            <div id="notripsdiv" runat="server">
                <div class="form-group col-md-8">
                    <asp:Label ID="Label1" runat="server" Text="No trip info available. Please add a Manual Entry"></asp:Label>
 <%--               </div>
                <div class="form-group col-md-2">--%>
                    <asp:LinkButton ID="btnmanualtrip" CssClass="btn btn-default btn-sm" runat="server" OnClick="btnmanualtrip_click" OnClientClick="">
                    <span class="fa fa-keyboard-o"></span> ADD TRIP INFO MANUALLY
                    </asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <asp:GridView ID="GridView1" CssClass="table table-bordered table-hover table-condensed table-responsive" runat="server" AutoGenerateColumns="False" DataSourceID="GridDS" DataKeyNames="ORDER_NO,APPROVAL_STATUS" OnRowDataBound="GridView1_RowDataBound" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" HeaderStyle-HorizontalAlign="Center">
                    <Columns>
                        <asp:BoundField DataField="ORDER_NO" HeaderText="ORDER_NO" SortExpression="ORDER_NO" Visible="False" />
                        <asp:BoundField DataField="APPROVAL_STATUS" HeaderText="APPROVAL_STATUS" SortExpression="APPROVAL_STATUS" Visible="False" />
                        <asp:TemplateField HeaderText="APPROVED">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkallok" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <asp:CheckBox ID="chkok" runat="server" />
                                    </ContentTemplate>
                            </asp:UpdatePanel>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="PURPOSE" FooterStyle-CssClass="hidden-sm hidden-xs" HeaderStyle-CssClass="hidden-sm hidden-xs" ItemStyle-CssClass="hidden-sm hidden-xs">
                            <HeaderTemplate>
                                <asp:DropDownList ID="ddlpurpose" runat="server" AppendDataBoundItems="True" AutoPostBack="False" class="hidden-sm hidden-xs form-control input-mini" DataSourceID="PurposeDS" DataTextField="PURPOSE" DataValueField="PURPOSE">
                                    <asp:ListItem Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="ddlpurpose" class="hidden-sm hidden-xs form-control input-mini" runat="server" DataSourceID="PurposeDS" DataTextField="PURPOSE" DataValueField="PURPOSE" AppendDataBoundItems="True" SelectedValue='<%# Eval("PURPOSE") %>' AutoPostBack="False">
                                            <asp:ListItem Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </ItemTemplate>
                            <FooterStyle CssClass="hidden-sm hidden-xs"></FooterStyle>
                            <HeaderStyle CssClass="hidden-sm hidden-xs"></HeaderStyle>
                            <ItemStyle CssClass="hidden-sm hidden-xs"></ItemStyle>
                        </asp:TemplateField>
                        <asp:BoundField DataField="START_TIME" HeaderText="START TIME" SortExpression="START_TIME" HeaderStyle-CssClass="hidden-sm hidden-xs" FooterStyle-CssClass="hidden-sm hidden-xs" ControlStyle-CssClass="hidden-sm hidden-xs" ItemStyle-CssClass="hidden-sm hidden-xs">
                            <ControlStyle CssClass="hidden-sm hidden-xs"></ControlStyle>
                            <FooterStyle CssClass="hidden-sm hidden-xs"></FooterStyle>
                            <HeaderStyle CssClass="hidden-sm hidden-xs"></HeaderStyle>
                            <ItemStyle CssClass="hidden-sm hidden-xs"></ItemStyle>
                        </asp:BoundField>
                        <asp:HyperLinkField DataNavigateUrlFields="START_LOCATION_LATITUDE, START_LOCATION_LONGITUDE" DataNavigateUrlFormatString="https://maps.google.com/maps?q={0},{1}" DataTextField="START_LOCATION" HeaderText="START LOCATION" Target="maptab" />
                        <asp:BoundField DataField="END_TIME" HeaderText="REACH TIME" SortExpression="END_TIME" HeaderStyle-CssClass="hidden-sm hidden-xs" FooterStyle-CssClass="hidden-sm hidden-xs" ControlStyle-CssClass="hidden-sm hidden-xs" ItemStyle-CssClass="hidden-sm hidden-xs">
                            <ControlStyle CssClass="hidden-sm hidden-xs"></ControlStyle>
                            <FooterStyle CssClass="hidden-sm hidden-xs"></FooterStyle>
                            <HeaderStyle CssClass="hidden-sm hidden-xs"></HeaderStyle>
                            <ItemStyle CssClass="hidden-sm hidden-xs"></ItemStyle>
                        </asp:BoundField>
                        <asp:HyperLinkField DataNavigateUrlFields="END_LOCATION_LATITUDE, END_LOCATION_LONGITUDE" DataNavigateUrlFormatString="https://maps.google.com/maps?q={0},{1}" DataTextField="END_LOCATION" HeaderText="REACH LOCATION" Target="maptab" />
                        <asp:BoundField DataField="MILEAGE" HeaderText="(km) RUN" SortExpression="MILEAGE" DataFormatString="{0:N}" />
                        <asp:BoundField DataField="DRIVING_DURATION" HeaderText="DRIVING DURATION" SortExpression="DRIVING_DURATION" />
                        <asp:TemplateField ShowHeader="False">
                            <ItemTemplate>
                                <asp:ImageButton ID="ImageButton1" runat="server" CausesValidation="False" CommandName="Select" ImageUrl="~/images/comments.png" Text="" UseSubmitBehavior="false"/>
                            </ItemTemplate>
                            <ControlStyle CssClass="hidden-sm hidden-xs" />
                            <FooterStyle CssClass="hidden-sm hidden-xs" />
                            <HeaderStyle CssClass="hidden-sm hidden-xs" />
                            <ItemStyle CssClass="hidden-sm hidden-xs" />
                        </asp:TemplateField>
                        <%--<asp:TemplateField>
                            <ItemTemplate>
                                <asp:Button ID="btnaddress" runat="server" Text="Locate" CommandArgument="<%# ((GridViewRow) Container).RowIndex %>" />
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                    </Columns>
                    <HeaderStyle BackColor="#CCCCCC" Font-Bold="False" Font-Size="Small" HorizontalAlign="Center" />
                    <RowStyle Height="25px" />
                    <SelectedRowStyle BackColor="#E6EEFF" />
                </asp:GridView>
            </div>
        </div>
    </div>

    <asp:LinkButton Text="" ID = "lnkFake" runat="server" />
    <asp:ModalPopupExtender ID="commentsbox" runat="server"
        Enabled="True" CancelControlID="btnclose" PopupControlID="Panel1"
        TargetControlID="lnkFake" BackgroundCssClass="modalBackground" OkControlID="">
    </asp:ModalPopupExtender>

    <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup" align="center" DefaultButton="btnok">
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">

            <ContentTemplate>
        <%--<div class="container">--%>
            <div class="row">
                <div class="form-group col-md-2">
                    <h5><asp:Label ID="Label22" runat="server" Text="COMMENTS"></asp:Label></h5>
                </div>
                <div class="form-group col-md-10">
                    <asp:TextBox ID="txtcomment" class="form-control" runat="server" MaxLength="100"></asp:TextBox>
                </div>
            </div>
            <div class="row">
                <div class="form-group col-md-10">
                    <asp:Button ID="btnclose" CssClass="btn btn-default btn-large" runat="server" Text="Close" />
                    <asp:Button ID="btnok" CssClass="btn btn-primary btn-large" runat="server" Text="Save" OnClick="btnok_Click"/>
                </div>
            </div>
            <%--<asp:TextBox ID="txtorderno" runat="server"></asp:TextBox>--%>
            <asp:HiddenField ID="hdnorderno" runat="server" />
        <%--</div>--%>
                </ContentTemplate>

        </asp:UpdatePanel>
    </asp:Panel>

    <script>
        $(function () {
            $("input[type=checkbox]").not('#ContentPlaceHolder1_GridView1_chkallok').addClass("toggle");
            //$(".switch").bootstrapSwitch();
            $(".toggle").bootstrapToggle({
                on: 'YES',
                off: 'NO',
                onstyle: 'success', offstyle: 'default', size: 'small', height: '25'
            });
        });

        //change the approved yes/no when header check all is changed
        $("#ContentPlaceHolder1_GridView1_chkallok").change(function () {
            if (this.checked) {
                $("input[type=checkbox]").not('#ContentPlaceHolder1_GridView1_chkallok').bootstrapToggle('on');
            }
            else {
                $("input[type=checkbox]").not('#ContentPlaceHolder1_GridView1_chkallok').bootstrapToggle('off');
            }
        });

        //change all the purpose ddls when header purpose ddl is changed
        $("select[id*=ContentPlaceHolder1_GridView1_ddlpurpose]").change(function () {
            if ($("select option:selected").index() > 0) {
                var ind = $("select option:selected").index();
                var i = 0;
                //alert(ind);

                $("#<%=GridView1.ClientID%> tr:has(td)").each(function () {
                    var id = "ContentPlaceHolder1_GridView1_ddlpurpose_" + i;
                    $(this).find('select[id$=' + id + ']').prop('selectedIndex', ind);
                    i++;
                });
            }
        });

    </script>

    <script type="text/javascript">

    
        $(document).ready(function () {

            $("select[id*=ddlpurpose]").change( function () {

                var selectid = this.id;
                var startpos = selectid.length - 1;
                var id = selectid.substr(startpos, 1);
                var chkid = "#ContentPlaceHolder1_GridView1_chkok_" + id;
                var imgbtnid = "#ContentPlaceHolder1_GridView1_ImageButton1_" + id;

                ////var selectedRow = $(this).closest('tr');
                //var selectedRow = $(this).parent("td").parent("tr");
                //var chkid = selectedRow.find('input:checkbox[id$="chkok"]');
                //alert(chkid.id);
                //$(chkid).bootstrapToggle('on');
                //if ($("select[id*=ddlpurpose]").val().length > 0)

                if ($(this).val().length > 0)
                    $(chkid).bootstrapToggle('on');
                else
                    $(chkid).bootstrapToggle('off');

                
                if ($(this).val() == "OTHERS") {
                    $(imgbtnid).click();
                }

            });
        });

        $(document).ready(function () {
            $('input:image').tooltip({ title: "Click to enter additional comments" });
        });


        $("#ContentPlaceHolder1_btnapprove").click(function () {
            //alert("p");
            var txt = $('#ContentPlaceHolder1_txtdrivername');
            var vtype = $('#ContentPlaceHolder1_vehicletype');

            if ((txt.val() == null || txt.val() == '') && (vtype.val() == "OWNED")) {
                //alert(txt.val());
                $('#mytooltip').tooltip({ delay: { show: 0, hide: 2000 } }).tooltip('show');
                $('#ContentPlaceHolder1_txtdriver').focus();
                return false;
            }
            else {
                $('#mytooltip').tooltip('hide');
                return confirm('Approval Status Confirmed?');
            }
        });


        $("#ContentPlaceHolder1_btndisapprove").click(function () {
                return confirm('Are you sure to DISAPPROVE all?');
            }
        );


    </script>

</asp:Content>

