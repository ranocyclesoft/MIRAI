<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="UOM_Edit.aspx.vb" Inherits="IBS.UOM_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    function OpenPopupUOM(ctrl1, ctrl2) {
        window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getUOMValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    </script>


    <h2>Parameter - Unit Of Measurement - Edit</h2>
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

                <td width="150px"><b>UOM Code</b></td>
                <td><asp:TextBox ID="txtUOMCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtUOMName" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

             <%--<tr style="vertical-align:middle;">
                <td style="height: 30px; width: 149px;"><b>UOM Convertion</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtUOMConvertionValue" Width="80px"  runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:TextBox ID="txtUOMConvertion" Width="304px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowseUOMConvertion" runat="server" Text="..." CssClass="Btn" />
                     <asp:HiddenField ID="hfUOMConvertion" runat="server" />
                             <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtUOMConvertionValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    </td>             
            </tr>--%>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>