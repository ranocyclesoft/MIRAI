<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PurchaseOrder_Edit.aspx.vb" Inherits="IBS.PurchaseOrder_Edit" %>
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



        function OpenPopupPurchaseRequestItem(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8) {
            window.open("PopUp/PopPRItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchaseRequestItemValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, val1, val2, val3, val4, val5, val6, val7, val8) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
            document.getElementById(ctrl6).value = val6;
            document.getElementById(ctrl7).value = val7;
            document.getElementById(ctrl8).value = val8;
            //__doPostBack(ctrl4, '');
        }

        function blockSpecialChar(e) {
            var regex = new RegExp("^[0-9a-zA-Z \b]+$");
            var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
            if (!regex.test(key)) {
                event.preventDefault();
                return false;
            }
        }

    </script>
    <h2>Purchasing - Purchase Order - Edit</h2>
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
                <td style="height: 30px; width: 447px;"><asp:TextBox ID="txtQuote" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox></td>
         
                <td style="height: 30px; width: 109px;"><b>Supplier<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfSupplier" runat="server" /><asp:TextBox ID="txtSupplier" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtSupplier_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseSupplier" runat="server" Text="..." CssClass="Btn" />
                </td>


            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Payment Term</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:DropDownList ID="ddlPaymentTerm" runat="server" Width="215px" OnSelectedIndexChanged="ddlPaymentTerm_SelectedIndexChanged" AutoPostBack="true" Enabled="false">
                    <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                    <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                    <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                    <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                    </asp:DropDownList></td>
               
                
                 <td style="height: 30px; width: 109px;"><b>Phone No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtPhone" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox></td>
            
            </tr>

             <tr style="vertical-align:middle;">
                  <td style="height: 30px; width: 197px;"><b>Term Days</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:TextBox ID="txtTerm" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtTerm" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
             
                  
                  <td style="height: 30px; width: 109px;"><b>Fax</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtFax" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox></td>
            
             </tr>
             <tr style="vertical-align:middle;">
               
                  <td style="height: 30px; width: 197px;"><b>Delivery Date <font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:TextBox ID="txtDeliveryDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                      <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDeliveryDate" />
                </td>
            
                   <td style="height: 30px; width: 109px;"><b>Email</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtEmail" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox></td>
            
             </tr>
            
             <tr style="vertical-align:middle;">
                
                         <td style="height: 30px; width: 197px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 447px;"><asp:HiddenField ID="hfPlant" runat="server" /><asp:TextBox ID="txtPlant" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtPlant_TextChanged" AutoPostBack="true" Enabled="false"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" Visible="false" />
                </td>
        

                  <td style="height: 30px; width: 109px;"><b>Attention<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfAttention" runat="server" /><asp:TextBox ID="txtAttention" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseAtt" runat="server" Text="..." CssClass="Btn" Enabled ="false" />
                </td>

            </tr>    
               <tr style="vertical-align:middle;">
               
                           <td style="height: 30px; width: 197px;"><b>Delivery Address</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:TextBox ID="txtDeliveryPO" Width="390px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox></td>
                    
                   
                   <td style="height: 30px; width: 109px;"><b>Currency<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfCurrency" runat="server" /><asp:TextBox ID="txtCurrency" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseCurr" runat="server" Text="..." CssClass="Btn" />
                </td>
               </tr>           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Description</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px; margin-left: 40px;"><asp:TextBox ID="txtDescription" Width="390px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
           </table>
        </fieldset>
        <br />

     <fieldset>
        <legend>Detail Purchase Request</legend>
        <br />
         <table width="80%">
         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 18%"><b>Purchase Request Code<font color="#FF0000" size="2"> &nbsp;*</font></b></td>
                <td style="width: 447px">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPurchaseRequest" runat="server" />
                            <asp:TextBox ID="txtPRCode" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePR" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
             <td style="width: 19%"><b>Purchase Request Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 23%">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPRDate" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 18%"><b>Department<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 447px">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPRDept" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                  <td style="width: 19%"><b>Purchase Part Name<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 23%">
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPPName" runat="server" />
                            <asp:TextBox ID="txtPPName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 18%"><b>Type<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 447px">
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtTypeHeader" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                  <td style="width: 19%"><b>Brand<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 23%">
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtBrandHeader" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                     <tr style="height:30px;vertical-align:middle;">
                <td style="width: 18%"><b>Description</b></td>
                <td style="width: 447px">
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtDescriptionPR" Width="390px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>
                        <tr>
                            <td colspan="2">

                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
            </table>
         <br />
         <br />
        <asp:GridView ID="gvPR" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvPR_RowEditing" OnRowDeleting="gvPR_RowDeleting" 
            OnRowDataBound="gvPR_RowDataBound" >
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
        <legend id="ItemList" runat="server">List Of Item</legend>
        <asp:GridView ID="gvItem" runat="server" Width="100%"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available" OnRowEditing="gvItem_RowEditing"
                    OnRowUpdating="gvItem_RowUpdating" 
                    OnRowCancelingEdit="gvItem_RowCancelingEdit">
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
                            <FooterTemplate>
                                <asp:TextBox ID="txtType" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Brand" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblBrand" runat="server" Text='<%# Bind("BrandName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtBrandEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("BrandName")  %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtBrand" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" 
                                    Text='<%# Bind("Quantity") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtQuantityEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Quantity") %>'
                                    ontextchanged="txtQuantityEdit_TextChanged"></asp:TextBox>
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
                                <asp:TextBox ID="txtYear" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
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
                                <asp:TextBox ID="txtNeededDate" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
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
                                <asp:TextBox ID="txtPriceEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("Price", "{0:n2}") %>' 
                                    ontextchanged="txtPriceEdit_TextChanged"></asp:TextBox>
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
                                    ontextchanged="txtDiscountPercentEdit_TextChanged"></asp:TextBox>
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
                                <asp:TextBox ID="txtDiscountEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("DiscountItem", "{0:n2}") %>' 
                                    ontextchanged="txtDiscountEdit_TextChanged"></asp:TextBox>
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
                                <asp:TextBox ID="txtServiceFeeEdit" Width="95%" runat="server"  AutoPostBack="true"
                                    Text='<%# Eval("ServiceFee", "{0:n2}") %>'
                                    ontextchanged="txtServiceFeeEdit_TextChanged"></asp:TextBox>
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
                                <asp:TextBox ID="txtOtherExpenseEdit" Width="95%" runat="server" AutoPostBack="true"
                                    Text='<%# Eval("OtherExpense", "{0:n2}") %>'
                                    ontextchanged="txtOtherExpenseEdit_TextChanged"></asp:TextBox>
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
                                <asp:TextBox ID="txtDescriptionDetailPREdit" Width="95%" runat="server" 
                                    Text='<%# Eval("DescriptionDetailPR") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" 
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
                        </asp:TemplateField>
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
                                <asp:TextBox ID="txtDocumentNoEdit" Width="90%" runat="server" Text='<%# Eval("DocumentNo") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtDocumentNo" Width="90%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="350px" />
                        </asp:TemplateField>     
                        <asp:TemplateField HeaderText="File Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="350px">
                            <EditItemTemplate>
                                <asp:FileUpload ID="FUDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:FileUpload ID="FUNewDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="LnkDocument" Text='<%# Eval("fileName") %>' OnClick="LnkDocument_Click" runat="server">LinkButton</asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="20%" Wrap="False" />
                            <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" Wrap="False" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>  
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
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
                        </asp:CommandField>                                                                                                            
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
                    <asp:TextBox ID="txtSubtotalPO" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
                
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>PPN</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:TextBox ID="txtPPN" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtPPN_TextChanged"></asp:TextBox>
                       <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtPPN" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
             <td style="height: 30px; width: 33px;"><b> % - </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtPPNValue" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txtPPNValue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                
                </td>
            
            </tr>

             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>PPH</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:TextBox ID="txtPPH" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtPPH_TextChanged"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID="txtPPH" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
             <td style="height: 30px; width: 33px;"><b> % - </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtPPHValue" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                TargetControlID="txtPPHValue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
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
        </fieldset>
        <br />
    <fieldset id="fsTermIn">
        <legend>&nbsp;List Of Term</legend>
        <asp:Button ID="btnAddTerm" runat="server" CssClass="Btn" Text="Add Term" />
        <asp:Label ID="lblCount" runat="server" Visible="False"></asp:Label>
        <asp:Panel ID="pnlAddTerm" runat="server">
            <table style="width:100%;">
                <tr>
                    <td style="width: 194px; height: 32px;">
                        <b>Term Level</b></td>
                    <td style="width: 31px; height: 32px;">&nbsp;</td>
                    <td style="height: 32px">
                        <asp:Label ID="lblLevelTerm" runat="server" CssClass="LblNoWidth"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 194px; height: 32px;">
                        <b>Term Description</b>
                    </td>
                    <td style="width: 31px; height: 32px;">
                    </td>
                    <td style="height: 32px">
                        <asp:TextBox ID="txtTermDescription" runat="server" CssClass="Txt" 
                            Width="270px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                    </td>
                </tr>
               <tr id="duedate" runat="server" Visible="false">
                    <td style="width: 194px; height: 32px">
                        <b>Due Date</b>
                    </td>
                    <td style="width: 31px; height: 32px"></td>
                    <td style="height: 32px">
                        <asp:TextBox ID="txtDueDate" runat="server" CssClass="Txt" Width="90px"></asp:TextBox>
                         <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />
                    </td>
                </tr>
                <tr>
                    <td style="height: 16px; width: 194px">
                        <b>Percentage Of Payment</b>
                    </td>
                    <td style="height: 16px; width: 31px"></td>
                    <td style="height: 16px">
                        <asp:TextBox ID="txtPercentTerm" runat="server" CssClass="Txt" Width="36px"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                TargetControlID="txtPercentTerm" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
             
                    </td>
                </tr>
                <tr id="Tr1" runat="server" Visible="false">
                    <td style="width: 194px">
                        <b>Total Payment</b>
                    </td>
                    <td style="width: 31px">&nbsp;</td>
                    <td>
                        <asp:Label ID="lblTotalPayment" runat="server" CssClass="LblNoWidth"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="width: 194px">&nbsp;</td>
                    <td style="width: 31px">&nbsp;</td>
                    <td>
                        <asp:Button ID="btnSaveTerm" runat="server" CssClass="Btn" Text="Add Term" />
                        &nbsp&nbsp&nbsp
                        <asp:Button ID="btnCancelTerm" runat="server" CssClass="Btn" Text="Cancel" />
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <br />
        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
           <ContentTemplate>
                <asp:GridView ID="gvTermIn" runat="server" AutoGenerateColumns="False" HorizontalAlign="Center" 
                     Width="80%" EnableModelValidation="True"> <%--OnRowCancelingEdit="gvItem_RowCancelingEdit" OnRowEditing="gvItem_RowEditing" 
                    OnRowUpdating="gvItem_RowUpdating"--%>
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <EmptyDataRowStyle Wrap="True" />
                    <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <Columns>
                        <%--<asp:BoundField DataField="DueDate_PurchaseOrderTerm" HeaderText="Due Date" DataFormatString="{0:dd-MMM-yyyy}" >
                              <ItemStyle Width="150px" />
                        </asp:BoundField>--%>
                        <asp:BoundField DataField="Level_PurchaseOrderTerm" HeaderText="Term Level">
                        <ItemStyle Width="200px" HorizontalAlign="Center" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Term Description">
                            <ItemTemplate>
                                <asp:Label ID="lblTermDescription" runat="server" CssClass="LblNoWidth" Text='<%# Bind("Description_PurchaseOrderTerm") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="200px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Percentage of Payment">
                            <ItemTemplate>
                                <asp:Label ID="lblPercentTerm" runat="server" CssClass="LblNoWidth" Text='<%#Bind("PaymentPercent_PurchaseOrderTerm") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle Width="200px" />
                        </asp:TemplateField>
                        <asp:BoundField DataField="PaymentValue_PurchaseOrderTerm" HeaderText="Value of Payment"  DataFormatString="{0:N2}" >
                            <ItemStyle Width="200px" />
                        </asp:BoundField>
                        <asp:CommandField DeleteText="Remove" ShowDeleteButton="True" />
                    </Columns>
                </asp:GridView>
                <br />
                <asp:Label ID="lblTotalPercentTerm" runat="server" Visible="False"></asp:Label>
                <br />
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />

    <fieldset>
  
        <table width="100%">

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Status</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>

           </table>
        </fieldset>
    <br />

    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
