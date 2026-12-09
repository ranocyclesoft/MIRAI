<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Department_Detail.aspx.vb" Inherits="IBS.Department_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Department - Detail</h2>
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
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Department Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Department Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Division<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtdivisi" MaxLength="100" Width="400px" runat="server" AutoPostBack = "true" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 51px" class="style2">
                                <b>COA<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfCOA" runat="server" />
                                <asp:TextBox ID="txtcoa" Width="398px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="btnBrowseCOA" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
                    
                    
                </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Width ="400px" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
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

