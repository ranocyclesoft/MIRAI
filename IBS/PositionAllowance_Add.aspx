<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PositionAllowance_Add.aspx.vb" Inherits="IBS.PositionAllowance_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

 
function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }

</script>
<h2>
        Parameter - Position Allowance - <asp:Label ID="lblJudul" runat="server" /></h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelDetail" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Detail</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Position Allowance Code<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionCode" runat="server" CssClass="Txt" Width="190px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Position Allowance Name<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionName" runat="server" CssClass="Txt" Width="190px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                    
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Value<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionAllowance" Width="190px" runat="server" CssClass="Txt" AutoPostBack = "true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Description</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionDescription" runat="server" CssClass="Txt" Width="190px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
                <ajaxToolkit:FilteredTextBoxExtender ID="ftbPositionAllowance" runat="server"
                    TargetControlID="txtPositionAllowance" FilterType="Custom, Numbers" ValidChars=",."  />
            </fieldset>
            <br />
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
            
            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    
    

</asp:Content>
