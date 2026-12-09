<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProcessCost_Delete.aspx.vb" Inherits="IBS.ProcessCost_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Manufacturing Process Cost - Delete</h2>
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
                <td width="150px"><b>MP Cost Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtProcessCostCode" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td width="150px"><b>MP Cost Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtProcessCostName" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px"><b>Value<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtValue" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px"><b>Start Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDateStart" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender7" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateStart" />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px"><b>End Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDateEnd" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateEnd" />
                </td>
            </tr>

        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
