<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="SalesReturn_Add.aspx.vb" 
    Inherits="IBS.SalesReturn_Add" 
    MasterPageFile="~/MasterPage.Master"
    MaintainScrollPositionOnPostback="true" %>

<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>

<%@ Register 
    Assembly="TimePicker" 
    Namespace="MKB.TimePicker" 
    TagPrefix="cc1"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%--<script src=""http://ajax.googleapis.com/ajax/libs/jquery/1.11.2/jquery.min.js""><</script>--%>
    <script type="text/javascript">
        function getValue()
        {
            if ($('#<%=rbIsInsertAllItem.ClientID %> input[type=radio]:checked').val() == "Yes")
            {
                $("#hideQty").hide();
                $("#hidePartNum").hide();
                $("#hideItem").hide();
                $("#hideQuot").hide();
                $("#hideSO").hide();
                $("#hideItemName").hide();
                $("#hideDesc").hide();
                $("#hideWH").hide();
                $("#hideStatStock").hide();
            }
            else
            {
                $("#hideQty").show();
                $("#hidePartNum").show();
                $("#hideItem").show();
                $("#hideQuot").show();
                $("#hideSO").show();
                $("#hideItemName").show(); 
                $("#hideDesc").show();
                $("#hideWH").show();
                $("#hideStatStock").show();
            }
        }

        //pop up select customer from and customer to *start
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomer.aspx?src=sradd&ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
            __doPostBack(ctrl3, '');
        }

        //pop up select dn to *start
        function OpenPopupDeliveryNoteSalesReturn(ctrl1, ctrl2, ctrl3, ctrl4) {
            window.open(
                "PopUp/PopDeliveryNoteSalesReturn.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getDeliveryNoteSalesReturnValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl2, '');
        }

        function OpenPopupSalesOrderByDN(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopSalesOrderSalesReturn.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSalesOrderByDN(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl2, '');
        }


        function OpenPopupWarehouse(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getWarehouseGroupValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>

    <h2>Delivery - Sales Return - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

 <fieldset>
        <legend>Header Sales Return</legend>
        <br />

        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Sales Return Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:Label ID="lblSalesReturnCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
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
                    <b>Sales Return Date<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                   <asp:TextBox ID="txtSalesReturnDate" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtSalesReturnDate" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Return Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtReturnCode" Width="240px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Customer<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:TextBox ID="txtCustomer" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtCustomer_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomer" runat="server" Text="..." CssClass="Btn" Enabled="True"/>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Description</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescription" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ReadOnly="false"></asp:TextBox>
                </td>
            </tr>

        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail Sales Return</legend>
        <table width="100%">

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Delivery Note<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfDeliveryNoteHeader" runat="server" />
                    <asp:TextBox ID="txtDeliveryNoteHeader" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtDeliveryNoteHeader_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseDeliveryNoteHeader" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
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
                    <b>Description Delivery Note</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescriptionDN" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="50px"><b>Do You Want To Insert All Items?<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:RadioButtonList runat="server" ID ="rbIsInsertAllItem" RepeatDirection="Horizontal" AutoPostBack="false">
                        <asp:ListItem Text=" No"  Value="No"></asp:ListItem>
                        <asp:ListItem Text=" Yes" Value="Yes"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>

            
            <tr style="height:30px;vertical-align:middle;" id="hideSO">
                <td style="height: 30px; width: 197px;">
                    <b>Sales Order<font color="#FF0000" size="2"> * </font></b>
                    <asp:HiddenField ID="hfDeliveryNoteDetail" runat="server"  OnValueChanged="hfDeliveryNoteDetail_ValueChanged"/>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfSalesOrder" runat="server" />
                    <asp:TextBox ID="txtSalesOrder" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseSalesOrder" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hideQuot">
                <td style="height: 30px; width: 197px;">
                    <b>Sales Quotation Code<font color="#FF0000" size="2"></font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfSalesQuotation" runat="server" />
                    <asp:TextBox ID="txtSalesQuotationCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false" Enabled="false"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hideItemName">
                <td style="height: 30px; width: 197px;">
                    <b>Item Name<font color="#FF0000" size="2"></font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:TextBox ID="txtItemParentName" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hideItem">
                <td style="height: 30px; width: 197px;">
                    <b>Item Code<font color="#FF0000" size="2"></font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtItemParentCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hidePartNum">
                <td style="height: 30px; width: 197px;">
                    <b>Part Number<font color="#FF0000" size="2"></font></b>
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

            <tr style="height:30px;vertical-align:middle;" id="hideQty">
                <td style="height: 30px; width: 197px;">
                    <b>Quantity Return<font color="#FF0000" size="2"></font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtQuantity" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" Enabled="false" ></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hideDesc">
                <td style="height: 30px; width: 197px;">
                    <b>Description Return Detail</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescription_DetailSRD" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ReadOnly="false"></asp:TextBox>
                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;" id="hideWH">
                <td style="height: 30px; width: 197px;">
                    <b>Warehouse<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfWarehouse" runat="server" />
                    <asp:TextBox ID="txtWarehouse" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnBrowseWarehouse" runat="server" Text="..." CssClass="Btn" Enabled="true"/>
                </td>
            </tr>

            <%--<tr style="height:30px;vertical-align:middle;" id="hideStatStock">
                <td width="50px"><b>Stock Condition<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:RadioButtonList runat="server" ID ="rbStockCondition" RepeatDirection="Horizontal" AutoPostBack="false">
                        <asp:ListItem Text=" Good Stock"  Value="Good Stock"></asp:ListItem>
                        <asp:ListItem Text=" Bad Stock" Value="Bad Stock"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>--%>

            <tr><td></td></tr>
            <tr>
                <td>
                    <asp:Button ID="btnAddDetail" runat="server" Text="Add Items" CssClass="Btn" />
                </td>
            </tr>
        </table>
        <br />

        <legend id="ItemList" runat="server">List Of Sales Return</legend>
        <asp:GridView ID="gvDN" runat="server" 
            Width="100%" 
            ShowFooter="True" 
            AutoGenerateColumns="False" 
            HorizontalAlign="Center" 
            EmptyDataText="No Data Seleted" 
            OnRowEditing="gvDN_RowEditing" 
            OnRowUpdating="gvDN_RowUpdating" 
            OnRowDeleting="gvDN_RowDeleting"
            OnRowCancelingEdit="gvDN_RowCancelingEdit">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>

                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDeliveryNoteHeader" runat="server" Value='<%# Eval("Fk_TrDeliveryNoteHeader") %>'  />
                        <asp:HiddenField ID="hfDeliveryNoteDetail" runat="server" Value='<%# Eval("Fk_TrDeliveryNoteDetail") %>'  />
                        <asp:Label ID="lblDeliveryNoteCode" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Purchase Order" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblDescriptionDN" runat="server" Text='<%# Bind("Description_DetailDN") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrder" runat="server" Value='<%# Eval("Fk_TrSalesOrderHeader") %>'  />
                        <asp:Label ID="lblSalesOrderCode" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Quotation Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesQuotation" runat="server" Value='<%# Eval("Fk_TrSalesQuotationHeader") %>'  />
                        <asp:Label ID="lblSalesQuotationCode" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfItem" runat="server" Value='<%# Eval("Fk_MsItem") %>'  />
                        <asp:Label ID="lblItemParentName" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblItemParentCode" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Part Number" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblPartNumber" runat="server" Text='<%# Bind("PartNumber") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity Return" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtQuantityEdit" Width="95%" runat="server" Text='<%# Eval("Quantity") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Return Detail" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblDescription_DetailSRD" runat="server" Text='<%# Bind("Description_DetailSRD") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDescription_DetailSRDEdit" Width="95%" runat="server"  Text='<%# Eval("Description_DetailSRD") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfWarehouse" runat="server" Value='<%# Eval("Fk_MsWarehouse") %>'  />
                        <asp:Label ID="lblWarehouse" runat="server" Text='<%# Bind("WarehouseName") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfWarehouseEdit" runat="server" Value='<%# Eval("Fk_MsWarehouse") %>'/>
                        <asp:TextBox ID="txtWarehouseEdit" Width="100px"  runat="server" CssClass="Txt" Text='<%# Eval("WarehouseName") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowseWarehouseEdit" runat="server" Text="..." CssClass="Btn" Enabled="true"/>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <%--<asp:TemplateField HeaderText="Stock Condition" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:Label ID="lblStockCondition" runat="server" Text='<%# Bind("StockCondition") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfStockConditionEdit" Value='<%# Eval("StockCondition") %>' runat="server" />
                            <asp:DropDownList ID="ddlStockConditionEdit" runat="server" CssClass="ComboBox" AutoPostBack="false" Text='<%# Eval("StockCondition") %>' TabIndex="1" Width="100px">
                                <asp:ListItem Selected="True">Good Stock</asp:ListItem>
                                <asp:ListItem>Bad Stock</asp:ListItem>
                            </asp:DropDownList>
                    </EditItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="30px" />
                </asp:TemplateField>--%>

                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <EditItemTemplate>
                        <asp:LinkButton ID="lbUpdate" runat="server" CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                            <asp:LinkButton ID="lbCancel" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                    </EditItemTemplate>
                      
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                    </ItemTemplate>
                     <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="30px" />
                </asp:TemplateField>


                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="30px"></ItemStyle>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>

    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>