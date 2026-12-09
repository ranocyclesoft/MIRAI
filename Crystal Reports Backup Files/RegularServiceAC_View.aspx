<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RegularServiceAC_View.aspx.vb" Inherits="IBS.RegularServiceAC_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>--%>

<h2>Parameter - Regular AC Service -  View</h2>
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
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom"><b>Service Code</b></td>
                <td width="250px" valign="bottom"><b>Room Name</b></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtCode" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                    </b>
                </td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtName" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            
                    </b>
                </td>
                
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td >&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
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
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                 <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_MsServiceAC" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                    <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="ServiceCode" SortExpression="ServiceCode" 
                            HeaderText="Service Code" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" 
                            DataField="RoomName" SortExpression="RoomName" 
                            HeaderText="Room Name" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="Date" DataFormatString="{0:dd-MMM-yyyy}" SortExpression="Date" 
                            HeaderText="Date" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="Qty" SortExpression="Qty" 
                            HeaderText="Quantity" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                         <%--<asp:BoundField DataField="Pk_MsBank" HeaderText="Pk" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Pk_MsVehicle" Visible="false">--%>

                        <%--<ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>--%>

                    <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                        <ControlStyle Width="35px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
                <table>
                    <tr align="right">
                        <td><asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" /></td>
                        <td><asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" /></td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td><asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" /></td>
                        <td><asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" /></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
