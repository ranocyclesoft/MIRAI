<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Attendance_Delete.aspx.vb" Inherits="IBS.Attendance_Delete" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
<%--<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>--%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
</script>

    <h2>HRD - Attendance Upload - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
    <legend>Employee Attendance Upload Form Detail</legend>
        <br />
        <table cellpadding="0" cellspacing="0" border="0" style="width: 100%;">
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 114px">
                    <b>Input Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtAttendanceDate" runat="server" CssClass="Txt" Font-Bold="true"
                        Width="300px" Enabled="false"></asp:TextBox>
                    <%--<ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                        TargetControlID="txtAttendanceDate" />--%>
                </td>
            </tr>
            <%--<tr style="vertical-align: middle;" runat="server" id="trFileUpload">
                <td style="height: 30px; width: 114px;">
                </td>
                <td style="height: 30px">
                    <asp:FileUpload ID="FUAttendance" Width="300px" runat="server" Enabled="false"/> 
                    
                </td>
                
            </tr>--%>
            <tr style="height: 30px; vertical-align: middle;" runat="server" id="trBtnPreview">
                <td style="width: 114px">
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:GridView ID="gvAttendance" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="100px" DataField="ACNo" SortExpression="ACNo" HeaderText="AC No" />
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="150px" DataField="EmployeeName" SortExpression="EmployeeName" HeaderText="Employee Name" />
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="150px" DataField="AttendanceDate" SortExpression="AttendanceDate" HeaderText="Attendance Date" DataFormatString="{0:dd-MM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="100px" DataField="TimeTable" SortExpression="TimeTable" HeaderText="Time Table"/>
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="100px" DataField="ClockIn" SortExpression="ClockIn" HeaderText="Clock In" DataFormatString="{0:hh:mm}"/>
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="100px" DataField="ClockOut" SortExpression="ClockOut" HeaderText="Clock Out" DataFormatString="{0:hh:mm}"/>
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="150px" DataField="MinutesOfLate" SortExpression="MinutesOfLate" HeaderText="Minutes Of Late" />
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="150px" DataField="AbsentEmployee" SortExpression="AbsentEmployee" HeaderText="Absent Employee" />
                                <asp:BoundField ItemStyle-CssClass="gvAttendance" ItemStyle-Width="100px" DataField="Exception" SortExpression="Exception" HeaderText="Exception" />
                            </Columns>
                        </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp
    <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" CausesValidation="false" />
</asp:Content>
