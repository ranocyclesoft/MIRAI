<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GoodsReceiveApproval_Detail.aspx.vb" Inherits="IBS.GoodsReceiveApproval_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    
    <script type="text/javascript">
        function OpenPopupPurchaseOrder(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPurchaseOrder.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getPurchaseOrderValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        __doPostBack(ctrl3, '');
    }
   
    </script>
    <h2>Purchasing - Goods Receive - Approval Detail</h2>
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
            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>Goods Receive Code</b></td>
                <td><asp:Label ID="txtCode" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Date</b></td>
                <td><asp:Label ID="txtDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Purchase Order</b></td>
                <td>
                   
                            
                            <asp:Label ID="txtPurchaseOrder" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                            
                      
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td>
                    <table width="100%">
                    <tr style="height:30px;vertical-align:middle;">
                    <td><b>Supplier</b></td>
                    </tr>
                     </table>
                </td>
                <td>
                           <asp:Label ID="txtSupplierName" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                           </td>
            </tr>
            
             <tr style="height:30px;vertical-align:middle;">
                <td>
                    <table width="100%">
                    <tr style="height:30px;vertical-align:middle;">
                    <td><b>Warehouse</b></td>
                    </tr>
                     </table>
                </td>
                <td>
                           <asp:Label ID="txtWH" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                           </td>
            </tr>

            <%--<tr style="height:30px;vertical-align:middle;">
                <td><b>Shipping</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfShipping" runat="server" />
                            <asp:TextBox ID="txtShipping" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseShipping" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Permit Number</b></td>
                <td><asp:TextBox ID="txtPermit" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Submitted By</b></td>
                <td><asp:TextBox ID="txtSubmittedBy" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td>
                    <table width="100%">
                    <tr style="height:30px;vertical-align:middle;">
                    <td><b>No. Surat Jalan / Faktur</b></td>
                    </tr>
                     </table>
                </td>
                <td>
                            <asp:Label ID="txtNOSJFaktur" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                           </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td>
                    <table width="100%">
                    <tr style="height:30px;vertical-align:middle;">
                    <td><b>Sender Name</b></td>
                    </tr>
                     </table>
                </td>
                <td>
                            <asp:Label ID="txtSenderGR" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                           </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td> <asp:Label ID="txtDescriptionGR" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <%-- <tr style="height:30px;vertical-align:middle;">
                <td><b>Label Received</b></td>
                <td><asp:CheckBox ID="cbLabel" runat="server" AutoPostBack="true" /> &nbsp&nbsp&nbsp
                <asp:Label ID="LabelDate" MaxLength="50" Width="400px" runat="server" CssClass="lblnowidth"></asp:Label></td>
               
            </tr>--%>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Item</legend>
        <br />
       
                <asp:GridView ID="gvItem" runat="server" Width="100%"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>
                       
                         <asp:TemplateField HeaderText="Purchase Request" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblPR" runat="server" Text='<%# Bind("PurchaseRequestCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfPREdit" Value='<%# Eval("FK_TrPurchaseRequestHeader") %>' runat="server" />
                                <asp:Label ID="txtPREdit" Width="80%" runat="server" Text='<%# Eval("PurchaseRequestCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfItemEdit" Value='<%# Eval("Fk_MsPurchasePart") %>' runat="server" />
                                <asp:Label ID="txtItemEdit" Width="80%" runat="server" Text='<%# Eval("PurchasePartName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        
                        
                        <asp:TemplateField HeaderText="Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblType" runat="server" Text='<%# Bind("Type") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtTypeEdit" Width="95%" runat="server" Text='<%# Eval("Type") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Brand" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblBrand" runat="server" Text='<%# Bind("BrandName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtBrandsEdit" Width="95%" runat="server" Text='<%# Eval("BrandName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="125px" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("QuantityPO") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtQuantityEdit" Width="95%" runat="server" Text='<%# Eval("QuantityPO") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remaining" ItemStyle-CssClass="GvItem" ItemStyle-Width="125px" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblRemains" runat="server" Text='<%# Bind("Remains") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtRemainsEdit" Width="95%" runat="server" Text='<%# Eval("Remains") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Received" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblReceived" runat="server" Text='<%# Bind("QuantityGR") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtReceivedEdit" Width="95%" runat="server" Text='<%# Eval("QuantityGR") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblUOM" runat="server" Text='<%# Bind("UoMCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfUOMEdit" Value='<%# Eval("Fk_MsUoM") %>' runat="server" />
                                <asp:Label ID="txtUOMEdit" Width="80%" runat="server" Text='<%# Eval("UoMCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        
                        
                        <asp:TemplateField HeaderText="NON CIP / CIP" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblNonCIPorCIP" runat="server" Text='<%# Bind("isCIP") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                               <%--  <asp:HiddenField ID="hfNonEdit" Value='<%# Eval("isCIP") %>' runat="server" />--%>
                                
                                <asp:DropDownList ID="ddlNonCIPorCIPEdit" runat="server" CssClass="comboBox" Text='<%# Eval("isCIP") %>'
                                    TabIndex="1" Width="100px">
                                    
                                    <asp:ListItem Selected="True">NON CIP</asp:ListItem>
                                    <asp:ListItem>CIP</asp:ListItem>
                                    
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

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
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    
        <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" Visible="false" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
