<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ChangePassword.aspx.vb" Inherits="IBS.ChangePassword" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function CxPwOnload() {
            const urlParams = new URLSearchParams(window.location.search);
            const Hparam = urlParams.get('Mode');
            var h2 = document.getElementById('_h2');
            var tr = document.getElementById('_TrOld');
            if (Hparam == '1') {
                tr.style.visibility = 'hidden';
                h2.innerHTML = "Change Expired Password";
            }
            else if (Hparam == '0') {
                tr.style.visibility = 'show';
                h2.innerHTML = "Change Password";
            }
            else {
                window.location.href("Default.aspx");
            }
        }
    </script>
    <h2 id="_h2">Change Password</h2>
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
            <tr id="_TrOld" style="height: 30px; vertical-align: middle;">
                <td width="150px"><b>Old Password</b></td>
                <td>
                    <asp:TextBox ID="txtOldPassword" TextMode="Password" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td><b>New Password</b></td>
                <td>
                    <asp:TextBox ID="txtNewPassword" TextMode="Password" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td><b>Re-Enter New Password</b></td>
                <td>
                    <asp:TextBox ID="txtReEnterPassword" TextMode="Password" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnChange" runat="server" Text="Change Password" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
