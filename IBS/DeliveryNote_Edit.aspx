<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="DeliveryNote_Edit.aspx.vb" 
    Inherits="IBS.DeliveryNote_Edit"
    MasterPageFile="~/MasterPage.Master" 
    %>

<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" 
    %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script src="Scripts/jquery.dynDateTime.min.js" type="text/javascript"></script>
    <script src="Scripts/calendar-en.min.js" type="text/javascript"></script>
    <link href="CSS/calendar-blue.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        //bissmillah
        $(document).ready(function () {
            $("#<%=txtDeliveryNoteDate.ClientID %>").dynDateTime({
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

        //pop tirp plan
        function OpenPopupTripPlan(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopDeliverySchedulePlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }

        function getDeliverySchedulePlanValues(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop wh plan *end

        //pop item and asset
        function OpenPopupItemAndAsset(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopItemAndAsset_DeliveryNote.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1500,height=400");
            return false;
        }

        function getItemAndAssetValues(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop item and asset


        //pop WH Stock
        function OpenPopupWarehouseStock(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopWarehoueStock_DeliveryNote.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getWarehouseStockValues(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop WH Stock

        //pop up driver plan *start
        function OpenPopupDriver(ctrl1, ctrl2) {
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
        function OpenPopupVehicle(ctrl1, ctrl2) {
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

        //pop destination *start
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
        //pop destination *end
    </script>

    <h2>Delivery - Delivery Note - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
        <legend>Header Delivery Note</legend>
        <br />
        <table width="100%" style="width: 930px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Delivery Note Code</b></td>
                <td style="width: 50px">
                    <asp:Label ID="txtDeliveryNoteCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" style="margin-left: 0">&nbsp;&nbsp;[Auto Generate By System]</asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Delivery Type <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:RadioButtonList runat="server" ID ="rbDeliveryType" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbDeliveryType_SelectedIndexChanged">
                        <asp:ListItem Text=" Internal"  Value="Internal"></asp:ListItem>
                        <asp:ListItem Text=" Eksternal" Value="Eksternal"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Trip Plan <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfDeliveryPlanDetailTrip" runat="server" OnValueChanged="hfDeliveryPlanDetailTrip_ValueChanged"/>
                    <asp:TextBox ID="txtDeliveryPlan" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDeliveryPlan" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Plant <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfBranch" runat="server" />
                    <asp:Label ID="lblBranchCode" Width="261px" runat="server" CssClass="LblNoWidth" Height="19px"></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Trip No <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:TextBox ID="txtTripNo" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Customer Name <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:TextBox ID="txtCustomer" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Destination <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfDestination" runat="server"></asp:HiddenField>
                    <asp:TextBox ID="txtDestination" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="240px"></asp:TextBox>
                    <asp:Button ID="btnBrowseDestination" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            
            <tr id="DNDate" runat="server" style="height:30px;vertical-align:middle;pointer-events:none;">
                <td style="width: 10px"><b>Delivery Note Date <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                      <asp:TextBox ID="txtDeliveryNoteDate" Width="240px" runat="server" CssClass="Txt" autocomplete="off"></asp:TextBox>
                     <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDeliveryNoteDate" />
                 <%--   <asp:TextBox ID="txtDeliveryNoteDate" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <img src="calender.png" />--%>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Driver Name <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfDriver" runat="server" />
                    <asp:TextBox ID="txtDriverName" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDriver" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Vehicle Code <span style="color: Red">*</span></b></td>
                <td style="width: 50px">
                    <asp:HiddenField ID="hfVehicle" runat="server" />
                    <asp:TextBox ID="txtVehicleCode" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseVehicle" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 10px"><b>Description</b></td>
                <td style="width: 50px">
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="240px"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail Delivery Note</legend>
        <br />
        <table width="100%" style="width: 920px">

            <tr id="Tr1" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Select Item/Asset <span style="color: Red">*</span></b></td>
                <td id="td_SelectItemAsset" runat="server" style="width: 460px">
                    <asp:HiddenField ID="hfDeliveryPlanDetailItem" runat="server" OnValueChanged="hfDeliveryPlanDetailItem_ValueChanged"/>
                    <asp:TextBox ID="txtItemAndAsset" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <asp:Button ID="btnBrowseItemAndAsset" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="width: 400px"><b>Types Of Purpose <span style="color: Red">*</span></b></td>
                <td id="td_TypesOfPurpose" style="width: 460px; pointer-events: none;">
                    <asp:TextBox ID="txtTypesOfPurpose" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr2" style="height: 32px; vertical-align: middle; pointer-events: none;" runat="server">
                <td style="width: 400px"><b>Sales Order</td>
                <td id="td_SalesOrder" runat="server" runat="server" style="width: 460px;  opacity: 1;">
                    <asp:TextBox ID="txtSalesOrderCode" Width="240px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Write Off Sales</b></td>
                <td id="td_WOSales" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtWriteOffCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr3" style="height: 32px; vertical-align: middle; pointer-events: none;" runat="server">
                <td style="width: 400px"><b>Description SO</b></td>
                <td id="td_DescSO" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtDescriptionSO" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="240px"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Description WO Sales</b></td>
                <td id="td_DescWO" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtDescriptionWOSales" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="240px"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr4" style="height: 32px; vertical-align: middle; pointer-events: none;" runat="server">
                <td style="width: 400px"><b>Warehouse</b></td>
                <td id="td_Warehouse" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtWarehouse" Width="240px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Delivery Note</b></td>
                <td id="td_DN" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtDeliveryNoteCode_DND" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr6" style="height: 32px; vertical-align: middle; pointer-events: none;" runat="server">
                <td style="width: 400px"><b>Item Name</b></td>
                <td id="td_ItemName" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtItemName" Width="240px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Asset Name</b></td>
                <td id="td_AssetName" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtAssetName" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr7" style="height: 32px; vertical-align: middle; pointer-events: none;" runat="server">
                <td style="width: 400px"><b>Sales Quotation Code</b></td>
                <td id="td_SalesQuot" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtSalesQuotationCode" Width="240px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Asset Mutation Code</b></td>
                <td id="td_AssetMutCode" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtAssetMutationCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr8" style="height: 32px; vertical-align: middle; pointer-events: none;" runat="server">
                <td style="width: 400px"><b>Item Code</b></td>
                <td id="td_ItemCode" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtItemCode" Width="240px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Asset Code</b></td>
                <td id="td_AssetCode" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtAssetCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr5" style="height: 32px; vertical-align: middle; " runat="server">
                <td style="width: 400px"><b>Select Warehouse FG <span style="color: Red">*</span></b></td>
                <td id="td_WarehouseFG" runat="server" style="width: 460px">
                    <asp:HiddenField  ID="hfWarehouseStock" runat="server"/>
                    <asp:TextBox ID="txtWarehouseFG" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <asp:Button ID="btnBrowseWarehouseFG" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="width: 400px"><b>Exchange Quantity <span style="color: Red">*</span></b></td>
                <td id="td_Qty" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtExchangeQuantity" Width="110px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <b><asp:Label ID="lblUOMName" runat="server">Unit</asp:Label></b>
                </td>
            </tr>

            <tr id="Tr9" style="height: 32px; vertical-align: middle; " runat="server">
                <td style="width: 400px"></td>
                <td style="width: 460px">
                    
                </td>

                <td style="width: 400px"><b>Remark</b></td>
                <td id="td_Remark" runat="server" style="width: 460px">
                    <asp:TextBox ID="txtRemark" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="240px"></asp:TextBox>
                </td>
            </tr>
        </table>

        <br />
        <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Item</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: 150px">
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
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="20px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="20px" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Types Of Purpose" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDeliveryPlanDetailItem" runat="server" Value='<%# Eval("Fk_TrDeliveryPlanDetailItem") %>' />
                            <asp:Label ID="txtTypesOfPurpose" Width="80%" runat="server" Text='<%# Bind("TypesOfPurpose") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtWarehouse" Width="80%" runat="server" Text='<%# Bind("WarehouseName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtSalesOrder" Width="80%" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Write Off Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtWwriteOff" Width="80%" runat="server" Text='<%# Bind("Code_WriteOff") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Mutation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtMutationCode" Width="80%" runat="server" Text='<%# Bind("Code_AssetMutation") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtDeliveryNoteCode_DND" Width="80%" runat="server" Text='<%# Bind("DeliveryNoteCode_DND") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Quotation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtSalesQuotationCode" Width="80%" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description SO" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionSO" Width="80%" runat="server" Text='<%# Bind("Description_SO") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Parent Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtItemCode" Width="80%" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Asset Registration Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtAssetRegristation" Width="80%" runat="server" Text='<%# Eval("AssetRegistrationName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Asset Registration Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtAssetCode" Width="80%" runat="server" Text='<%# Eval("AssetRegistrationCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Exchange Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" Visible="true">
                    <ItemTemplate>
                        <asp:Label ID="txtExchangeQuantity" Width="80%" runat="server" Text='<%# Bind("Exchange_Quantity") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="lblUomName" Width="80%" runat="server" Text='<%# Bind("UomName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse FG" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfWarehouseStock" runat="server" Value='<%# Eval("Fk_WarehouseStock") %>' />
                            <asp:Label ID="txtWarehouseFG" Width="80%" runat="server" Text='<%# Bind("WarehouseFG") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remark" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtRemark" Width="80%" runat="server" Text='<%# Bind("Remark") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" />
                </asp:TemplateField>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px" Visible="true">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px" Visible="true">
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
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;
    &nbsp;
    &nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
