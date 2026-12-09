<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" 
CodeBehind="HRDCashLoanApproval_View.aspx.vb" Inherits="IBS.HRDCashLoanApproval_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupDepartment(ctrl1, ctrl2) {
            window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

       </script>

    <h2>
        HRD - Cash Loan - Approval View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td valign="bottom" class="style1" style="width: 92px"><b>Cash Loan Code</b></td>
                <td width="250px" valign="bottom"><b>Department</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" class="style1" style="width: 92px"><asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td valign="top" style="width: 258px; height: 10px;">
                    <asp:HiddenField ID="hfDepartmentMutasion" runat="server" />
                    <asp:TextBox ID="txtDepartmentCL" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowseDepartmentMutasion" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                </td>
                <%--<td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                    <br />
                </td>--%>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data
        </legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <asp:GridView ID="gvData" runat="server" Width="100%" DataKeyNames="PkCashBond" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CashBondNo"
                            SortExpression="CashBondNo" HeaderText="Cash Loan Code">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CashLoanDate"
                            SortExpression="CashLoanDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CreatorBy"
                            SortExpression="CreatorBy" HeaderText="NIK">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CreatorName"
                            SortExpression="CreatorName" HeaderText="Employee Name">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="DepartmentName"
                            SortExpression="DepartmentName" HeaderText="Department Name">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="PositionName"
                            SortExpression="PositionName" HeaderText="Position Name">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="ApprovalStatus_CashLoan"
                            SortExpression="ApprovalStatus_CashLoan" HeaderText="Approval Status">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="ApprovalRemaks_CashLoan"
                            SortExpression="ApprovalRemaks_CashLoan" HeaderText="Approval Remaks">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <%--<asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="PositionName"
                            SortExpression="PositionName" HeaderText="Position">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>--%>
                        <asp:CommandField ControlStyle-Width="50px" ItemStyle-HorizontalAlign="Center" SelectText="Approval"
                    ShowSelectButton="true" >
                <ControlStyle Width="50px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                    </Columns>
                </asp:GridView>
        <%--<asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="PkCashBond" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="CashBondNo" HeaderText="Cash Loan Code" 
                    SortExpression="CashBondNo" />
                <asp:BoundField DataField="CreatorBy" HeaderText="Employee Code"
                    SortExpression="CreatorBy" />
                <asp:BoundField DataField="CreatorName" HeaderText="Employee Name"
                    SortExpression="CreatorName" />
                <asp:BoundField DataField="CreatorDate" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}"
                    SortExpression="CreatorDate" />
                <asp:BoundField DataField="ApprovalStatus_CashLoan" HeaderText="Approval Status" 
                    SortExpression="ApprovalStatus_CashLoan" />
                <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="Approval"
                    ShowSelectButton="true" CancelText="" DeleteText="" EditText="" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
            </Columns>
        </asp:GridView>--%>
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
