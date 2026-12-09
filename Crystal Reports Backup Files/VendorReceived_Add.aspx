<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="VendorReceived_Add.aspx.vb" Inherits="IBS.VendorReceived_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupSupplier(ctrl1, ctrl2) {
        window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getSupplierValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }

    function OpenPopupPlant(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        
    }

    function OpenPopupCurrency(ctrl1, ctrl2) {
        window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;

    }

    //function OpenPopupPurchaseOrderVR(ctrl1, ctrl2) {
    //    window.open("PopUp/PopPurchaseOrderVR.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}
    //function getPurchaseOrderVRValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;

    //}

    //function OpenPopupGoodReceipt(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7) {
    //    window.open("PopUp/PopGoodReceipt.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7,
    //        "List",
    //        "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}
    //function getGoodReceiptValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, val1, val2, val3, val4, val5, val6, val7) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //    document.getElementById(ctrl3).value = val3;
    //    document.getElementById(ctrl4).value = val4;
    //    document.getElementById(ctrl5).value = val5;
    //    document.getElementById(ctrl6).value = val6;
    //    document.getElementById(ctrl7).value = val7;
        
    //}

    function OpenPopupGoodReceiptVR(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
        window.open("PopUp/PopGoodReceiptVR.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5,
            "List",
            "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getGoodReceiptVRValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        document.getElementById(ctrl5).value = val5;
        __doPostBack(ctrl5, '');

    }
    </script>
    <h2>
        Finance & Accounting - Invoice Vendor Received - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Vendor Received Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtvrcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Vendor Received Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtvrdate" MaxLength="50" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtvrdate" />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Type Receipt<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 237px">
                                <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true">
                        <asp:ListItem Text="Invoice" Selected="True" Value="1"></asp:ListItem>
                       <%-- <asp:ListItem Text="Other" Value="2"></asp:ListItem>--%>
                    </asp:RadioButtonList>
                            </td>
            </tr>
             <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantWeight" runat="server" />
                            <asp:TextBox ID="txtplantweight" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowsePlantWeight" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Currency<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfCurrencyVR" runat="server" />
                                <asp:TextBox ID="txtCurrencyVR" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnBrowseCurrencyVR" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Value Currency<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtcurrencyvalue" MaxLength="50" Width="150px" runat="server" CssClass="Txt" OnTextChanged="txtcurrencyvalue_TextChanged" AutoPostBack ="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                                TargetControlID="txtcurrencyvalue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Supplier<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                  <%--   <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>--%>
                                <asp:HiddenField ID="hfrvsupplier" runat="server"  />
                                <asp:TextBox ID="txtvrsupplier" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtvrsupplier_TextChanged"></asp:TextBox>
                                <asp:Button ID="BtnBrowsevrsupplier" runat="server" Text="..." 
                        CssClass="Btn" />
                             <%--</ContentTemplate>
                    </asp:UpdatePanel>--%>
                            </td>
            </tr>
             <tr style="height: 30px; vertical-align: middle;" id="paymentterm" runat="server" visible="false">
                <td width="150px">
                    <b>Term Type<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtTermType" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Due Date</b>
                </td>
                <td>
                    <asp:TextBox ID="txtduedate" MaxLength="50" Width="150px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>
           <%-- <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Price<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtprice" MaxLength="50" Width="150px" runat="server" CssClass="Txt" OnTextChanged="txtprice_TextChanged" AutoPostBack ="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txtprice" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Qty<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtqty" MaxLength="50" Width="150px" runat="server" CssClass="Txt" AutoPostBack ="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                TargetControlID="txtqty" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Value<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtvalue" MaxLength="50" Width="150px" runat="server" CssClass="Txt" AutoPostBack ="true" OnTextChanged="txtvalue_TextChanged"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                TargetControlID="txtvalue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>--%>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Total Received</b>
                </td>
                <td>
                    <asp:TextBox ID="txttotalreceive" MaxLength="50" Width="150px" runat="server" CssClass="Txt" enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txttotalreceive" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>     
    
    <br />

    <fieldset>
                    <legend>Detail Invoice</legend>
                    <br />
                    <table width="100%">
                        
                        <tr>
<%--                             <td style="width: 134px; height: 32px;">
                                <b>Good Receipt <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 304px; height: 32px;">
                            <asp:HiddenField ID="hfgrinvoice" runat="server" />
                            <asp:TextBox ID="txtgrinvoice" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                            </td>--%>

                            <td style="width: 169px">
                                <b>Invoice Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 237px">
                                <asp:TextBox ID="txtinvoicecode" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            </td>

                            <td style="width: 140px">
                                <b>Invoice Date<font color="#FF0000" size="2">*</font></b>
                            
                            </td>
                            <td>
                                <asp:TextBox ID="txtinvoicename" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                             <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtinvoicename" />
                            </td>
                        </tr>
                        <tr>

                            <td style="width: 169px">
                                <b>Faktur Pajak<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 237px">
                                <asp:TextBox ID="txtfaktur" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            </td>
                            
                            
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddInvoice" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvInvoice" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvInvoice_RowEditing"
                            OnRowDeleting="gvInvoice_RowDeleting" OnRowDataBound="gvInvoice_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Good Receipt" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfGrInvoice" runat="server" Value='<%# Eval("Fk_GoodReceiptInvoice") %>'  />
                                        <asp:Label ID="lblGrInvoice" runat="server" Text='<%# Bind("GoodReceiveCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvInvoice" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Invoice Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblinvoicecode" runat="server" Text='<%# Bind("InvoiceCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvInvoice" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Invoice Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblinvoicename" runat="server" Text='<%# Bind("InvoiceDate", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvInvoice" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Faktur Pajak" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfakturpajak" runat="server" Text='<%# Bind("FakturPajak") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvInvoice" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit"
                                            Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
     <br /> 

     <fieldset>
                    <legend>Detail Good Receipt</legend>
                    <br />
                    <table width="100%">

                        <tr>
                            <td style="width: 134px; height: 32px;">
                                <b>Good Receipt <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 304px; height: 32px;">
                            <asp:HiddenField ID="hfgr" runat="server" />
                            <asp:TextBox ID="txtgr" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseGoodsR" runat="server" Text="..." CssClass="Btn" />
                            </td>
                            
                             <td style="width: 140px; height: 32px;">
                                <b>Purchase Order<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 304px; height: 32px;">
                            <asp:HiddenField ID="hfpo" runat="server" />
                            <asp:TextBox ID="txtpo" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            </td>
                        </tr>

                        <tr>
                            <td width="150px">
                    <b>Total Amount<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="pointer-events:none;">
                    <asp:TextBox ID="txtamount" MaxLength="50" Width="150px" runat="server" CssClass="Txt" visibility="visible" OnTextChanged="txtamount_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtamount" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Panel ID="Panel1" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvItem_RowEditing"
                            OnRowDeleting="gvItem_RowDeleting" OnRowDataBound="gvItem_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Invoice Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblgrinvoicecode" runat="server" Text='<%# Bind("InvoiceGRCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Good Receipt" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfgr" runat="server" Value='<%# Eval("Fk_GoodReceipt") %>'  />
                                        <asp:Label ID="lblGoodReceiveCode" runat="server" Text='<%# Bind("GoodReceiveCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Purchase Order" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfpo" runat="server" Value='<%# Eval("Fk_PurchaseOrder") %>'  />
                                        <asp:Label ID="lblPurchaseOrderCode" runat="server" Text='<%# Bind("PurchaseOrderCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Amount" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAmount" runat="server" Text='<%# Eval("TotalAmount", "{0:0,0}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit"
                                            Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>

    <br />

    <fieldset id="ItemList2" runat="server" visible="false">
        <legend id="ItemList" runat="server">List Of Item</legend>
        <asp:GridView ID="GridView1" runat="server" Width="100%"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" 
                                    Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="GR Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblDNCode" runat="server" 
                                    Text='<%# Bind("GoodReceiveCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfDNCodeEdit" 
                                    Value='<%# Eval("Fk_GoodReceipt") %>' runat="server" />
                                <asp:Label ID="txtDNCodeEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("GoodReceiveCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PO Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblPurchaseOrder" runat="server" 
                                    Text='<%# Bind("PurchaseOrderCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfSalesOrderEdit" 
                                    Value='<%# Eval("Fk_PurchaseOrder") %>' runat="server" />
                                <asp:Label ID="txtPurchaseOrderEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("PurchaseOrderCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfItemEdit" Value='<%# Eval("Fk_PurchasePart") %>' 
                                    runat="server" />
                                <asp:Label ID="txtItemEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("PurchasePartName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                       
                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" 
                                    Text='<%# Bind("Qtygr") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtQuantityEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Qtygr") %>'
                                    ></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>

                      <asp:TemplateField HeaderText="Unit" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblUOM" runat="server" 
                                    Text='<%# Bind("UoMCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfSalesOrderEdit" 
                                    Value='<%# Eval("FkUOM") %>' runat="server" />
                                <asp:Label ID="txtSalesOrderEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("UoMCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                       


                        <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblPrice" runat="server" 
                                        Text='<%# Bind("Price", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtPriceEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Price", "{0:n2}") %>' 
                                   ></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblValue" runat="server" 
                                        Text='<%# Bind("Value", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtValueEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Value", "{0:n2}") %>' 
                                    ></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Sub Total" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="lblSubTotal" runat="server" 
                                    Text='<%# Bind("SubTotal", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtSubTotalEdit" Width="95%" runat="server" 
                                    Text='<%# Eval("SubTotal", "{0:n2}") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:TemplateField>

                    </Columns>
                </asp:GridView>
    </fieldset>
    <br />      

     <table width="100%">

         <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 55px;"><b>Cheklist PO</b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:CheckBox ID="chkPO" runat="server" />
                </td>
                
            </tr>

           <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 55px;"><b>Cheklist Invoice</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;">
             
                    <asp:CheckBox ID="chkInvoice" runat="server" />
             
                </td>
            
             </tr>

          <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 55px;"><b>Checlist SJ / Faktur Pajak</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;">
             
                    <asp:CheckBox ID="chkSJ" runat="server" />
             
                </td>
             
             </tr>

          <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 55px;"><b>Checlist Good Receive</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;">
             
                    <asp:CheckBox ID="chkGR" runat="server" />
             
                </td>
             
             </tr>
         </table>

    <br />

    <table width="100%">

         <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Subtotal<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:TextBox ID="txtSubtotalHeader" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
                
            </tr>

           <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>PPN<font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:TextBox ID="txtPPN" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtPPN_TextChanged"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID="txtPPN" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
             <td style="height: 30px; width: 33px;"><b> % - </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtPPNValue" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                TargetControlID="txtPPNValue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
            
             </tr>

          <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:TextBox ID="txtGrandTotal" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                TargetControlID="txtGrandTotal" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
             
             </tr>
         </table>
     <%--<tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Complete<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    
    <asp:CheckBox ID="chkcomplete" runat="server" OnCheckedChanged ="chkcomplete_CheckedChanged" AutoPostBack="true"/>
                </td>
            </tr>

    <br /> --%>
    <br /> 
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    <%--&nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Btn" />--%>
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>