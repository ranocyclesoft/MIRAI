<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Attendance_Upload.aspx.vb" Inherits="IBS.Attendance_Upload" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script>

    <h2>HRD - Attendance Upload - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <contenttemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </contenttemplate>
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
                    <asp:TextBox ID="txtAttendanceDate" runat="server" onkeypress="return blockSpecialChar(event)" CssClass="Txt" Font-Bold="true"
                        Width="300px">
                    </asp:TextBox>
                    <ajaxtoolkit:calendarextender id="CalendarExtender1" format="d-MMM-yyyy" runat="server"
                        targetcontrolid="txtAttendanceDate" />
                </td>
            </tr>
            <tr style="vertical-align: middle;" runat="server" id="trFileUpload">
                <td style="height: 30px; width: 114px;"></td>
                <td style="height: 30px">
                    <asp:FileUpload ID="FUAttendance" Width="300px" runat="server" />

                </td>

            </tr>
            <tr style="height: 30px; vertical-align: middle;" runat="server" id="trBtnPreview">
                <td style="width: 114px">&nbsp;
                </td>
                <td>
                    <asp:Button ID="btnPreview" runat="server" CssClass="Btn" Text="Preview" /><font color="#FF0000" size="2"> *</font>
                    &nbsp
                    <asp:LinkButton ID="lbDownloadTemplate" runat="server">Download Template</asp:LinkButton>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:GridView ID="gvAttendance" runat="server" AutoGenerateColumns="False"
                        Width="100%">
                        <columns>
                            <asp:TemplateField HeaderText="No.">
                                <itemtemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </itemtemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="ACNo" HeaderText="AC-No." />
                            <asp:BoundField DataField="EmployeeName" HeaderText="Name" />
                            <asp:BoundField DataField="AttendanceDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" ControlStyle-Width="300" />
                            <asp:BoundField DataField="TimeTable" HeaderText="Time Table" />
                            <asp:BoundField DataField="ClockIn" HeaderText="Clock In" DataFormatString="{0:hh:mm}" ControlStyle-Width="300" />
                            <asp:BoundField DataField="ClockOut" HeaderText="Clock Out" DataFormatString="{0:hh:mm}" ControlStyle-Width="300" />
                            <asp:BoundField DataField="MinutesOfLate" HeaderText="Minutes Of Late" />
                            <asp:BoundField DataField="AbsentEmployee" HeaderText="Absent" />
                            <asp:BoundField DataField="Exception" HeaderText="Exception" />
                        </columns>
                        <headerstyle cssclass="GvHeader" />
                        <pagersettings mode="NumericFirstLast" />
                        <rowstyle cssclass="GvRow" />
                    </asp:GridView>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnUpload" runat="server" CssClass="Btn" Text="Upload" />
    &nbsp;
    <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" CausesValidation="false" />
</asp:Content>
