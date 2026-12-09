<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_WeeklyProductionTonnage.aspx.vb" Inherits="IBS.ReportWeeklyProductionTonnage"
    Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";
    </script>

    <h2>Report - Weekly Production Tonnage</h2>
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
                <td style="font-size: small; width: 100px">
                    <b>Date</b></td>
                <td width="250px" valign="top" style="width: 458px">
                    <asp:TextBox ID="txtDateSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                        TargetControlID="txtDateSearch" />
                </td>
            </tr>

            <tr>
                <td style="width: 100px">&nbsp;</td>
                <td style="width: 458px">
                    <asp:Button ID="btnViewReport" runat="server" CssClass="Btn"
                        Text="View Report" />
                </td>
                <td style="width: 39px">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Report View</legend>
        <CR:CrystalReportViewer ID="ReportWeeklyProductionTonnage" runat="server" AutoDataBind="true"
            DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
            HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None" />
    </fieldset>
</asp:Content>

