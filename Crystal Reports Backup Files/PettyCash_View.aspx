<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PettyCash_View.aspx.vb" Inherits="IBS.PettyCash_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>
        Parameter - Petty Cash</h2>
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
                <td width="250px" valign="bottom">
                    <b>Petty Cash No</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Department</b>
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                    <%--<asp:DropDownList ID="ddDepartment" runat="server">
                    </asp:DropDownList>--%>
                    <asp:DropDownList ID="DropDownList1" runat="server">
                        <asp:ListItem>IT</asp:ListItem>
                        <asp:ListItem>HRD</asp:ListItem>
                        <asp:ListItem>GA</asp:ListItem>
                        <asp:ListItem>Accounting</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />
                </td>
                <td align="right">
                    <%--<asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />--%>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" Width="100%" DataKeyNames="PkCashBond" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" Visible="false"
                            DataField="PkCashBond" SortExpression="PkCashBond" HeaderText="Pk">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CashBondNo"
                            SortExpression="CashBondNo" HeaderText="Petty Cash No">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CreatorDate"
                            SortExpression="CreatorDate" HeaderText="Create Date" DataFormatString="{0:dd-MMM-yyyy}">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="CreatorBy"
                            SortExpression="CreatorBy" HeaderText="Creator By">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="CreatorDept"
                            SortExpression="CreatorDept" HeaderText="Department">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="CreatorPosition"
                            SortExpression="CreatorPosition" HeaderText="Position">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="ApprovalStatus"
                            SortExpression="ApprovalStatus" HeaderText="Approval Status">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="ApproverPosition"
                            SortExpression="ApproverPosition" 
                            HeaderText="Approver Position">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                            ShowSelectButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowEditButton="true" EditText="Edit"
                            ControlStyle-Width="50px">
                            <ControlStyle Width="50px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                            ControlStyle-Width="50px">
                            <ControlStyle Width="50px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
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
