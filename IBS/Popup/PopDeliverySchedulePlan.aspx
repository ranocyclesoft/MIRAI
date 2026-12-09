<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopDeliverySchedulePlan.aspx.vb" Inherits="IBS.PopDeliverySchedulePlan" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Select Trip From Delivery Schedule Plan</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
        <script type="text/javascript" language="javascript">
            function SetDeliverySchedulePlan(ctrl1, ctrl2, val1, val2)
            {
                window.opener.getDeliverySchedulePlanValues(ctrl1, ctrl2, val1, val2);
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
                <%--DataKeyNames="Pk_TrDeliveryPlanDetailTrip, DeliveryPlanCode, TripNo_Plan, DeliveryType_Plan, BranchCode, DriverName, VehicleCode, CustName, Destination"--%> 
                    
                <asp:GridView ID="gvData" 
                    runat="server" 
                    Width="100%" 
                    DataKeyNames="Pk_TrDeliveryPlanDetailTrip, DeliveryPlanCode, TripNo_Plan, BranchCode, DriverName, VehicleCode, CustName, Destination" 
                    AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="<center><b> No Data Available </b></center>" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />

                    <Columns>
                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Pk_TrDeliveryPlanDetailTrip" SortExpression="Pk_TrDeliveryPlanDetailTrip" HeaderText="Delivery Plan Detail Trip" Visible="false">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryPlanCode" SortExpression="DeliveryPlanCode" HeaderText="Delivery Plan Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="TripNo_Plan" SortExpression="TripNo_Plan" HeaderText="Trip Plan No" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

<%--                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryType_Plan" SortExpression="DeliveryType_Plan" HeaderText="Delivery Type" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>--%>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="BranchCode" SortExpression="BranchCode" HeaderText="Plant" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                           <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DriverName" SortExpression="DriverName" HeaderText="Driver Name" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="VehicleCode" SortExpression="VehicleCode" HeaderText="Vehicle Plan" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName" SortExpression="CustName" HeaderText="Customer" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Destination" SortExpression="Destination" HeaderText="Destination" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" SelectText="Select" ControlStyle-Width="35px" >
                            <ControlStyle Width="35px"></ControlStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>

            </div>
        </form>
    </body>
</html>