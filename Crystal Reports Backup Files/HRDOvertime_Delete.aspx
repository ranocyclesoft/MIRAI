<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDOvertime_Delete.aspx.vb" Inherits="IBS.HRDOvertime_Delete" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
</script>

    <h2>HRD - Overtime - Delete</h2>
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
                            <asp:Button ID="BtnDept" runat="server" Text="..." CssClass="Btn" />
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
                            <asp:Button ID="btnBrowseCode" runat="server" Text="..." CssClass="Btn" />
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
                            <asp:Button ID="btnPosition" runat="server" Text="..." CssClass="Btn" />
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
                            <asp:Button ID="BtnPlant" runat="server" Text="..." CssClass="Btn" />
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
                    <%--<tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Request For</b>&nbsp; <span style="color: red"><b>*</b>
                        </td>
                        <td colspan="3">
                            <asp:CheckBox ID="cbRequestForMe" runat="server" Text="Myself" Enabled="false"/>
                            <asp:CheckBox ID="cbRequestForOther" runat="server" Text="Other" Enabled="false" AutoPostBack="True"/>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;" runat="server" id="trGridEmployee"
                        visible="false">
                        <td width="250px">
                            &nbsp;
                        </td>
                        <td colspan="3">
                            <asp:GridView ID="gvEmployee" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvEmployee" ItemStyle-Width="100px" DataField="NIKofPersonDoingOvertime" SortExpression="NIKofPersonDoingOvertime" HeaderText="Employee Code" />
                                <asp:BoundField ItemStyle-CssClass="gvEmployee" ItemStyle-Width="100px" DataField="NameofPersonDoingOvertime" SortExpression="NameofPersonDoingOvertime" HeaderText="Employee Name" />
                            </Columns>
                        </asp:GridView>
                        </td>
                    </tr>--%>
                    <%--</caption>--%>
                    <caption>
                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="250px"><b>Task Details</b> &nbsp; <span style="color: red"><b>*</b></span> </td>
                            <td colspan="3">
                                <asp:TextBox ID="txtTaskDetails" runat="server" CssClass="Txt" Enabled="false" TextMode="MultiLine" Width="350"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="trPlantoStartOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px"><b>Start Overtime Plan</b> &nbsp; <span style="color: red"><b>*</b></span> </td>
                            <td>Date&nbsp;
                                <asp:TextBox ID="txtPlantoStartOvertime" runat="server" CssClass="Txt" MaxLength="50" Width="100px" Enabled="false"></asp:TextBox>
                                &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" Format="d-MMM-yyyy" TargetControlID="txtPlantoStartOvertime" />

                            </td>
                            <td>Time </td>
                            <td>
                                <cc1:TimeSelector ID="tpStart" runat="server" AmPm="AM" BorderColor="Silver" ReadOnly="true"
                                    DisplayButtons="false" Height="26px" Hour="0" Minute="0" Second="0" SelectedTimeFormat="TwentyFour" 
                                    style="margin-bottom: 0px" Width="150px">
                                </cc1:TimeSelector>
                            </td>
                        </tr>
                        <tr id="trPlantoEndOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px"><b>End Overtime Plan</b> &nbsp; <span style="color: red"><b>*</b></span> </td>
                            <td>Date&nbsp;
                                <asp:TextBox ID="txtPlantoEndOvertime" runat="server" CssClass="Txt" MaxLength="50" Width="100px" Enabled="false"></asp:TextBox>
                                &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" Format="d-MMM-yyyy" TargetControlID="txtPlantoEndOvertime" />

                            </td>
                            <td>Time </td>
                            <td>
                                <cc1:TimeSelector ID="tpEnd" runat="server" AmPm="PM" BorderColor="Silver" DisplayButtons="false" ReadOnly="true" Height="26px" Hour="0" Minute="0" Second="0" SelectedTimeFormat="TwentyFour" style="margin-bottom: 0px" Width="150px">
                                </cc1:TimeSelector>
                            </td>
                        </tr>
                        <tr style="height:30px;vertical-align:middle;">
                            <td><b>Type Overtime<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                    <ContentTemplate>
                                        <asp:DropDownList ID="DropDownList1" runat="server" Enabled="false">
                                            <asp:ListItem>Working Days</asp:ListItem>
                                            <asp:ListItem>Day Off</asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                        <tr id="trTotalPlanHourofOvertime" runat="server" style="vertical-align: middle;" visible="false">
                            <td style="height: 30px" width="250px"><b>Total Hour Overtime Plan</b> </td>
                            <td colspan="3" style="height: 30px">
                                <asp:Label ID="lblTotalPlanHourofOvertime" runat="server"></asp:Label>
                            </td>
                        </tr>
                        <%-- <tr id="trRealizationStartingOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px"><b>Start Realization Overtime</b> </td>
                        <td>Date&nbsp;
                            <asp:TextBox ID="txtRealizationStartingOvertime" runat="server" CssClass="Txt" MaxLength="50" Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server" Format="d-MMM-yyyy" TargetControlID="txtRealizationStartingOvertime" />
                        </td>
                        <td>Time </td>
                        <td>
                            <cc1:TimeSelector ID="tpRealiStart" runat="server" AmPm="AM" BorderColor="Silver" DisplayButtons="false" Enable="false"
                                Height="26px" Second="00" SelectedTimeFormat="TwentyFour" style="margin-bottom: 0px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr id="trRealizationEndingOvertime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px"><b>End Realization Overtime</b> </td>
                        <td>Date&nbsp;
                            <asp:TextBox ID="txtRealizationEndingOvertime" runat="server" CssClass="Txt" MaxLength="50" Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" Format="d-MMM-yyyy" TargetControlID="txtRealizationEndingOvertime" />
                        </td>
                        <td>Time </td>
                        <td>
                            <cc1:TimeSelector ID="tpRealiEnd" runat="server" AmPm="AM" BorderColor="Silver" DisplayButtons="false" Enable="false"
                                Height="26px" Second="00" SelectedTimeFormat="TwentyFour" style="margin-bottom: 0px" Width="150px">
                            </cc1:TimeSelector>
                        </td>
                    </tr>
                    <tr id="trRealizationTotalOvertimeHour" runat="server" style="height: 30px;
                        vertical-align: middle;" visible="false">
                        <td width="250px"><b>Total Hour Realization Overtime</b> </td>
                        <td colspan="3">
                            <asp:Label ID="lblRealizationTotalOvertimeHour" runat="server"></asp:Label>
                        </td>
                    </tr>--%>
                    <%--</caption>--%>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <br />
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <fieldset>
                <br />
                <table width="100%">
                    <tr style="height: 30px;">
                        <td width="250px">
                            <asp:Button ID="Button1" runat="server" Text="Delete" CssClass="Btn" CausesValidation="false" /> &nbsp
                            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" CausesValidation="false" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
</asp:Content>
