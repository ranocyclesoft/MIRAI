<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_LaporanPOTahunanPerKategoriForm.aspx.vb" Inherits="IBS.Report_LaporanPOTahunanPerKategoriForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
               var fooElement = document.getElementById("container");
    fooElement.style["width"] = "1600px";
</script>

    <h2>Report - Laporan PO Tahunan Per Kategori</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
    <legend>Report Parameters</legend>
          <br />
    <table style="width: 339px">

       
        <tr>
            <td style="width: 65px; height: 32px">
                        <asp:Label ID="lblEndDate" runat="server" CssClass="LblNoWidth" Text="Year" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;">&nbsp<asp:DropDownList ID="DDLYears" runat="server" CssClass="comboBox" 
                        Width="161px" Height="27px">
                        <asp:ListItem Value="0">--Pilih--</asp:ListItem>
                            </asp:DropDownList>
                </td>
           
        </tr>
        
        <tr>
            <td colspan="3" align=right>
<asp:Button ID="btnViewReport" CssClass="Btn" Text="View Report" runat="server" />
</td>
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
