<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="HousingAllowance_Edit.aspx.vb" Inherits="IBS.HousingAllowance_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<h2>
        Parameter - Housing Allowance - <asp:Label ID="lblJudul" runat="server" /></h2>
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
                        <td style="width: 166px">
                            <b>Housing Allowance Code<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHousingCode" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 166px">
                            <b>Housing Allowance Name<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHousingName" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                        </td>
                    </tr>
                    
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 166px">
                            <b>Value<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHousingAllowance" Width="190px" runat="server" CssClass="Txt" AutoPostBack = "true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 166px">
                            <b>Description</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtHousingDescription" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
                <ajaxToolkit:FilteredTextBoxExtender ID="ftbHousingAllowance" runat="server"
                    TargetControlID="txtHousingAllowance" FilterType="Custom, Numbers" ValidChars=",."  />
            </fieldset>
            <br />
            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />&nbsp
            
            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    
    
</asp:Content>
