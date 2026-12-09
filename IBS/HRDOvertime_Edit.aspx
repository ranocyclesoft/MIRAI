<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDOvertime_Edit.aspx.vb" Inherits="IBS.HRDOvertime_Edit" %>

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

    <h2>HRD - Overtime - Edit</h2>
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
                            <asp:Label ID="txtNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Overtime Date</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreateDate" MaxLength="20" Width="300px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Department<font color="#FF0000" size="2"> *</font></b>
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
                    <tr id="trCode" runat="server" style="height:30px;vertical-align:middle;">
                <td><b>NIK<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCode" runat="server" />
                            <asp:TextBox ID="txtCode" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr id="trName" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Employee Name</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreatorName" MaxLength="100" Width="300px" runat="server" CssClass="Txt" 
                                Enabled="false" Font-Bold="true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Position<font color="#FF0000" size="2"> *</font></b>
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
                            <b>Plant<font color="#FF0000" size="2"> *</font></b>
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
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Employee Overtime Form Detail</legend>
                <br />
                <table cellpadding="0" cellspacing="0" border="0">
                    <tr style="height: 30px; vertical-align: middle;">
                        <%--<td width="250px">
                            <b>Request For</b>&nbsp; <span style="color: red"><b>*</b>
                        </td>
                        <td colspan="3">
                            <asp:CheckBox ID="cbRequestForMe" runat="server" Text="Myself" />
                            <asp:CheckBox ID="cbRequestForOther" runat="server" Text="Other" AutoPostBack="True"/>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;" runat="server" id="trGridEmployee"
                        visible="false">
                        <td width="250px">
                            &nbsp;
                        </td>
                        <td colspan="3">
                            <asp:GridView ID="gvEmployee" runat="server" AutoGenerateColumns="False" EmptyDataText="No Data Seleted"
                                HorizontalAlign="Center" OnRowCancelingEdit="gvEmployee_RowCancelingEdit" OnRowCommand="gvEmployee_RowCommand"
                                OnRowDataBound="gvEmployee_RowDataBound" OnRowDeleting="gvEmployee_RowDeleting"
                                OnRowEditing="gvEmployee_RowEditing" OnRowUpdating="gvEmployee_RowUpdating" ShowFooter="True"
                                Width="100%">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <Columns>
                                    <asp:TemplateField HeaderText="Employee No" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmployeeCode" runat="server" Text='<%# Bind("NIKofPersonDoingOvertime") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:HiddenField ID="hfEmployeeCodeEdit" runat="server" />
                                            <asp:TextBox ID="txtEmployeeCodeEdit" runat="server" Width="70%"></asp:TextBox>
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:HiddenField ID="hfEmployeeCode" runat="server" />
                                            <asp:TextBox ID="txtEmployeeCode" runat="server" Width="70%"></asp:TextBox>
                                        </FooterTemplate>
                                        <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="90px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Employee Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                                        <ItemTemplate>
                                            <asp:Label ID="lblEmployeeName" runat="server" Text='<%# Bind("NameofPersonDoingOvertime") %>'></asp:Label>
                                        </ItemTemplate>
                                        <EditItemTemplate>
                                            <asp:TextBox ID="txtEmployeeNameEdit" runat="server" Width="70%"></asp:TextBox>
                                            <asp:Button ID="btnBrowseEmployeeCodeEdit" runat="server" CssClass="Btn" Text="..." />
                                        </EditItemTemplate>
                                        <FooterTemplate>
                                            <asp:TextBox ID="txtEmployeeName" runat="server" Width="70%"></asp:TextBox>
                                            <asp:Button ID="btnBrowseEmployeeCode" runat="server" CssClass="Btn" Text="..." />
                                        </FooterTemplate>
                                        <ItemStyle CssClass="GvItem" Width="500px" />
                                    </asp:TemplateField>
                                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                        <EditItemTemplate>
                                            <asp:LinkButton ID="lbUpdate" runat="server" CausesValidation="True" CommandName="Update"
                                                Text="Update"></asp:LinkButton>
                                            <asp:LinkButton ID="lbCancel" runat="server" CausesValidation="False" CommandName="Cancel"
                                                Text="Cancel"></asp:LinkButton>
                                        </EditItemTemplate>
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit"
                                                Text="Edit" Width="40px"></asp:LinkButton>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            <asp:LinkButton ID="lbAdd" runat="server" CausesValidation="True" CommandName="AddNew"
                                                Text="Add" Width="40px"></asp:LinkButton>
                                        </FooterTemplate>
                                        <FooterStyle HorizontalAlign="Center" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:CommandField DeleteText="Remove" ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true">
                                        <ItemStyle HorizontalAlign="Center" Width="60px" />
                                    </asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </td>--%>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Task Details</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtTaskDetails" runat="server" Width="350" CssClass="Txt" TextMode="MultiLine"></asp:TextBox>
                        </td>
                    </tr>
                    <tr id="trPlantoStartOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Start Overtime Plan</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            Date&nbsp;
                            <asp:TextBox ID="txtPlantoStartOvertime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtPlantoStartOvertime" />
                        </td>
                        <td>
                            Time
                        </td>
                        <td>
                            <cc1:TimeSelector ID="tpStart" runat="server" Date=""
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Hour="0" Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr id="trPlantoEndOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>End Overtime Plan</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            Date&nbsp;
                            <asp:TextBox ID="txtPlantoEndOvertime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtPlantoEndOvertime" />
                        </td>
                        <td>
                            Time
                        </td>
                        <td>
                            <cc1:TimeSelector ID="tpEnd" runat="server" Date=""
                        style="margin-bottom: 0px" AmPm="PM" BorderColor="Silver" Hour="0" Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                <td><b>Type Overtime<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            
                            <asp:DropDownList ID="DropDownList1" runat="server">
                                <asp:ListItem>Working Days</asp:ListItem>
                                <asp:ListItem>Day Off</asp:ListItem>
                            </asp:DropDownList>
                            
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr id="trTotalPlanHourofOvertime" runat="server" visible="false" 
                        style="vertical-align: middle;">
                        <td width="250px" style="height: 30px">
                            <b>Total Hour Overtime Plan</b>
                        </td>
                        <td colspan="3" style="height: 30px">
                            <asp:Label ID="lblTotalPlanHourofOvertime" runat="server"></asp:Label>
                        </td>
                    </tr>
                    <%--<tr id="trRealizationStartingOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Start Realization Overtime</b>
                        </td>
                        <td>
                            Date&nbsp;
                            <asp:TextBox ID="txtRealizationStartingOvertime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtRealizationStartingOvertime" />
                        </td>
                        <td>
                            Time
                        </td>
                        <td>
                            <cc1:TimeSelector ID="tpRealiStart" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Second="00" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr id="trRealizationEndingOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>End Realization Overtime</b>
                        </td>
                        <td>
                            Date&nbsp;
                            <asp:TextBox ID="txtRealizationEndingOvertime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtRealizationEndingOvertime" />
                        </td>
                        <td>
                            Time
                        </td>
                        <td>
                            <cc1:TimeSelector ID="tpRealiEnd" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Second="00" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr id="trRealizationTotalOvertimeHour" runat="server" visible="false" style="height: 30px;
                        vertical-align: middle;">
                        <td width="250px">
                            <b>Total Hour Realization Overtime</b>
                        </td>
                        <td colspan="3">
                            <asp:Label ID="lblRealizationTotalOvertimeHour" runat="server"></asp:Label>
                        </td>--%>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:GridView ID="gvApproval" runat="server" Width="100%" AutoGenerateColumns="False"
        HorizontalAlign="Center" PageSize="50" EmptyDataText="No Data Available">
        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
        <AlternatingRowStyle CssClass="GvRowAlternate" />
        <PagerStyle CssClass="GvPager" />
        <Columns>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="RowNumber"
                SortExpression="RowNumber" HeaderText="No">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="LevelApproval"
                SortExpression="LevelApproval" HeaderText="Level">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="EmpNo"
                SortExpression="EmpNo" HeaderText="Employee No">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="EmpName"
                SortExpression="EmpName" HeaderText="Employee Name">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="ActionDate"
                SortExpression="ActionDate" HeaderText="Action Date" DataFormatString="{0:dd-MMM-yyyy}">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="ApprovalStatus_Overtime"
                SortExpression="ApprovalStatus_Overtime" HeaderText="Approval Status">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="ApprovalRemarks_Overtime"
                SortExpression="ApprovalRemarks_Overtime" HeaderText="Remarks">
                <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                </ItemStyle>
            </asp:BoundField>
        </Columns>
    </asp:GridView>
    <br />
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <fieldset>
                <br />
                <table width="100%">
                    <tr style="height: 30px;">
                        <td width="250px">
                            
                            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
                            &nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" CausesValidation="false" Height="30px"/>
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
