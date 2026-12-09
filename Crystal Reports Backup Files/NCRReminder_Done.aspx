<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="NCRReminder_Done.aspx.vb" Inherits="IBS.NCRReminder_Done" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>Utility - NCR Reminder - Done</h2>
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

                <td style="width: 177px"><b>NCR Code</b></td>
                <td><asp:Label ID="txtCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Date</b></td>
                <td><asp:Label ID="txtDate" Width="400px"  runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Department From</b></td>
                <td><asp:Label ID="txtfrom" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Department To</b></td>
                <td><asp:Label ID="txtto" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Description Confirmitty</b></td>
                <td><asp:Label ID="txtdesc" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>Root Cause</b></td>
               <td><asp:TextBox ID="txtRootCause" MaxLength="100" Width="400px" runat="server"
                        CssClass="Txt"></asp:TextBox></td>

                 <td style="width: 47px" class="style2"><b> Date </b></td>
                <td><asp:Label ID="txtdateroot" runat="server" Text="Label"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 157px"><b>Corective Action <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCorective" MaxLength="100" Width="400px" runat="server"
                        CssClass="Txt"></asp:TextBox></td>

                <td style="width: 47px" class="style2"><b> Date </b></td>
                <td><asp:Label ID="txtdateaction" runat="server" Text="Label"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 177px"><b>NCR Done <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:CheckBox ID="cbDone" runat="server" Text="Yes" Enabled="false"/></td>
            </tr>
            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Done" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
        
</asp:Content>
