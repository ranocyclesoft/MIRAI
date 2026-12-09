<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PayrollProcessApproval_View.aspx.vb" Inherits="IBS.PayrollProcessApproval_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        HRD - Payroll Process - Approval View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
              
    </fieldset>
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_ResultPayrollProcessApprove" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="ResultPayrollProcessApproveCode" HeaderText="Payroll Process Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="ResultPayrollProcessApproveCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="ResultPayrollProcessApproveDate" HeaderText="Payroll Process Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ResultPayrollProcessApproveDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="ResultBatch" HeaderText="Batch" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ResultBatch" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

               <%-- <asp:BoundField DataField="ResultProcessSalaryOrTHR" HeaderText="Process" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ResultProcessSalaryOrTHR" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                 <asp:BoundField DataField="TotalPayrollProcess" HeaderText="Total Payroll" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="TotalPayrollProcess" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>--%>

                 <asp:BoundField DataField="ApprovalStatus_PayrollProcess" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ApprovalStatus_PayrollProcess" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                  <asp:BoundField DataField="ApprovalRemarks_PayrollProcess" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ApprovalRemarks_PayrollProcess" >
                <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:BoundField>

                <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="Approval"
                    ShowSelectButton="true" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                               
            </Columns>
        </asp:GridView>
         </ContentTemplate>
    </asp:UpdatePanel>
        <br />
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" />
                        </td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" />
                        </td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" />
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
