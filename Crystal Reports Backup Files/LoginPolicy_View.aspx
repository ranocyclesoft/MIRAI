<%@ Page Title=".'. Integrated Business Online .'." Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" Inherits="IBS.LoginPolicy_View" Codebehind="LoginPolicy_View.aspx.vb" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Security - Login Policy</h2>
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

                <td width="250px"><b>Password Expired Period (x) Days<font color="#FF0000" size="2"> *</font></b></td>

                <td width="20px"><b>:</b> </td>
                <td><asp:TextBox ID="txtExpired" runat="server" CssClass="Txt" Enabled="False" 
                        MaxLength="3" width="30px"></asp:TextBox><ajaxToolkit:FilteredTextBoxExtender ID="ftbExpired" runat="server" TargetControlID="txtExpired" FilterType="Numbers" /> </td>
                       
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td><b>User Disabled After (x) Days<font color="#FF0000" size="2"> *</font></b></td>

                <td><b>:</b> </td>
                <td><asp:TextBox ID="txtLock" runat="server" CssClass="Txt" Enabled="False" 
                        MaxLength="3" width="30px"></asp:TextBox></td>
                <ajaxToolkit:FilteredTextBoxExtender ID="ftbLock" runat="server" TargetControlID="txtLock" FilterType="Numbers" />       
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td><b>User Lock After (x) Attempts<font color="#FF0000" size="2"> *</font></b></td>

                <td><b>:</b></td>
                <td><asp:TextBox ID="txtFailed" runat="server" CssClass="Txt" Enabled="False" 
                        MaxLength="3" width="30px"></asp:TextBox></td>
                <ajaxToolkit:FilteredTextBoxExtender ID="ftbFailed" runat="server" TargetControlID="txtFailed" FilterType="Numbers" />       
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td><b>Password Minimum Length<font color="#FF0000" size="2"> *</font></b></td>

                <td><b>:</b></td>
                <td><asp:TextBox ID="txtMinimum" runat="server" CssClass="Txt" Enabled="False" 
                        MaxLength="3" width="30px"></asp:TextBox></td>
                <ajaxToolkit:FilteredTextBoxExtender ID="ftbMinimum" runat="server" TargetControlID="txtMinimum" FilterType="Numbers" />              
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnChange" runat="server" Text="Change" CssClass="Btn" />
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" 
        Visible="False" />
        &nbsp;&nbsp;&nbsp;
     <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" 
        Visible="False" />
</asp:Content>

