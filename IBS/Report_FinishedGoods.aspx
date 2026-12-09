<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Report_FinishedGoods.aspx.vb" Inherits="IBS.ReportFinishedGoods"
    Title="" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";

        function OpenPopupItemTypeforItem(ctrl1, ctrl2) {
            window.open("PopUp/PopItemTypeforItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemTypeforItemValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    </script>

    <h2>Report - Finished Goods</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <fieldset>
        <legend>Report Parameters</legend>
        <table style="width: 100%;">
            <tr>
                <td style="font-size: small; width: 100px; height: 80px;">
                    <b>Item Category</b></td>
                <td width="250px" style="height: 80px; width: 458px">
                    <asp:HiddenField ID="hfItemCategory" runat="server" />
                    <asp:TextBox ID="txtItemCategory" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseItemCategory" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr>
                <td style="width: 100px">&nbsp;</td>
                <td style="width: 458px">
                    <asp:Button ID="btnViewReport" runat="server" CssClass="Btn"
                        Text="View Report" />
                </td>
                <td style="width: 39px">&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Report View</legend>
        <cr:crystalreportviewer id="ReportFinishGood" runat="server" autodatabind="true"
            displaypage="true" displaytoolbar="True" hascrystallogo="False" hassearchbutton="False"
            hastogglegrouptreebutton="False" reuseparametervaluesonrefresh="true" toolpanelview="None" /> 
    </fieldset>
</asp:Content>

