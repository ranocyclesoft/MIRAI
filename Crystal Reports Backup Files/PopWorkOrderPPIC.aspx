<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopWorkOrderPPIC.aspx.vb" Inherits="IBS.PopWorkOrderPPIC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
 <head id="Head1" runat="server">
        <title>Select Work Order</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetWorkOrderPPICValue(ctrl1, ctrl2, val1, val2) {
                window.opener.getWorkOrderPPICValue(ctrl1, ctrl2, val1, val2);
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
            .Btn
            {
                height: 26px;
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
                        <asp:ListItem Value="1">WO Code</asp:ListItem>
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
                    DataKeyNames="WorkOrderCode,SalesOrderCode" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProductionPlanCode" 
                            SortExpression="ProductionPlanCode" HeaderText="Production Plan Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WorkOrderCode" 
                            SortExpression="WorkOrderCode" HeaderText="Work Order Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                           <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesOrderCode" 
                            SortExpression="SalesOrderCode" HeaderText="SO Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                              <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName" 
                            SortExpression="CustName" HeaderText="Customer Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode" 
                            SortExpression="ItemParentCode" HeaderText="Item Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName" 
                            SortExpression="ItemParentName" HeaderText="Item Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MaterialCode" 
                            SortExpression="MaterialCode" HeaderText="Material Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MaterialName" 
                            SortExpression="MaterialName" HeaderText="Material Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Grade" 
                            SortExpression="Grade" HeaderText="Grade" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                               <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Stock" 
                            SortExpression="Stock" HeaderText="Stock" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Quantity" 
                            SortExpression="Quantity" HeaderText="Quantity" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                            <asp:BoundField ItemStyle-CssClass="GvItem" DataField="UOMQuantity" 
                            SortExpression="UOMQuantity" HeaderText="UOM" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingMale" 
                            SortExpression="ToolingMale" HeaderText="Tooling Male" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingFemale" 
                            SortExpression="ToolingFemale" HeaderText="Tooling Female" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberName" 
                            SortExpression="ChamberName" HeaderText="Chamber Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineName" 
                            SortExpression="MachineName" HeaderText="Machine Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Cavity" 
                            SortExpression="Cavity" HeaderText="Cavity" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CycleTime" 
                            SortExpression="CycleTime" HeaderText="Cycle Time" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                          <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProdPlanStartDateTime" 
                            SortExpression="ProdPlanStartDateTime" HeaderText="Start Date" DataFormatString="{0:dd-MMM-yyyy}">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProdPlanFinishDateTime" 
                            SortExpression="ProdPlanFinishDateTime" HeaderText="Finish Date" DataFormatString="{0:dd-MMM-yyyy}">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryDate" 
                            SortExpression="DeliveryDate" HeaderText="Delivery Date" DataFormatString="{0:dd-MMM-yyyy}">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" DataField="username_user" 
                            SortExpression="username_user" HeaderText="Creator User">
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
