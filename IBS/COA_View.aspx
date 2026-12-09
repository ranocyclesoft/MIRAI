<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="COA_View.aspx.vb" Inherits="IBS.COA_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script type="text/javascript">
        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }

    </script>
<h2>
        Parameter - Chart Of Account - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>COA Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>COA Name</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Plant</b>
                </td>
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtCOACodeSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtCOANameSearch" MaxLength="100" CssClass="Txt"  runat="server"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                    <asp:DropDownList ID="cboEntity" runat="server" CssClass="ComboBox" TabIndex="1" Width="190px">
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
                <td>
                  <br />
                    <br />
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                    <br />
                </td>
                <td align="right">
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
            AutoGenerateColumns="False" DataKeyNames="Pk_MsCOA" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>

                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="COACode"
                    SortExpression="COACode" HeaderText="COA Code" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" DataField="COAName"
                    SortExpression="COAName" HeaderText="COA Name" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="BranchName"
                    SortExpression="BranchName" HeaderText="Plant" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField>
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="CoaType"
                    SortExpression="CoaType" HeaderText="Type" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField>
                 <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="COALevel"
                    SortExpression="COALevel" HeaderText="Level" >
                <ItemStyle CssClass="GvItem" Width="50px" />
                </asp:BoundField>     
                 <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="COACode"
                    SortExpression="COACode" HeaderText="CMD" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField>      
                  <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="COAGrup"
                    SortExpression="COAGrup" HeaderText="Grup" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField> 
                 <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="COAReport"
                    SortExpression="COAReport" HeaderText="Report" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField>      
                 <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="COAPosition"
                    SortExpression="COAPosition" HeaderText="Position" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField>               
                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="75px" DataField="CurrencyCode"
                    SortExpression="CurrencyCode" HeaderText="Currency" >
                <ItemStyle CssClass="GvItem" Width="75px" />
                </asp:BoundField>               
               
               <%--  <asp:CommandField ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                    SelectText="View" ControlStyle-Width="20px" >
                <ControlStyle Width="20px" />
                <ItemStyle HorizontalAlign="Center" Width="50px" />
                </asp:CommandField>--%>
                <asp:CommandField ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ShowEditButton="true"
                    EditText="Edit" ControlStyle-Width="20px" >
                <ControlStyle Width="20px" />
                <ItemStyle HorizontalAlign="Center" Width="50px" />
                </asp:CommandField>
                <asp:CommandField ItemStyle-Width="50px" ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true"
                    DeleteText="Delete" ControlStyle-Width="20px" >
                
                <ControlStyle Width="20px" />
                <ItemStyle HorizontalAlign="Center" Width="50px" />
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