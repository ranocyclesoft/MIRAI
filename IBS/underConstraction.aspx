<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="underConstraction.aspx.vb" Inherits="IBS.underConstraction" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
  

    <h2 align="center" style="font-family: Arial, Helvetica, sans-serif; font-size: xx-large; font-weight: bold">Under Construction</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend></legend>
        <br />
        <table width="100%">
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="height: 30px; width: 75px;">
                            <b></b> &nbsp;
                        </td>
                        <td style="height: 30px">
                            
                        </td>
                    </tr>
                    <tr>
                        <td style="height: 30px; width: 75px;">
                            <b></b> &nbsp;
                        </td>
                        <td style="height: 30px">
                           
                        </td>
                    </tr>
        </table>
    </fieldset>
    
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />


</asp:Content>
