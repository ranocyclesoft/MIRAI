<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDLeaveRequestApproval_Detail.aspx.vb" Inherits="IBS.HRDLeaveRequestApproval_Detail" %>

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

    <h2>HRD - Leave Request - Approval Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Leave Request Code<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 241px">
                        <asp:Label ID="txtCodeApproval" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Date</b></td>
                <td>
                    <asp:Label ID="txtdateLR" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>NIK</b></td>
                <td>
                    <asp:Label ID="txtcode" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Name Employee<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 241px">
                    <asp:Label ID="txtname" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="txtDepartment" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Annual Leave Remaining</b></td>
                <td>
                    <asp:Label ID="txtannual" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Leave Type</b></td>
                
            <td style="width: 241px">
                    
                <asp:DropDownList ID="ddlLeaveType" runat="server" AutoPostBack="true" Enabled="false"
                        style="margin-left: 5px">
                                <asp:ListItem Selected="True" Value="0">Annual Leave</asp:ListItem>
                                <asp:ListItem Value="1">Special Leave</asp:ListItem>
                            </asp:DropDownList>
                    
                </td>
                </tr>
            <tr style="height: 30px; vertical-align: middle;" runat="server" id="TrSpecialLeaveType"
                        visible="false">
                        <td width="150px"> <b>Special Leave Type</b></td>
                        <td style="width: 241px">
                            <asp:DropDownList ID="ddlSpecialLeaveType" runat="server" AutoPostBack="true" Enabled = "false"
                        style="margin-left: 5px">
                              <asp:ListItem Value="0">Wedding</asp:ListItem>
                              <asp:ListItem Value="1">Family Member Dies</asp:ListItem>
                              <asp:ListItem Value="2">Child Marriage</asp:ListItem>
                              <asp:ListItem Value="3">Child Circumcision / Baptism</asp:ListItem>
                              <asp:ListItem Value="4">Wife Gave Birth / Miscarriage</asp:ListItem>
                              </asp:DropDownList>
                            
                        </td>
                       
                    </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Leave Start Date<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtstartdate" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                <td>
                        
                            <asp:CheckBox ID="ChxHalfDay" runat="server" Text="Half Day" />
                        
                        </td>
                       
                    </tr>
            <tr style="height: 30px; vertical-align: middle;" runat="server" id="trLeaveEndDate">
                        <td width="150px">
                            <b>Leave End Date<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtenddate" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                       
                    </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Leave Reason</b>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtreason" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                       
                    </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Mobile Phone</b>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtphone" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                       
                    </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Replacement During Leave</b>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtreplacement" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                       
                    </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Created By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
                <td width="200px"><b>Last Approval Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovalStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>PIC Name</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblPICName" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approved By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                <td width="200px"><b>Last Approval Remarks</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>

            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Finish Workflow</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblFinishWorflow" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Approval Remarks</b></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" 
        TabIndex="1" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" 
        TabIndex="2" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" 
        TabIndex="3" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" 
        TabIndex="4" />
</asp:Content>
