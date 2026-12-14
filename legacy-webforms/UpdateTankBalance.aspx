<%@ Page Title="Fuel Tank Balance Update" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="UpdateTankBalance.aspx.cs" Inherits="UpdateTankBalance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
    
    <style type="text/css">
    
        .form-control.input-mini {
            height: 29px;
            padding: 4px;
        }

        .CaptionStyle {
            font-size: small;
            color: #0026ff;
        }
    </style>

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">
    
    <!-- Bootstrap Date-Picker Plugin -->
<%--    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/js/bootstrap-datepicker.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/css/bootstrap-datepicker3.css"/>--%>

    <script src="scripts/bootstrap-datepicker.min.js"></script>
    <link href="CSS/bootstrap-datepicker3.css" rel="stylesheet" />

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container">
        <div class="row well well-sm">
            <div class="form-group col-md-2">
                <h5><asp:Label ID="Label22" runat="server" ForeColor="Black" Text="SELECT VEHICLE NO"></asp:Label></h5>
            </div>
            <div class="form-group col-md-3">
                <asp:DropDownList ID="ddlsearchby" class="form-control" runat="server" AppendDataBoundItems="True" OnSelectedIndexChanged="ddlsearchby_SelectedIndexChanged" ValidationGroup="search" Width="200">
                    <asp:ListItem Selected="True"></asp:ListItem>
                </asp:DropDownList>
                <%--<div class="col-md-8">--%>
                <a href="#" id="mytooltip" class="tooltip-large" data-toggle="tooltip" data-placement="bottom" title="Please select a vehicle number" ></a>
            </div>
            <div class="form-group col-md-2">
                <asp:LinkButton ID="btnSearch" CssClass="btn btn-primary btn-large" runat="server" CausesValidation="True" ValidationGroup="search">
                        <span class="glyphicon glyphicon-search"></span> Search
                </asp:LinkButton>
            </div>
        </div>
    </div>

    <div class="container">
        <div class="row well" style="background-color: #FFFFFF" id="div_detview" runat="server">
            <div class="col-md-10">
                <asp:DetailsView ID="DetailsView1" runat="server" DataSourceID="DetViewDS" CssClass="table table-bordered table-striped table-condensed table-responsive" AutoGenerateRows="False" DataKeyNames="VEHICLENO" OnModeChanged="DetailsView1_ModeChanged" OnDataBound="DetailsView1_DataBound" OnItemInserted="DetailsView1_ItemInserted" Caption="<span class='CaptionStyle'>Fuels Pumps / Running KMs on the same day as &quot;AS AT DATE&quot; will not be considered for total fuel pumps / total KM runs for the monthly summary. Therefore enter the Tank Balance as at the end of the &quot;AS AT DATE&quot;</span>" OnItemUpdated="DetailsView1_ItemUpdated">
                    <Fields>
                        <asp:TemplateField HeaderText="VEHICLE NO" SortExpression="VEHICLENO">
                            <EditItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Eval("VEHICLENO") %>'></asp:Label>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <asp:TextBox ID="txtvehicleno" class="form-control input-mini" runat="server" Width="100px" ReadOnly="True" Text='<%# Bind("VEHICLENO") %>' Font-Bold="True"></asp:TextBox>
                            </InsertItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label1" runat="server" Text='<%# Bind("VEHICLENO") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="AS AT DATE" SortExpression="ASAT_DATE">
                            <EditItemTemplate>
                                <div class="col-md-4 input-group">
                                    <asp:TextBox ID="txtasatdate" class="form-control input-mini" runat="server" Text='<%# Bind("ASAT_DATE","{0:d}") %>'></asp:TextBox>
                                    <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtasatdate" CssClass="ValidationText" Display="Dynamic" ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>                                 
                               </EditItemTemplate>
                            <InsertItemTemplate>
                                <div class="col-md-4 input-group">
                                    <asp:TextBox ID="txtasatdate" class="form-control input-mini" runat="server" Text='<%# Bind("ASAT_DATE") %>'></asp:TextBox>
                                    <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-calendar"></i></span>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtasatdate" CssClass="ValidationText" Display="Dynamic" ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>                                 
                            </InsertItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblasatdate" runat="server" Text='<%# Bind("ASAT_DATE","{0:d}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="BALANCE IN THE TANK (L)" SortExpression="BALANCE_LITERS">
                            <EditItemTemplate>
                                <div class="col-md-3 input-group">
                                    <asp:TextBox ID="txtbalance" class="form-control input-mini" runat="server" Text='<%# Bind("BALANCE_LITERS") %>' MaxLength="6"></asp:TextBox>
                                    <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="glyphicon glyphicon-tint"></i></span>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtbalance" CssClass="ValidationText" Display="Dynamic" ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtbalance" Display="Dynamic" ErrorMessage="RangeValidator" Font-Bold="True" ForeColor="#CC3300" MaximumValue="999.99" MinimumValue="0.01" Type="Double">Invalid Value</asp:RangeValidator>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <%--<div class="col-md-8">--%>
                                    <div class="col-md-3 input-group">
                                        <asp:TextBox ID="txtbalance" class="form-control input-mini" runat="server" Text='<%# Bind("BALANCE_LITERS") %>' MaxLength="6"></asp:TextBox>
                                        <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="glyphicon glyphicon-tint"></i></span>
                                    </div>
                                    <%--<div class="col-md-2">--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtbalance" CssClass="ValidationText" Display="Dynamic" ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                                        <asp:RangeValidator ID="RangeValidator1" runat="server" ControlToValidate="txtbalance" Display="Dynamic" ErrorMessage="RangeValidator" Font-Bold="True" ForeColor="#CC3300" MaximumValue="999.99" MinimumValue="0.01" Type="Double">Invalid Value</asp:RangeValidator>
                                    <%--</div>--%>
                                <%--</div>--%>
                            </InsertItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="Label3" runat="server" Text='<%# Bind("BALANCE_LITERS") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="FUEL CONSUMPTION RATE (KMPL)">
                            <EditItemTemplate>
                                <div class="col-md-3 input-group">
                                    <asp:TextBox ID="txtkmpl" runat="server" class="form-control input-mini" MaxLength="3"></asp:TextBox>
                                    <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="glyphicon glyphicon-dashboard"></i></span>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtkmpl" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtkmpl" Display="Dynamic" ErrorMessage="Invalid Value" Font-Bold="True" ForeColor="#CC3300" MaximumValue="100" MinimumValue="1" Type="Integer"></asp:RangeValidator>
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <div class="col-md-3 input-group">
                                    <asp:TextBox ID="txtkmpl" runat="server" class="form-control input-mini" MaxLength="3"></asp:TextBox>
                                    <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="glyphicon glyphicon-dashboard"></i></span>
                                </div>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtkmpl" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:RangeValidator ID="RangeValidator2" runat="server" ControlToValidate="txtkmpl" Display="Dynamic" ErrorMessage="Invalid Value" Font-Bold="True" ForeColor="#CC3300" MaximumValue="100" MinimumValue="1" Type="Integer"></asp:RangeValidator>
                            </InsertItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblkmpl" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="UPDATEDBY" HeaderText="UPDATED BY" SortExpression="UPDATEDBY" ReadOnly="True" ControlStyle-CssClass="form-control input-mini" InsertVisible="False">
                            <ControlStyle CssClass="form-control input-mini"></ControlStyle>
                        </asp:BoundField>
                        <asp:BoundField DataField="UPDATEDON" HeaderText="UPDATED ON" SortExpression="UPDATEDON" ReadOnly="True" ControlStyle-CssClass="form-control input-mini" InsertVisible="False" DataFormatString="{0:dd/MM/yyyy hh:mm tt}">
                            <ControlStyle CssClass="form-control input-mini"></ControlStyle>
                        </asp:BoundField>
                        <asp:TemplateField ShowHeader="False">
                            <EditItemTemplate>
                                <asp:Button ID="Button1" runat="server" CausesValidation="True" CommandName="Update" Text="Update" />
                                &nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel" />
                            </EditItemTemplate>
                            <InsertItemTemplate>
                                <asp:Button ID="Button1" runat="server" CausesValidation="True" CssClass="btn btn-primary btn-sm" CommandName="Insert" Text="Insert" />
                                &nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-sm" CommandName="Cancel" Text="Cancel" Visible="False" />
                            </InsertItemTemplate>
                            <ItemTemplate>
                                <asp:Button ID="Button1" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-sm" CommandName="Edit" Text="Edit" />
                                &nbsp;<asp:Button ID="btnnew" runat="server" CausesValidation="False" CssClass="btn btn-primary btn-sm" CommandName="New" Text="New" Visible="False" />
                            </ItemTemplate>
                            <ControlStyle CssClass="btn btn-primary btn-sm" />
                        </asp:TemplateField>
                    </Fields>
                    <HeaderStyle VerticalAlign="Middle" />
                    <HeaderTemplate>
                        <asp:Label ID="Label23" runat="server" Font-Bold="False" ForeColor="#009900" Text="Please enter As At Date a day of the first week of the month"></asp:Label>
                    </HeaderTemplate>
                </asp:DetailsView>
            </div>
        </div>
    </div>
    
    
    <asp:HiddenField ID="loginuser" runat="server" />

    <asp:SqlDataSource ID="DetViewDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        DeleteCommand="DELETE FROM RUN_TANKBALANCE WHERE VEHICLENO = :VEHICLENO" 
        InsertCommand="INSERT INTO RUN_TANKBALANCE (VEHICLENO, ASAT_DATE, BALANCE_LITERS, UPDATEDBY, UPDATEDON) VALUES (:VEHICLENO, :ASAT_DATE, :BALANCE_LITERS, :UPDATEDBY, :UPDATEDON)" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT VEHICLENO, ASAT_DATE, BALANCE_LITERS, UPDATEDBY, UPDATEDON FROM RUN_TANKBALANCE WHERE VEHICLENO = :VEHICLENO" 
        UpdateCommand="UPDATE RUN_TANKBALANCE SET ASAT_DATE = :ASAT_DATE, BALANCE_LITERS = :BALANCE_LITERS, UPDATEDBY = :UPDATEDBY, UPDATEDON = :UPDATEDON WHERE VEHICLENO = :VEHICLENO" OnInserting="DetViewDS_Inserting" OnUpdating="DetViewDS_Updating">
        <DeleteParameters>
            <asp:Parameter Name="VEHICLENO" Type="String" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="VEHICLENO" Type="String" />
            <asp:Parameter Name="ASAT_DATE" Type="DateTime" />
            <asp:Parameter Name="BALANCE_LITERS" Type="Decimal" />
            <asp:Parameter Name="UPDATEDBY" Type="String" />
            <asp:Parameter Name="UPDATEDON" Type="DateTime" />
        </InsertParameters>
        <UpdateParameters>
            <asp:Parameter Name="ASAT_DATE" Type="DateTime" />
            <asp:Parameter Name="BALANCE_LITERS" Type="Decimal" />
            <asp:Parameter Name="VEHICLENO" Type="String" />
            <asp:Parameter Name="UPDATEDBY" Type="String" />
            <asp:Parameter Name="UPDATEDON" Type="DateTime" />
        </UpdateParameters>
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlsearchby" Name="VEHICLENO" PropertyName="SelectedValue" />
        </SelectParameters>
    </asp:SqlDataSource>

     <%--<asp:SqlDataSource ID="VehicleListDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT VEHICLENO, (VEHICLENO ||' - ' || VEHICLETYPE) AS VEHICLEDESC FROM VDB_ALLCURALLO WHERE RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER ORDER BY VEHICLENO">
        <SelectParameters>
            <asp:ControlParameter ControlID="loginuser" Name="LOGINUSER" PropertyName="Value" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>--%>


    <script>
        $(document).ready(function () {
            var date_input = $('input[name="ctl00$ContentPlaceHolder1$DetailsView1$txtasatdate"]'); //our date input has the name "date"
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

