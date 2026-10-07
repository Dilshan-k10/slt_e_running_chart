<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ManualTripInfo.aspx.cs" Inherits="ManualTripInfo" %>

<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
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
        .watermarked
        {
            color: Gray;
        }

        .GridPager td
        {
              padding-left: 4px;     
              padding-right: 4px;
              font-size: 10pt;
              font-weight:500;
        }

        .GridPager a, .GridPager span {
            display: block;
            height: 20px;
            width: 20px;
            font-weight: bold;
            text-align: center;
            text-decoration: none;
        }

        .GridPager a {
            background-color: #f5f5f5;
            color: #969696;
            border: 1px solid #969696;
        }

        .GridPager span {
            background-color: #A1DCF2;
            color: #000;
            border: 1px solid #3AC0F2;
        }
    </style>

    <link href="CSS/font-awesome.min.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">--%>

    <!-- Bootstrap Date-Picker Plugin -->
<%--    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/js/bootstrap-datepicker.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/css/bootstrap-datepicker3.css" />--%>

    <script src="scripts/bootstrap-datepicker.min.js"></script>
    <link href="CSS/bootstrap-datepicker3.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
    <div class="container">
        <div class="row well well-sm">
            <div class="form-group col-md-2">
                <h5>
                    <asp:Label ID="Label22" runat="server" ForeColor="Black" Text="SELECT VEHICLE NO"></asp:Label></h5>
            </div>
            <div class="form-group col-md-3">
                <asp:DropDownList ID="ddlsearchby" class="form-control" runat="server" AppendDataBoundItems="True" ValidationGroup="search" OnSelectedIndexChanged="ddlsearchby_SelectedIndexChanged" Width="200">
                    <asp:ListItem></asp:ListItem>
                </asp:DropDownList>
                <%--<div class="col-md-5">--%>
                <a href="#" id="mytooltip" class="tooltip-large" data-toggle="tooltip" data-placement="bottom" title="Please select a vehicle number"></a>
            </div>
            <div class="form-group col-md-2">
                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-large" runat="server" CausesValidation="True" ValidationGroup="search">
                        <span class="glyphicon glyphicon-search"></span> Search
                </asp:LinkButton>
            </div>
        </div>
    </div>

    <div class="container">
        <div class="row">
            <div class="alert alert-warning" id="msgdiv" runat="server">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <div class="row well" style="background-color: #FFFFFF" id="div_detview" runat="server">
            <asp:DetailsView ID="DetailsView1" runat="server" CssClass="table table-bordered table-striped table-condensed table-responsive" Height="50px" Width="100%" AutoGenerateRows="False" DataKeyNames="VEHICLENO,EVENT_DATE" DataSourceID="DetViewDS" OnDataBound="DetailsView1_DataBound" OnModeChanged="DetailsView1_ModeChanged" OnItemInserted="DetailsView1_ItemInserted" OnItemInserting="DetailsView1_ItemInserting" OnItemDeleted="DetailsView1_ItemDeleted">
                <Fields>
                    <asp:TemplateField HeaderText="VEHICLE NO" SortExpression="VEHICLENO">
                        <EditItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("VEHICLENO") %>'></asp:Label>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="txtvehicleno" class="form-control input-mini Disabled_Color" runat="server" ReadOnly="True" Text='<%# Bind("VEHICLENO") %>' Width="100" Font-Bold="True"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtvehicleno" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*">*</asp:RequiredFieldValidator>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("VEHICLENO") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="EVENT DATE" SortExpression="EVENT_DATE">
                        <EditItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("EVENT_DATE") %>'></asp:Label>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <div class="col-md-3 input-group">
                                <asp:TextBox ID="txteventdate" class="form-control input-mini" runat="server" Text='<%# Bind("EVENT_DATE", "{0:dd/MM/yyyy hh:mm tt}") %>'></asp:TextBox>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-calendar"></i>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txteventdate" CssClass="ValidationText" Display="Dynamic" Text="*"></asp:RequiredFieldValidator>    
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("EVENT_DATE","{0:d}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="TOTAL (km) RUN" SortExpression="MILEAGE">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("MILEAGE") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <div class="col-md-3 input-group">
                                <asp:TextBox ID="txtmileage" class="form-control input-mini" runat="server" MaxLength="10" Text='<%# Bind("MILEAGE") %>'></asp:TextBox>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-dashboard"></i>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtmileage" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*">*</asp:RequiredFieldValidator>
                            <asp:RangeValidator ID="RangeValidator1" runat="server" ErrorMessage="RangeValidator" Display="Dynamic" MaximumValue="9999.999" MinimumValue="1" Type="Double" ControlToValidate="txtmileage" Text="Invalid Value (1-9999.999)" Font-Bold="True" ForeColor="#CC3300"></asp:RangeValidator>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Eval("MILEAGE") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="START LOCATION">
                        <InsertItemTemplate>
                            <div class="col-md-8 input-group">
                                <asp:TextBox ID="txtstartlocation" class="form-control input-mini" runat="server" MaxLength="200"></asp:TextBox>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-home"></i>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator14" runat="server" ControlToValidate="txtstartlocation" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*">*</asp:RequiredFieldValidator>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblstartlocation" runat="server" Text="Label"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="TRIP INFO (comma seperated list)">
                        <InsertItemTemplate>
                            <div class="col-md-8 input-group">
                                <asp:TextBox ID="txttripinfo" class="form-control input-mini watermarked" runat="server" MaxLength="200"></asp:TextBox>
                                <asp:TextBoxWatermarkExtender runat="server" Enabled="True" TargetControlID="txttripinfo" ID="txttripinfo_TextBoxWatermarkExtender" WatermarkText="Fort, Slave Island, Borella"></asp:TextBoxWatermarkExtender>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-map-marker"></i>
                                </span>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator15" runat="server" ControlToValidate="txttripinfo" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*">*</asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txttripinfo" Display="Dynamic" ErrorMessage="RegularExpressionValidator" Font-Bold="True" ForeColor="#CC3300" ValidationExpression="^[a-zA-Z0-9-, ]+">Invalid Text (only letters, digits, commas and spaces allowed)</asp:RegularExpressionValidator>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lbltripinfo" runat="server" Text="Label"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PURPOSE">
                        <InsertItemTemplate>
                            <asp:DropDownList ID="ddlpurpose" runat="server" AppendDataBoundItems="True" AutoPostBack="False" class="form-control input-mini" DataSourceID="PurposeDS" DataTextField="PURPOSE" DataValueField="PURPOSE" Width="200">
                                <asp:ListItem Selected="True"></asp:ListItem>
                            </asp:DropDownList>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="lblpurpose" runat="server" Text="Label"></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="DRIVER SVCNO (Not required for HIRED vehicles)" SortExpression="DRIVER_SVCNO">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("DRIVER_SVCNO") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <div class="col-md-3 input-group">
                                <asp:TextBox ID="txtdriversvcno" class="form-control input-mini" runat="server" Text='<%# Bind("DRIVER_SVCNO") %>' MaxLength="6"></asp:TextBox>
                                <span class="input-group-btn">
                                    <asp:Button ID="btndriverchk" runat="server" Text="CHECK" class="btn btn-sm btn-default" OnClick="btndriverchk_Click" CausesValidation="False" />
                                </span>
                            </div>                        
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("DRIVER_SVCNO") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="DRIVER NAME" SortExpression="DRIVER_NAME">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Bind("DRIVER_NAME") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="txtdrivername" class="form-control input-mini Disabled_White" runat="server" Text='<%# Bind("DRIVER_NAME") %>' Width="300" ReadOnly="True"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="requireddrivername" runat="server" ControlToValidate="txtdrivername" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*">*</asp:RequiredFieldValidator>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("DRIVER_NAME") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="REMARKS" SortExpression="REMARKS">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Bind("REMARKS") %>'></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="txtremarks" class="form-control input-mini" runat="server" Text='<%# Bind("REMARKS") %>' Width="400" MaxLength="100"></asp:TextBox>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("REMARKS") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="APPROVAL_STATUS" HeaderText="APPROVAL STATUS" ReadOnly="True" SortExpression="APPROVAL_STATUS" InsertVisible="False" />
                    <asp:BoundField DataField="APPROVEDBY" HeaderText="APPROVED BY" ReadOnly="True" SortExpression="APPROVEDBY" InsertVisible="False" />
                    <asp:BoundField DataField="APPROVEDON" HeaderText="APPROVED ON" SortExpression="APPROVEDON" InsertVisible="False" ReadOnly="True" />
                    <asp:BoundField DataField="ENTRYTYPE" HeaderText="ENTRYTYPE" SortExpression="ENTRYTYPE" InsertVisible="False" ReadOnly="True" />
                    <asp:TemplateField ShowHeader="False">
                        <EditItemTemplate>
                            <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
                            &nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Insert" Text="Insert" />
                            &nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Button ID="btnedit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit" Visible="False" />
                            &nbsp;<asp:Button ID="btnnew" runat="server" CausesValidation="False" CommandName="New" Text="New" />
                            &nbsp;<asp:Button ID="btndelete" runat="server" CausesValidation="False" CommandName="Delete" Text="Delete" OnClientClick="return confirm('Delete this Trip?');" />
                        </ItemTemplate>
                        <ControlStyle CssClass="btn btn-primary btn-sm" />
                    </asp:TemplateField>
                </Fields>
            </asp:DetailsView>
        </div>
    </div>

    <div></div>

    <div class="container">
        <div class="row well" style="background-color: #FFFFFF" id="div_girdview" runat="server">
            <asp:GridView ID="GridView1" CssClass="table table-bordered table-hover table-condensed table-responsive" Width="100%" runat="server" AllowPaging="True" DataSourceID="GridDS" DataKeyNames="VEHICLENO,EVENT_DATE" AutoGenerateColumns="False">
                <Columns>
                    <asp:CommandField ButtonType="Button" ShowSelectButton="True" ControlStyle-CssClass="btn btn-primary btn-sm" >
                            <ControlStyle CssClass="btn btn-primary btn-sm"></ControlStyle>
                    </asp:CommandField>
                    <asp:BoundField DataField="VEHICLENO" HeaderText="VEHICLE NO" ReadOnly="True" SortExpression="VEHICLENO" />
                    <asp:BoundField DataField="EVENT_DATE" DataFormatString="{0:d}" HeaderText="EVENT DATE" ReadOnly="True" SortExpression="EVENT_DATE" />
                    <asp:BoundField DataField="MILEAGE" HeaderText="(km) RUN" SortExpression="MILEAGE" />
                    <asp:BoundField DataField="ENTRYTYPE" HeaderText="ENTRY TYPE" SortExpression="ENTRYTYPE" />
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" Font-Bold="False" VerticalAlign="Middle" Font-Size="Small" HorizontalAlign="Center" />
                <PagerStyle HorizontalAlign="Center" CssClass="GridPager"/>
                <SelectedRowStyle BackColor="#E6EEFF" />
            </asp:GridView>
        </div>
    </div>

    <asp:SqlDataSource ID="DetViewDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        DeleteCommand="DELETE FROM RUN_MILEAGEINFO WHERE VEHICLENO = :VEHICLENO AND EVENT_DATE = :EVENT_DATE" 
        InsertCommand="INSERT INTO RUN_MILEAGEINFO (VEHICLENO, EVENT_DATE, MILEAGE, APPROVAL_STATUS, APPROVEDBY, APPROVEDON, DRIVER_SVCNO, DRIVER_NAME, REMARKS, ENTRYTYPE) VALUES (:VEHICLENO, :EVENT_DATE, :MILEAGE, :APPROVAL_STATUS, :APPROVEDBY, :APPROVEDON, :DRIVER_SVCNO, :DRIVER_NAME, :REMARKS, :ENTRYTYPE)" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT * FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) AND (EVENT_DATE = :EVENT_DATE)">
        <DeleteParameters>
            <asp:Parameter Name="VEHICLENO" Type="String" />
            <asp:Parameter Name="EVENT_DATE" Type="DateTime" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="VEHICLENO" Type="String" />
            <asp:Parameter Name="EVENT_DATE" Type="DateTime" />
            <asp:Parameter Name="MILEAGE" Type="Decimal" />
            <asp:Parameter Name="APPROVAL_STATUS" Type="String" DefaultValue="APPROVED"/>
            <asp:Parameter Name="APPROVEDBY" Type="String" />
            <asp:Parameter Name="APPROVEDON" Type="DateTime" />
            <asp:Parameter Name="DRIVER_SVCNO" Type="String" />
            <asp:Parameter Name="DRIVER_NAME" Type="String" />
            <asp:Parameter Name="REMARKS" Type="String" />
            <asp:Parameter Name="ENTRYTYPE" Type="String" DefaultValue="MANUAL"/>
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter ControlID="GridView1" Name="VEHICLENO" PropertyName='SelectedDataKey["VEHICLENO"]' Type="String" />        
            <asp:ControlParameter ControlID="GridView1" Name="EVENT_DATE" PropertyName='SelectedDataKey["EVENT_DATE"]' Type="DateTime" />        
        </SelectParameters>
        <%--<UpdateParameters>
            <asp:Parameter Name="DRIVING_DURATION" Type="String" />
            <asp:Parameter Name="MILEAGE" Type="Decimal" />
            <asp:Parameter Name="APPROVAL_STATUS" Type="String" />
            <asp:Parameter Name="APPROVEDBY" Type="String" />
            <asp:Parameter Name="APPROVEDON" Type="DateTime" />
            <asp:Parameter Name="DRIVER_SVCNO" Type="String" />
            <asp:Parameter Name="DRIVER_NAME" Type="String" />
            <asp:Parameter Name="REMARKS" Type="String" />
            <asp:Parameter Name="ENTRYTYPE" Type="String" />
            <asp:Parameter Name="VEHICLENO" Type="String" />
            <asp:Parameter Name="EVENT_DATE" Type="DateTime" />
        </UpdateParameters>--%>
    </asp:SqlDataSource>
    <asp:SqlDataSource ID="GridDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT VEHICLENO, EVENT_DATE, MILEAGE, ENTRYTYPE FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) AND (ENTRYTYPE = :ENTRYTYPE) ORDER BY EVENT_DATE DESC">
        <SelectParameters>
            <asp:Parameter DefaultValue="MANUAL" Name="ENTRYTYPE" Type="String" />
            <asp:ControlParameter ControlID="ddlsearchby" Name="VEHICLENO" PropertyName="SelectedValue" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:HiddenField ID="loginuser" runat="server" />

    <asp:HiddenField ID="vehicletype" runat="server" />

    <asp:HiddenField ID="hdeventdate" runat="server" />

    <asp:SqlDataSource ID="PurposeDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT PURPOSE, ORDERNO FROM RUN_TRIP_PURPOSE ORDER BY PURPOSE">
    </asp:SqlDataSource>


    <script>
        $(document).ready(function () {
            var date_input = $('input[name="ctl00$ContentPlaceHolder1$DetailsView1$txteventdate"]'); //our date input has the name "date"
            //var container = $('.bootstrap-iso form').length > 0 ? $('.bootstrap-iso form').parent() : "body";
            var container = $(document.activeElement).parent();
            var options = {
                format: 'dd/mm/yyyy',
                todayHighlight: true,
                orientation: "top right",
                pickerPosition: "top right",
                autoclose: true,
                container: container,
            };
            date_input.datepicker(options);
        })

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


        $('select').change(function () {

            if ($("select option:selected").index() > 0) {
                $('#mytooltip').tooltip('hide');
            }
        });
    </script>  
    </asp:Content>

