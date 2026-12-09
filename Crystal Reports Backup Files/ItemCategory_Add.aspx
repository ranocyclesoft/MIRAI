<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ItemCategory_Add.aspx.vb" Inherits="IBS.ItemCategory_New" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Finished Goods Category - New</h2>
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

                <td width="150px"><b>FG Category Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtItemTypeCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>FG Category Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtItemTypeName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtItemTypeDescription" Width="600px" textmode="MultiLine" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
                   
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
