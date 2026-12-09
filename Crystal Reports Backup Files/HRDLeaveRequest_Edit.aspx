<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDLeaveRequest_Edit.aspx.vb" Inherits="IBS.HRDLeaveRequest_Edit" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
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

    function getPositionValue(ctrl1, ctrl2,val1, val2) {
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
</script>

    <h2>HRD - Utility - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Creator Detail</legend>
        <br />
        <table width="100%">
        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 153px" class="style1"><b> Leave Request Code<font color="#FF0000" size="2">*</font></b></td>
                    <td style="width: 399px">
                            <asp:Label ID="txtNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 153px" class="style1"><b> Date</b></td>
                    <td style="width: 399px">
                            <asp:Label ID="txtdateleave" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 153px" class="style1"><b>NIK</b></td>
                    <td style="width: 399px">
                        <asp:Label ID="txtnikleave" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 153px" class="style1"><b>Name Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 399px">
                   
                            <asp:HiddenField ID="hfName" runat="server" />
                            <asp:Label ID="txtNameEmployee" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                            <%--<asp:Button ID="btnBrowseName" runat="server" Text="..." CssClass="Btn" />--%>
                        
                </td>
            </tr>
            
            <tr style="vertical-align:middle;">
                <td style="width: 153px; height: 30px;" class="style1"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 399px; height: 30px;">
                   
                            <asp:HiddenField ID="hfdepartment" runat="server" />
                            <asp:Label ID="txtDepartment" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                            <%--<asp:Button ID="BtnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />--%>
                     
                </td>
            </tr>
            
                </table>
            </fieldset>
    <br />

            <fieldset>
            <legend>Employee Leave Request Form Detail</legend>
                <br />
                <table cellpadding="0" cellspacing="0" border="0">
                <tr style="vertical-align: middle;" runat="server" id="trAnnual">
                        <td width="250px" style="height: 30px">
                            <b>Annual Leave Remaining</b>
                        </td>
                        <td style="width: 381px; height: 30px;">
                            <asp:TextBox ID="txtAnnualLeaveRemaining" runat="server" CssClass="Txt" ReadOnly="true"
                                Width="95px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">

                <td style="width: 275px"><b>Annual Leave</b></td>
                
            <td style="width: 381px">
                    <asp:DropDownList ID="ddlLeaveType" runat="server" AutoPostBack="true" 
                        style="margin-left: 5px">
                                <asp:ListItem Selected="True" Value="0">Annual Leave</asp:ListItem>
                                <asp:ListItem Value="1">Special Leave</asp:ListItem>
                            </asp:DropDownList>
                </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;" runat="server" id="TrSpecialLeaveType"
                        visible="false">

                <td style="width: 275px"><b>Special Leave Type</b></td>
                
            <td style="width: 381px">
                    <asp:DropDownList ID="ddlSpecialLeaveType" runat="server" AutoPostBack="true" 
                        style="margin-left: 5px">
                                <asp:ListItem Value="0">Wedding</asp:ListItem>
                                <asp:ListItem Value="1">Family Member Dies</asp:ListItem>
                                <asp:ListItem Value="2">Child Marriage</asp:ListItem>
                                <asp:ListItem Value="3">Child Circumcision / Baptism</asp:ListItem>
                                <asp:ListItem Value="4">Wife Gave Birth / Miscarriage</asp:ListItem>
                                <asp:ListItem Value="5">Change Working Day</asp:ListItem>
                              </asp:DropDownList>
                </td>
                </tr>
                <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 275px">
                            <b>Start Date Leave</b><span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtStartDate" />
                            
                        </td>
                        <td>
                        
                            <asp:CheckBox ID="ChxHalfDay" runat="server" Text="Half Day" />
                        
                        </td>

                    </tr>
                    <tr style="height: 30px; vertical-align: middle;" runat="server" id="trLeaveEndDate">
                        <td style="width: 275px">
                            <b>End Date Leave</b><span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtEnddate" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtEnddate" />
                            
                        </td>
                       
                    </tr>
                    <tr style="height:30px;vertical-align:middle;" runat="server" id="trReason">
                <td style="width: 275px"><b>Leave Reason</b><span style="color: red"><b>*</b></span></td>
                    <td style="width: 381px"><asp:TextBox ID="txtreason" Width="241px" ReadOnly="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="vertical-align: middle;" runat="server" id="trPhone">
                        <td style="width: 275px; height: 30px;">
                            <b>Mobile Phone</b>
                        </td>
                        <td style="width: 381px; height: 30px;">
                            <asp:TextBox ID="txtMobilePhone" runat="server" CssClass="Txt" Font-Bold="true" MaxLength="20"
                                Width="240px"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtMobilePhone" FilterType="Numbers" />
                        </td>
                    </tr>
            <tr style="height: 30px; vertical-align: middle;" runat="server" id="trReplace">
                        <td style="width: 275px">
                            <b>Replacement During Leave</b>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtReplacementDuringLeave" runat="server" CssClass="Txt" Font-Bold="true"
                                TextMode="MultiLine" Width="241px"></asp:TextBox>
                        </td>
                    </tr>
                    </table>
                    </fieldset>
           


            <fieldset id="FlUtility" visible="false" runat="server">
            <legend>Utility</legend>
                <br />
                <table cellpadding="0" cellspacing="0" border="0">
                
                <tr id="tr2" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 275px">
                            <b> Date Change</b><span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtdatechange" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtdatechange" />
                            
                        </td>

                    </tr>
                    <tr style="height: 30px; vertical-align: middle;" runat="server" id="tr3">
                        <td style="width: 275px">
                            <b>Replacement Date</b><span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtreplacedate" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtreplacedate" />
                            
                        </td>
                       
                    </tr>
                    <%--<tr style="height:30px;vertical-align:middle;">--%>
                <%--<td style="width: 275px"><b>Leave Reason</b><span style="color: red"><b>*</b></span></td>
                    <td style="width: 381px"><asp:TextBox ID="TextBox4" Width="241px" ReadOnly="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>--%>
            <%--</tr>--%>
                    </table>
                    </fieldset>
          
    <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
