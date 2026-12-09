<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_PrintAssetSalesDN.aspx.vb" Inherits="IBS.ReportPrintAssetSalesDN"
    Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";

    </script>

    <h2>Finnace & Accounting - Asset Write Off - Print</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
        <legend>Report View</legend>
        <table width="100%">
            <tr align="center" style="height: 30px; vertical-align: middle;">
                <td>
                    <CR:CrystalReportViewer ID="ReportPrintAssetSalesDN" runat="server"
                        AutoDataBind="true" />
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend></legend>
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <asp:Button ID="btnBack" CssClass="Btn" Text="Back" runat="server" />
                </td>
            </tr>
        </table>
    </fieldset>
</asp:Content>
