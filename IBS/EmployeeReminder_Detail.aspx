<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="EmployeeReminder_Detail.aspx.vb" Inherits="IBS.EmployeeReminder_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>Utility - Employee Reminder - Detail</h2>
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

                <td style="width: 177px"><b>Employee Reminder Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtERCode" MaxLength="50" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtERDate" Width="400px"  runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Reminder Type<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="rdbtype" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Reminder Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtERName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
          
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Due Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtERDueDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Reminder Before<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtReminderBefore" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;" runat="server" id="Employee">
                <td style="width: 177px"><b>Reminder To Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtReminderTo" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;" runat="server" id="Department" visible="false">
                <td style="width: 177px"><b>Reminder To Department<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtDepartment" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server" id="Plant">
                <td style="width: 177px"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtPlant" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Description</b></td>
                <td><asp:Label ID="txtDescription" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Reminder Done</b></td>
                <td><asp:Label ID="txtReminderDone" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
    
</asp:Content>