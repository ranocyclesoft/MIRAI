<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SubCategorySupportingMaterial_Detail.aspx.vb" Inherits="IBS.SubCategorySupportingMaterial_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    </script>
    <h2>Parameter - Sub Category Supporting Material - Detail</h2>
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

                <td style="width: 264px"><b>Sub Category Supporting Material Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSupportingMaterialCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="False" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 264px"><b>Sub Category Supporting Material Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSupportingMaterialName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="False" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 264px"><b>Supporting Material Category<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfSupporting" runat="server" />
                            <asp:TextBox ID="txtsupporting" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsesupporting" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 264px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" Enabled="False" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            

           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 264px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

