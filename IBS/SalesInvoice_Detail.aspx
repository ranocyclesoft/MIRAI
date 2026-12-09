<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalesInvoice_Detail.aspx.vb" Inherits="IBS.SalesInvoice_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      
    <h2>Finance - Sales Invoice - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <%--<legend>Header</legend>--%>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Invoice Code<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 447px">
                            <asp:Label ID="txtInvCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                
               
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 <td style="height: 30px; width: 143px;"><b>Invoice Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtInvDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
                <td style="height: 30px; width: 197px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 447px;"><asp:HiddenField ID="hfPlant" runat="server" /><asp:Label ID="txtPlant" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                    
                </td>
               
                
            </tr>
            <tr style="vertical-align:middle;">
                 <td style="height: 30px; width: 197px;"><b>Invoice Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="ddlInvoice" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
                  <td style="width: 18%"><b>Customer<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 447px">
                    
                            <asp:HiddenField ID="hfCustomer" runat="server" />
                            <asp:Label ID="txtCustomer" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                            
                        
                </td>
                
                
            </tr>

             <tr style="vertical-align:middle;">
                
                  <td style="height: 30px; width: 197px;"><b>Payment Term</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="ddlPaymentTerm" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
               
                  <td style="height: 30px; width: 197px;"><b>Term Days</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px;"><asp:Label ID="txtTerm" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                    
                </td>
             
             </tr>
            
             <tr style="vertical-align:middle;">
                
               <td style="height: 30px; width: 143px;"><b>Email</b></td>
                <td style="height: 30px"><asp:Label ID="txtEmail" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
                 <td style="height: 30px; width: 143px;"><b>NPWP</b></td>
                <td style="height: 30px"><asp:Label ID="txtNPWP" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
             
             </tr>
              
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Alamat Customer</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px; margin-left: 40px;"><asp:Label ID="txtAlamat" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            
                <td style="height: 30px; width: 197px;"><b>Description</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 447px; margin-left: 40px;"><asp:Label ID="txtDescription" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
        <br />

     <fieldset>
        <legend>Detail Sales Invoice</legend>
        <br />
        
        <asp:GridView ID="gvInvoice" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvInvoice_RowEditing"       
            OnRowCancelingEdit="gvInvoice_RowCancelingEdit" 
            OnRowUpdating="gvInvoice_RowUpdating" >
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
                 
                <asp:TemplateField HeaderText="E-Faktur No" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEFakturNo" runat="server" Text='<%# Bind("EFaktur") %>'></asp:Label>
                                    </ItemTemplate>
                               <EditItemTemplate>
                                <asp:TextBox ID="txtEFaktur" Width="95%" runat="server" Text='<%# Eval("EFaktur") %>'
                                     AutoPostBack="true"></asp:TextBox>
                                <%--  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server"
                                TargetControlID="txtWIP2CETAKCetakEPSEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />--%>
                            </EditItemTemplate>
                             
                                     <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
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
                    <asp:Label ID="txtSubtotalHeader" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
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
                <td style="height: 30px; width: 216px;"><asp:Label ID="txtPPN" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
             
                </td>
             <td style="height: 30px; width: 33px;"><b> % = </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtPPNValue" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
             
                </td>
            
             </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Stamp Duty</b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:Label ID="txtStampDuty" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Down Payment</b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:Label ID="txtDP" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:Label ID="txtGrandTotal" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
             
                </td>
             
             </tr>
            
           </table>
        </fieldset>
        <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 130px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 130px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 130px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 130px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 130px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 130px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
    <br />
    <fieldset>
        <legend>Collector</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 129px"><b>Invoice Delivery Date</b></td>
                <td>
                            <asp:TextBox ID="txtInvoiceDelDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtInvoiceDelDate" /> </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 129px;"><b>Sender</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtSender" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 129px;"><b>Invoice Receive Date</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtInvRecDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                     <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtInvRecDate" /> 

                </td>
            
             </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 129px;"><b>Invoice Receive Ref</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtInvRecRef" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 129px;"><b>Due Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtDueDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />

                </td>
            
            </tr>
           
           </table>
        </fieldset>
    <br />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnKwitansi" runat="server" Text="Print Kwitansi" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPrint" runat="server" Text="Print Invoice" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnUpdate" runat="server" Text="Collector" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

