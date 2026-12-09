<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopDeliveryNoteDeliveryActual.aspx.vb" Inherits="IBS.PopDeliveryNoteDeliveryActual" %>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Select Delivery Note</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
        <script type="text/javascript" language="javascript">
            function setDeliveryNote(ctrl1, ctrl2, val1, val2) {
                window.opener.getDeliveryNoteValue(ctrl1, ctrl2, val1, val2);
                window.close();
            }
        </script>
        <style type="text/css">
        .style1 {width: 302px;}
        .style2 {width: 97px;}
        .auto-style1 {width: 378px;}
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
                                <asp:ListItem Value="2">Delivery Note Code</asp:ListItem>
                                <asp:ListItem Value="3">Sales Order Code</asp:ListItem>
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
                    DataKeyNames="Pk_TrDeliveryNoteHeader, DeliveryNoteCode, DeliveryType_Plan, TripNo_DN, CustName, Address, DeliveryNoteDate" 
                    AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />

                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="TripNo_DN" SortExpression="TripNo_DN" HeaderText="Trip No" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryNoteCode" SortExpression="DeliveryNoteCode" HeaderText="Delivery Note Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryType_Plan" SortExpression="DeliveryType_Plan" HeaderText="Delivery Type" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName" SortExpression="CustName" HeaderText="Customer" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Address" SortExpression="Address" HeaderText="Destination" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryNoteDate" SortExpression="DeliveryNoteDate" HeaderText="Delivery Note Date" >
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