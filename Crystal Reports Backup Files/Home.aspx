<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Home.aspx.vb" Inherits="IBS.Home" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <br />
    <table width="100%">
        <tr style="height: 30px; vertical-align: middle;">
            <td width="40%" valign="top">
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr>
                        <td style="height: 201px">
                            <h2>Task List</h2>
                            <asp:Label ID="lblNotification" runat="server" Visible="false" CssClass="Lbl"></asp:Label>
                            <br />
                            <asp:HyperLink ID="hlAssetRegistrationApproval" Visible="false" runat="server" NavigateUrl="AssetRegistrationApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlAssetMutationApproval" Visible="false" runat="server" NavigateUrl="AssetMutationApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlAssetWriteOffApproval" Visible="false" runat="server" NavigateUrl="AssetWriteOffApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlPurchaseRequestApproval" Visible="false" runat="server" NavigateUrl="PurchaseRequestApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlEmployeeMutasionApproval" Visible="false" runat="server" NavigateUrl="HRDEmployeeMutasionApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlCashLoanApproval" Visible="false" runat="server" NavigateUrl="HRDCashLoanApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlLeaveRequestApproval" Visible="false" runat="server" NavigateUrl="HRDLeaveRequestApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlOvertimeApproval" Visible="false" runat="server" NavigateUrl="HRDOvertimeApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlRejectAnalysisApproval" Visible="false" runat="server" NavigateUrl="RejectAnalysisApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlWeightDataApproval" Visible="false" runat="server" NavigateUrl="WeightDataApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlPayrollProcess" Visible="false" runat="server" NavigateUrl="PayrollProcessApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlPurchaseOrder" Visible="false" runat="server" NavigateUrl="PurchaseOrderApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlGoodsReceive" Visible="false" runat="server" NavigateUrl="GoodsReceiveApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlQuotation" Visible="false" runat="server" NavigateUrl="QuotationApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlSalesOrder" Visible="false" runat="server" NavigateUrl="SalesOrderApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlMutationInOut" Visible="false" runat="server" NavigateUrl="MutationOutApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlStockOpname" Visible="false" runat="server" NavigateUrl="StockOpnameApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlInvoiceVendor" Visible="false" runat="server" NavigateUrl="VendorReceivedApproval_View.aspx"></asp:HyperLink>

                            <asp:HyperLink ID="hlSalesInvoice" Visible="false" runat="server" NavigateUrl="SalesInvoice_ApprovalView.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlPaymentVoucher" Visible="false" runat="server" NavigateUrl="PaymentVoucherApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlARVoucher" Visible="false" runat="server" NavigateUrl="ARVoucherApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlBankRecon" Visible="false" runat="server" NavigateUrl="BankReconciliationApproval_View.aspx"></asp:HyperLink>

                            <asp:HyperLink ID="hlDeliveryNote" Visible="false" runat="server" NavigateUrl="DeliveryNoteApproval_View.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlSalesReturn" Visible="false" runat="server" NavigateUrl="SalesReturnApproval_View.aspx"></asp:HyperLink>

                            <%--  <asp:GridView ID="GrdTaskList" SkinID="GridviewDefaultHome" runat="server" AllowPaging="True"
                                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="Pk_MsApprovalType" Style="background-color: transparent"
                                BackColor="White"  ShowHeader="False">
                                <Columns>
                                    <asp:BoundField DataField="TaskList" ShowHeader="False">
                                        <ItemStyle Font-Size="10px" Font-Strikeout="False" />
                                    </asp:BoundField>
                                    <asp:TemplateField>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkDetailTask" runat="server" Width="50px" OnClick="lnkDetailTask_Click">Detail</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle BackColor="Transparent" Font-Size="10px" />
                                <AlternatingRowStyle BackColor="Transparent" />
                            </asp:GridView>
                            <asp:Label ID="LabelMessage" runat="server" Font-Bold="True" ForeColor="#000"></asp:Label>--%>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <br />
                            <br />
                            <br />
                            &nbsp;
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <h2>Reminder List</h2>
                            <asp:Label ID="lblReminderTask" runat="server" Visible="false" CssClass="Lbl"></asp:Label>
                            <br />
                            <asp:HyperLink ID="hlEmpReminder" Visible="false" runat="server" NavigateUrl="EmployeeReminder_List.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlDocReminder" Visible="false" runat="server" NavigateUrl="DocumentReminder_List.aspx"></asp:HyperLink>
                            <asp:HyperLink ID="hlNcrReminder" Visible="false" runat="server" NavigateUrl="NCR_Reminder.aspx"></asp:HyperLink>

                            <%-- <asp:GridView ID="GridReminder" SkinID="GridviewDefaultHome" runat="server" AllowPaging="True"
                                AllowSorting="True" AutoGenerateColumns="False" DataKeyNames="Pk_InventoryDocument_Id"
                                Style="background-color: transparent" BackColor="White" ShowHeader="False">
                                <Columns>
                                    <asp:BoundField DataField="Reminder" ShowHeader="False">
                                        <ItemStyle Font-Size="10px" Font-Strikeout="False" />
                                    </asp:BoundField>
                                    <asp:TemplateField>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtReminder" runat="server"></asp:TextBox>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkReminders" runat="server" Width="50px" OnClick="lnkReminders_Click">Detail</asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <RowStyle BackColor="Transparent" Font-Size="10px" />
                                <AlternatingRowStyle BackColor="Transparent" />
                            </asp:GridView>
                            <asp:Label ID="lblMessageReminder" runat="server" Font-Bold="True" ForeColor="#000"></asp:Label>--%>
                        </td>
                    </tr>
                </table>
            </td>
            <td>
                <img  src="Images/MaxfosDashboard.jpg"/></td>
        </tr>
    </table>
</asp:Content>
