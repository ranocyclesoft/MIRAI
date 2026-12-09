<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalesInvoice_Add.aspx.vb" Inherits="IBS.SalesInvoice_Add" %>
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
        //__doPostBack(ctrl2, '');
        }

        function OpenPopupDeliveryNote(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopDeliveryNote.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getDeliveryNoteValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            //__doPostBack(ctrl2, '');
        }
   
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
            __doPostBack(ctrl2, '');
        }


        function OpenPopupSalesOrderSI(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopSalesOrderSI.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSalesOrderSIValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }

    </script>
    <h2>Finance - Sales Invoice - New</h2>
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

                <td style="width: 197px"><b>Invoice Code<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 447px">
                            <asp:Label ID="txtInvCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
               
               
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 <td style="height: 30px; width: 143px;"><b>Invoice Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtInvoiceDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtInvoiceDate" />
                </td> 
                <td style="height: 30px; width: 197px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 447px;"><asp:HiddenField ID="hfPlant" runat="server" /><asp:TextBox ID="txtPlant" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                </td>
               
                
            </tr>
            <tr style="vertical-align:middle;">
                 <td style="height: 30px; width: 197px;"><b>Invoice Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:DropDownList ID="ddlInvoice" runat="server" Width="215px" OnSelectedIndexChanged="ddlInvoice_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem >Non Cash Advance</asp:ListItem>
                    <asp:ListItem >Cash Advance</asp:ListItem>
                    
                    </asp:DropDownList></td>
                  <td style="width: 18%"><b>Customer<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 447px">
                    
                            <asp:HiddenField ID="hfCustomer" runat="server" />
                            <asp:TextBox ID="txtCustomer" Width="200px" runat="server" CssClass="Txt" OnTextChanged="txtCustomer_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnCustomer" runat="server" Text="..." CssClass="Btn" />
                        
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
               
                  <td style="height: 30px; width: 197px;"><b>Term Days</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:TextBox ID="txtTerm" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtTerm" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
             
             </tr>
            
             <tr style="vertical-align:middle;">
                
               <td style="height: 30px; width: 143px;"><b>Email</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtEmail" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td> 
                 <td style="height: 30px; width: 143px;"><b>NPWP</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtNPWP" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td> 
             
             </tr>
              
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Alamat Customer</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px; margin-left: 40px;"><asp:TextBox ID="txtAlamat" Width="390px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px" Enabled="false"></asp:TextBox></td>
            
                <td style="height: 30px; width: 197px;"><b>Description</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px; margin-left: 40px;"><asp:TextBox ID="txtDescription" Width="390px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox></td>
            </tr>
           </table>
        </fieldset>
        <br />

     <fieldset>
        <legend>Detail Sales Invoice</legend>
        <br />
         <table width="50%">
         <tr style="height:30px;vertical-align:middle;">
              <td style="height: 30px; width: 132px;"><b>Month VAT</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 67%;"><asp:DropDownList ID="ddlMonthVAT" runat="server" Width="215px">
                    <asp:ListItem >January</asp:ListItem>
                    <asp:ListItem >February</asp:ListItem>
                    <asp:ListItem >March</asp:ListItem>
                    <asp:ListItem >April</asp:ListItem>
                                        <asp:ListItem >May</asp:ListItem>
                                        <asp:ListItem >June</asp:ListItem>
                                        <asp:ListItem >July</asp:ListItem>
                                        <asp:ListItem >August</asp:ListItem>
                                        <asp:ListItem >September</asp:ListItem>
                                        <asp:ListItem >October</asp:ListItem>
                                        <asp:ListItem >November</asp:ListItem>
                                        <asp:ListItem >December</asp:ListItem>

                    </asp:DropDownList></td>

                  <%--<td style="height: 30px; width: 197px;"><b>VAT Code <font color="#FF0000" size="2"> *</font></b></td>--%>
                <%--<td style="height: 30px; width: 447px;"><asp:TextBox ID="txtVAT" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <asp:Button ID="btnGenerateVAT" runat="server" Text="Generate VAT" CssClass="Btn" Width="115px" />
                      
                </td>--%>
            </tr>


             <tr style="height:30px;vertical-align:middle;">
              <td style="height: 30px; width: 132px;"><b>Ordered E-Faktur</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 67%;"><asp:DropDownList ID="ddlEFaktur" runat="server" Width="50px">
                                        <asp:ListItem >1</asp:ListItem>
                                        <asp:ListItem >2</asp:ListItem>
                                        <asp:ListItem >3</asp:ListItem>
                                        <asp:ListItem >4</asp:ListItem>
                                        <asp:ListItem >5</asp:ListItem>
                                        <asp:ListItem >6</asp:ListItem>
                                        <asp:ListItem >7</asp:ListItem>
                                        <asp:ListItem >8</asp:ListItem>
                                        <asp:ListItem >9</asp:ListItem>
                                        <asp:ListItem >10</asp:ListItem>
                    </asp:DropDownList></td>

                  <%--<td style="height: 30px; width: 197px;"><b>VAT Code <font color="#FF0000" size="2"> *</font></b></td>--%>
                <%--<td style="height: 30px; width: 447px;"><asp:TextBox ID="txtVAT" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <asp:Button ID="btnGenerateVAT" runat="server" Text="Generate VAT" CssClass="Btn" Width="115px" />
                      
                </td>--%>
            </tr>
              <tr style="height:30px;vertical-align:middle;" id="DN" runat="server" visible="false">
               
                <td style="width: 132px"><b>Delivery Note Code<font color="#FF0000" size="2"> &nbsp;*</font></b></td>
                <td style="width: 67%">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDN" runat="server" />
                            <asp:TextBox ID="txtDNCode" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseDN" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
             <%--<td style="width: 19%"><b>Sales Order Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 23%">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfSO" runat="server" />
                            <asp:TextBox ID="txtSOCode" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnSO" runat="server" Text="..." CssClass="Btn" />
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>--%>
                

            </tr>
            
              <tr style="height:30px;vertical-align:middle;" id="SO" runat="server">
               
                <td style="width: 132px"><b>Sales Order Code<font color="#FF0000" size="2"> &nbsp;*</font></b></td>
                <td style="width: 67%">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfSOSI" runat="server" />
                            <asp:TextBox ID="txtSOSI" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnSOSI" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
             <%--<td style="width: 19%"><b>Sales Order Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 23%">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfSO" runat="server" />
                            <asp:TextBox ID="txtSOCode" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnSO" runat="server" Text="..." CssClass="Btn" />
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>--%>
                

            </tr>
             <tr style="height:30px;vertical-align:middle;">
             <td style="width: 132px"><b>Total<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 67%">
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSubtotalDetail" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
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
        <asp:GridView ID="gvInvoice" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvInvoice_RowEditing" OnRowDeleting="gvInvoice_RowDeleting" 
            OnRowDataBound="gvInvoice_RowDataBound" >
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
                                
                 <asp:TemplateField HeaderText="Month E-Faktur" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMonthVAT" runat="server" Text='<%# Bind("MonthEFaktur") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
                <asp:TemplateField HeaderText="Ordered E-Faktur" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrderEFaktur" runat="server" Text='<%# Bind("OrderedEFaktur") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px" Visible="false">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfDNCode" runat="server" Value='<%# Eval("Fk_TrDeliveryNote") %>'  />
                                        <asp:Label ID="lblDNCode" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfSOCode" runat="server" Value='<%# Eval("Fk_TrSalesOrder") %>'  />
                                        <asp:Label ID="lblSOCode" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <%--<asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfSOCode" runat="server" Value='<%# Eval("Fk_SalesOrder") %>'  />
                                        <asp:Label ID="lblSOCode" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                
                                <asp:TemplateField HeaderText="PO No" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPOCode" runat="server" Text='<%# Bind("PONo") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>

                                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubtotal" runat="server" Text='<%# Bind("SubtotalDetail") %>'></asp:Label>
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

      <fieldset id="ItemList2" runat="server" visible="false">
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

                        <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblDNCode" runat="server" 
                                    Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfDNCodeEdit" 
                                    Value='<%# Eval("Fk_TrDeliveryNote") %>' runat="server" />
                                <asp:Label ID="txtDNCodeEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("DeliveryNoteCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblSalesOrder" runat="server" 
                                    Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfSalesOrderEdit" 
                                    Value='<%# Eval("Fk_TrSalesOrderHeader") %>' runat="server" />
                                <asp:Label ID="txtSalesOrderEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("SalesOrderCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="PO No" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblPONo" runat="server" 
                                    Text='<%# Bind("PoCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtPONoEdit" Width="95%" runat="server"
                                    Text='<%# Eval("PoCode") %>'
                                    ></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>



                        <asp:TemplateField HeaderText="FG Name" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfItemEdit" Value='<%# Eval("Fk_MsItem") %>' 
                                    runat="server" />
                                <asp:Label ID="txtItemEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("ItemParentName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                       
                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" 
                                    Text='<%# Bind("QtySI") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtQuantityEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("QtySI") %>'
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
                                    Value='<%# Eval("FK_MsUOM") %>' runat="server" />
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

                        <asp:TemplateField HeaderText="Discount (%)" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblDiscount" runat="server" 
                                        Text='<%# Bind("DiscountItem", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDiscountEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("DiscountItem", "{0:n2}") %>' 
                                    ></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Discount Value" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblDiscountValue" runat="server" 
                                        Text='<%# Bind("DiscountValueItem", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDiscountEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("DiscountValueItem", "{0:n2}") %>' 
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
                <br />
   
    </fieldset>

    <fieldset>
        
        <br />
        <table width="100%">
                                                       
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Subtotal<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:TextBox ID="txtSubtotalHeader" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
                
            </tr>
            <%--<tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Discount</b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:TextBox ID="txtDiscountHeader" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
                
            </tr>--%>
            
            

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
                <td style="height: 30px; width: 140px;"><b>Stamp Duty</b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:TextBox ID="txtStampDuty" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtStampDuty_TextChanged"></asp:TextBox>
                </td>
                
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Down Payment</b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:TextBox ID="txtDP" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtDP_TextChanged" Enabled="false"></asp:TextBox>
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
   
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
