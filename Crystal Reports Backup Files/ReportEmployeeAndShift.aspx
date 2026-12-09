<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ReportEmployeeAndShift.aspx.vb" Inherits="IBS.ReportEmployeeAndShift" 
    title="" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
    var fooElement = document.getElementById("container");
    fooElement.style["width"] = "1600px";
    
    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
</script>
    <h2>Report - Employee And Shift</h2>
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
            <td style="font-size: small; width: 100px">
                <b>Start Date</b></td>
             <td width="250px" valign="top"><asp:TextBox ID="txtDateStartSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateStartSearch" />
                </td>
            <td style="width: 81px">
                <b>Department</b></td>
            <td>
                <asp:TextBox ID="txtDepartment" runat="server" CssClass="Txt" Width="250px"></asp:TextBox>
                <asp:Button ID="btnDepartment" runat="server" CssClass="Btn" Text="..." />
                <asp:HiddenField ID="hfDepartment" runat="server" />
            </td>
        </tr>
        <tr>
            <td style="font-size: small; width: 100px">
                <b>End Date</b></td>
             <td width="250px" valign="top"><asp:TextBox ID="txtDateEndSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateEndSearch" />
                </td>
            <td style="width: 81px">
                <b></b></td>
            <td>
                &nbsp;</td>
        </tr>
        <tr>
            <td style="width: 100px">
                &nbsp;</td>
            <td style="width: 300px">
                <asp:Button ID="btnViewReport" runat="server" CssClass="Btn" 
                    Text="View Report" />
            </td>
            <td style="width: 81px">
                &nbsp;</td>
            <td>
                &nbsp;</td>
        </tr>
    </table>
    </fieldset> 
    <br />
    <fieldset>
        <legend>Report View</legend>
       <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
                         DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
                        HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None"  />
    </fieldset>
</asp:Content>

