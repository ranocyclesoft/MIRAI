<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_PrintAssetSalesDN.aspx.vb" Inherits="IBS.ReportPrintAssetSalesDN" 
    title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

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
                    <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" 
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
