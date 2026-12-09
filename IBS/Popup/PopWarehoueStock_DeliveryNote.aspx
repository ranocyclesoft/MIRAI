<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopWarehoueStock_DeliveryNote.aspx.vb" Inherits="IBS.PopWarehoueStock_DeliveryNote" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Select Warehouse Stock</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
        <script type="text/javascript" language="javascript">
            function SetWarehouseStock(ctrl1, ctrl2, val1, val2)
            {
                window.opener.getWarehouseStockValues(ctrl1, ctrl2, val1, val2);
                window.close();
            }
        </script>
        <style type="text/css">
            .style1 {width: 500px;}
            .style2 {width: 97px;}
            .auto-style1 {width: 500px;}
        </style>
    </head>

    <body>
        <form id="form1" runat="server">
            <div>
                <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
                <br />
            </div>

            <table width="100%">
                <tr>
                    <td class="style2">Search Criteria</td>
                    <td class="style1">
                        <asp:DropDownList ID="ddlSearhBy" runat="server" CssClass="comboBox">
                            <asp:ListItem Value="0">- All -</asp:ListItem>
                            <asp:ListItem Value="1">Warehouse Name</asp:ListItem>
                        </asp:DropDownList>
                         &nbsp;
                        <asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt" Width="183px"></asp:TextBox>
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

           <asp:GridView ID="gvData" 
                    runat="server" 
                    Width="100%" 
                    DataKeyNames="Pk_WarehouseStock, WarehouseName, ItemParentName, Quantity, UoMName"  
                    AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="<center><b> No Data Available </b></center>">

               <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
               <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
               <AlternatingRowStyle CssClass="GvRowAlternate" />
               <PagerStyle CssClass="GvPager" />

               <Columns>
                   <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WarehouseName" SortExpression="WarehouseName" HeaderText="Warehouse Name">
                       <ItemStyle CssClass="GvItem"></ItemStyle>
                   </asp:BoundField>

                   <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName" SortExpression="ItemParentName" HeaderText="Item Name">
                       <ItemStyle CssClass="GvItem"></ItemStyle>
                   </asp:BoundField>

                   <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Quantity" SortExpression="Quantity" HeaderText="Quantity Stock" >
                       <ItemStyle CssClass="GvItem"></ItemStyle>
                   </asp:BoundField>

                   <asp:BoundField ItemStyle-CssClass="GvItem" DataField="UoMName" SortExpression="UoMName" HeaderText="UOM Name" >
                       <ItemStyle CssClass="GvItem"></ItemStyle>
                   </asp:BoundField>

                   <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" SelectText="Select" ControlStyle-Width="35px" >
                       <ControlStyle Width="35px"></ControlStyle>
                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                   </asp:CommandField>
               </Columns>

           </asp:GridView>
        </form>
    </body>
</html>