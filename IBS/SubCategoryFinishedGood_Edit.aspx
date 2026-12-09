<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SubCategoryFinishedGood_Edit.aspx.vb" Inherits="IBS.SubCategoryFinishedGood_Edit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupFinishedGood(ctrl1, ctrl2) {
        window.open("PopUp/PopFinishedGood.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCategoryFinishedGoodValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>Parameter - Sub Category Finished Good - Edit</h2>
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

                <td style="width: 224px"><b>Sub Category Finished Good Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtFinishedGoodCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 224px"><b>Sub Category Finished Good Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtFinishedGoodName" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr>
            <td style="width: 224px">
                                <b>Finished Good Category<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfFinishedGood" runat="server" />
                                <asp:TextBox ID="txtFinishedGood" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseFinishedGood" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
                        </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 224px"><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

