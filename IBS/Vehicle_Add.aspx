<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Vehicle_Add.aspx.vb" Inherits="IBS.Vehicle_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupAssetCode(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopAssetCode.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getAssetCodeValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }
    </script>

    <h2>Parameter - Vehicle - New</h2>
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

                <td width="150px"><b>Vehicle Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtVehicleCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Asset Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:HiddenField ID="hfAsset" runat="server" />
                    <asp:TextBox ID="txtAsset" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnBrowseAsset" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Vehicle Name</b></td>
                <td><asp:TextBox ID="txtVehicleName" Width="400px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
           
             <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>KM<font color="#FF0000" size="2"> *</font></b></td>
               <td style="height: 30px"><asp:TextBox ID="txtKM" Width="100px"  runat="server" CssClass="Txt" ></asp:TextBox>&nbsp;KM
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtKM" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                   
                </td>
                
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtVehicleDescription" Width="600px"  runat="server" CssClass="Txt" TextMode ="MultiLine"></asp:TextBox></td>
            </tr>
                 
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
