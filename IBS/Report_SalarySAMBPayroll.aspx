<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_SalarySAMBPayroll.aspx.vb" Inherits="IBS.ReportSalarySAMBPayroll"
    Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";
    </script>

    <h2>Report - Employee Salary</h2>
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
        <CR:CrystalReportViewer ID="ReportSalarySAMBPayroll" runat="server" AutoDataBind="true"
            DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
            HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None" />
    </fieldset>
</asp:Content>

