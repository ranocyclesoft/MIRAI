<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopWarehouseMutationOut.aspx.vb" Inherits="IBS.PopWarehouseMutationOut" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head id="Head1" runat="server">
        <title>Select Stock </title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetWarehouseMutationOutValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, val1, val2, val3, val4, val5, val6, val7) {
                window.opener.getWarehouseMutationOutValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, val1, val2, val3, val4, val5, val6, val7);
                window.close();
            }
        </script>
        <style type="text/css">
            .style1
            {
                width: 302px;
            }
            .style2
            {
                width: 97px;
            }
        </style>
    </head>
    <body>
        <form id="form1" runat="server">
            <div>
                <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
                <br />
                <table width="100%">
                <tr>
                <td class="style2">Search Criteria</td>
                <td class="style1">
                    <asp:DropDownList ID="ddlSearhBy" runat="server" CssClass="comboBox">
                        <asp:ListItem Value="0">- All -</asp:ListItem>
                        <asp:ListItem Value="1">Stock Code</asp:ListItem>
                        <asp:ListItem Value="2">Stock Name</asp:ListItem>
                    </asp:DropDownList>&nbsp;<asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                <td>
                    <asp:Button ID="btnSearch" runat="server" CssClass="Btn" Text="Search" />
                    </td>                
                </tr>
                <tr>
                <td class="style2">&nbsp;</td>
                <td class="style1">&nbsp;</td>
                <td>&nbsp;</td>                
                </tr>
                </table>
                             <%--  DataKeyNames="Pk_WarehouseStockDetail,WarehouseStockCode,WarehouseStockName,QuantityStock,UomName,Density,Value" AllowSorting="True"--%>
                <asp:GridView ID="gvData" runat="server" Width="100%" 
                    DataKeyNames="Pk_WarehouseStockDetail,WarehouseStockCode,WarehouseStockName,QuantityStock,UomName,Density,Value" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                             <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WarehouseStockCode" 
                            SortExpression="WarehouseStockCode" HeaderText="Stock Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                         
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WarehouseStockName" 
                            SortExpression="WarehouseStockName" HeaderText="Stock Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DateIn" 
                            SortExpression="DateIn" HeaderText="Date In" DataFormatString="{0:dd-MMM-yyyy}">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Quantity" 
                            SortExpression="Quantity" HeaderText="Quantity" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                          <asp:BoundField ItemStyle-CssClass="GvItem" DataField="QuantityStock" 
                            SortExpression="QuantityStock" HeaderText="Total Quantity" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="UomName" 
                            SortExpression="UomName" HeaderText="UOM Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                           <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Density" 
                            SortExpression="Density" HeaderText="Density" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                          <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Value" 
                            SortExpression="Value" HeaderText="Value" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" 
                            SelectText="Select" ControlStyle-Width="35px" >
<ControlStyle Width="35px"></ControlStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
            </div>
        </form>
    </body>
</html>

