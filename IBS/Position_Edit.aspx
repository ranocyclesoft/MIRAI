<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Position_Edit.aspx.vb" Inherits="IBS.Position_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupAlternatePosition(ctrl1, ctrl2) {
        window.open("PopUp/PopAlternatePosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getAlternatePositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function blockSpecialChar(e) {
        var regex = new RegExp("^[0-9a-zA-Z \b]+$");
        var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
        if (!regex.test(key)) {
            event.preventDefault();
            return false;
        }
    }
    </script>
<h2>
        Parameter - Position - <asp:Label ID="lblJudul" runat="server" /></h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelDetail" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Detail</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Position Code<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionCode" runat="server" ReadOnly="true" CssClass="Txt" Width="190px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Position Name<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionName" runat="server" CssClass="Txt" Width="190px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Department<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfDepartment" runat="server" />
                            <asp:TextBox ID="txtDepartment" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                            <asp:Button ID="btnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />
                        </td>
                    </tr>

                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Head Position<font color="#FF0000" size="2"> *</font></b>
                        &nbsp;</td>
                        <td>
                            <asp:HiddenField ID="hfPositionHead" runat="server" />
                            <asp:TextBox ID="txtPositionHead" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                            <asp:Button ID="btnBrowsePositionHead" runat="server" Text="..." CssClass="Btn" />
                        </td>
                    </tr>


                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Subordinate Position</b>
                        &nbsp;</td>
                        <td>
                            <asp:HiddenField ID="hfSubordinate" runat="server" />
                            <asp:TextBox ID="txtSubordinat" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                            <asp:Button ID="btnBrowsePositionSub" runat="server" Text="..." CssClass="Btn" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Description</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Vehicle Usage</b>
                        </td>
                        <td>
                            
                            <asp:CheckBox ID="CheckBox1" runat="server" />
                            
                        </td>
                    </tr>
                    
                </table>
                
                
            </fieldset>
            <br />
            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />&nbsp
            
            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
