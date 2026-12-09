<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master"
    CodeBehind="RejectAnalysisApproval_View.aspx.vb" Inherits="IBS.RejectAnalysisApproval_View" %>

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

    <h2>QC - Reject Analysis - Approval View</h2>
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
                <td width="250px" valign="bottom"><b>Work Order Code</b></td>
                <td width="250px" valign="bottom"><b>Item Name</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="TextBox1" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <%--&nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="TextBox1" />--%>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2" class="style1" style="width: 81px">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                </td>
                <%--<td class="style1" style="width: 81px">
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                </td>--%>
                <td align="right">
                   <%-- <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />--%>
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
                    AutoGenerateColumns="False" DataKeyNames="Pk_TrRejectAnalysisHeader" EmptyDataText="No Data Available"
                    HorizontalAlign="Center" PageSize="50" Width="100%">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>

                        <asp:BoundField DataField="RejectAnalysisCode" HeaderText="Reject Code" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="RejectAnalysisCode">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="WorkOrderCode" HeaderText="Work Order" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="200px" SortExpression="WorkOrderCode">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ItemParentName" HeaderText="Item Name" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="200px" SortExpression="ItemParentName">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <%--<asp:BoundField DataField="MachineName" HeaderText="Asset" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="200px"   SortExpression="MachineName" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>--%>
                        <asp:BoundField DataField="ApprovalStatus_DataReject" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="ApprovalStatus_DataReject">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField DataField="ApprovalRemaks_DataReject" HeaderText="Approval Remaks" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="200px" SortExpression="ApprovalRemaks_DataReject">
                            <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:CommandField ControlStyle-Width="80px" ItemStyle-HorizontalAlign="Center" SelectText="Approval"
                            ShowSelectButton="true" CancelText="" DeleteText="" EditText="">
                            <ControlStyle Width="80px" />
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
