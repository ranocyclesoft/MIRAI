<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopGoodReceiptVR.aspx.vb" Inherits="IBS.PopGoodReceiptVR" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Select Good Receipt</title>
    <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />

    <script type="text/javascript" language="javascript">
        //function SetGoodReceiptValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6,ctrl7,ctrl8, val1, val2, val3, val4, val5, val6,val7,val8) {
        //    window.opener.getGoodReceiptValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6,ctrl7,ctrl8, val1, val2, val3, val4, val5, val6,val7,val8);
        //    window.close();
        //}
        function SetGoodReceiptVRValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
            window.opener.getGoodReceiptVRValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5);
            window.close();
        }
    </script>
    <style type="text/css">
        .style1 {
            width: 302px;
        }

        .style2 {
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
                            <asp:ListItem Value="1">Good Receipt Code</asp:ListItem>
                            <%-- <asp:ListItem Value="2">Supplier</asp:ListItem>--%>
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
                DataKeyNames="PK_TrGoodReceiveHeader,GoodReceiveCode,Fk_TrPurchaseOrderHeader,PurchaseOrderCode,QuantityGR,Price,PPN,PPNValue,GrandTotal" AllowSorting="True"
                AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                EmptyDataText="No Data Available">
                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                <AlternatingRowStyle CssClass="GvRowAlternate" />
                <PagerStyle CssClass="GvPager" />
                <Columns>

                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="GoodReceiveCode"
                        SortExpression="GoodReceiveCode" HeaderText="Good Receipt Code">
                        <ItemStyle CssClass="GvItem"></ItemStyle>
                    </asp:BoundField>

                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="PurchaseOrderCode"
                        SortExpression="PurchaseOrderCode" HeaderText="Purchase Order Code">
                        <ItemStyle CssClass="GvItem"></ItemStyle>
                    </asp:BoundField>

                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="QuantityGR"
                        SortExpression="QuantityGR" HeaderText="Qty">
                        <ItemStyle CssClass="GvItem"></ItemStyle>

                    </asp:BoundField>

                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Price"
                        SortExpression="Price" HeaderText="Price"  DataFormatString="Rp. {0:N2}">
                        <ItemStyle CssClass="GvItem" HorizontalAlign="Right"></ItemStyle>

                    </asp:BoundField>

                    <%--    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Value"
                        SortExpression="Value" HeaderText="Value (P x Q)">
                        <ItemStyle CssClass="GvItem"></ItemStyle>

                    </asp:BoundField>--%>

                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="PPN"
                        SortExpression="PPN" HeaderText="PPN (%)">
                        <ItemStyle CssClass="GvItem"></ItemStyle>

                    </asp:BoundField>

                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="PPNValue"
                        SortExpression="PPNValue" HeaderText="PPN (Value)"  DataFormatString="Rp. {0:N2}">
                        <ItemStyle CssClass="GvItem" HorizontalAlign="Right"></ItemStyle>

                    </asp:BoundField>

                    <asp:BoundField ItemStyle-CssClass="GvGT" DataField="GrandTotal"
                        SortExpression="GrandTotal" HeaderText="Grand Total"  DataFormatString="Rp. {0:N2}">
                        <ItemStyle CssClass="GvItem" HorizontalAlign="Right"></ItemStyle>

                    </asp:BoundField>

                    <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                        SelectText="Select" ControlStyle-Width="35px">
                        <ControlStyle Width="35px"></ControlStyle>

                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                    </asp:CommandField>
                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
