<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="User_Add.aspx.vb" Inherits="IBS.User_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupUserGroup(ctrl1, ctrl2) {
        window.open("PopUp/PopUserGroup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
        window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getUserGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) { 
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        document.getElementById(ctrl5).value = val5;
    }
</script>
    <h2>Security - User - New</h2>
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

                <td width="150px"><b>Username<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtUsername" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtUsername" 
                           FilterType="Custom" ValidChars="" InvalidChars="[{!@#$%^&amp;&quot;*()_;:+=\|/?&lt;&gt;'}]" FilterMode="InvalidChars"/>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Full Name <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtfullname" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="ftbCode" runat="server" TargetControlID="txtfullname" 
                           FilterType="Custom" ValidChars="" InvalidChars="[{!@#$%^&amp;&quot;*()_;:+=\|/?&lt;&gt;'}]" FilterMode="InvalidChars"/>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Password<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtPassword" Width="400px" TextMode="Password" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Re-Enter Password<font color="#FF0000" size="2"> *</font></b></td>

                <td><asp:TextBox ID="txtReEnterPassword" Width="400px" TextMode="Password" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Email <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtEmail" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td><b>User Group<font color="#FF0000" size="2"> *</font></b></td>

                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUserGroup" runat="server" />
                            <asp:TextBox ID="txtUserGroup" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUserGroup" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            

           <%--<tr style="height:30px;vertical-align:middle;">
                <td><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>
           <tr style="height:30px;vertical-align:middle;">
                <td><b>Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfEmployee" runat="server" />
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtEmployee" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseEmployee" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>SysAdmin</b></td>
                <td>
                    <asp:RadioButtonList ID="rdbSysAdmin" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Text="No" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

