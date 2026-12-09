<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MealAllowance_Detail.aspx.vb" Inherits="IBS.MealAllowance_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>
        Parameter - Meal Allowance - <asp:Label ID="lblJudul" runat="server" /></h2>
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
                            <b>Meal Allowance Code<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMealCode" runat="server" CssClass="Txt" Width="190px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Meal Allowance Name<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMealName" runat="server" CssClass="Txt" Width="190px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Value<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMealAllowance" Width="190px" runat="server" CssClass="Txt" Enabled="False" AutoPostBack = "true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Description</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMealDescription" runat="server" CssClass="Txt" Width="190px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
                
            </fieldset>
            <br />
           
            
            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    
</asp:Content>
