<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_ProductionActual.aspx.vb" Inherits="IBS.ReportProductionActual" 
    title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
    var fooElement = document.getElementById("container");
    fooElement.style["width"] = "1600px";

</script>

    <h2>Report - Production Actual</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
    <legend>Report Parameters</legend>
    <table style="width:100%;">
         <tr>
            <td style="font-size: small; width: 100px; height: 32px;">
                <b>Start Date</b></td>
             <td valign="top" style="width: 458px; height: 32px;"><asp:TextBox ID="txtDateStartSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateStartSearch" />
                </td>
        </tr>
        <tr>
            <td style="font-size: small; width: 100px">
                <b>End Date</b></td>
             <td valign="top" style="width: 458px"><asp:TextBox ID="txtDateEndSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateEndSearch" />
                </td>
            <td style="width: 39px">
                <b></b></td>
            <td>
                &nbsp;</td>
        </tr>

    <tr>
                            <td style="width: 250px; height: 32px;">
                                <b>Production Actual Type</b>
                            </td>
                            <td style="height: 32px">
                                <asp:DropDownList ID="ddlProductionActualType" runat="server" CssClass="comboBox" 
                                    Width="190px" >
                                    <asp:ListItem Value="EPS Shape Moulding">EPS Shape Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPP Shape Moulding">EPP Shape Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPS Block Moulding">EPS Block Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPS Craft">EPS Craft</asp:ListItem>
                                    <asp:ListItem Value="EPP Craft">EPP Craft</asp:ListItem>
                                </asp:DropDownList>               
                            </td>
                        </tr>   

        <tr>
            <td style="width: 100px">
                &nbsp;</td>
            <td style="width: 458px">
                <asp:Button ID="btnViewReport" runat="server" CssClass="Btn" 
                    Text="View Report" />
            </td>
            <td style="width: 39px">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>

    </table>
    </fieldset> 
    <br />    <fieldset>
        <legend>Report View</legend>
       <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
                         DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
                        HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None"  />
    </fieldset>
</asp:Content>
