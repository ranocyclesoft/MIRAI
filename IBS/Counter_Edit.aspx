<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Counter_Edit.aspx.vb" Inherits="IBS.Counter_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>
        Parameter - Counter - Edit</h2>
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
        <asp:Panel ID="pnlDetail" runat="server">
                    <table width="100%">
                                                <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Plant<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:DropDownList ID="cboPlant" Width="250px" runat="server" CssClass="Txt" Enabled="false"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td id = "Td5" runat = "server" style="width: 98px"><b>Module</b></td>
                        <td style="width: 42%" id = "Td6" runat = "server">
                        <asp:DropDownList ID="cboModule" Width="250" runat="server" CssClass ="Txt" Enabled="false"></asp:DropDownList>
                    </td>
                    <td style="width: 8%">
                        <b>Last Counter</b>
                    </td>
                    <td style="width: 39%">
                        <asp:TextBox ID="txtcounter" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtcounter" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td7" runat = "server" style="width: 98px"><b>First String <font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 42%" id = "Td8" runat = "server">
                        <asp:TextBox ID="txtfirst" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack ="true"></asp:TextBox>
                    </td>
                    <td style="width: 8%">
                        <b>Middle String </b>
                    </td>
                    <td style="width: 39%">
                        <asp:TextBox ID="txtmiddle" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack ="true"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td9" runat = "server" style="width: 98px">
                        <b>Last String <font color="#FF0000" size="2"></font></b>
                    </td>
                    <td style="width: 42%" id = "Td10" runat = "server">
                        <asp:TextBox ID="txtlast" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td id = "Td1" runat = "server" style="width: 98px">
                        <b>Digit <font color="#FF0000" size="2"> *</font></b>
                    </td>
                    <td style="width: 42%" id = "Td2" runat = "server">
                        <asp:TextBox ID="txtdigit" MaxLength="2" Width="50px" runat="server"  AutoPostBack="true" OnTextChanged="txtdigit_TextChanged"
                            CssClass="Txt"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtDigit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                        </tr>
                <tr>
                    <td id = "Td3" runat = "server" style="width: 98px">
                        <b>Example</b>
                    </td>
                    <td style="width: 42%" id = "Td4" runat = "server">
                        <asp:TextBox ID="txtExample" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" Enabled="false"></asp:TextBox>
                    </td>
                        </tr>
                        </table>
                    </asp:Panel>
                </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>