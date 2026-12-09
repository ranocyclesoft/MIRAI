<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Warehouse_Add.aspx.vb" Inherits="IBS.Warehouse_New" %>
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
        __doPostBack(ctrl2, '');
    }

    function OpenPopupCOAPlant(ctrl1, ctrl2) {
        window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCOAValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }

   function OpenPopupUOMMtrCm(ctrl1, ctrl2) {
        window.open("PopUp/PopUOMMtrCm.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getUOMMtrCmValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    </script>

    <h2>Parameter - Warehouse - New</h2>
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

                <td width="150px"><b>Warehouse Code</b></td>
                   <td>
          <asp:Label ID="lblWarehouseCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
      </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Warehouse Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtWarehouseName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

<%--            <tr>
                            <td style="width: 250px; height: 32px;">
                                <b>Type</b>
                            </td>
                            <td style="height: 32px">
                                <asp:DropDownList ID="ddlType" runat="server" CssClass="comboBox" 
                                    Width="100px">
                                    <asp:ListItem Value="In">In</asp:ListItem>
                                    <asp:ListItem Value="Out">Out</asp:ListItem>
                                    <asp:ListItem Value="In & Out">In & Out</asp:ListItem>
                                </asp:DropDownList>               
                            </td>
                        </tr>    --%>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
               
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>COA</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCoa" runat="server" />
                            <asp:TextBox ID="txtcoa" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowseCOA" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
               
            </tr>

  <tr style="vertical-align:middle;" id="Size" runat ="server">
                <td style="width: 149px"><b>Volume<font color="#FF0000" size="2"> *</font></b></td>
                <td>L :<asp:TextBox ID="txtVolumeLength" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtVolumeWidth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtVolumeHeight" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtVolumeLength" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtVolumeWidth" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtVolumeHeight" 
                           FilterType="Custom, Numbers" ValidChars=",." />   
                            <asp:TextBox ID="txtUomVolume" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomVolume" runat="server" Text="..." CssClass="Btn" />
                       <asp:HiddenField ID="hfUomVolume" runat="server" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtWarehouseDescription" Width ="400px" Rows="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" ></asp:TextBox></td>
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
