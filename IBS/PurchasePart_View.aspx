<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PurchasePart_View.aspx.vb" Inherits="IBS.PurchasePart_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

 
    //function blockSpecialChar(e) {
    //        var k = e.keyCode;
    //        return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
    //}

</script>

<h2>Parameter - Purchase Part -  View</h2>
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
                <td width="250px" valign="bottom"><b>Purchase Part Code</b></td>
                <td width="250px" valign="bottom"><b>Purchase Part Name</b></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="top"><asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
                <td width="250px" valign="top"><asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
                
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
            AutoGenerateColumns="False" DataKeyNames="Pk_MsPurchasingPart" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="PurchasePartCode" SortExpression="PurchasePartCode" 
                            HeaderText="Purchase Part Code" >
                        <ItemStyle CssClass="GvItem" Width="120px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="PurchasePartName" SortExpression="PurchasePartName" 
                            HeaderText="Purchase Part Name" >
                        <ItemStyle CssClass="GvItem" Width="120px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="120px" 
                            DataField="Type" SortExpression="Type" 
                            HeaderText="Type" >
                        <ItemStyle CssClass="GvItem" Width="120px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="120px" 
                            DataField="Category" SortExpression="Category" 
                            HeaderText="Category" >
                        <ItemStyle CssClass="GvItem" Width="120px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="120px" 
                            DataField="SubCategory" SortExpression="SubCategory" 
                            HeaderText="Sub Category" >
                        <ItemStyle CssClass="GvItem" Width="120px" />
                        </asp:BoundField>
                         <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="120px" 
                            DataField="Durability" SortExpression="Durability" 
                            HeaderText="Durability" >
                        <ItemStyle CssClass="GvItem" Width="120px" />
                        </asp:BoundField>
                                          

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
