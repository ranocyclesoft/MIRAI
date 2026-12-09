<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AlternateApprovalPolicy_Edit.aspx.vb" Inherits="IBS.AlternateApprovalPolicy_Edit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<script type="text/javascript">
    

    </script>

    <h2>Security - Alternate Approval Policy - Edit</h2>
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
                <td width="150px"><b>Parameter Type</b></td>
                <td>
                    <asp:DropDownList ID="ddlType" runat="server">
                        <asp:ListItem Value="Hour" Text="Hour"></asp:ListItem>
                        <asp:ListItem Value="Day" Text="Day"></asp:ListItem>
                        <asp:ListItem Value="Month" Text="Month"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Value</b></td>
                <td><asp:TextBox ID="txtValue" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
