<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="CustomerCategory_Delete.aspx.vb" Inherits="IBS.CustomerCategory_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<h2>Parameter - Customer Category - Delete</h2>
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

                <td style="width: 170px"><b>Customer Category Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCustCatCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 170px"><b>Customer Category Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCustCatName" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 170px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtCustCatDescription" Width="400px" rows="5" TextMode="MultiLine"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
