<%@ Page Language="VB" Title="Select Warehouse Group" AutoEventWireup="false" Inherits="IBS.PopWarehouseOpname" Codebehind="PopWarehouseOpname.aspx.vb" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head id="Head1" runat="server">
        <title>Select Finished Good</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetWarehouseOpnameValue(ctrl1, ctrl2,ctrl3,ctrl4,ctrl5,ctrl6,ctrl7, val1, val2, val3, val4, val5, val6, val7) {
                window.opener.getWarehouseOpnameValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6,ctrl7, val1, val2, val3, val4, val5, val6, val7);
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
                        <asp:ListItem Value="1">Finished Good Code</asp:ListItem>
                        <asp:ListItem Value="2">Finished Good Name</asp:ListItem>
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
                <asp:GridView ID="gvData" runat="server" Width="100%" 
                    DataKeyNames="Pk_WarehouseStock,WarehouseName,Fk_MsWarehouse,Fk_MsItem,ItemParentCode,ItemParentName,Weight,Density,Quantity" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WarehouseName" 
                            SortExpression="WarehouseName" HeaderText="Warehouse" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode" 
                            SortExpression="ItemParentCode" HeaderText="FG Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName" 
                            SortExpression="ItemParentName" HeaderText="FG Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>


                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Weight" 
                            SortExpression="Weight" HeaderText="Weight" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>


                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Density" 
                            SortExpression="Density" HeaderText="Density" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Quantity" 
                            SortExpression="Quantity" HeaderText="Quantity" >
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
