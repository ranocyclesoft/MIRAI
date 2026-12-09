<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_StockCard.aspx.vb" Inherits="IBS.ReportStockCard"
    Title="" %> 
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";

        function OpenPopupWarehouseStockCard(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopWarehouseStockCard.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getWarehouseStockCardValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            debugger
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }

        function OpenPopupWarehouse(ctrl1, ctrl2) {
            window.open("PopUp/PopWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getWarehouseGroupValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }

    </script>
    <h2>Report - Stock Card</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
        <legend>Report Parameters</legend>
        <table style="width: 100%;">
            <tr>
                <td style="font-size: small; width: 100px; height: 51px;">
                    <b>Warehouse</b></td>
                <td valign="top" style="height: 50px; width: 458px">
                    <asp:HiddenField ID="hfWarehouse" runat="server" />
                    <asp:TextBox ID="txtWarehouse" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseWarehouse" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            <tr>
                <td style="font-size: small; width: 100px; height: 50px;">
                    <b>Item Name</b></td>
                <td valign="top" style="height: 50px; width: 458px">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:TextBox ID="txtitem" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseItem" runat="server" CssClass="Btn" Text="..." />
                </td>
            </tr>


            <tr>
                <td style="width: 100px">&nbsp;</td>
                <td style="width: 458px">
                    <asp:Button ID="btnViewReport" runat="server" CssClass="Btn"
                        Text="View Report" />
                </td>
                <td style="width: 133px">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Report View</legend>
        <CR:CrystalReportViewer ID="ReportStockCard" runat="server" AutoDataBind="true"
            DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
            HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None" />
    </fieldset>
</asp:Content>

