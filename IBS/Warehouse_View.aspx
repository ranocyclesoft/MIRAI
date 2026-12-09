<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" 
CodeBehind="Warehouse_View.aspx.vb" Inherits="IBS.Warehouse_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script>

    <h2>
        Parameter - Warehouse - View</h2>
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
                    <b>Warehouse Code</b>
                </td>
                 <td width="250px" valign="bottom"><b>Warehouse Name</b></td>
                <td width="250px" valign="bottom"><b>Plant</b></td>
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
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" onkeypress="return blockSpecialChar(event)" runat="server" 
                        Width="133px"></asp:TextBox>
                </td>
                <td width="250px" valign="top"><asp:TextBox ID="txtNameSearch" MaxLength="100" 
                        CssClass="Txt" onkeypress="return blockSpecialChar(event)" runat="server" Width="128px"></asp:TextBox></td>
                
                <td>
                    <asp:HiddenField ID="hfBranch" runat="server" />
                    <asp:TextBox ID="txtBranch" Width="100px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" />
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
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_MsWarehouse" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="WarehouseCode" SortExpression="WarehouseCode" 
                            HeaderText="Warehouse Code" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" 
                            DataField="WarehouseName" SortExpression="WarehouseName" 
                            HeaderText="Warehouse Name" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                 <%--         <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" 
                            DataField="WarehouseType" SortExpression="WarehouseType" 
                            HeaderText="Type" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>--%>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" 
                            DataField="Plant" SortExpression="Plant" 
                            HeaderText="Plant" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <%-- <asp:BoundField DataField="Pk_MsWarehouse" HeaderText="Pk" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Pk_MsWarehouse" Visible="false">

                        <ItemStyle CssClass="GvItem" Width="100px" />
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
