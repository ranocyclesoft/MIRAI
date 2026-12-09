<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Vehicle_Delete.aspx.vb" Inherits="IBS.Vehicle_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Vehicle - Delete</h2>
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

                <td width="150px" style="height: 30px"><b>Vehicle Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtVehicleCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled ="false"></asp:TextBox></td>
            </tr>
           
             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Asset Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:HiddenField ID="hfAsset" runat="server" />
                    <asp:TextBox ID="txtAsset" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Vehicle Name</b></td>
                <td><asp:TextBox ID="txtVehicleName" Width="400px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
           
        <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>KM<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtKM" Width="100px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>&nbsp;KM</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtVehicleDescription" Width="600px"  runat="server" CssClass="Txt" TextMode ="MultiLine" enabled ="false"></asp:TextBox></td>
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
