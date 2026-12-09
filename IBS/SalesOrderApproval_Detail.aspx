<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalesOrderApproval_Detail.aspx.vb" Inherits="IBS.SalesOrderApproval_Detail" %>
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
             
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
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
    </script>
    <h2>Sales - Sales Order - Approval Detail</h2>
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
                <td style="width: 388px"><asp:Label ID="txtSONo" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
                <td class="style3" style="width: 167px"><b>Sales Order Date</b></td>
                <td style="width: 361px"><asp:Label ID="txtSODate" Width="261px" runat="server" CssClass="LblNoWidth" Height="19px"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>PO No <span style="color: Red">*</span></b></td>
                <td style="width: 388px"><asp:Label ID="txtPONo" Width="240px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                     <td class="style3" style="width: 167px"><b>Currency<span style="color: Red">*</span></b></td>
                <td style="width: 361px">
                   <asp:HiddenField ID="hfCurrency" runat="server" />
                            <asp:Label ID="txtCurrency" Width="240px" runat="server" CssClass="LblNoWidth"></asp:Label>
                            
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>Customer<span style="color: Red">*</span></b></td>
                <td style="width: 388px">
                   <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>--%>
                            <asp:HiddenField ID="hfCustomer" runat="server" />
                            <asp:Label ID="txtCustomer" Width="240px" runat="server" CssClass="LblNoWidth"></asp:Label>
                            
                       <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td class="style3" style="width: 167px"><b>Salesman<span style="color: Red">*</span></b></td>
                <td style="width: 361px">
                    <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>--%>
                            
                        <%--</ContentTemplate>
                    </asp:UpdatePanel>--%><asp:HiddenField ID="hfSalesman" runat="server" />
                            <asp:Label ID="txtSalesman" Width="240px" runat="server" CssClass="LblNoWidth"></asp:Label>
                            
                </td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 145px;"><b>Payment Term <span style="color: Red">*</span></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 388px;"> <asp:Label ID="ddlPaymentTerm" Width="240px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
               
                
                 <td style="height: 30px; width: 145px;"><b>Term Days <span style="color: Red">*</span></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="txtTerm" Width="240px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                  
            </tr>
             <tr style="height:30px;vertical-align:middle;" id="SalesMan" runat = "server">
                <td style="width: 155px"><b>Description</b></td>
                <td style="width: 388px">
                    <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>--%>
                            <asp:Label ID="txtDescription" Width="240px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                        <%--</ContentTemplate>
                    </asp:UpdatePanel>--%>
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
                   >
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
                                <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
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
                        
                    </Columns>
                </asp:GridView>
        </fieldset>
         
    
    <br />
    <fieldset>
        
        <br />
        <table style="width: 720px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 130px" class="style1"><b>Total</b></td>
                <td style="width: 122px"><asp:Label ID="txtTotalSO" Width="122px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
               
            </tr>
            <tr style="vertical-align:middle;">
                <td style="width: 130px; height: 30px;"><b>PPN</b></td>
                <td style="width: 122px; height: 30px;"><asp:Label ID="txtPPNSO" Width="77px" runat="server" CssClass="LblNoWidth"></asp:Label> % </td>
                                    <td style="width: 470px; height: 30px;">
                            <asp:Label ID="txtPPNSOValue" Width="223px" runat="server" CssClass="LblNoWidth"></asp:Label>
                   </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 130px" class="style1"><b>Grand Total</b></td>
                <td style="width: 122px">
                   
                            <asp:Label ID="txtGrandTotalSO" Width="122px" runat="server" CssClass="LblNoWidth" Enabled="False"></asp:Label>
                   </td>
                                                 
            </table>
    </fieldset>
        <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 151px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>

    
    <br />
        <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b><span style="color: Red">*</span></td>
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


