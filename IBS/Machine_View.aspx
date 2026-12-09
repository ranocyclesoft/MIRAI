<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Machine_View.aspx.vb" Inherits="IBS.Machine_View" %>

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

        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script>

    <h2>Parameter - Machine -  View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom"><b>Machine Code</b></td>
                <td width="250px" valign="bottom"><b>Machine Name</b></td>
                <td width="250px" valign="bottom"><b>Machine Status</b></td>
                <td width="250px" valign="bottom"><b>Location</b></td>
                <td width="250px" valign="bottom"><b>Department</b></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" onkeypress="return blockSpecialChar(event)" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" onkeypress="return blockSpecialChar(event)" runat="server"></asp:TextBox></td>
                <td>
                    <asp:DropDownList ID="ddlMachineStatus" runat="server" CssClass="comboBox"
                        Width="190px">
                        <asp:ListItem Value="Ready to Use">Ready to Use</asp:ListItem>
                        <asp:ListItem Value="Service">Service</asp:ListItem>
                        <asp:ListItem Value="Stop">Stop</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td>
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="comboBox"
                        Width="190px">
                        <asp:ListItem Value="WIP 1">WIP 1</asp:ListItem>
                        <asp:ListItem Value="WIP 2">WIP 2</asp:ListItem>
                        <asp:ListItem Value="WIP 3">WIP 3</asp:ListItem>
                        <asp:ListItem Value="WIP 4">WIP 4</asp:ListItem>
                        <asp:ListItem Value="WIP 5">WIP 5</asp:ListItem>
                        <asp:ListItem Value="WIP 6">WIP 6</asp:ListItem>
                        <asp:ListItem Value="WIP 7">WIP 7</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td style="width: 250px">
                    <asp:HiddenField ID="hfDepartmentSearch" runat="server" />
                    <asp:TextBox ID="txtDepartmentSearch" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDepartmentSearch" runat="server" CssClass="Btn" Text="..." />
                </td>
                <td>&nbsp;</td>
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
                <td>
                    <br />
                    <br />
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
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" AllowSorting="True"
                    AutoGenerateColumns="False" DataKeyNames="Pk_MsMachine" EmptyDataText="No Data Available"
                    HorizontalAlign="Center" PageSize="50" Width="100%">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="MachineCode" SortExpression="MachineCode"
                            HeaderText="Machine Code">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="MachineName" SortExpression="MachineName"
                            HeaderText="Machine Name">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="MachineType" SortExpression="MachineType"
                            HeaderText="Machine Type">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="MachineStatus" SortExpression="MachineStatus"
                            HeaderText="Machine Status">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                      <%--  <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="ChamberName" SortExpression="ChamberName"
                            HeaderText="Steam Chamber">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>--%>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="Location" SortExpression="Location"
                            HeaderText="Location">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="DepartmentName" SortExpression="DepartmentName"
                            HeaderText="Department Name">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>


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
                <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" /></td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" /></td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" /></td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" /></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
