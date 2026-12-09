<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PremiAllowance_Edit.aspx.vb" Inherits="IBS.PremiAllowance_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        Parameter - Premi Allowance - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 366px">
                    <b>Premi Allowance Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="vertical-align: middle;">
                <td style="height: 32px; width: 366px">
                    <b>Premi Allowance Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 32px">
                    <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 366px">
                    <b>Value<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtValue" MaxLength="100" Width="400px" runat="server" AutoPostBack ="true" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <ajaxToolkit:FilteredTextBoxExtender ID="ftbPremiAllowance" runat="server"
                    TargetControlID="txtValue" FilterType="Custom, Numbers" ValidChars=",."  />
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 366px">
                    <b>Description</b>
                </td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                        MaxLength="200" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

