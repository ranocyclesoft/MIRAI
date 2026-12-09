<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="SubCategorySupportingMaterial_Add.aspx.vb" Inherits="IBS.SubCategorySupportingMaterial_New" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopupSupportingMaterial(ctrl1, ctrl2) {
        window.open("PopUp/PopSupportingMaterial.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCategorySupportingMaterialValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>Parameter - Sub Category Supporting Material - New</h2>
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

                <td style="width: 265px"><b>Sub Category Supporting Material Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSubSupportingMaterialCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 265px"><b>Sub Category Supporting Material Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSubSupportingMaterialName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr>
            <td style="width: 265px">
                                <b>Supporting Material Category<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfSupportingMaterial" runat="server" />
                                <asp:TextBox ID="txtsupportingmaterial" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseSupporting" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
                        </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 265px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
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
