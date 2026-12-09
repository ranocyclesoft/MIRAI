<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="VendorReceivedApproval_Detail.aspx.vb" Inherits="IBS.VendorReceivedApproval_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Finance & Accounting - Invoice Vendor Received - Approval Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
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
                    <asp:TextBox ID="txtvrdate" MaxLength="50" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                   <%-- <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtvrdate" />--%>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Type Receipt<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 237px">
                                <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true" Enabled="false">
                        <asp:ListItem Text="Invoice" Selected="True" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Other" Value="2"></asp:ListItem>
                    </asp:RadioButtonList>
                            </td>
            </tr>
             <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantWeight" runat="server" />
                            <asp:TextBox ID="txtplantweight" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnBrowsePlantWeight" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Currency<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                            <asp:TextBox ID="txtCurrencyVR" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnBrowsePlantWeight" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
             <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Value Currency<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtcurrencyvalue" MaxLength="50" Width="150px" runat="server" CssClass="Txt" AutoPostBack ="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                                TargetControlID="txtcurrencyvalue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Supplier<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfrvsupplier" runat="server" />
                                <asp:TextBox ID="txtvrsupplier" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="BtnBrowsevrsupplier" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Due Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtduedate" MaxLength="50" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <%--<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtduedate" />--%>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Total Received<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txttotalreceive" MaxLength="50" Width="150px" runat="server" CssClass="Txt" AutoPostBack ="true" Enabled="false"></asp:TextBox>
                    <%--<ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txttotalreceive" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />--%>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
           </table>
    </fieldset>

     <br />

                <fieldset>
                    <legend>Detail Invoice</legend>
                    <br />
        <asp:Panel ID="pnlday" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvDay" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="InvoiceCode" SortExpression="InvoiceCode" HeaderText="Invoice Code" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="InvoiceDate" SortExpression="InvoiceDate" HeaderText="Invoice Date" DataFormatString="{0:dd-MMM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="FakturPajak" SortExpression="FakturPajak" HeaderText="Faktur Pajak" />    
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>

    <br />

 <fieldset>
                    <legend>Detail Good Receipt</legend>
        <asp:Panel ID="Panel1" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvGR" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvGR" DataField="InvoiceGRCode" SortExpression="InvoiceGRCode" HeaderText="Invoice Code" />
                                <asp:BoundField ItemStyle-CssClass="gvGR" DataField="GoodReceiveCode" SortExpression="GoodReceiveCode" HeaderText="Good Receive" />
                                <asp:BoundField ItemStyle-CssClass="gvGR" DataField="PurchaseOrderCode" SortExpression="PurchaseOrderCode" HeaderText="Purchase Order"/>
                                <asp:BoundField ItemStyle-CssClass="gvGR" DataField="TotalAmountDetail" SortExpression="TotalAmountDetail" HeaderText="Total Amount" />    
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
    <br />

    <fieldset id="ItemList2" runat="server">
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

    <table width="100%">

         <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Subtotal<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 216px;">
                    <asp:TextBox ID="txtSubtotalHeader" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
                
            </tr>

           <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>PPN<font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:TextBox ID="txtPPN" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                           <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtPPN" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
             <td style="height: 30px; width: 33px;"><b> % - </b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtPPNValue" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtPPNValue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
            
             </tr>

          <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 140px;"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 216px;"><asp:TextBox ID="txtGrandTotal" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server"
                                TargetControlID="txtGrandTotal" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
             
                </td>
             
             </tr>
         </table>

    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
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
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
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

