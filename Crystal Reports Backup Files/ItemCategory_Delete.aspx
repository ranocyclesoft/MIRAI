<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ItemCategory_Delete.aspx.vb" Inherits="IBS.ItemCategory_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Finished Goods Category - Delete</h2>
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
            <tr style="vertical-align:middle;">

                <td width="150px" style="height: 30px"><b>FG Category Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtItemTypeCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ReadOnly ="true" Enabled="False" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>FG Category Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtItemTypeName" Width="400px" runat="server" CssClass="Txt" 
                        ReadOnly ="true" Enabled="False" ></asp:TextBox></td>
            </tr>
          
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" ReadOnly="true" Enabled="False" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
