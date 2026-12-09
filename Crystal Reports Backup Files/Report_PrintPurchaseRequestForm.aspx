<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_PrintPurchaseRequestForm.aspx.vb" Inherits="IBS.Report_PrintPurchaseRequestForm" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        Purchase Request - Print</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Report View</legend>
        <table width="100%">
            <tr align="center" style="height: 30px; vertical-align: middle;">
                <td>
                  <%--  <CR:CrystalReportViewer ID="CrystalReportViewer2" runat="server" AutoDataBind="true" 
                        DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
                        HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" />      --%>
                        
                    <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
                         DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
                        HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None"  />
                        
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

