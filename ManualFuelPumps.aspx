<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ManualFuelPumps.aspx.cs" Inherits="ManualFuelPumps" %>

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

    <link href="CSS/font-awesome.min.css" rel="stylesheet" />

<%--    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">--%>
    <link rel="stylesheet" href="CSS/GridPager.css" />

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
                <asp:DropDownList ID="ddlsearchby" class="form-control" runat="server" AppendDataBoundItems="True" ValidationGroup="search" OnSelectedIndexChanged="ddlsearchby_SelectedIndexChanged" Width="200">
                    <asp:ListItem Selected="True"></asp:ListItem>
                </asp:DropDownList>
                <%--<div class="col-md-5">--%>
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
        <div class="row">
            <div class="alert alert-warning" id="msgdiv" runat="server">
                <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>
            </div>
        </div>

        <div class="row">
            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl="~/Resources/Fuel Pumps Help.pdf" Target="_blank" Font-Size="Medium" CssClass="btn btn-default">How to edit ?</asp:HyperLink>
        </div>

        <br />

        <div class="row well" style="background-color: #FFFFFF" id="div_detview" runat="server">
            <asp:DetailsView ID="DetailsView1" CssClass="table table-bordered table-striped table-condensed table-responsive" runat="server" Height="50px" Width="100%" AutoGenerateRows="False" DataKeyNames="RECID" DataSourceID="DetViewDS" OnDataBound="DetailsView1_DataBound" OnItemInserted="DetailsView1_ItemInserted" OnModeChanged="DetailsView1_ModeChanged">
                <Fields>
                    <asp:TemplateField HeaderText="VEHICLE NO" SortExpression="VEHICLENO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtvehicleno" runat="server" ReadOnly="True" Text='<%# Eval("VEHICLENO") %>' CssClass="Disabled_Color"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="txtvehicleno" class="form-control input-mini" runat="server" ReadOnly="True" Text='<%# Bind("VEHICLENO") %>' Width="100" Font-Bold="True"></asp:TextBox>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label1" runat="server" Text='<%# Bind("VEHICLENO") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PUMPED ON" SortExpression="PUMPED_ON">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox1" runat="server" Text='<%# Eval("PUMPED_ON", "{0:d}") %>' CssClass="Disabled_White"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <div class="col-md-3 input-group">
                                <asp:TextBox ID="txtpumpedon" class="form-control input-mini" runat="server" Text='<%# Bind("PUMPED_ON", "{0:dd/MM/yyyy hh:mm tt}") %>'></asp:TextBox>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-calendar"></i></span>
                            </div>
                            
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtpumpedon" CssClass="ValidationText" Display="Dynamic" ErrorMessage="RequiredFieldValidator">*</asp:RequiredFieldValidator>
                            
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label7" runat="server" Text='<%# Bind("PUMPED_ON", "{0:dd/MM/yyyy hh:mm tt}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="LITERS PUMPED (L)" SortExpression="PUMPED_LITERS">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox2" runat="server" Text='<%# Eval("PUMPED_LITERS") %>' CssClass="Disabled_Color"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <div class="col-md-3 input-group">
                                <asp:TextBox ID="txtlitres" class="form-control input-mini" runat="server" MaxLength="10" Text='<%# Bind("PUMPED_LITERS") %>'></asp:TextBox>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="glyphicon glyphicon-tint"></i></span>
                            </div>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtlitres" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*">*</asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtlitres" Display="Dynamic" ErrorMessage="Invalid Value (only digits, max.2 decimals)" Font-Bold="True" ForeColor="#CC3300" ToolTip="negative values allowed" ValidationExpression="^-?[0-9]\d*(\.\d{1,2})?$"></asp:RegularExpressionValidator>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label2" runat="server" Text='<%# Bind("PUMPED_LITERS","{0:N2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="PUMPED VALUE (Rs)" SortExpression="PUMPED_VALUE">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox3" runat="server" Text='<%# Eval("PUMPED_VALUE") %>' CssClass="Disabled_White"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <div class="col-md-3 input-group">
                                <asp:TextBox ID="txtamount" class="form-control input-mini" runat="server" MaxLength="10" Text='<%# Bind("PUMPED_VALUE") %>'></asp:TextBox>
                                <span style="border-top-right-radius: 4px; border-bottom-right-radius: 4px;" class="input-group-addon"><i class="fa fa-money"></i></span>
                            </div>
                            <%--<div class="col-md-5">--%>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtamount" CssClass="ValidationText" Display="Dynamic" ErrorMessage="*"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server" ControlToValidate="txtamount" Display="Dynamic" ErrorMessage="Invalid Value (only digits, max.2 decimals)" Font-Bold="True" ForeColor="#CC3300" ToolTip="negative values allowed" ValidationExpression="^-?[0-9]\d*(\.\d{1,2})?$"></asp:RegularExpressionValidator>
                            <%--</div>--%>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label3" runat="server" Text='<%# Bind("PUMPED_VALUE","{0:N2}") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="FUEL TYPE" SortExpression="FUEL_TYPE">
                        <EditItemTemplate>
                            <asp:TextBox ID="TextBox4" runat="server" Text='<%# Eval("FUEL_TYPE") %>' CssClass="Disabled_Color"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:DropDownList ID="DropDownList1" class="form-control input-mini" runat="server" SelectedValue='<%# Bind("FUEL_TYPE") %>' Width="150">
                                <asp:ListItem>PETROL</asp:ListItem>
                                <asp:ListItem>DIESEL</asp:ListItem>
                                <asp:ListItem>PETROL 92</asp:ListItem>
                                <asp:ListItem>PETROL 95</asp:ListItem>
                            </asp:DropDownList>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label4" runat="server" Text='<%# Bind("FUEL_TYPE") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="FUEL SUPPLIER" SortExpression="FUEL_SUPPLIER">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtsupplier" runat="server" Text='<%# Bind("FUEL_SUPPLIER") %>' class="form-control input-mini" MaxLength="50" Width="200"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="txtsupplier" class="form-control input-mini" runat="server" MaxLength="50" Text='<%# Bind("FUEL_SUPPLIER") %>' Width="200"></asp:TextBox>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label5" runat="server" Text='<%# Bind("FUEL_SUPPLIER") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="INVOICE NO" SortExpression="INVOICENO">
                        <EditItemTemplate>
                            <asp:TextBox ID="txtinvno" runat="server" Text='<%# Bind("INVOICENO") %>' class="form-control input-mini" MaxLength="20" Width="100"></asp:TextBox>
                        </EditItemTemplate>
                        <InsertItemTemplate>
                            <asp:TextBox ID="txtinvno" class="form-control input-mini" runat="server" MaxLength="20" Text='<%# Bind("INVOICENO") %>' Width="100"></asp:TextBox>
                        </InsertItemTemplate>
                        <ItemTemplate>
                            <asp:Label ID="Label6" runat="server" Text='<%# Bind("INVOICENO") %>'></asp:Label>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="INFO_SOURCE" HeaderText="INFO SOURCE" InsertVisible="False" ReadOnly="True" SortExpression="INFO_SOURCE" />
                    <asp:BoundField DataField="UPDATEDBY" HeaderText="UPDATED BY" InsertVisible="False" ReadOnly="True" SortExpression="UPDATEDBY" />
                    <asp:BoundField DataField="UPDATEDON" DataFormatString="{0:dd/MM/yyyy hh:mm tt}" HeaderText="UPDATED ON" InsertVisible="False" ReadOnly="True" SortExpression="UPDATEDON" />
                    <asp:BoundField DataField="RECID" HeaderText="RECID" InsertVisible="False" ReadOnly="True" SortExpression="RECID" Visible="False" />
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
                            <asp:Button ID="btnedit" runat="server" CausesValidation="False" CommandName="Edit" Text="Edit" />
                            &nbsp;<asp:Button ID="Button2" runat="server" CausesValidation="False" CommandName="New" Text="New" />
                        </ItemTemplate>
                        <ControlStyle CssClass="btn btn-primary btn-sm" />
                    </asp:TemplateField>
                </Fields>
            </asp:DetailsView>
        </div>

        <div class="row well" style="background-color: #FFFFFF" id="div_girdview" runat="server">
            <asp:GridView ID="GridView1" CssClass="table table-bordered table-hover table-condensed table-responsive" runat="server" AllowPaging="True" AllowSorting="True" AutoGenerateColumns="False" DataSourceID="GridDS" Width="100%" DataKeyNames="RECID" EmptyDataText="NO FUEL PUMP RECORDS" OnRowDataBound="GridView1_RowDataBound">
                <Columns>
                    <asp:CommandField ButtonType="Button" ShowSelectButton="True" ControlStyle-CssClass="btn btn-primary btn-sm" >
                            <ControlStyle CssClass="btn btn-primary btn-sm"></ControlStyle>
                    </asp:CommandField>
                    <asp:BoundField DataField="VEHICLENO" HeaderText="VEHICLE NO" SortExpression="VEHICLENO" />
                    <asp:BoundField DataField="PUMPED_LITERS" HeaderText="LITERS PUMPED" SortExpression="PUMPED_LITERS" DataFormatString="{0:N2}"/>
                    <asp:BoundField DataField="PUMPED_VALUE" HeaderText="VALUE (Rs)" SortExpression="PUMPED_VALUE" DataFormatString="{0:N2}" />
                    <asp:BoundField DataField="PUMPED_ON" HeaderText="PUMPED ON" SortExpression="PUMPED_ON" DataFormatString="{0:d}" />
                    <asp:BoundField DataField="INFO_SOURCE" HeaderText="INFO SOURCE" SortExpression="INFO_SOURCE" />
                    <asp:TemplateField HeaderText="PRINT SLIP">
                        <ItemTemplate>
                            <asp:HyperLink ID="HyperLink1" runat="server" NavigateUrl='<%# Eval("RECID", "~/Reports/PrintFuelSlip.aspx?RECID={0}") %>' Target="_blank" Text=""></asp:HyperLink>
                        </ItemTemplate>
                        <ControlStyle CssClass="btn btn-default btn-sm glyphicon glyphicon-file" />
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                </Columns>
                <HeaderStyle BackColor="#CCCCCC" Font-Bold="False" VerticalAlign="Middle" Font-Size="Small" HorizontalAlign="Center" />
                <PagerStyle CssClass="GridPager" HorizontalAlign="Center" />
                <SelectedRowStyle BackColor="#E6EEFF" />
            </asp:GridView>
        </div>
    </div>

    <asp:HiddenField ID="loginuser" runat="server" />



    <asp:SqlDataSource ID="GridDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT RECID, VEHICLENO, PUMPED_LITERS, PUMPED_VALUE, PUMPED_ON, INFO_SOURCE FROM RUN_FUELPUMPINFO WHERE (VEHICLENO = :VEHICLENO) ORDER BY PUMPED_ON DESC">
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlsearchby" Name="VEHICLENO" PropertyName="SelectedValue" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>

    <asp:SqlDataSource ID="DetViewDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        DeleteCommand="DELETE FROM RUN_FUELPUMPINFO WHERE RECID = :RECID" 
        InsertCommand="INSERT INTO RUN_FUELPUMPINFO (VEHICLENO, PUMPED_LITERS, PUMPED_VALUE, FUEL_TYPE, PUMPED_ON, INFO_SOURCE, UPDATEDBY, UPDATEDON, INVOICENO, FUEL_SUPPLIER, RECID) VALUES (:VEHICLENO, :PUMPED_LITERS, :PUMPED_VALUE, :FUEL_TYPE, :PUMPED_ON, :INFO_SOURCE, :UPDATEDBY, :UPDATEDON, UPPER(:INVOICENO), UPPER(:FUEL_SUPPLIER), :RECID)" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT * FROM RUN_FUELPUMPINFO WHERE (RECID = :RECID)" 
        UpdateCommand="UPDATE RUN_FUELPUMPINFO SET UPDATEDBY = :UPDATEDBY, UPDATEDON = :UPDATEDON, INVOICENO = :INVOICENO, FUEL_SUPPLIER = :FUEL_SUPPLIER WHERE RECID = :RECID" 
        OnInserting="DetViewDS_Inserting" OnUpdating="DetViewDS_Updating">
        <DeleteParameters>
            <asp:Parameter Name="RECID" Type="Decimal" />
        </DeleteParameters>
        <InsertParameters>
            <asp:Parameter Name="VEHICLENO" Type="String" />
            <asp:Parameter Name="PUMPED_LITERS" Type="Decimal" />
            <asp:Parameter Name="PUMPED_VALUE" Type="Decimal" />
            <asp:Parameter Name="FUEL_TYPE" Type="String" />
            <asp:Parameter Name="PUMPED_ON" Type="DateTime" />
            <asp:Parameter Name="INFO_SOURCE" Type="String" />
            <asp:Parameter Name="UPDATEDBY" Type="String" />
            <asp:Parameter Name="UPDATEDON" Type="DateTime" />
            <asp:Parameter Name="INVOICENO" Type="String" />
            <asp:Parameter Name="FUEL_SUPPLIER" Type="String" />
            <asp:Parameter Name="RECID" Type="Decimal" />
        </InsertParameters>
        <SelectParameters>
            <asp:ControlParameter ControlID="GridView1" Name="RECID" PropertyName="SelectedValue" Type="Decimal" />
        </SelectParameters>
        <UpdateParameters>
            <asp:Parameter Name="UPDATEDBY" Type="String" />
            <asp:Parameter Name="UPDATEDON" Type="DateTime" />
            <asp:Parameter Name="INVOICENO" Type="String" />
            <asp:Parameter Name="FUEL_SUPPLIER" Type="String" />
            <asp:Parameter Name="RECID" Type="Decimal" />
        </UpdateParameters>
    </asp:SqlDataSource>

    <%--</div>--%>

    <script>
        $(document).ready(function () {
            var date_input = $('input[name="ctl00$ContentPlaceHolder1$DetailsView1$txtpumpedon"]'); //our date input has the name "date"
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

