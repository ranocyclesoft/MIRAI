<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeBehind="User_View.aspx.vb" Inherits="IBS.User_View" %>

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
        
        function OpenPopupUserGroup(ctrl1, ctrl2) {
            window.open("PopUp/PopUserGroup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function getUserGroupValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    </script>

    <h2>
        Security - User - View</h2>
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
                    <b>Username</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>User Group</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfUserGroupSearch" runat="server" />
                    <asp:TextBox ID="txtUserGroupSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <asp:Button ID="btnBrowseUserGroupSearch" runat="server" Text="..." CssClass="Btn" />
                </td>
                <td width="250px" valign="top">
                    <%--<asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible = "false">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranchSearch" runat="server" />
                            <asp:TextBox ID="txtBranchSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranchSearch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                <td>
                    <%--<asp:UpdatePanel ID="UpdatePanel4" runat="server" Visible = "false">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPositionSearch" runat="server" />
                            <asp:TextBox ID="txtPositionSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBrowsePositionSearch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>--%>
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
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" Visible="True" runat="server" />
                </td>
                <td align="right">
                    <br />
                    <br />
                </td>
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowPaging="False" AllowSorting="true"
            AutoGenerateColumns="false" DataKeyNames="Pk_User" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="Username_User" HeaderText="Username" ItemStyle-CssClass="GvItem"
                    SortExpression="Username_User" />
                <asp:BoundField DataField="IpAddress_User" HeaderText="IP Address" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="IpAddress_User" />
                <asp:BoundField DataField="Email_User" HeaderText="Email" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Email_User" />
                <asp:BoundField DataField="Name_UserGroup" HeaderText="User Group" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Name_UserGroup" />
                <%-- <asp:BoundField DataField="Name_Branch" HeaderText="Branch" 
                        ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                        SortExpression="Name_Branch" Visible = "false" />
                    <asp:BoundField DataField="Name_Position" HeaderText="Position" 
                        ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                        SortExpression="Name_Position" Visible = "false" />--%>
                <asp:BoundField DataField="LastLogin_User" HeaderText="Last Login" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="LastLogin_User" DataFormatString = "{0:dd MMMM yyyy hh:mm tt}" />
                <asp:BoundField DataField="IsInUsed" HeaderText="In Use" ItemStyle-CssClass="GvItem"
                    ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" SortExpression="IsInUsed" />
                <asp:BoundField DataField="IsSysAdmin" HeaderText="Sysadmin" ItemStyle-CssClass="GvItem"
                    ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" SortExpression="IsSysAdmin" />
                <asp:BoundField DataField="IsDisabled" HeaderText="Disabled" ItemStyle-CssClass="GvItem"
                    ItemStyle-HorizontalAlign="Center" ItemStyle-Width="65px" SortExpression="IsDisabled" />
                <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" />
                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" />
                <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" />
                <asp:TemplateField>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkResetPassword" runat="server" OnClick="lnkResetPassword_Click"
                            CommandArgument='<%# Eval("Pk_User") %>'>Reset Password</asp:LinkButton>
                    </ItemTemplate>
                    <HeaderStyle Wrap="False" />
                    <ItemStyle Wrap="False" Width="5%" />
                </asp:TemplateField>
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
