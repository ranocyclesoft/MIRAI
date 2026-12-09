<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="PurchasePart_Add.aspx.vb" Inherits="IBS.PurchasePart_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

    function OpenPopupUOM(ctrl1, ctrl2) {
        window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getUOMValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupUOMDayMonYear(ctrl1, ctrl2) {
        window.open("PopUp/PopUOMDayMonYear.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getUOMDayMonYearValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupBrand(ctrl1, ctrl2) {
        window.open("PopUp/PopBrand.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBrandValue(ctrl1, ctrl2, val1, val2) {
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
        //var k = e.keyCode;
        //return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
    }
    </script>

    <h2>Parameter - Purchase Part - New</h2>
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

                <td class="style1" style="width: 150px"><b>PP Code</b></td>
                <td style="width: 920px">
                            <asp:Label ID="lblPurchasePartCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>PP Name<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 920px;"><asp:TextBox ID="txtPurchasePartName" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px" class="style1"><b>Brand </b></td>
                <td style="width: 920px"> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfbrand" runat="server" />
                            <asp:TextBox ID="txtbrand" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsebrand" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Type</b></td>
                <td style="height: 30px; width: 920px;"><asp:TextBox ID="txtType" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            
            

         

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px" class="style1"><b>UOM<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 920px"> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUom" runat="server" />
                            <asp:TextBox ID="txtUom" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUom" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
   
            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px" class="style1">
                                <b>Category</b> 
                            </td>
                            <td style="width: 920px">
                                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="comboBox"  AutoPostBack ="true"
                                    Width="190px">
                                    <asp:ListItem Value="Raw Material">Raw Material</asp:ListItem>
                                    <asp:ListItem Value="Support Material">Support Material</asp:ListItem>
                                    <asp:ListItem Value="Engineering">Engineering</asp:ListItem>
                                    <asp:ListItem Value="Grocery">Grocery</asp:ListItem>
                        <%--        <asp:ListItem Value="Asset">Asset</asp:ListItem>--%>
                                   
                                </asp:DropDownList>
                            </td>
                            </tr>

               <tr style="vertical-align: middle;" id="SubCategoryMaterial" runat="server">
                            <td style="height: 30px; width: 150px;">
                                <b>Sub Category</b> 
                            </td>
                            <td style="height: 30px; width: 920px;">
                                <asp:DropDownList ID="ddlSubCategoryMaterial" runat="server" CssClass="comboBox"
                                    Width="190px">          
                                 <asp:ListItem Value="EPS">EPS</asp:ListItem>
                                    <asp:ListItem Value="EPP">EPP</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            </tr>

            <tr style="vertical-align: middle;" id="SubCategory" visible="false" runat="server">
                            <td style="height: 30px; width: 150px;">
                                <b>Sub Category</b> 
                            </td>
                            <td style="height: 30px; width: 920px;">
                                <asp:DropDownList ID="ddlSubCategory" runat="server" CssClass="comboBox"  
                                    Width="190px">
                                    <asp:ListItem Value="Sandpaper">Sandpaper</asp:ListItem>
                                    <asp:ListItem Value="Bolt">Bolt</asp:ListItem>
                                      <asp:ListItem Value="Aluminium">Aluminium</asp:ListItem>
                                     <asp:ListItem Value="Spare Part">Spare Part</asp:ListItem>
                                     <asp:ListItem Value="Coal">Coal</asp:ListItem>
                                    <asp:ListItem Value="Bearings">Bearings</asp:ListItem>
                                    <asp:ListItem Value="Paint">Paint</asp:ListItem>
                                    <asp:ListItem Value="Filter">Filter</asp:ListItem>                                 
                                    <asp:ListItem Value="Weld">Weld</asp:ListItem>
                                    <asp:ListItem Value="Electricity">Electricity</asp:ListItem>
                                    <asp:ListItem Value="Pipe">Pipe</asp:ListItem>
                                    <asp:ListItem Value="Seal">Seal</asp:ListItem>
                                    <asp:ListItem Value="Hose">Hose</asp:ListItem>
                                    <asp:ListItem Value="Steam Hole">Steam Hole</asp:ListItem>
                                    <asp:ListItem Value="Tools">Tools</asp:ListItem>
                                    <asp:ListItem Value="Plywood">Plywood</asp:ListItem>
                                    <asp:ListItem Value="Local">Local</asp:ListItem>
                                    <asp:ListItem Value="Import">Import</asp:ListItem>
                                    <asp:ListItem Value="Waste">Waste</asp:ListItem>     
                                </asp:DropDownList>
                            </td>
                            </tr>

                    <tr style="vertical-align: middle;" id="SubCategoryGrocery" visible="false" runat="server">
                            <td style="height: 30px; width: 150px;">
                                <b>Sub Category</b> 
                            </td>
                            <td style="height: 30px; width: 920px;">
                                <asp:DropDownList ID="ddlSubCategoryGrocery" runat="server" CssClass="comboBox"
                                    Width="190px">          
                                      <asp:ListItem Value="Other">Other</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            </tr>

            <%-- <tr style="vertical-align: middle;" id="SubCategoryAsset" visible="false" runat="server">
                            <td style="height: 30px; width: 150px;">
                                <b>Sub Category</b> 
                            </td>
                            <td style="height: 30px; width: 920px;">
                                <asp:DropDownList ID="ddlSubCategoryAsset" runat="server" CssClass="comboBox" AutoPostBack ="true"
                                    Width="190px">          
                                    <asp:ListItem Value="Building">Building</asp:ListItem>
                                    <asp:ListItem Value="Land">Land</asp:ListItem>
                                    <asp:ListItem Value="Boiler">Boiler</asp:ListItem>
                                    <asp:ListItem Value="Factory Machine">Factory Machine</asp:ListItem>
                                    <asp:ListItem Value="Machine & Boiler Equipment">Machine & Boiler Equipment</asp:ListItem>
                                    <asp:ListItem Value="Factory Equipment">Factory Equipment</asp:ListItem>
                                    <asp:ListItem Value="Factory Tools">Factory Tools</asp:ListItem>        
                                    <asp:ListItem Value="Vehicle">Vehicle</asp:ListItem>   
                                    <asp:ListItem Value="Office Inventory">Office Inventory</asp:ListItem>
                                    <asp:ListItem Value="Factory Inventory">Factory Inventory</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            </tr>--%>

             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Durability<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 920px;"><asp:TextBox ID="txtDurability" Width="50px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                    </td>                        
            </tr>
            

             <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Durability<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDurability" runat="server" />
                            <asp:TextBox ID="txtUomDurability" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDurability" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

               <%--    <tr style="vertical-align: middle;" >
                            <td style="height: 30px; width: 150px;">
                                <b>Unit Of Time</b>
                            </td>
                            <td style="height: 30px; width: 920px;">
                                <asp:DropDownList ID="ddlTypeDurability" runat="server" CssClass="comboBox"
                                    Width="190px">          
                                    <asp:ListItem Value="Day">Day</asp:ListItem>
                                    <asp:ListItem Value="Month">Month</asp:ListItem>
                                    <asp:ListItem Value="Year">Year</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                         </tr>--%>
            
               <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 150px;"><b>Description</b></td>
                <td style="height: 30px; width: 920px;"><asp:TextBox ID="txtDescription" Width="400px" rows="5" runat="server" CssClass="Txt" TextMode ="MultiLine" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>

        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
