<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master"
    CodeBehind="UserLock_View.aspx.vb" Inherits="IBS.UserLock_View" %>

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

        function OpenPopupUserGroup(ctrl1, ctrl2) {
            window.open("PopUp/PopUserGroup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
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

        function getUserGroupValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script>

    <h2>
        Security - User Lock Management - View</h2>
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
                <td width="250px" valign="bottom">
                    <b></b>
                </td>
                <%--Branch--%>
                <td valign="bottom">
                    <b></b>
                </td>
                <%--Position--%>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                    <asp:Button ID="Button1" runat="server" Text="" BackColor="White" BorderColor="White"
                        BorderStyle="None" />
                </td>
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfUserGroupSearch" runat="server" />
                    <asp:TextBox ID="txtUserGroupSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <asp:Button ID="btnBrowseUserGroupSearch" runat="server" Text="..." CssClass="Btn" />
                </td>
                <%--<td width="250px" valign="top">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" Visible = "false">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranchSearch" runat="server" />
                            <asp:TextBox ID="txtBranchSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranchSearch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server" Visible = "false">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPositionSearch" runat="server" />
                            <asp:TextBox ID="txtPositionSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Button ID="btnBrowsePositionSearch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>--%>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="3">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    <%--<asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />--%>
                </td>
                <td align="right">
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" Width="100%" DataKeyNames="Pk_User" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" OnRowCommand="gvData_RowCommand" OnRowDataBound="gvData_RowDataBound"
                    EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Username_User" SortExpression="Username_User"
                            HeaderText="Username" >
                           
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="IpAddress_User"
                            SortExpression="IpAddress_User" HeaderText="IP Address" >
                           
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Email_User"
                            SortExpression="Email_User" HeaderText="Email" >
                           
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Name_UserGroup"
                            SortExpression="Name_UserGroup" HeaderText="User Group" >
                           
                        </asp:BoundField>
                        <%--<asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Name_Branch" SortExpression="Name_Branch" HeaderText="Branch" Visible = "false"  />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Name_Position" SortExpression="Name_Position" HeaderText="Position" Visible = "false" />--%>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="LastLogin_User"
                            SortExpression="LastLogin_User" HeaderText="Last Login" DataFormatString = "{0:dd MMMM yyyy hh:mm tt}" >
                           
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="65px" ItemStyle-HorizontalAlign="Center"
                            DataField="IsInUsed" SortExpression="IsInUsed" HeaderText="In Use" >
                           
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="65px" ItemStyle-HorizontalAlign="Center"
                            DataField="IsSysAdmin" SortExpression="IsSysAdmin" HeaderText="Sysadmin" >
                           
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="65px" ItemStyle-HorizontalAlign="Center"
                            DataField="IsDisabled" SortExpression="IsDisabled" HeaderText="Disabled" >
                           
                        </asp:BoundField>
                        <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton runat="server" ID="Redirect1"  CommandName="LockUnlock" CommandArgument='<%# Container.DisplayIndex %>' Text="Enabled"></asp:LinkButton>
               <%-- <asp:Button  ID="Redirect1" runat="server"
                    CommandName="Redirect" OnClick="Redirect1_Click"
                    Text="Enable" />--%>
            </ItemTemplate>
        </asp:TemplateField>

                         <asp:TemplateField>
            <ItemTemplate>
                <asp:LinkButton runat="server" ID="Redirect2"  CommandName="IsNotUse" CommandArgument='<%# Container.DisplayIndex %>'  Text="Set Not In Use"></asp:LinkButton>
               <%-- <asp:Button  ID="Redirect1" runat="server"
                    CommandName="Redirect" OnClick="Redirect1_Click"
                    Text="Enable" />--%>
            </ItemTemplate>
        </asp:TemplateField>
<%--                        <asp:CommandField  ItemStyle-HorizontalAlign="Center"   ShowSelectButton="true" SelectText="Enable" ControlStyle-Width="70px" />--%>
<%--                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowEditButton="true" EditText="Set Not In Use" ControlStyle-Width="70px" />--%>
                    
                    </Columns>
                </asp:GridView>
                </ContentTemplate>
    </asp:UpdatePanel>
    <br />
        <label runat="server" id="lb"></label>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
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
