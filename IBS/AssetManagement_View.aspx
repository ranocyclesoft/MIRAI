<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetManagement_View.aspx.vb" Inherits="IBS.AssetManagement_View" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Finance & Accouting - Asset Management -  View</h2>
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
                <td width="250px" valign="bottom"><b>Fixed Asset Code</b></td>
                <td width="250px" valign="bottom"><b>Fixed Asset Name</b></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox></td>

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
                    <%--<asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />--%>
                </td>
                <td>
                    <br />
                    <br />
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" Visible="false" />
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
                    AutoGenerateColumns="False" DataKeyNames="Pk_TrAssetRegistration" EmptyDataText="No Data Available"
                    HorizontalAlign="Center" PageSize="50" Width="100%">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px"
                            DataField="AssetRegistrationCode" SortExpression="AssetRegistrationCode"
                            HeaderText="FA Code">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="500px"
                            DataField="AssetRegistrationName" SortExpression="AssetRegistrationName"
                            HeaderText="FA Name">
                            <ItemStyle CssClass="GvItem" Width="500px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="AssetRegistrationDate" SortExpression="AssetRegistrationDater"
                            HeaderText="Receive Date" DataFormatString="{0:dd-MMM-yyyy}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="BranchName" SortExpression="BranchName"
                            HeaderText="Plant">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="AssetRegistrationUser" SortExpression="AssetRegistrationUser"
                            HeaderText="User">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px"
                            DataField="AssetRegistrationStatus" SortExpression="AssetRegistrationStatus"
                            HeaderText="Status">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px"
                            DataField="ModifiedStatus" SortExpression="ModifiedStatus"
                            HeaderText="Modified Status">
                            <ItemStyle CssClass="GvItem" Width="200px" />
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
                        <%-- <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                        <ControlStyle Width="35px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        --%>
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
