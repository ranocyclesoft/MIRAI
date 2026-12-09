<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDOvertimeApproval_Detail.aspx.vb" Inherits="IBS.HRDOvertimeApproval_Detail" %>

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

    <h2>HRD - Overtime - Approval Detail</h2>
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
                <td class="style2" style="width: 50px"><b>Overtime Code<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 241px">
                        <asp:Label ID="txtCodeApproval" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td class="style2" style="width: 50px">
                            <b>Date</b>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtDate" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                       
                    </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style2" style="width: 50px"><b>Code Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="txtCode" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td class="style2" style="width: 50px"><b>Name Employee</b></td>
                    <td style="width: 241px">
                    <asp:Label ID="txtName" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td class="style2" style="width: 50px"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="txtDepartment" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style2" style="width: 50px"><b>Position<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="txtPosition" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td class="style2" style="width: 50px"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                
            <td style="width: 241px">
                    <asp:Label ID="txtpalnt" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                <asp:HiddenField ID="hfPlant" runat="server" />
                </td>
                </tr>
        </table>
    </fieldset>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Employee Overtime Form Detail</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <%--<td width="250px">
                            <b>Request For</b>&nbsp;
                        </td>
                        <td style="width: 241px">
                            <asp:CheckBox ID="cbRequestForMe" runat="server" Text="Me" />
                            <asp:CheckBox ID="cbRequestForOther" runat="server" AutoPostBack="True" 
                                Text="Other" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;" runat="server" id="trGridEmployee"
                        visible="false">
                        <td width="250px">
                            &nbsp;
                        </td>
                        <td colspan="3">
                            <asp:GridView ID="gvEmployee" runat="server" AutoGenerateColumns="False" EmptyDataText="No Data Seleted"
                                HorizontalAlign="Center" ShowFooter="True"
                                Width="100%">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Employee Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmployeeCode" runat="server" Text='<%# Bind("NIKofPersonDoingOvertime") %>'></asp:Label>
                                        </ItemTemplate>
                              
                                        <FooterTemplate>
                                            <asp:HiddenField ID="hfEmployeeCode" runat="server" />
                                           
                                        </FooterTemplate>
                                        <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="90px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Employee Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Bind("NameofPersonDoingOvertime") %>'></asp:Label>
                                        </ItemTemplate>
                                      
                                        <ItemStyle CssClass="GvItem" Width="500px" />
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </td>--%>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px" style="width: 166px">
                            <b>Task Detail</b>&nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 194px">
                            <asp:Label ID="lblTaskDetail" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px" style="width: 166px">
                            <b>Start Overtime Plan</b>&nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 194px">
                            <b>Date</b> <asp:Label ID="lblStartOvertimePlan" runat="server"></asp:Label>
                            &nbsp; <b>Time</b> 
                            &nbsp;</td><td><cc1:TimeSelector ID="tpPlantoStartOvertime" runat="server" AmPm="AM" BorderColor="Silver" Date=""
                                    DisplayButtons="false" Height="26px" Hour="0" Minute="0" SelectedTimeFormat="TwentyFour" 
                                    style="margin-bottom: 0px" Width="150px">
                                </cc1:TimeSelector></td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px" style="width: 166px">
                            <b>End Overtime Plan</b>&nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 194px">
                            <b>Date</b> <asp:Label ID="lblEndOvertimePlan" runat="server"></asp:Label>
                            &nbsp;  &nbsp;<b> Time</b></td><td><cc1:TimeSelector ID="tpPlantoEndOvertime" runat="server" AmPm="AM" BorderColor="Silver" DisplayButtons="false" Enabled="false" Height="26px" Date=""
                            Hour="0" Minute="0" SelectedTimeFormat="TwentyFour" style="margin-bottom: 0px" Width="150px">
                                </cc1:TimeSelector>
                            </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                <td><b>Type Overtime<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            
                            <asp:DropDownList ID="DropDownList1" runat="server" Enabled="false">
                                <asp:ListItem>Working Days</asp:ListItem>
                                <asp:ListItem>Day Off</asp:ListItem>
                            </asp:DropDownList>
                            
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px" style="width: 166px">
                            <b>Total Hour Overtime Plan</b>&nbsp;
                        </td>
                        <td style="width: 194px">
                            <asp:Label ID="lblTotalHour" runat="server"></asp:Label>
                        </td>
                        <td style="width: 100px">
                        <asp:Label ID="txtvalue" TabIndex="2" runat="server" Width="100px" 
                            visible="false" />
                        </td>
                        <td style="width: 100px">
                        <asp:Label ID="txtBasic" TabIndex="2" runat="server" Width="100px" 
                            visible="false" />
                        </td>
                        <td style="width: 100px">
                        <asp:Label ID="txtStartShift" TabIndex="2" runat="server" Width="100px" 
                            visible="false" />
                        </td>
                        <td style="width: 100px">
                        <asp:Label ID="txtEndShift" TabIndex="2" runat="server" Width="100px" 
                            visible="false" />
                        </td>
                    </tr>
             
                     <%--<tr id="trRealizationTotalOvertimeHour" runat="server" visible="false" style="height: 30px;
                        vertical-align: middle;">
                        <td width="250px">
                            <b>Start Realization Overtime</b>&nbsp;
                        </td>
                        <td style="width: 241px">
                            <b>Date</b> <asp:Label ID="lblStartRealizationOvertime" runat="server"></asp:Label>
                            &nbsp; <b>Time</b> 
                            &nbsp;</td><td><cc1:TimeSelector ID="tpRealizationStartingOvertime" runat="server"
                        style="margin-bottom: 0px" AmPm="PM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="Twelve" Height="26px" Width="150px">
                            </cc1:TimeSelector></td>
                    </tr>
                    <tr id="trRealizationTotalOvertimeHour1" runat="server" visible="false" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>End Realization Overtime</b>&nbsp;
                        </td>
                        <td style="width: 241px">
                            <b>Date</b> <asp:Label ID="lblEndRealizationOvertime" runat="server"></asp:Label>
                            &nbsp;  &nbsp;<b> Time</b></td><td><cc1:TimeSelector ID="tpRealizationEndingOvertime" runat="server"
                        style="margin-bottom: 0px" AmPm="PM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="Twelve" Height="26px" Width="150px">
                            </cc1:TimeSelector></td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Total Hour Realization Overtime</b>&nbsp;
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="lblTotalHourRealization" runat="server"></asp:Label>
                        </td>
                    </tr>--%>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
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
                <td><b>Approval Remarks <font color="#FF0000" size="2"> *</font></b></td>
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
