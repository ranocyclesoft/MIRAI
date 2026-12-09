<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Color_Edit.aspx.vb" Inherits="IBS.Color_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">

    </script>

    <h2>Parameter - Color  - Edit</h2>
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
                <td style="width: 150px"><b>Color Code</b></td>
                <td>
                     <asp:Label ID="lblColorCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
           
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Color Name</b></td>
                <td><asp:TextBox ID="txtColorName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" height="72px" enabled ="false"></asp:TextBox></td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

