<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="User_ResetPassword.aspx.vb" Inherits="IBS.User_ResetPassword_Add" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Security - User Reset Password - New</h2>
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
            <tr>
            <td width="150px">
                <b>UserName</b>
            </td>
            <td width="90%" class="arial12 black">
                <asp:Label ID="txtUsername" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label>
            </td>
        </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Password<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtNewPassword" Width="400px" TextMode="Password" 
                        runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Re-Enter Password<font color="#FF0000" size="2"> *</font></b></td>

                <td><asp:TextBox ID="txtReEnterPassword" Width="400px" TextMode="Password" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

