<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Rack_Detail.aspx.vb" Inherits="IBS.Rack_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Rack - Detail</h2>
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

                <td width="150px"><b>Rack Code</b></td>
               <td>
          <asp:Label ID="lblRackCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
      </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Rack Name</b></td>
                <td><asp:TextBox ID="txtRackName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="False" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Warehouse</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfWarehouse" runat="server" />
                            <asp:TextBox ID="txtWarehouse" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox>
                            
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>


     <tr style="vertical-align:middle;" id="Size" runat ="server">
                <td style="width: 149px"><b>Volume</b></td>
                <td>L :<asp:TextBox ID="txtVolumeLength" Width="50px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtVolumeWidth" Width="50px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtVolumeHeight" Width="50px"  runat="server" CssClass="Txt"  Enabled="false"></asp:TextBox> 
                &nbsp;<asp:Label ID="LblUomVolume" runat="server"> </asp:Label>    
                </td>
            </tr>


            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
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
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

