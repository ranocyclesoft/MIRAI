<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="DeliverySchedulePlan_Add.aspx.vb" 
    Inherits="IBS.DeliverySchedulePlan_Add" 
    MasterPageFile="~/MasterPage.Master"
    %>
<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>
<%@ Register 
    Assembly="TimePicker" 
    Namespace="MKB.TimePicker" 
    TagPrefix="cc1"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="Scripts/jquery.dynDateTime.min.js" type="text/javascript"></script>
    <script src="Scripts/calendar-en.min.js" type="text/javascript"></script>
    <link href="CSS/calendar-blue.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        trip.disabled {
            background-color: grey;
        }
        </style>
    <script type="text/javascript">
        //bissmillah
       <%-- $(document).ready(function () {
            $("#<%=txtStartDateTime_Plan.ClientID %>").dynDateTime({
                showsTime: true,
                ifFormat: "%Y/%m/%d %H:%M",
                daFormat: "%l;%M %p, %e %m, %Y",
                align: "BR",
                electric: false,
                singleClick: false,
                displayArea: ".siblings('.dtcDisplayArea')",
                button: ".next()"
            });
        });

        $(document).ready(function () {
            $("#<%=txtFinishDateTime_Plan.ClientID %>").dynDateTime({
                showsTime: true,
                ifFormat: "%Y/%m/%d %H:%M",
                daFormat: "%l;%M %p, %e %m, %Y",
                align: "BR",
                electric: false,
                singleClick: false,
                displayArea: ".siblings('.dtcDisplayArea')",
                button: ".next()"
            });
        });--%>

        function OpenPopupBranch(ctrl1, ctrl2)
        {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupBranchTo(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopBranch_DeliverySchedulePlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getBranchToValue(ctrl1, ctrl2, ctrl3, val1, val2, val3)
        {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        //pop up driver plan *start
        function OpenPopupDriverPlan(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopDriver.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getDriverGroupValue(ctrl1, ctrl2, val1, val2)
        {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        //pop up driver plan *end

        //pop up vehicle plan *start
        function OpenPopupVehiclePlan(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopVehicle.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getVehicleValue(ctrl1, ctrl2,ctrl3, val1, val2,val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl3, '');
        }
        //pop up vehicle plan *end

        //pop up select Delivery From and Delivery To 
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
            __doPostBack(ctrl2, '');
        }
        //pop up select Delivery From and Delivery To 

        function OpenPopupDestination(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomerDeliveryAddress_DeliveryPlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerDeliveryAddressValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        //pop up sales order *start
        function OpenPopupSalesOrder(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopSalesOrder_DeliveryPlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function OpenPopupDeliveryNote(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopSchedulePlan_DeliveryNote.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        } 
        function getDeliveryNoteValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        function getSalesOrderValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop up sales order *end

        //pop item plan *start
        function OpenPopupItemPlan(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopItem_DeliveryPlanSO.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }

        function getItemValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }
        //pop item plan *end

        //pop wh plan *start
        function OpenPopupWarehousePlan(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopWarehouse_DeliveryPlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }

        function getWarehouseValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop wh plan *end

        //pop WO Sales *start
        function OpenPopupWOSales(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopWOSales_DeliverySchedulePlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=600,height=400");
            return false;
        }

        function getWOSalesValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop WO Sales *end

        //pop asset *start
        function OpenPopupAsset(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopAsset_DeliverySchedulePlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }

        function getAssetValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl2, '');
        }
        //pop asset *end
    </script>
   
    <h2>Delivery - Delivery Schedule Plan - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
        <legend>Header</legend>
            <table width="100%" style="width: 930px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Delivery Plan Code</b></td>
                <td style="width: 50px">
                    <asp:Label ID="txtDeliveryPlanCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >&nbsp;&nbsp;[Auto Generate By System]</asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 50px"><b>Delivery Plan Date</b></td>
                <td style="width: 50px  "><asp:Label ID="txtDeliveryPlanDate" Width="261px" runat="server" CssClass="LblNoWidth" Height="19px">&nbsp;&nbsp;[Auto Generate By System]</asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Plant</b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfBranch" runat="server" />
                    <asp:TextBox ID="txtBranch" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Driver</b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfDriverPlan" runat="server" />
                    <asp:TextBox ID="txtDriverPlan" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDriverPlan" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Vehicle Code</b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfVehiclePlan" runat="server" />
                    <asp:TextBox ID="txtVehiclePlan" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseVehcilePlan" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Description</b></td>
                <td style="width: 50px">
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="276px" ></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail Trip</legend>
        <table width="100%" style="width: 920px">
            <tr id="Tr1" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Trip No <span style="color: Red">*</span></b></td>
                <td style="width: 460px" class="trip">
                    <asp:TextBox ID="txtTripNo_Plan" Width="100px"  runat="server" CssClass="Txt" type="number"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>KM Plan <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtKM_Plan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr2" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Delivery Type <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:RadioButtonList runat="server" ID ="rbDeliveryType" RepeatDirection="Horizontal" AutoPostBack="true">
                        <asp:ListItem Text=" Internal"  Value="Internal"></asp:ListItem>
                        <asp:ListItem Text=" Eksternal" Value="Eksternal"></asp:ListItem>
                        <asp:ListItem Text=" Mutation" Value="Mutation"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>

                <td style="width: 400px"><b>Fuel Liter <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtFuel_LiterPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr3" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Customer To <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfCustomerTo" runat="server" />
                    <asp:TextBox ID="txtCustomerTo" Width="240px" runat="server" CssClass="Txt" OnTextChanged="txtCustomerTo_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomerTo" runat="server" Text="..." CssClass="Btn" />
                    <asp:Button ID="btnBrowseBranchTo" runat="server" Text="..." CssClass="Btn" Visible="false" />
                </td>

                <td style="width: 400px"><b>Fuel Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtFuel_PricePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbFuel_PricePlan" 
                        runat="server" 
                        TargetControlID="txtFuel_PricePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr4" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px" rowspan="4">
                    <b>Destination SO <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px" rowspan="4">
                    <asp:HiddenField ID="hfDestination" runat="server" />
                    <asp:TextBox ID="txtDestination" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="241px" ></asp:TextBox>
                    <asp:Button ID="btnBrowseDestination" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="width: 400px"><b>Trip Price&nbsp; <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TripPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="FilteredTextBoxExtender1" 
                        runat="server" 
                        TargetControlID="txtPrice_TripPlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr5" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Toll Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TollPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TollPlan" 
                        runat="server" 
                        TargetControlID="txtPrice_TollPlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr6" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Fee Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_FeePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_FeePlan" 
                        runat="server" 
                        TargetControlID="txtPrice_FeePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr7" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Coolie Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_CooliePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_CooliePlan" 
                        runat="server" 
                        TargetControlID="txtPrice_CooliePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />  
                </td>
            </tr>

            <tr id="Tr8" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px">
                    <b>Customer From <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfCustomerFrom" runat="server" />
                    <asp:TextBox ID="txtCustomerFrom" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomerFrom" runat="server" Text="..." CssClass="Btn"  />
                </td>

                <td style="width: 400px"><b>PJR Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_PJRPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_PJRPlan" 
                        runat="server" 
                        TargetControlID="txtPrice_PJRPlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr9" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px">
                    <b>Start Date Time <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtStartDateTime_Plan" Width="240px" runat="server" CssClass="Txt" ReadOnly="false" autocomplete="off"></asp:TextBox> 
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtStartDateTime_Plan" />
                </td>
                 <%-- <td style="width: 460px">
                    <asp:TextBox ID="TextBox1" Width="240px" runat="server" CssClass="Txt" ReadOnly="false"></asp:TextBox> 
                    <img src="calender.png" />
                </td>--%>
                 
                            
                <td style="width: 400px"><b>Tenure Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TenurePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TenurePlan" 
                        runat="server" 
                        TargetControlID="txtPrice_TenurePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr10" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px">
                    <b>Finish Date Time <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtFinishDateTime_Plan" Width="240px" runat="server" CssClass="Txt" autocomplete="off"></asp:TextBox> 
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtFinishDateTime_Plan" />
                </td>
                 <%--<td style="width: 460px">
                    <asp:TextBox ID="TextBox1" Width="240px" runat="server" CssClass="Txt" ></asp:TextBox> 
                    <img src="calender.png" />
                </td>--%>
                <td style="width: 400px"><b>Waste Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_WastePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_WastePlan" 
                        runat="server" 
                        TargetControlID="txtPrice_WastePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr11" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px" rowspan="2">
                    <b>Description Detail Trip</b>
                </td>
                <td style="width: 460px" rowspan="2">
                    <asp:TextBox ID="txtDescriptionDetailTrip" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="241px" ></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Assist Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_AssistPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_AssistPlan" 
                        runat="server" 
                        TargetControlID="txtPrice_AssistPlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr12" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Total Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtTotal_PricePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ReadOnly="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbTotal_PricePlan" 
                        runat="server" 
                        TargetControlID="txtTotal_PricePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>
        </table>
        <br />
        <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Trip</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: 200px">
            <asp:GridView ID="gvTrip"
                runat="server"
                Width="3000px"
                ShowFooter="true"
                AutoGenerateColumns="False"
                HorizontalAlign="Center"
                EmptyDataText="No Data Selected"
                OnRowEditing="gvTrip_RowEditing"
                OnRowDeleting="gvTrip_RowDeleting"
                OnRowDataBound="gvTrip_RowDataBound">

                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                <AlternatingRowStyle CssClass="GvRowAlternate" />
                <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

                <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="20px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="20px" />
                     </asp:TemplateField>

                    <asp:TemplateField HeaderText="Trip No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" >
                        <ItemTemplate>
                                <asp:Label ID="txtTripNo_Plan" Width="80%" runat="server" Text='<%# Bind("TripNo_Plan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="30px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="80px">
                        <ItemTemplate>
                                <asp:Label ID="txtDeliveryType_Plan" Width="80%" runat="server" Text='<%# Bind("DeliveryType_Plan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="80px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery To" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfCustomerTo" Value='<%# Eval("Fk_CustomerTo") %>' runat="server" />
                                <asp:Label ID="txtCustomerTo" Width="80%" runat="server" Text='<%# Bind("CustomerToName") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Destination Address" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfDestination" Value='<%# Eval("Fk_Destination") %>' runat="server" />
                                <asp:Label ID="txtDestination" Width="80%" runat="server" Text='<%# Bind("Destination") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="200px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery From" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfCusrtomerFrom" Value='<%# Eval("Fk_CustomerFrom") %>' runat="server" />
                                <asp:Label ID="txtCusrtomerFromName" Width="80%" runat="server" Text='<%# Bind("CustomerFromName") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Start Date Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtStartDateTime_Plan" Width="80%" runat="server" Text='<%# Bind("StartDateTime_Plan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Finish Date Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtFinishDateTime_Plan" Width="80%" runat="server" Text='<%# Bind("FinishDateTime_Plan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="KM Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                        <ItemTemplate>
                                <asp:Label ID="txtKMPlan" Width="80%" runat="server" Text='<%# Bind("KM_Plan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Fuel Liter Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtFuelLiterPlan" Width="80%" runat="server" Text='<%# Bind("Fuel_LiterPlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Fuel Price Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtFuelPricePlan" Width="80%" runat="server" Text='<%# Bind("Fuel_PricePlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Trip Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceTripPlan" Width="80%" runat="server" Text='<%# Bind("Price_TripPlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Toll Pan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceTollPlan" Width="80%" runat="server" Text='<%# Bind("Price_TollPlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Fee Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceFeePlan" Width="80%" runat="server" Text='<%# Bind("Price_FeePlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Coolie Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceCooliePlan" Width="80%" runat="server" Text='<%# Bind("Price_CooliePlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price PJR Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPricePJRPlan" Width="80%" runat="server" Text='<%# Bind("Price_PJRPlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Tenure Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceTenurePlan" Width="80%" runat="server" Text='<%# Bind("Price_TenurePlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Waste Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceWastePlan" Width="80%" runat="server" Text='<%# Bind("Price_WastePlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Assist Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceAssistPlan" Width="80%" runat="server" Text='<%# Bind("Price_AssistPlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Total Price Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtTotalPricePlan" Width="80%" runat="server" Text='<%# Bind("Total_PricePlan") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Description Detail Trip" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                        <ItemTemplate>
                                <asp:Label ID="txtDecription_DetailTrip" Width="80%" runat="server" Text='<%# Bind("Decription_DetailTrip") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="200px" />
                    </asp:TemplateField>

                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>

                </Columns>
             </asp:GridView>
        </div>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail Item Transaction</legend>
        <table width="100%" style="width: 920px" id="TableDetailItem" runat="server">
            <tr id="Tr20" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Transaction Type<span style="color: Red">*</span></b>
                </td>
                <td>
                    <asp:DropDownList ID="ddlTypeOfItem" runat="server" Width="240px" Height="30px" OnSelectedIndexChanged="ddlTypeOfItem_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Value="0" Selected="True">Select Type</asp:ListItem>
                        <asp:ListItem Value="Sales Order">Sales Order</asp:ListItem>
                       <%-- <asp:ListItem Value="Write Off">Write Off</asp:ListItem>--%>
                        <asp:ListItem Value="Sample Item">Sample Item</asp:ListItem>
                        <asp:ListItem Value="Ruislag Delivery Note">Ruislag Delivery Note</asp:ListItem>
                        <asp:ListItem Value="Asset Mutation">Asset Mutation</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr id="SelectDN" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Select DN <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfDeliveryNote" runat="server" />
                    <asp:TextBox ID="txtDeliveryNote" Width="240px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnBrowseDeliveryNote" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr id="SelectWH" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Select Warehouse <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfWarehouse" runat="server" />
                    <asp:TextBox ID="txtWarehouse" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtWarehouse_TextChanged" ></asp:TextBox>
                    <asp:Button ID="btnBrowseWarehouse" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr id="SelectSO" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Sales Order <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfSalesOrder" runat="server" />
                    <asp:TextBox ID="txtSalesOrder" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtSalesOrder_Changed" ></asp:TextBox>
                    <asp:Button ID="btnBrowseSalesOrder" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr id="SelectWO" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Write Off Sales <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfWriteOff" runat="server" />
                    <asp:TextBox ID="txtWriteOff" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtWriteOff_Changed"></asp:TextBox>
                    <asp:Button ID="btnBrowseWriteOff" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr id="DescriptionAssetSales" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Description Write Off</b>
                </td>
                <td style="width: 460px">
                     <asp:TextBox ID="txtDescriptionWO" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="277px" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>

            <tr id="DescSO" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Description Sales Order </b>
                </td>
                <td style="width: 460px">
                     <asp:TextBox ID="txtDescriptionSO" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="277px" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>

            <tr id="SelectItem" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Select Item <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfSalesOrderDetail" runat="server" />
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:TextBox ID="txtItem" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtItem_TextChanged" ></asp:TextBox>
                    <asp:Button ID="btnBrowseItem" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
             <tr id="MutationCode" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">                 
                    <b>Mutation Code <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfAssetSalesDetail" runat="server" />
                    <asp:HiddenField ID="hfAssetRegistration" runat="server" />
                    <asp:HiddenField ID="hfMutation" runat="server" />
                    <asp:TextBox ID="txtMutationCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <asp:Button ID="btnBrowseAsset" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            <tr id="AssetCode" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>FA Code <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtAssetCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>
            <tr id="SelectAsset" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Asset Name <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtAssetRegristation" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtAssetRegristation_TextChanged"></asp:TextBox>
                </td>
            </tr>
            <tr id="SalesQuot" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Sales Quotation Code <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtSalesQuotationCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="ItemCode" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Item Code <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtItemCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Quantity" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Quantity <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtQuantityPlan" Width="70px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <asp:label ID="lblUomName" Width="84px" runat="server" CssClass="Txt" AutoPostBack="false" Visible ="false" ></asp:label>
                </td>
            </tr>

            
        </table>
        <br />
        <asp:Button ID="btnAddDetail2" runat="server" Text="Add Detail" CssClass="Btn" />
    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Item</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: 200px">
            <asp:GridView ID="gvItem"
            runat="server"
            Width= "3000px"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvItem_RowEditing"
            OnRowDeleting="gvItem_RowDeleting"
            OnRowDataBound="gvItem_RowDataBound"
            Height="50px">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" /> 

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="20px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="20px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Trip No" ItemStyle-CssClass="GvItem" ItemStyle-Width="20px">
                    <ItemTemplate>
                            <asp:Label ID="txtTripNo_Plan" Width="80%" runat="server" Text='<%# Bind("TripNo_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="20px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                    <ItemTemplate>
                            <asp:Label ID="txtDeliveryType" Width="80%" runat="server" Text='<%# Bind("DeliveryType_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Types Of Purpose" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtTypesOfPurpose" Width="80%" runat="server" Text='<%# Bind("TypesOfPurpose") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfWarehouse" Value='<%# Eval("Fk_MsWarehouse") %>' runat="server" />
                            <asp:Label ID="txtWarehouse" Width="80%" runat="server" Text='<%# Bind("WarehouseName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrder" Value='<%# Eval("Fk_TrSalesOrderHeader") %>' runat="server" />
                            <asp:Label ID="txtSalesOrder" Width="80%" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Write Off Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfWriteOff" Value='<%# Eval("Fk_TrAssetWriteOff") %>' runat="server" />
                            <asp:Label ID="txtWwriteOff" Width="80%" runat="server" Text='<%# Bind("Code_WriteOff") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Mutation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfMutation" Value='<%# Eval("Fk_TrAssetMutation") %>' runat="server" />
                            <asp:Label ID="txtMutationCode" Width="80%" runat="server" Text='<%# Bind("Code_AssetMutation") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDeliveryNote" Value='<%# Eval("Fk_TrDeliveryNote") %>' runat="server" />
                            <asp:Label ID="txtDeliveryNote" Width="80%" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Quotation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtSalesQuotationCode" Width="80%" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrderDetail" Value='<%# Eval("Fk_SalesOrderDetail") %>' runat="server" />
                        <asp:HiddenField ID="hfItem" Value='<%# Eval("Fk_MsItem") %>' runat="server" />
                            <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Parent Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtItemCode" Width="80%" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Asset Registration Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfAssetSalesDetail" Value='<%# Eval("Fk_TrAssetSalesDetail") %>' runat="server" />
                        <asp:HiddenField ID="hfAssetRegistration" Value='<%# Eval("Fk_TrAssetRegistration") %>' runat="server" />
                            <asp:Label ID="txtAssetRegristation" Width="80%" runat="server" Text='<%# Eval("AssetRegistrationName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Asset Registration Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAssetCode" Width="80%" runat="server" Text='<%# Eval("AssetRegistrationCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                    <ItemTemplate>
                            <asp:Label ID="txtQuantityPlan" Width="80%" runat="server" Text='<%# Bind("Quantity_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                    <ItemTemplate>
                            <asp:Label ID="lblUomName" Width="80%" runat="server" Text='<%# Bind("UomName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description SO" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionSO" Width="80%" runat="server" Text='<%# Bind("Description_SO") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery To" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfCustomerTo" Value='<%# Eval("Fk_CustomerTo") %>' runat="server" />
                            <asp:Label ID="txtCustomerTo" Width="80%" runat="server" Text='<%# Bind("CustomerToName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Destination Address" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDestination" Value='<%# Eval("Fk_Destination") %>' runat="server" />
                            <asp:Label ID="txtDestination" Width="80%" runat="server" Text='<%# Bind("Destination") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:TemplateField>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>
            </Columns>
        </asp:GridView>
        </div>
    </fieldset>
    <br />
    <asp:Button ID="btnInsertNewTrip" runat="server" Text="Insert New Trip" CssClass="Btn" />
    <br />
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn"  OnClick="btnSave_Click"/>
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" OnClick="btnBack_Click"/>
</asp:Content>