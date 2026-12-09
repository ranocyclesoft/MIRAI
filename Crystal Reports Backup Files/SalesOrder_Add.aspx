<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalesOrder_Add.aspx.vb" Inherits="IBS.SalesOrder_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";
        
       
        function OpenPopupItemQuotation(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopItemQuotation.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemQuotationValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            //__doPostBack(ctrl3, '');
        }
             
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3, ctrl4) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&src=soadd", "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;

            __doPostBack(ctrl2, '');
        }

        function OpenPopupCurrency(ctrl1, ctrl2) {
            window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            //__doPostBack(ctrl2, '');
        }


        function OpenPopupSalesman(ctrl1, ctrl2) {
            window.open("PopUp/PopSalesman.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSalesmanValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            //__doPostBack(ctrl2, '');
        }


        function OpenPopupSalesQuotation(ctrl1, ctrl2) {
            window.open("PopUp/PopSalesQuotation.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSalesQuotationValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }

        function OpenPopupCustomerDelivery(ctrl1, ctrl2) {
            window.open("PopUp/PopCustomerDelivery.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerDeliveryValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

            //__doPostBack(ctrl2, '');
        }

        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

            //__doPostBack(ctrl2, '');
        }

        function OpenPopupApplication(ctrl1, ctrl2) {
            window.open("PopUp/PopApplication.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getApplicationValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

            //__doPostBack(ctrl2, '');
        }
    </script>
    <h2>Sales - Sales Order - New</h2>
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
                <td style="width: 155px"><b>Sales Order No</b></td>
                <td style="width: 388px"><asp:Label ID="txtSONo" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
                <td class="style3" style="width: 167px"><b>Sales Order Date</b></td>
                <td style="width: 361px"><asp:Label ID="txtSODate" Width="261px" runat="server" CssClass="LblNoWidth" Height="19px"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>PO No <span style="color: Red">*</span></b></td>
                <td style="width: 388px"><asp:TextBox ID="txtPONo" Width="240px" runat="server" CssClass="Txt"></asp:TextBox></td>
                     <td class="style3" style="width: 167px"><b>Currency<span style="color: Red">*</span></b></td>
                <td style="width: 361px">
                   <asp:HiddenField ID="hfCurrency" runat="server" />
                            <asp:TextBox ID="txtCurrency" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCurrency" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>Customer<span style="color: Red">*</span></b></td>
                <td style="width: 388px">
                   <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>--%>
                            <asp:HiddenField ID="hfCustomer" runat="server" />
                            <asp:TextBox ID="txtCustomer" Width="240px" runat="server" CssClass="Txt" OnTextChanged="txtCustomer_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseCustomer" runat="server" Text="..." CssClass="Btn" />
                       <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td class="style3" style="width: 167px"><b>Salesman<span style="color: Red">*</span></b></td>
                <td style="width: 361px">
                    <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>--%>
                            
                        <%--</ContentTemplate>
                    </asp:UpdatePanel>--%><asp:HiddenField ID="hfSalesman" runat="server" />
                            <asp:TextBox ID="txtSalesman" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnSalesman" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 145px;"><b>Payment Term <span style="color: Red">*</span></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 388px;"><asp:DropDownList ID="ddlPaymentTerm" runat="server" Width="255px" OnSelectedIndexChanged="ddlPaymentTerm_SelectedIndexChanged" AutoPostBack="true" Height="25px" Enabled="false">
                    <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                    <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                    <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                    <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                    </asp:DropDownList></td>
               
                
                 <td style="height: 30px; width: 145px;"><b>Term Days <span style="color: Red">*</span></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtTerm" Width="240px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtTerm" FilterType="Custom, Numbers" ValidChars="+-=/*(),." /></td>
            
            </tr>
             <tr style="height:30px;vertical-align:middle;" id="SalesMan" runat = "server">
                <td style="width: 155px"><b>Description</b></td>
                <td style="width: 388px">
                    <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>--%>
                            <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="300px" ></asp:TextBox>
                        <%--</ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                 
              
           
               
            </tr>

            
                                   
            </table>
    </fieldset>
    
    <br />
  
    <fieldset>
                <legend>Detail</legend>
                <table width="100%" style="width: 920px">
                    <tr id="Tr6" style="height: 32px; vertical-align: middle;" runat="server">
                        <td style="width: 234px">
                            <b>Quotation Code <span style="color: Red">*</span></b>
                        </td>
                        <td style="width: 460px">
                            <asp:HiddenField ID="hfQuotation" runat="server" />
                            <asp:TextBox ID="txtQuotation" Width="240px" runat="server" CssClass="Txt" OnTextChanged="txtQuotation_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnQuotation" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                        </td>
                        <td style="width: 175px">
                            <b>FG Name <span style="color: Red">*</span></b>
                        </td>
                        <td style="width: 332px">
                            <asp:HiddenField ID="hfItemDetail" runat="server" />
                            <asp:TextBox ID="txtItemNameDetail" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseItemDetail" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                        </td>
                    </tr>
                    <tr id="Tr1" style="height: 32px; vertical-align: middle;" runat="server">
                        <td style="width: 234px">
                            <b>Quantity <span style="color: Red">*</span></b>
                        </td>
                        <td style="width: 460px">
                            
                            <asp:TextBox ID="txtQtyDetail" Width="120px" runat="server" CssClass="Txt" OnTextChanged="txtQtyDetail_TextChanged" AutoPostBack="true"></asp:TextBox>
                            &nbsp<b>UOM <span style="color: Red">*</span></b>&nbsp;
                            <asp:HiddenField ID="hfUOM" runat="server" />
                            <asp:TextBox ID="txtUOM" Width="113px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnUOM" runat="server" Text="..." CssClass="Btn"/>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtQtyDetail" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                        </td>
                         <td style="width: 175px">
                            <b>Price <span style="color: Red">*</span></b>
                        </td>
                        <td style="width: 332px">
                            
                            <asp:TextBox ID="txtPriceDetail" Width="240px" runat="server" CssClass="Txt" OnTextChanged="txtPriceDetail_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txtPriceDetail" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                        </td>
                    </tr>
                     <tr id="Tr3" style="height: 32px; vertical-align: middle;" runat="server">
                        <td style="width: 234px">
                            <b>Discount</b>
                        </td>
                        <td style="width: 460px">
                            
                            <asp:TextBox ID="txtDiscountDetail" Width="45px" runat="server" CssClass="Txt" OnTextChanged="txtDiscountDetail_TextChanged" AutoPostBack="true"></asp:TextBox>&nbsp; % 
                            <asp:TextBox ID="txtDiscountValue" Width="157px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox> 
                             <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID="txtDiscountDetail" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            
                        </td>
                         <td style="width: 175px">
                            <b>Subtotal <span style="color: Red">*</span></b>
                        </td>
                        <td style="width: 332px">
                            
                            <asp:TextBox ID="txtSubtotalDetail" Width="240px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                TargetControlID="txtSubtotalDetail" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                        </td>
                    </tr>
                    <tr id="Tr5" style="height: 32px; vertical-align: middle;" runat="server">
                        <td style="width: 234px">
                            <b>Delivery Date <span style="color: Red">*</span></b>
  
                        </td>
                        <td style="width: 460px">
                            <asp:TextBox ID="txtDeliveryDate" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                           <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDeliveryDate" />
                            
                        </td>

                        <td style="width: 175px">
                            <b>Application <font color="#FF0000" size="2"> *</font></b></td>
                        <td style="width: 332px">
                            <asp:HiddenField ID="hfApplication" runat="server" />
                             <asp:TextBox ID="txtApplication" runat="server" CssClass="Txt" Width="240px" ></asp:TextBox>
                            <asp:Button ID="btnApplication" runat="server" Text="..." CssClass="Btn" />
                        </td>
                    </tr>
                    <tr id="Tr7" style="height: 32px; vertical-align: middle;" runat="server">
                        <td style="width: 234px">
                            <b>Delivery Address <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 460px">
                            <asp:HiddenField ID="hfDeliverySO" runat="server" />
                            <asp:TextBox ID="txtDeliverySO" Width="300px"  runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseDeliverySO" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                        </td>
                        <td style="width: 175px">
                            <b>Description</b></td>
                        <td style="width: 332px">
                            
                             <asp:TextBox ID="txtDescriptionDetail" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="300px" ></asp:TextBox>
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
        <legend>List Of Item</legend>
        <br />
       
                <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
                   OnRowEditing="gvItem_RowEditing" OnRowDeleting="gvItem_RowDeleting" OnRowCancelingEdit="gvItem_RowCancelingEdit">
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
                        <asp:TemplateField HeaderText="Quotation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfQuotation" Value='<%# Eval("Fk_TrSalesQuotationHeader") %>' runat="server" />
                                <asp:Label ID="txtQuotation" Width="80%" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="FG Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfItem" Value='<%# Eval("Fk_MsItem") %>' runat="server" />
                                <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemName") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="txtQty" Width="80%" runat="server" Text='<%# Eval("Quantity") %>'></asp:Label>
                            </ItemTemplate>
                           
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Unit" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                 <asp:HiddenField ID="hfUnitDetail" Value='<%# Eval("Fk_MsUOM") %>' runat="server" />
                                <asp:Label ID="txtUnitDetail" Width="80%" runat="server" Text='<%# Bind("UoMCode") %>'></asp:Label>
                            </ItemTemplate>
                           
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblPrice" runat="server" Text='<%# Bind("Price") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Discount (%)" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblDiscount" runat="server" Text='<%# Bind("Discount") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Subtotal" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblSubtotal" runat="server" Text='<%# Bind("SubTotal") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                                            
                        
                        <asp:TemplateField HeaderText="Delivery" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDelivery" runat="server" Text='<%# Bind("DeliverySalesOrder") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Delivery Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDeliveryDate" runat="server" Text='<%# Bind("DeliveryDate") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Application" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                  <asp:HiddenField ID="hfApplicationDetail" Value='<%# Eval("Fk_MsApplication") %>' runat="server" />
                                <asp:Label ID="txtApplicationDetail" Width="80%" runat="server" Text='<%# Bind("ApplicationName") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("DescriptionDetailSO") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                    </Columns>
                </asp:GridView>
        </fieldset>
         
    
    <br />
    <fieldset>
        
        <br />
        <table style="width: 720px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 130px" class="style1"><b>Total</b></td>
                <td style="width: 269px"><asp:TextBox ID="txtTotal" Width="223px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
               
            </tr>
            <tr style="vertical-align:middle;">
                <td style="width: 130px; height: 30px;"><b>PPN</b></td>
                <td style="width: 269px; height: 30px;"><asp:TextBox ID="txtPPN" Width="223px" runat="server" CssClass="Txt" OnTextChanged="txtPPN_TextChanged" AutoPostBack="true"></asp:TextBox> % </td>
                                    <td style="width: 349px; height: 30px;">
                            <asp:TextBox ID="txtPPNValue" Width="223px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                   </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 130px" class="style1"><b>Grand Total</b></td>
                <td style="width: 269px">
                   
                            <asp:TextBox ID="txtGrandTotal" Width="223px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                   </td>
                                                 
            </table>
    </fieldset>
    

    
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>