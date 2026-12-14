<%@ Page Title="" Language="C#" MasterPageFile="~/MasterPage.master" AutoEventWireup="true" CodeFile="ViewRunningChart.aspx.cs" Inherits="ViewRunningChart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
<%--    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">--%>
    <link href="../CSS/font-awesome.min.css" rel="stylesheet" />

    <!-- Bootstrap Date-Picker Plugin -->
<%--    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/js/bootstrap-datepicker.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.4.1/css/bootstrap-datepicker3.css"/>--%>

    <script src="../scripts/bootstrap-datepicker.min.js"></script>
    <link href="../CSS/bootstrap-datepicker3.css" rel="stylesheet" />

</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <div class="container well">
        <div class="row">
            <div class="form-group col-md-3">
                <label for="ddlvehicleno" class="control-label">VEHICLE NO</label>
                <asp:DropDownList ID="ddlvehicleno" class="form-control" runat="server" AppendDataBoundItems="True" Width="200">
                    <asp:ListItem Selected="True"></asp:ListItem>
                </asp:DropDownList>
                <a href="#" id="mytooltip" class="tooltip-large" data-toggle="tooltip" data-placement="bottom" title="Please select a vehicle number" ></a>
            </div>
            <div class="form-group col-md-2">
                <label for="txtfromdate" class="control-label">DATE RANGE FROM</label>
                <asp:TextBox ID="txtfromdate" class="form-control" runat="server" required></asp:TextBox>
            </div>
            <div class="form-group col-md-2">
                <label for="txttodate" class="control-label">TO</label>
                <asp:TextBox ID="txttodate" class="form-control" runat="server" required></asp:TextBox>
            </div>
        </div>
        <div class="row">
            <div class="form-group col-md-3">
                <asp:LinkButton ID="btnview" CssClass="btn btn-primary btn-large" runat="server" OnClick="btnview_Click">
                    <span class="glyphicon glyphicon-list-alt"></span> View Running Chart
                </asp:LinkButton>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <div class="alert alert-warning" id="msgdiv" runat="server">
                    <asp:Label ID="lblMsg" runat="server" Text=""></asp:Label>
                </div>
            </div>
        </div>
    </div>

    <asp:HiddenField ID="loginuser" runat="server" />

    <%--<asp:SqlDataSource ID="VehicleListDS" runat="server" 
        ConnectionString="<%$ ConnectionStrings:ConnOracle %>" 
        ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT VEHICLENO FROM VDB_ALLCURALLO WHERE RC_APPR1_SVCNO = :LOGINUSER OR RC_APPR2_SVCNO = :LOGINUSER ORDER BY VEHICLENO">
        <SelectParameters>
            <asp:ControlParameter ControlID="loginuser" Name="LOGINUSER" PropertyName="Value" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>--%>

    <asp:SqlDataSource ID="GridDS" runat="server" ConnectionString="<%$ ConnectionStrings:ConnOracle %>" ProviderName="<%$ ConnectionStrings:ConnOracle.ProviderName %>" 
        SelectCommand="SELECT VEHICLENO, TO_CHAR(EVENT_DATE,'DD/MM/YYYY') AS EVENT_DATE, DRIVING_DURATION, MILEAGE, APPROVAL_STATUS FROM RUN_MILEAGEINFO WHERE (VEHICLENO = :VEHICLENO) ORDER BY EVENT_DATE DESC">
        <SelectParameters>
            <asp:ControlParameter ControlID="ddlvehicleno" Name="VEHICLENO" PropertyName="SelectedValue" Type="String" />
        </SelectParameters>
    </asp:SqlDataSource>


    <script>
        $(document).ready(function () {
            var date_input = $('input[name="ctl00$ContentPlaceHolder1$txtfromdate"]'); //our date input has the name "date"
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


            date_input = $('input[name="ctl00$ContentPlaceHolder1$txttodate"]'); //our date input has the name "date"
            //var container = $('.bootstrap-iso form').length > 0 ? $('.bootstrap-iso form').parent() : "body";
            container = $(document.activeElement).parent();
            options = {
                format: 'dd/mm/yyyy',
                todayHighlight: true,
                orientation: "top right",
                pickerPosition: "top right",
                autoclose: true,
                container: container,
            };
            date_input.datepicker(options);


            $("#ContentPlaceHolder1_btnview").click(function () {
                if ($("select option:selected").index() <= 0) {
                    $('#mytooltip').tooltip({ delay: { show: 0, hide: 500 } }).tooltip('show');
                    $('select').first().focus();
                    return false;
                }
            });

            $('select').change(function () {

                //alert("Handler for .change() called.");
                if ($("select option:selected").index() > 0) {
                    $('#mytooltip').tooltip('hide');
                }
            });


            $("#ContentPlaceHolder1_btnview").click(function () {
                //alert("p");
                var fromdate = $('#ContentPlaceHolder1_txtfromdate');
                var todate = $('#ContentPlaceHolder1_txttodate');

                if ((fromdate.val() == null || fromdate.val() == '')) {
                    $('#ContentPlaceHolder1_txtfromdate').focus();
                    return false;
                }
                else
                    if ((todate.val() == null || todate.val() == '')) {
                        $('#ContentPlaceHolder1_txttodate').focus();
                        return false;
                    }
            });

        })
    </script>  
</asp:Content>

