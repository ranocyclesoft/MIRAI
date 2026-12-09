<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Bank_Delete.aspx.vb" Inherits="IBS.Bank_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<h2>Parameter - Bank - Delete</h2>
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

                <td width="150px"><b>Bank Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtBankCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Bank Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtBankName" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOA" runat="server" />
                            <asp:TextBox ID="txtCOA" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="btnBrowseCOA" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>COA Name<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtCOAName" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px" Rows ="5"  TextMode="MultiLine" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
