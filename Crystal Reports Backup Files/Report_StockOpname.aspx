<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_StockOpname.aspx.vb" Inherits="IBS.ReportStockOpname" 
    title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">


        function OpenPopupReportStockOpname(ctrl1, ctrl2) {
            window.open("PopUp/PopReportStockOpname.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getReportStockOpnameValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    var fooElement = document.getElementById("container");
    fooElement.style["width"] = "1600px";

</script>

    <h2>Report - Stock Opname</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
    <legend>Report Parameters</legend>
    <table style="width:100%;">
        

      <tr style="height:30px;vertical-align:middle;">
                <td><b>Stock Opname Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfStockOpname" runat="server" />
                            <asp:TextBox ID="txtStockOpname" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseStockOpname" runat="server" Text="..." CssClass="Btn" />
                     
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
