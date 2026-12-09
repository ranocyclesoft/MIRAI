<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    MasterPageFile="~/MasterPage.Master"
    CodeBehind="DeliverySchedulePlan_Add.aspx.vb" 
    Inherits="IBS.DeliverySchedulePlan_Add" 
    MaintainScrollPositionOnPostback="true"%>
<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>
<%@ Register 
    Assembly="TimePicker" 
    Namespace="MKB.TimePicker" 
    TagPrefix="cc1"%>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        //pop up sales order *start
        function OpenPopupSalesOrder(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopSalesOrder.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSalesOrderValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop up sales order *end

        //pop select item *start
        function OpenPopupItemBySalesOrder(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
            window.open(
                "PopUp/PopItemBySalesOrder.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemBySalesOrder(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
            document.getElementById(ctrl3).value = val4;
            document.getElementById(ctrl4).value = val5;
        }
        //pop select item *end

        //pop up select customer from and customer to *start
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
        }
        //pop up select customer from and customer to *end

        //pop up driver plan *start
        function OpenPopupDriverPlan(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopDriver.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getDriverGroupValue(ctrl1, ctrl2, val1, val2) {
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

        function getVehicleValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        //pop up vehicle plan *end

        function OpenPopupDestination(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomerDeliveryAddress.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerDeliveryAddressValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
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
        <br />

        <table width="100%" style="width: 930px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Delivery Plan Code</b></td>
                <td style="width: 50px">
                    <asp:Label ID="txtDeliveryPlanCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 50px"><b>Delivery Plan Date</b></td>
                <td style="width: 50px  "><asp:Label ID="txtDeliveryPlanDate" Width="261px" runat="server" CssClass="LblNoWidth" Height="19px">[Auto Generate By System]</asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="50px"><b>Delivery Type<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:RadioButtonList runat="server" ID ="rbDeliveryType" RepeatDirection="Horizontal" AutoPostBack="false">
                        <asp:ListItem Text=" Internal" Selected="True" Value="Internal"></asp:ListItem>
                        <asp:ListItem Text=" Eksternal" Value="Eksternal"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Description</b></td>
                <td style="width: 50px">
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="300" ></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail</legend>

        <table width="100%" style="width: 920px">

            <tr id="Tr1a" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Trip No <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtTripNo_Plan" Width="100px"  runat="server" CssClass="Txt" Type="number"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>KM Plan <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtKM_Plan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr1" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Sales Order <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfSalesOrder" runat="server" />
                    <asp:TextBox ID="txtSalesOrder" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtSalesOrder_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseSalesOrder" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="width: 400px"><b>Fuel Liter Plan <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtFuel_LiterPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>
            
            <tr id="Tr2" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px" rowspan="4">
                    <b>Description SO</b>
                </td>
                <td style="width: 332px" rowspan="4">
                    <asp:TextBox ID="txtDescriptionSO" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="277px" ReadOnly="true"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Fuel Price Plan <span style="color: Red">*</span></b></td>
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

            <tr id="Tr3" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Price Trip Plan <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TripPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TripPlan" 
                        runat="server" 
                        TargetControlID="txtPrice_TripPlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr4" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Price Toll Plan <span style="color: Red">*</span></b></td>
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

            <tr id="Tr5" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Price Fee Plan <span style="color: Red">*</span></b></td>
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

            <tr id="Tr6" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Select Item <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:HiddenField ID="hfSalesOrderDetail" runat="server" />
                    <asp:TextBox ID="txtItem" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnItem" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                </td>

                <td style="width: 400px"><b>Price Coolie Plan <span style="color: Red">*</span></b></td>
                <td style="width: 332px">
                    <asp:TextBox ID="txtPrice_CooliePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_CooliePlan" 
                        runat="server" 
                        TargetControlID="txtPrice_CooliePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />  
                </td>
            </tr>

            <tr id="Tr7" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Quantity Plan <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtQuantityPlan" Width="70px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Price PJR Plan <span style="color: Red">*</span></b></td>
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

            <tr id="Tr8" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Customer From <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfCustomerFrom" runat="server" />
                    <asp:TextBox ID="txtCustomerFrom" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomerFrom" runat="server" Text="..." CssClass="Btn"  />
                </td>

                <td style="width: 400px"><b>Price Tenure Plan <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TenurePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TenurePlan" 
                        runat="server" 
                        TargetControlID="txtPrice_TenurePlan" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr9" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Customer To <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfCustomerTo" runat="server" />
                    <asp:TextBox ID="txtCustomerTo" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="true"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Price Waste Plan <span style="color: Red">*</span></b></td>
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

            <tr id="Tr10" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Destination Address <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfDestination" runat="server" />
                    <asp:TextBox ID="txtDestination" Width="240px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnBrowseDestination" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="width: 400px"><b>Price Assist Plan <span style="color: Red">*</span></b></td>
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

            <tr id="Tr11" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Driver Plan <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfDriverPlan" runat="server" />
                    <asp:TextBox ID="txtDriverPlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <asp:Button ID="btnBrowseDriverPlan" runat="server" Text="..." CssClass="Btn"  />
                </td>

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

            <tr id="Tr12" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Vehicle Plan <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfVehiclePlan" runat="server" />
                    <asp:TextBox ID="txtVehiclePlan" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnBrowseVehiclePlan" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="width: 400px" rowspan="4">
                    <b>Description Detail</b>
                </td>
                <td style="width: 277px" rowspan="4">
                    <asp:TextBox ID="txtDescriptionDetail" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="242px" ></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr13" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Delivery Date <span style="color: Red">*</span></b></td>
                    <td style="width: 460px">
                        <asp:TextBox ID="txtDeliveryDate" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDeliveryDate" />
                    </td>
            </tr>

            <tr id="Tr14" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Start Time</b></td>
                <td style="width: 460px">&nbsp;&nbsp;&nbsp;
                    <cc1:TimeSelector 
                        ID="tsStartTime" 
                        runat="server" 
                        style="margin-bottom: 0px" 
                        BorderColor="Silver" 
                        Date="" 
                        Hour="0" 
                        Minute="0" 
                        Second="0" 
                        SelectedTimeFormat="TwentyFour" 
                        AllowSecondEditing="true" 
                        Height="26px" 
                        Width="150px">
                     </cc1:TimeSelector>
                </td>
            </tr>

            <tr id="Tr15" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Finish Time</b></td>
                <td style="width: 460px">&nbsp;&nbsp;&nbsp;
                    <cc1:TimeSelector 
                        ID="tsFinishTime" 
                        runat="server" 
                        style="margin-bottom: 0px" 
                        BorderColor="Silver" 
                        Date="" 
                        Hour="0" 
                        Minute="0" 
                        Second="0" 
                        SelectedTimeFormat="TwentyFour" 
                        AllowSecondEditing="true" 
                        Height="26px" 
                        Width="150px">
                     </cc1:TimeSelector>
                </td>
            </tr>

        </table>
        
        <br />
        <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />

    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Trip</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: auto">
        <asp:GridView ID="gvItem"
            runat="server"
            Width="3500px"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvItem_RowEditing"
            OnRowDeleting="gvItem_RowDeleting"
            Height="141px">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Trip No" ItemStyle-CssClass="GvItem" ItemStyle-Width="175px">
                    <ItemTemplate>
                            <asp:Label ID="txtTripNo_Plan" Width="80%" runat="server" Text='<%# Bind("TripNo_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="175px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrder" Value='<%# Eval("Fk_TrSalesOrderHeader") %>' runat="server" />
                            <asp:Label ID="txtSalesOrder" Width="80%" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrderDetail" Value='<%# Eval("Fk_SalesOrderDetail") %>' runat="server" />
                        <asp:HiddenField ID="hfItem" Value='<%# Eval("Fk_MsItem") %>' runat="server" />
                            <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description SO" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionSO" Width="80%" runat="server" Text='<%# Bind("DescriptionSo") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtQuantity" Width="80%" runat="server" Text='<%# Bind("Quantity_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer From" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfCustomerFrom" Value='<%# Eval("Fk_CustomerFrom") %>' runat="server" />
                            <asp:Label ID="txtCustomerFrom" Width="80%" runat="server" Text='<%# Bind("CustomerFromName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer To" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfCustomerTo" Value='<%# Eval("Fk_CustomerTo") %>' runat="server" />
                            <asp:Label ID="txtCustomerTo" Width="80%" runat="server" Text='<%# Bind("CustomerToName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Destination Address" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDestination" Value='<%# Eval("Fk_Destination") %>' runat="server" />
                            <asp:Label ID="txtDestination" Width="80%" runat="server" Text='<%# Bind("Destination") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Driver Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDriverPlan" Value='<%# Eval("Fk_DriverPlan") %>' runat="server" />
                            <asp:Label ID="txtDriverPlan" Width="80%" runat="server" Text='<%# Bind("DriverPlanName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Vehicle Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfVehiclePlan" Value='<%# Eval("Fk_VehiclePlan") %>' runat="server" />
                            <asp:Label ID="txtVehiclePlan" Width="80%" runat="server" Text='<%# Bind("VehiclePlanName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <%--<asp:HiddenField ID="hfQuotation" Value='<%# Eval("Fk_TrSalesQuotationHeader") %>' runat="server" />--%>
                            <asp:Label ID="txtDeliveryDate" Width="80%" runat="server" Text='<%# Bind("Delivery_Date") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Start Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtStartTime" Width="80%" runat="server" Text='<%# Bind("StartTime_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Finish Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="175px">
                    <ItemTemplate>
                            <asp:Label ID="txtFinishTime" Width="80%" runat="server" Text='<%# Bind("FinishTime_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="175px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="KM Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="175px">
                    <ItemTemplate>
                            <asp:Label ID="txtKMPlan" Width="80%" runat="server" Text='<%# Bind("KM_Plan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="175px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Fuel Liter Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtFuelLiterPlan" Width="80%" runat="server" Text='<%# Bind("Fuel_LiterPlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Fuel Price Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtFuelPricePlan" Width="80%" runat="server" Text='<%# Bind("Fuel_PricePlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Trip Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceTripPlan" Width="80%" runat="server" Text='<%# Bind("Price_TripPlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Toll Pan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceTollPlan" Width="80%" runat="server" Text='<%# Bind("Price_TollPlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Fee Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceFeePlan" Width="80%" runat="server" Text='<%# Bind("Price_FeePlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Coolie Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceCooliePlan" Width="80%" runat="server" Text='<%# Bind("Price_CooliePlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price PJR Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPricePJRPlan" Width="80%" runat="server" Text='<%# Bind("Price_PJRPlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Tenure Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceTenurePlan" Width="80%" runat="server" Text='<%# Bind("Price_TenurePlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Waste Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceWastePlan" Width="80%" runat="server" Text='<%# Bind("Price_WastePlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Assist Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceAssistPlan" Width="80%" runat="server" Text='<%# Bind("Price_AssistPlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Total Price Plan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtTotalPricePlan" Width="80%" runat="server" Text='<%# Bind("Total_PricePlan") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Detail" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionDetail" Width="80%" runat="server" Text='<%# Bind("DescriptionDetail") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="EDIT"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="100px"></ItemStyle>
                </asp:TemplateField>
                
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="DELETE"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="100px"/>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>
        </div>
    </fieldset>

    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
