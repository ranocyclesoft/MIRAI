<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PurchaseOrderApproval_Detail.aspx.vb" Inherits="IBS.PurchaseOrderApproval_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }
   
        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }

        function OpenPopupCurrency(ctrl1, ctrl2) {
            window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }

        function OpenPopupSupplierContact(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplierContact.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getContactValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }



        function OpenPopupPurchaseRequest(ctrl1, ctrl2,ctrl3,ctrl4) {
            window.open("PopUp/PopPurchaseRequest.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchaseRequestValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            //__doPostBack(ctrl4, '');
        }

        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script>
    <h2>Purchasing - Purchase Order - Approval Detail</h2>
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
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Purchase Order Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 447px">
                            <asp:Label ID="txtPOCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                <td style="height: 30px; width: 109px;"><b>Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtPODate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                  <td style="height: 30px; width: 197px;"><b>Quotation Code</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="txtQuote" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
         
                <td style="height: 30px; width: 109px;"><b>Supplier<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtSupplier" Width="200px"  runat="server" CssClass="LblNoWidth" AutoPostBack="true" OnTextChanged="txtSupplier_TextChanged"></asp:Label>
                </td>


            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Payment Term</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="ddlPaymentTerm" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
               
                
                 <td style="height: 30px; width: 109px;"><b>Phone No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtPhone" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            
            </tr>

             <tr style="vertical-align:middle;">
                  <td style="height: 30px; width: 197px;"><b>Term Days</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="txtTerm" Width="200px"  runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                    
                </td>
             
                  
                  <td style="height: 30px; width: 109px;"><b>Fax</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtFax" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            
             </tr>
             <tr style="vertical-align:middle;">
               
                  <td style="height: 30px; width: 197px;"><b>Delivery Date <font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="txtDeliveryDate" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                     
                </td>
            
                   <td style="height: 30px; width: 109px;"><b>Email</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtEmail" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            
             </tr>
            
             <tr style="vertical-align:middle;">
                
                         <td style="height: 30px; width: 197px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 447px;"><asp:Label ID="txtPlant" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                    
                </td>
        

                  <td style="height: 30px; width: 109px;"><b>Attention<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtAttention" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                </td>

            </tr>    
               <tr style="vertical-align:middle;">
               
                           <td style="height: 30px; width: 197px;"><b>Delivery Address</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="txtDeliveryPO" Width="390px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
                    
                   
                   <td style="height: 30px; width: 109px;"><b>Currency<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtCurrency" Width="200px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                </td>
               </tr>           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Description</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px; margin-left: 40px;"><asp:Label ID="txtDescription" Width="390px"  runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
           </table>
        </fieldset>
        <br />

     <fieldset>
        <legend>Detail Purchase Request</legend>
        <br />
        <asp:GridView ID="gvPR" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
           >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Purchase Request Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfPR" runat="server" Value='<%# Eval("FK_TrPurchaseRequestHeader") %>'  />
                                        <asp:Label ID="lblPRCode" runat="server" Text='<%# Bind("PurchaseRequestCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                
                                <asp:TemplateField HeaderText="Purchase Request Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPRDate" runat="server" Text='<%# Bind("PurchaseRequestDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Department" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDepartment" runat="server" Text='<%# Bind("DepartmentName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                
                <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfPPNameDetail" runat="server" Value='<%# Eval("FK_MsPurchasePart") %>'  />
                                        <asp:Label ID="lblPPNameDetail" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Type" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTypeDetail" runat="server" Text='<%# Bind("Type") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Brand" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBrandDetail" runat="server" Text='<%# Bind("BrandName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescriptionPR" runat="server" Text='<%# Bind("Description_PR") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <%--<asp:TemplateField FooterStyle-HorizontalAlign="Center" 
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
                                </asp:TemplateField>--%>
            </Columns>
        </asp:GridView>
    </fieldset>

    <br />

      <fieldset>
        <legend id="ItemList" runat="server">List Of Item</legend>
        <asp:GridView ID="gvItem" runat="server" Width="100%"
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
                        <asp:TemplateField HeaderText="Purchase Request" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblPurchaseRequest" runat="server" 
                                    Text='<%# Bind("PurchaseRequestCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfPurchaseRequestEdit" 
                                    Value='<%# Eval("FK_TrPurchaseRequestHeader") %>' runat="server" />
                                <asp:Label ID="txtPurchaseRequestEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("PurchaseRequestCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfItemEdit" Value='<%# Eval("Fk_MsPurchasePart") %>' 
                                    runat="server" />
                                <asp:Label ID="txtItemEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("PurchasePartName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        

                        
                        <asp:TemplateField HeaderText="Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblType" runat="server" Text='<%# Bind("Type") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtTypeEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("Type")  %>'></asp:Label>
                            </EditItemTemplate>
                           
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Brand" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblBrand" runat="server" Text='<%# Bind("BrandName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtBrandEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("BrandName")  %>'></asp:Label>
                            </EditItemTemplate>
                          
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" 
                                    Text='<%# Bind("Quantity") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtQuantityEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Quantity") %>'
                                    ontextchanged="txtQuantityEdit_TextChanged"></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>

                       <%-- <asp:TemplateField HeaderText="Year Of Purchase" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblYear" runat="server" Text='<%# Bind("YearOfPurchase") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtYearEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("YearOfPurchase") %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="txtYear" MaxLength="100" Width="95%" runat="server"></asp:Label>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>--%>

                        <asp:TemplateField HeaderText="Needed Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblNeededDate" runat="server" Text='<%# Bind("NeededDate", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtNeededDateEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("NeededDate", "{0:dd-MMM-yyyy}")  %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="txtNeededDate" MaxLength="100" Width="95%" runat="server"></asp:Label>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblPrice" runat="server" 
                                        Text='<%# Bind("Price", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtPriceEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Price", "{0:n2}") %>' 
                                    ontextchanged="txtPriceEdit_TextChanged"></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Discount (%)" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblDiscountPercent" runat="server" 
                                        Text='<%# Bind("DiscountPercentageItem", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDiscountPercentEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("DiscountPercentageItem", "{0:n2}") %>' 
                                    ></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Discount" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblDiscount" runat="server" 
                                        Text='<%# Bind("DiscountItem", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtDiscountEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("DiscountItem", "{0:n2}") %>' 
                                    ontextchanged="txtDiscountEdit_TextChanged"></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Service Fee" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblServiceFee" runat="server"
                                    Text='<%# Bind("ServiceFee", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtServiceFeeEdit" Width="95%" runat="server"  AutoPostBack="true"
                                    Text='<%# Eval("ServiceFee", "{0:n2}") %>'
                                    ontextchanged="txtServiceFeeEdit_TextChanged"></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Other Expense" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblOtherExpense" runat="server" 
                                    Text='<%# Bind("OtherExpense", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtOtherExpenseEdit" Width="95%" runat="server" AutoPostBack="true"
                                    Text='<%# Eval("OtherExpense", "{0:n2}") %>'
                                    ontextchanged="txtOtherExpenseEdit_TextChanged"></asp:Label>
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
                                <asp:Label ID="txtSubTotalEdit" Width="95%" runat="server" 
                                    Text='<%# Eval("SubTotal", "{0:n2}") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Asset" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblAsset" runat="server" Text='<%# Bind("Asset") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfTransactionEdit" Value='<%# Eval("Asset") %>' runat="server" />
                                
                                <asp:DropDownList ID="ddlAssetEdit" runat="server" CssClass="ComboBox" AutoPostBack="true" Text='<%# Eval("Asset") %>'
                                    TabIndex="1" Width="190px">
                                    <asp:ListItem Selected="True">Asset</asp:ListItem>
                                    <asp:ListItem>Non Asset</asp:ListItem>
                            </asp:DropDownList>
                            </EditItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDescriptionDetailPR" runat="server" 
                                    Text='<%# Bind("DescriptionDetailPR") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtDescriptionDetailPREdit" Width="95%" runat="server" 
                                    Text='<%# Eval("DescriptionDetailPR") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                       <%-- <asp:TemplateField ItemStyle-HorizontalAlign="Center" 
                            FooterStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server"
                                    CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>--%>
                    </Columns>
                </asp:GridView>
                <br />
   
    </fieldset>
<br />
    <fieldset>
        <legend>List Of Document </legend>
        <br />
                <asp:GridView ID="gvDocumentDetailNew" runat="server" Width="65%" ShowFooter="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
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
                        <asp:TemplateField HeaderText="Document No" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDocumentNo" runat="server" Text='<%# Bind("DocumentNo") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtDocumentNoEdit" Width="90%" runat="server" Text='<%# Eval("DocumentNo") %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:Label ID="txtDocumentNo" Width="90%" runat="server"></asp:Label>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="350px" />
                        </asp:TemplateField>     
                        <asp:TemplateField HeaderText="File Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="350px">
                            <EditItemTemplate>
                                <asp:FileUpload ID="FUDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:FileUpload Visible="false" ID="FUNewDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="LnkDocument" Text='<%# Eval("fileName") %>' OnClick="LnkDocument_Click" runat="server">LinkButton</asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="20%" Wrap="False" />
                            <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" Wrap="False" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>  
                       <%-- <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server"
                                    CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lbAdd" runat="server"
                                    CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                            DeleteText="Remove" >
                        <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:CommandField>--%>                                                                                                            
                    </Columns>
                </asp:GridView>
    </fieldset>
   
    <br />
    <fieldset>
        
        <br />
        <table width="100%">
                                                       
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Subtotal<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:Label ID="txtSubtotalPO" Width="200px"  runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>
                
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>PPN</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:Label ID="txtPPN" Width="200px"  runat="server" CssClass="LblNoWidth" AutoPostBack="true" OnTextChanged="txtPPN_TextChanged"></asp:Label>
                </td>
             <td style="height: 30px; width: 33px;"><b> % - </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtPPNValue" Width="200px"  runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                
                </td>
            
            </tr>

             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>PPH</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:Label ID="txtPPH" Width="200px"  runat="server" CssClass="LblNoWidth" AutoPostBack="true" OnTextChanged="txtPPH_TextChanged"></asp:Label>
             
                </td>
             <td style="height: 30px; width: 33px;"><b> % - </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtPPHValue" Width="200px"  runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
             
                </td>
            
             </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:Label ID="txtGrandTotal" Width="200px"  runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
             
                </td>
             
             </tr>
            
           </table>
        </fieldset>
        <br />
    <fieldset id="fsTermIn">
        <legend>List Of Term</legend>
        <br />
        <asp:GridView ID="gvTermin" runat="server" Width="50%" AllowSorting="False"
            AutoGenerateColumns="false" HorizontalAlign="Center" PageSize="50" AllowPaging="False" 
            EmptyDataText="No Data Available">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <%--<asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="DueDate_PurchaseOrderTerm" SortExpression="DueDate_PurchaseOrderTerm" HeaderText="Due Date"/>--%>
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="Level_PurchaseOrderTerm" SortExpression="Level_PurchaseOrderTerm" HeaderText="Term Level" />
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="Description_PurchaseOrderTerm" SortExpression="Description_PurchaseOrderTerm" HeaderText="Term Description" />
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="PaymentPercent_PurchaseOrderTerm" SortExpression="PaymentPercent_PurchaseOrderTerm" HeaderText="Percentage Of Payment" />
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="PaymentValue_PurchaseOrderTerm" SortExpression="PaymentValue_PurchaseOrderTerm" HeaderText="Value Of Payment" DataFormatString="{0:n2}"/>
                
                
                
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
    <br/>
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox ></td>
            </tr>
        </table>
    </fieldset>
    
        <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
