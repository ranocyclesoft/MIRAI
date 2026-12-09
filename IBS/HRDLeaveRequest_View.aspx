<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master"
    CodeBehind="HRDLeaveRequest_View.aspx.vb" Inherits="IBS.HRDLeaveRequest_View" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function OpenPopupPosition(ctrl1, ctrl2) {
            window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function getPositionValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupRackGroup(ctrl1, ctrl2) {
            window.open("PopUp/PopRack.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function getRackGroupValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    </script>

    <h2>HRD - Utility - View</h2>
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
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom"><b>Leave Request Code</b></td>
                <td width="250px" valign="bottom"><b>Employee Name</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">

                <td width="250px" valign="top">
                    <asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmployee" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>&nbsp;</td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />
                </td>
                <td>
                    <br />
                    <br />
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                    <br />
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" AllowSorting="True"
                    AutoGenerateColumns="False" DataKeyNames="Pk_TrLeaveRequestHeader" EmptyDataText="No Data Available"
                    HorizontalAlign="Center" PageSize="50" Width="100%">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>

                        <asp:BoundField DataField="LeaveReqNo" HeaderText="Leave Request Code"
                            SortExpression="LeaveReqNo" />
                        <asp:BoundField DataField="DateLeave" HeaderText="Date"
                            SortExpression="DateLeave" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name"
                            SortExpression="EmployeeName" />
                        <asp:BoundField DataField="DepartmentName" HeaderText="Department Name"
                            SortExpression="DepartmentName" Visible="false" />
                        <asp:BoundField DataField="DepartmentName" HeaderText="Department"
                            SortExpression="DepartmentName"></asp:BoundField>
                        <asp:BoundField DataField="ApprovalStatus_LeaveRequest" HeaderText="Approval Status"
                            SortExpression="ApprovalStatus_LeaveRequest" />
                        <asp:BoundField DataField="ApprovalRemaks_LeaveRequest" HeaderText="Approval Remaks"
                            SortExpression="ApprovalRemaks_LeaveRequest" />
                        <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                            ShowSelectButton="true">
                            <ControlStyle Width="24px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                            ShowEditButton="true">
                            <ControlStyle Width="24px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                            ShowDeleteButton="true">
                            <ControlStyle Width="35px" />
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
