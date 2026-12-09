<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="DeliveryNote_Add-old.aspx.vb" 
    Inherits="IBS.DeliveryNote_Add" 
    MasterPageFile="~/MasterPage.Master"
    MaintainScrollPositionOnPostback="true"%>

<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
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
            __doPostBack(ctrl3, '');
        }
        //pop up select customer from and customer to *end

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

        //pop up driver plan *start
        function OpenPopupDriverDN(ctrl1, ctrl2) {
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

        //pop up sales order *start
        function OpenPopupItem(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10) {
            window.open(
                "PopUp/PopItemDN.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8 + "&ctrl9=" + ctrl9 + "&ctrl10=" + ctrl10,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val4;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val5;
            document.getElementById(ctrl5).value = val6;
            document.getElementById(ctrl6).value = val6;
            document.getElementById(ctrl7).value = val7;
            document.getElementById(ctrl8).value = val8;
            document.getElementById(ctrl9).value = val9;
            document.getElementById(ctrl10).value = val10;
            __doPostBack(ctrl9, '');

        }
        //pop up sales order *end

        //pop up delivery schedule plan *start
        function OpenPopupDeliverySchedulePlan(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopDeliverySchedulePlan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1100,height=400");
            return false;
        }

        function getDeliverySchedulePlanValues(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
        //pop up delivery schedule plan *end
    </script>

    <h2>Delivery - Delivery Note - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <%--header form--%>
    <fieldset>
        <legend>Header Delivery Note</legend>
        <br />

        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px">
                    <b>Delivery Note Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="width: 447px">
                    <asp:Label ID="txtDeliveryNoteCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>

                <td style="height: 30px; width: 143px;">
                    <b>Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtDeliveryNoteDate" CssClass="LblNoWidth" runat="server" Width="180px">Automatic Date</asp:Label>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Select Trip Delivery Plan<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtDeliverPlanCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnDeliveryPlan" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="height: 30px; width: 143px;">
                    <b>Customer<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:TextBox ID="txtCustomer" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtCustomer_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomer" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Destination<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfDestination" runat="server" />
                    <asp:TextBox ID="txtDestination" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <asp:Button ID="btnBrowseDestination" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="height: 30px; width: 143px;">
                    <b>Trip No <font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtTripNo_DN" Width="100px"  runat="server" CssClass="Txt" Type="number"></asp:TextBox>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Driver<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfDriver" runat="server" />
                    <asp:TextBox ID="txtDriver" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <asp:Button ID="btnBrowseDriver" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="height: 30px; width: 143px;">
                    <b>Vehicle<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfVehicle" runat="server" />
                    <asp:TextBox ID="txtVehicle" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <asp:Button ID="btnBrowseVehicle" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>
            
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Description</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescription" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px"></asp:TextBox>
                </td>
         
                <td>
                    <div id="dppk" style="display: none"><asp:TextBox ID="txtDeliveryPlanPk" Width="0px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtDeliveryPlanPk_TextChanged" Height="16px"></asp:TextBox></div>
                </td>
            </tr>
   
        </table>
    </fieldset>
    <br /><br />
    <%--header form--%>

    <%--detail form--%>
    <fieldset>
        <legend>Detail Delivery Note</legend>
        <br />

        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Sales Order<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfSalesOrder" runat="server" />
                    <asp:TextBox ID="txtSalesOrder" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtSalesOrder_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseSalesOrder" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Description Sales Order</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescriptionSO" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Select Item<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:HiddenField ID="hfUom" runat="server" />
                    <asp:HiddenField ID="hfSalesOrderDetail" runat="server"  OnValueChanged="hfSalesOrderDetail_ValueChanged"/>
                    <asp:TextBox ID="txtItem" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnBrowseItem" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Sales Quotation Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfSalesQuotation" runat="server" />
                    <asp:TextBox ID="txtSalesQuotationCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Item Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtItemCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Part Number<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtPartNumber" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Exchange Quantity<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfCurrentQuantity" runat="server" />
                    <asp:TextBox ID="txtExchangeQuantity" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Remark</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtRemark" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td colspan="2">
                    <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
                </td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend id="ItemList" runat="server">List Of Item</legend>
        <br />

        <asp:GridView
            ID="gvItem"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="false"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvItem_RowEditing"
            OnRowDeleting="gvItem_RowDeleting"
            OnRowDataBound="gvItem_RowDataBound">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="15px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="65px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrder" runat="server" Value='<%# Eval("Fk_TrSalesOrderHeader") %>'  />
                        <asp:HiddenField ID="txtDescriptionSO" runat="server" Value='<%# Eval("DescriptionSO") %>'  />
                        <asp:Label ID="lblSalesOrderCode" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="65px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Quotation Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="65px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesQuotation" runat="server" Value='<%# Eval("Fk_TrSalesQuotationHeader") %>'  />
                        <asp:Label ID="lblSalesQquotationCode" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="65px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Items Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="65px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrderDetail" runat="server" Value='<%# Eval("Fk_TrSalesOrderDetail") %>'  />
                        <asp:HiddenField ID="hfUom" runat="server" Value='<%# Eval("Fk_MsUOM") %>'  />
                        <asp:HiddenField ID="hfItem" runat="server" Value='<%# Eval("Fk_MsItem") %>'  />
                        <asp:Label ID="lblItemParentCode" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="65px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Items Name" ItemStyle-CssClass="gvItem" ItemStyle-Width="150px">
                    <ItemTemplate>
                        <asp:Label ID="lblItemParentName" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="150px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Part Number" ItemStyle-CssClass="gvItem" ItemStyle-Width="60px">
                    <ItemTemplate>
                        <asp:Label ID="lblPartNumber" runat="server" Text='<%# Bind("PartNumber") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="60px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Exchange Quantity" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:Label ID="lblExchangeQuantity" runat="server" Text='<%# Bind("ExchangeQuantity") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="30px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remark" ItemStyle-CssClass="gvItem" ItemStyle-Width="150px">
                    <ItemTemplate>
                        <asp:Label ID="lblRemark" runat="server" Text='<%# Bind("Remark") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="150px" HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lblDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>
    </fieldset>
    <%--detail form--%>

    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
