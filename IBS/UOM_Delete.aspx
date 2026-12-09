<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="UOM_Delete.aspx.vb" Inherits="IBS.UOM_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Unit of Measurement - Delete</h2>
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

                <td width="150px" style="height: 30px"><b>UOM Code</b></td>
                <td style="height: 30px"><asp:Label ID="lblUOMCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Name</td>
                <td><asp:Label ID="lblUOMName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>


              <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 149px;"><b>UOM Convertion</b></td>
                <td style="height: 30px">
                    <asp:Label ID="lblUOMConvertionValue" Width="70px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    <asp:Label ID="lblUOMConvertion" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>             
                    </td>             
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" Enabled="False" TextMode="MultiLine"></asp:TextBox></td>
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

