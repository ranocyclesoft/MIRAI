<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Holiday_Add.aspx.vb" Inherits="IBS.Holiday_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <script type="text/javascript">
        
        function blockSpecialChar(e) {
            var regex = new RegExp("^[0-9a-zA-Z \b]+$");
            var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
            if (!regex.test(key)) {
                event.preventDefault();
                return false;
            }
        }

</script>

<h2>
        Parameter - Holiday - <asp:Label ID="lblJudul" runat="server" /></h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Detail</legend>
                <br />
                <table width="100%">
                <tr style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 131px">
                            <b>Holiday Code<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHolidayCode" MaxLength="100" Width="400px" runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            <asp:CheckBox ID="cbIsPublicHoliday" Text="Mass Leave" runat="server" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 131px">
                            <b>Holiday Name<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHolidayName" MaxLength="100" Width="400px" runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 131px">
                            <b>Holiday Date <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHolidayDate" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtHolidayDate" />
                            <%--<input ID="btnDueDate" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(Images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnDueDate, 'dd-mmm-yyyy')" runat="server" />--%>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 131px">
                            <b>Description</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                <br />
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
                <%--<asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />--%>
                &nbsp;&nbsp;&nbsp;
                <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
            </fieldset>
            <br />
            </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
