<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Department_Add.aspx.vb" Inherits="IBS.Department_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopupCOAPlant(ctrl1, ctrl2) {
        window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCOAValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>
        Parameter - Department - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 161px">
                    <b>Department Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 161px">
                    <b>Department Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 161px">
                    <b>Division<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtdivisi" MaxLength="100" Width="400px" runat="server" AutoPostBack = "true" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
             <%--<tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 51px" class="style2">
                                <b>COA<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfCOA" runat="server" />
                                <asp:TextBox ID="txtcoa" Width="398px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseCOA" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>                                  
                </tr>--%>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>COA<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOA" runat="server" />
                            <asp:TextBox ID="txtCOA" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCOA" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 161px">
                    <b>Description</b>
                </td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Width ="400px" Rows="5" TextMode="MultiLine"
                        MaxLength="200" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>