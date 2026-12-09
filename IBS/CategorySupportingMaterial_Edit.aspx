<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="CategorySupportingMaterial_Edit.aspx.vb" Inherits="IBS.CategorySupportingMaterial_Edit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    </script>
    <h2>Parameter - Category Supporting Material - Edit</h2>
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

                <td width="200px"><b>Category Supporting Material Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSupportingMaterialCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>Category Supporting Material Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSupportingMaterialName" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

