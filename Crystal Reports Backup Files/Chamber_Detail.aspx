<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Chamber_Detail.aspx.vb" Inherits="IBS.Chamber_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Steam Chamber - Detail</h2>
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

                <td width="150px"><b>Chamber Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="lblCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Chamber Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>

               <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtChamberLength" Width="50px"  runat="server" enabled ="false" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtChamberWidth" Width="50px"  runat="server" enabled ="false" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtChamberHeight" Width="50px"  runat="server" enabled ="false" CssClass="Txt" ></asp:TextBox>
                    &nbsp;<asp:Label ID="LblUomDimension" runat="server"> </asp:Label>
                </td>
            </tr>
         
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" Width="600px" runat="server" 
                        CssClass="Txt" Enabled="false" TextMode="MultiLine"></asp:TextBox></td>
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

