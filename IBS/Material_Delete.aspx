<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Material_Delete.aspx.vb" Inherits="IBS.Material_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Material - Delete</h2>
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
                <td style="width: 150px"><b>Material Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtMaterialCode" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="width: 150px"><b>Material Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtMaterialName" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Grade<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtGrade" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtGrade"/>
                    </td>
                
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Price<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtPrice" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" TargetControlID="txtPrice"/>
                    </td>
                
            </tr>              

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" enabled ="false"></asp:TextBox></td>
            </tr>
  
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
