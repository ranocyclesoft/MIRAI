<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="HRDLeaveRequest_Detail.aspx.vb" Inherits="IBS.HRDLeaveRequest_Detail" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">


    </script>
    <h2>HRD - Utility - Detail</h2>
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
                <td style="width: 139px" class="style1"><b> Leave Request Code<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 399px">
                        <asp:Label ID="txtNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 139px" class="style1"><b> Date</b></td>
                    <td style="width: 399px">
                        <asp:Label ID="txtdateleave" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 139px" class="style1"><b>Employee Code</b></td>
                    <td style="width: 399px">
                         <asp:Label ID="txtCodeEmployee" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                    </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 139px" class="style1"><b>Name Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 399px">
                  
                            <asp:HiddenField ID="hfName" runat="server" />
                             <asp:Label ID="txtname" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                            <%--<asp:Button ID="btnBrowseName" runat="server" Text="..." CssClass="Btn" />--%>
                     
                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 139px" class="style1"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 399px">
                    
                            <asp:HiddenField ID="hfdepartment" runat="server" />
                             <asp:Label ID="txtdepartment" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
  <%--                          <asp:Button ID="BtnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />--%>
                    
                </td>
            </tr>
            
                </table>
            </fieldset>
    <br />

            <fieldset>
            <legend>Employee Leave Request Form Detail</legend>
                <br />
                <table cellpadding="0" cellspacing="0" border="0">
                <tr style="height: 30px; vertical-align: middle;" runat="server" id="trAnnual">
                        <td width="250px">
                            <b>Annual Leave Remaining</b>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtAnnualLeaveRemaining" runat="server" CssClass="Txt" Enabled="false"
                                Width="95px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">

                <td style="width: 275px"><b>Annual Leave</b></td>
                
            <td style="width: 381px">
                    <asp:DropDownList ID="ddlLeaveType" runat="server" AutoPostBack="true" Enabled = "false" 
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
                    <asp:DropDownList ID="ddlSpecialLeaveType" runat="server" AutoPostBack="true" Enabled = "false"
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
                                Width="100px" Enabled = "false"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtStartDate" />
                            
                        </td>
                        <td>
                        
                            <asp:CheckBox ID="ChxHalfDay" runat="server" Enabled="false" Text="Half Day" />
                        
                        </td>

                    </tr>
                    <tr style="height: 30px; vertical-align: middle;" runat="server" id="trLeaveEndDate">
                        <td style="width: 275px">
                            <b>End Date Leave</b><span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 381px">
                            <asp:TextBox ID="txtEnddate" runat="server" CssClass="Txt" MaxLength="50" Enabled = "false"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtEnddate" />
                            
                        </td>
                       
                    </tr>
                    <tr style="height:30px;vertical-align:middle;" runat="server" id="trReason">
                <td style="width: 275px"><b>Leave Reason</b><span style="color: red"><b>*</b></span></td>
                    <td style="width: 381px"><asp:TextBox ID="txtreason" Width="241px" Enabled = "false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="vertical-align: middle;" runat="server" id="trPhone">
                        <td style="width: 275px; height: 30px;">
                            <b>Mobile Phone</b>
                        </td>
                        <td style="width: 381px; height: 30px;">
                            <asp:TextBox ID="txtMobilePhone" runat="server" CssClass="Txt" Font-Bold="true" MaxLength="20"
                                Width="240px" Enabled = "false"></asp:TextBox>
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
                                TextMode="MultiLine" Width="241px" Enabled = "false"></asp:TextBox>
                        </td>
                    </tr>
                    </table>
                    </fieldset>
    <br />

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
                                Width="100px" Enabled = "false"></asp:TextBox>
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
                                Width="100px" Enabled = "false"></asp:TextBox>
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
    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
    <br />
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

