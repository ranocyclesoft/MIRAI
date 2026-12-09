<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Packaging_Edit.aspx.vb" Inherits="IBS.Packaging_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">

    function OpenPopupPackagingType(ctrl1, ctrl2) {
        window.open("PopUp/PopPackagingType.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPackagingTypeValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupUOMPcsKgGrLbr(ctrl1, ctrl2) {
        window.open("PopUp/PopUOMPcsKgGrLbr.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getUOMPcsKgGrLbrValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupColor(ctrl1, ctrl2) {
        window.open("PopUp/PopColor.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getColorValue(ctrl1, ctrl2, val1, val2) {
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
    <h2>Parameter - Packaging - Edit</h2>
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

                <td width="150px"><b>Packaging Code</b></td>
                <td>
                            <asp:Label ID="lblPackagingCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
           
              <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Packaging Name<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtPackagingName" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>              
                    </td>       
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Packaging Type<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPackagingType" runat="server" />
                            <asp:TextBox ID="txtPackagingType" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePackagingType" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Material Consumption<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtMaterialLength" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>        
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtMaterialWidth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtMaterialHeight" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;<asp:Label ID="LblUomMaterialConsumption" runat="server"> </asp:Label>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtMaterialLength" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtMaterialWidth" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtMaterialHeight" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

<%--            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Material Consumption<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomMaterialConsumption" runat="server" />
                            <asp:TextBox ID="txtUomMaterialConsumption" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomMaterialConsumption" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Packaging Weight<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtPackagingWeight" Width="100px"  runat="server" CssClass="Txt" ></asp:TextBox>
                     &nbsp;<asp:Label ID="lblUomPackagingWeight" runat="server"> </asp:Label>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" ValidChars=",." TargetControlID="txtPackagingWeight" />
                    </td>
                
            </tr>

    <%--        <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Packaging Weight<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomPackagingWeight" runat="server" />
                            <asp:TextBox ID="txtUomPackagingWeight" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowseUomPackagingWeight" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Color</b></td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfPackagingColor" runat="server" />
                    <asp:TextBox ID="txtPackagingColor" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnBrowsePackagingColor" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Quantity<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtQuantity" Width="100px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtQuantity" />
                    </td>
                
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Quantity<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomQuantity" runat="server" />
                            <asp:TextBox ID="txtUomQuantity" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomQuantity" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>


            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Shipping Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtShippingLength" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtShippingWidth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtShippingHeight" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;<asp:Label ID="LblUomShippingDimension" runat="server" > </asp:Label>        
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtShippingLength" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtShippingWidth" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtShippingHeight" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    &nbsp;&nbsp;</td>
            </tr>

          <%--  <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Shipping Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomShippingDimension" runat="server" />
                            <asp:TextBox ID="txtUomShippingDimension" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomShippingDimension" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Total Weight<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtTotalWeight" Width="100px"  runat="server" CssClass="Txt" ></asp:TextBox>
                       &nbsp;<asp:Label ID="lblUomTotalWeight" runat="server" > </asp:Label>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" 
                                runat="server" FilterType="Numbers" ValidChars=",." TargetControlID="txtTotalWeight" />
                    </td>
                
            </tr>
           <%-- <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Total Weight<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomTotalWeight" runat="server" />
                            <asp:TextBox ID="txtUomTotalWeight" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomTotalWeight" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

  <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>


            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

