<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="User_Detail.aspx.vb" Inherits="IBS.User_Detail" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">

</script>
    <h2>Security - User - Detail</h2>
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
            <tr style="height: 30px; vertical-align: middle;">

                <td width="150px"><b>Username<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:TextBox ID="txtUsername" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px"><b>Full Name<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:TextBox ID="txtfullname" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox></td>
            </tr>
            <%--<tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Password<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtPassword" Width="400px" TextMode="Password" runat="server" CssClass="Txt" Enabled="False" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Re-Enter Password<font color="#FF0000" size="2"> *</font></b></td>

                <td><asp:TextBox ID="txtReEnterPassword" Width="400px" TextMode="Password" runat="server" CssClass="Txt" Enabled="False" ></asp:TextBox></td>
            </tr>--%>
            <tr style="height: 30px; vertical-align: middle;">
                <td><b>Email <font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:TextBox ID="txtEmail" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">

                <td><b>User Group<font color="#FF0000" size="2"> *</font></b></td>

                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUserGroup" runat="server" />
                            <asp:TextBox ID="txtUserGroup" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox>
                            <asp:Button ID="btnBrowseUserGroup" runat="server" Text="..." CssClass="Btn" Enabled="false" Visible="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>


           <%-- <tr style="height: 30px; vertical-align: middle;">
                <td><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>
            <tr style="height: 30px; vertical-align: middle;">
                <td><b>Employee</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfEmployee" runat="server" />
                            <asp:TextBox ID="txtEmployee" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox>
                            <asp:Button ID="btnBrowseEmployee" runat="server" Text="..." CssClass="Btn" Enabled="false" Visible="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td><b>SysAdmin</b></td>
                <td>
                    <asp:RadioButtonList ID="rdbSysAdmin" runat="server" RepeatDirection="Horizontal" Enabled="false" >
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

