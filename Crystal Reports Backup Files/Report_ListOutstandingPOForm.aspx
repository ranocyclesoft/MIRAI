<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_ListOutstandingPOForm.aspx.vb" Inherits="IBS.Report_ListOutstandingPOForm" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
       
        function OpenPopupPurchasePart(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val3;
       
    }
        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            

        }

    var fooElement = document.getElementById("container");
    fooElement.style["width"] = "1600px";
</script>

    <h2>Report - List Outstanding PO</h2>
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
    <table style="width: 700px">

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
                        <asp:Label ID="lblItem" runat="server" CssClass="LblNoWidth" Text="Item" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;">
                        <asp:HiddenField ID="hfItem" runat="server" />
                        <asp:TextBox ID="txtItemName" Width="150px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseItem" runat="server" Text="..." CssClass="Btn" />
                </td>
             <td style="width: 65px; height: 32px">
                            <asp:Label ID="lblSupplier" runat="server" CssClass="LblNoWidth" Text="Supplier" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;">
                        <asp:HiddenField ID="hfSupplier" runat="server" />
                        <asp:TextBox ID="txtSupplier" Width="150px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseSupplier" runat="server" Text="..." CssClass="Btn" />
                </td>
        </tr>
        
        <tr>
            <td style="width: 65px; height: 32px">
                        <asp:Label ID="lblStatus" runat="server" CssClass="LblNoWidth" Text="Status" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="width: 5px; height: 32px">:</td>
                    <td style="height: 32px; width: 269px;">&nbsp<asp:DropDownList ID="ddlStatus" runat="server" Width="161px" Height="27px">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>Outstanding PO</asp:ListItem>
                   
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



