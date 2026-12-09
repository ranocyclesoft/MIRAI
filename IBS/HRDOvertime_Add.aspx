<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDOvertime_Add.aspx.vb" Inherits="IBS.HRDOvertime_Add" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }
    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
</script>

    <h2>HRD - Overtime - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Creator Detail</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b> Overtime Code</b>
                        </td>
                        <td>
                            <asp:Label ID="txtOvertimeNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Overtime Date</b>
                        </td>
                        <td>
                            <asp:Label ID="txtCreateDate" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                        </td>
                    </tr>
                    
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Department<font color="#FF0000" size="2"> </font></b>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDept" runat="server" />
                            <asp:TextBox ID="txtCreatorDept" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                <td><b>NIK<font color="#FF0000" size="2"> </font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCode" runat="server" />
                            <asp:TextBox ID="txtCode" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Employee Name</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreatorName" MaxLength="100" Width="297px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Position<font color="#FF0000" size="2"> </font></b>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtCreatorPosition" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Plant<font color="#FF0000" size="2"> </font></b>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlant" runat="server" />
                            <asp:TextBox ID="txtplant" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
            <fieldset>
                <legend>Employee Overtime Form Detail</legend>
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Task Details</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtTaskDetails" runat="server" Width="350" CssClass="Txt" TextMode="MultiLine"></asp:TextBox>
                            <br />
                        </td>
                    </tr>
                    &nbsp;
                    <tr id="trPlantoStartOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width:250px">
                            <b>Start Overtime Plan</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width:241px">
                            Date&nbsp;
                            <asp:TextBox ID="txtPlantoStartOvertime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtPlantoStartOvertime" />
                        </td>
                        <td class="style1" style="width: 89px">
                            Time
                        </td>
                        <td>
                            <cc1:TimeSelector ID="tpPlantoStartOvertime" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr id="trPlantoEndOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width:250px">
                            <b>End Overtime Plan</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width:241px">
                            Date&nbsp;
                            <asp:TextBox ID="txtPlantoEndOvertime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtPlantoEndOvertime" />
                        </td>
                        <td class="style1" style="width: 89px">
                            Time
                        </td>
                        <td>
                            <cc1:TimeSelector ID="tpPlantoEndOvertime" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                <td><b>Type Overtime<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            
                            <asp:DropDownList ID="DropDownList1" runat="server">
                                <asp:ListItem>Working Days</asp:ListItem>
                                <asp:ListItem>Day Off</asp:ListItem>
                            </asp:DropDownList>
                            
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr runat="server" visible ="true"
                        style="vertical-align: middle;">
                        <td width="250px" style="height: 30px">
                            <b>Total Hour Overtime Plan</b>
                        </td>
                        <td colspan="3" style="height: 30px">
                            <asp:Label ID="txttotalhour" runat="server" AutoPostBack="true"></asp:Label>
                        </td>
                    </tr>
                    </table> 
            </fieldset>
    
    <br />
          <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
          &nbsp;&nbsp;&nbsp;
          <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
          &nbsp;&nbsp;&nbsp;
</asp:Content>
