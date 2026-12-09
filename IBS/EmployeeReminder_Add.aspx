<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="EmployeeReminder_Add.aspx.vb" Inherits="IBS.EmployeeReminder_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val3, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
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
    <h2>Utility - Employee Reminder - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Reminder Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:Label ID="txtERCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>     
           
             

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtERDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Reminder Type<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:RadioButtonList ID="rdbType" runat="server" AutoPostBack="true" 
                        RepeatDirection="Horizontal" Width="200px">
                        <asp:ListItem Selected="True">Employee</asp:ListItem>
                                    <asp:ListItem>Department</asp:ListItem>
                    </asp:RadioButtonList>
                            
                </td>
                    
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Reminder Name<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtReminderName" CssClass="Txt" runat="server" Width="400px"></asp:TextBox>
                </td>
                    
            </tr>


              <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Due Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtDueDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />
                </td>
                    
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Reminder Before<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtReminderBefore" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                    
            </tr>


             <tr style="vertical-align:middle;" runat="server" id="employee">
                <td style="height: 30px; width: 197px;"><b>Reminder To Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfEmployee" runat="server" />
                    <asp:TextBox ID="txtEmployee" Width="400px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtEmployee_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseEmployee" runat="server" Text="..." CssClass="Btn"/>
                </td>
            </tr>
            <tr style="vertical-align:middle;" runat="server" id="department" visible="false">
                <td style="height: 30px; width: 197px;"><b>Reminder To Department<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfDepartment" runat="server" />
                    <asp:TextBox ID="txtDepatrment" Width="400px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDepartment" runat="server" Text="..." CssClass="Btn"/>
                </td>
            </tr>
            <tr style="vertical-align:middle;" runat="server" id="Plant">
                <td style="height: 30px; width: 197px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfPlant" runat="server" /><asp:TextBox ID="txtPlant" Width="180px"  runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Description</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" Width="400px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox></td>
            </tr>


             <tr style="vertical-align:middle;" runat="server" visible="false">
                <td style="height: 30px; width: 197px;"><b>Reminder Done</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:CheckBox ID="cbDone" runat="server" Text="Yes" AutoPostBack = "true" /></td>
            </tr>
           </table>
        </fieldset>
        <br />

     
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
