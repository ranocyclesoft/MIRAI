<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopDeliveryPlan_DeliveryActual.aspx.vb" Inherits="IBS.PopDeliveryPlan_DeliveryActual" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Select Delivery Schedule Plan</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
        <script type="text/javascript" language="javascript">
            function SetDeliveryPlan(ctrl1, ctrl2, val1, val2)
            {
                window.opener.getDeiveryPlanValue(ctrl1, ctrl2, val1, val2);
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
                            <asp:ListItem Value="1">Delivery Plan Code</asp:ListItem>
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
            <div >
                <asp:GridView ID="gvData" 
                    runat="server" 
                    Width="100%" 
                    DataKeyNames="Pk_TrDeliveryPlanHeader, DeliveryPlanCode, EmployeeName, VehicleCode, BranchName"  
                    AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="<center><b> No Data Available </b></center>">
                
                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                <AlternatingRowStyle CssClass="GvRowAlternate" />
                <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryPlanCode" SortExpression="DeliveryPlanCode" HeaderText="Delivery Plan Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="EmployeeName" SortExpression="EmployeeName" HeaderText="Driver Name">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="VehicleCode" SortExpression="VehicleCode" HeaderText="Vehicle Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="BranchName" SortExpression="BranchName" HeaderText="Plant" >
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