<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Driver_Add.aspx.vb" Inherits="IBS.Driver_Add" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupEmployeeName(ctrl1, ctrl2) {
        window.open("PopUp/PopEmployeeName.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeNameValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        
    }
    </script>
    <h2>Parameter - Driver - New</h2>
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

                <td width="150px"><b>Driver Code<font color="#FF0000" size="2">&nbsp; *</font></b></td>
                <td><asp:TextBox ID="txtDriverCode" MaxLength="50" Width="400px" runat="server" 
                        CssClass="Txt" ></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Driver Name<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfEmployee" runat="server" />
                            <asp:TextBox ID="txtEmployee" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseEmployee" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description</b></td>

                <td><asp:TextBox ID="txtDescription" Width="600px" TextMode="MultiLine" 
                        runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

