<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProcessCostAcc_Edit.aspx.vb" Inherits="IBS.ProcessCostAcc_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

      <script type="text/javascript">
     function OpenPopupCOA(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCOAValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }

    </script>

    <h2>Parameter - Manufacturing Process Cost Accounting - Edit</h2>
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
           <tr style="vertical-align:middle;">
                <td width="150px"><b>MP Cost Acc Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtProcessCostAccCode" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td width="150px"><b>MP Cost Acc Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtProcessCostAccName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOACode" runat="server" />
                            <asp:TextBox ID="txtCOACode" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCOACode" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>COA Name</b></td>
                    <td><asp:TextBox ID="txtCOAName" Width="400px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px"><b>Value<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtValue" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px"><b>Date Start<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDateStart" Width="200px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender7" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateStart" />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px"><b>Date End<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDateEnd" Width="200px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateEnd" />
                </td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

