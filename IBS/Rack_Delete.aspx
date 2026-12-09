<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Rack_Delete.aspx.vb" Inherits="IBS.Rack_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupEmployee(ctrl1, ctrl2) {
        window.open("PopUp/PopArea.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupDriverGroup(ctrl1, ctrl2) {
        window.open("PopUp/PopRackGroup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getEmployeeValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getDriverGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>Parameter - Rack - Delete</h2>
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

                <td width="150px" style="height: 30px"><b>Rack Code</b></td>
               <td>
          <asp:Label ID="lblRackCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
      </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Rack Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtRackName" Width="400px" runat="server" CssClass="Txt" 
                        ReadOnly ="true" enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Warehouse<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfWarehouse" runat="server" />
                            <asp:TextBox ID="txtWarehouse" Width="400px" runat="server" CssClass="Txt" enabled="false"></asp:TextBox>
                            
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

          <tr style="vertical-align:middle;" id="Size" runat ="server">
       <td style="width: 149px"><b>Volume</b></td>
                <td>L :<asp:TextBox ID="txtVolumeLength" Width="50px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtVolumeWidth" Width="50px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtVolumeHeight" Width="50px"  runat="server" CssClass="Txt"  Enabled="false"></asp:TextBox> 
                &nbsp;<asp:Label ID="LblUomVolume" runat="server"> </asp:Label>
                
                  
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" ReadOnly="true" TextMode="MultiLine" enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
