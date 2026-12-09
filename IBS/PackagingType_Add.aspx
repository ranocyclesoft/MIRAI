<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="PackagingType_Add.aspx.vb" Inherits="IBS.PackagingType_New" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

 
    function blockSpecialChar(e) {
        var regex = new RegExp("^[0-9a-zA-Z \b]+$");
        var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
        if (!regex.test(key)) {
            event.preventDefault();
            return false;
        }
        }

</script>

    <h2>Parameter - Packaging Type - New</h2>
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

                <td width="150px"><b>Packaging Type Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtPackagingTypeCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Packaging Type Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtPackagingTypeName" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtPackagingTypeDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            

           
           <%--  <tr style="height:30px;vertical-align:middle;">
                <td><b>Position</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtPosition" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>

            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
