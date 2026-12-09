<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_ListSO.aspx.vb" Inherits="IBS.Report_ListSO" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
    var fooElement = document.getElementById("container");
    fooElement.style["width"] = "1600px";
</script>

    <h2>Report - List Sales Order</h2>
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
                        <asp:Label ID="lblStartDate" runat="server" CssClass="LblNoWidth" Text="Start Date" Width="98px" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;">
                        <asp:TextBox ID="txtDateStartSearch" MaxLength="100" CssClass="Txt" runat="server" Width="150px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateStartSearch" />
                </td>
        </tr>
        <tr>
            <td style="width: 65px; height: 32px">
                        <asp:Label ID="lblEndDate" runat="server" CssClass="LblNoWidth" Text="End Date" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;"><asp:TextBox ID="txtDateEndSearch" MaxLength="100" CssClass="Txt" runat="server" Width="150px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateEndSearch" />
                </td>
           
        </tr>
        <tr>
            <td style="width: 65px; height: 32px">
                        <asp:Label ID="lblStatus" runat="server" CssClass="LblNoWidth" Text="Status" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;">&nbsp<asp:DropDownList ID="ddlStatus" runat="server" Width="161px" Height="27px">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>Full Approved</asp:ListItem>
                    <asp:ListItem>Pending</asp:ListItem>
                    <asp:ListItem>Rejected</asp:ListItem>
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

