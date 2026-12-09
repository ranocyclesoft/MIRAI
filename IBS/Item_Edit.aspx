<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Item_Edit.aspx.vb" Inherits="IBS.Item_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function OpenPopupItemTypeforItem(ctrl1, ctrl2) {
            window.open("PopUp/PopItemTypeforItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemTypeforItemValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }


        function OpenPopupUOMWeight(ctrl1, ctrl2) {
            window.open("PopUp/PopUOMWeight.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMWeightValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }


        function OpenPopupUOMVolume(ctrl1, ctrl2) {
            window.open("PopUp/PopUOMVolume.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMVolumeValue(ctrl1, ctrl2, val1, val2) {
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

        function OpenPopupUOMSize(ctrl1, ctrl2) {
            window.open("PopUp/PopUOMSize.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMSizeValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupUOMPurchasePart(ctrl1, ctrl2) {
            window.open("PopUp/PopUOMPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMPurchasePartValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupPackagingName(ctrl1, ctrl2) {
            window.open("PopUp/PopPackagingName.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPackagingNameValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupPurchasePartMaterial(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopMaterial.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getMaterialValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupPurchasePartName(ctrl1, ctrl2) {
            window.open("PopUp/PopPurchasePartName.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchasePartNameValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupProcessCost(ctrl1, ctrl2) {
            window.open("PopUp/PopProcessCost.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getProcessCostValue(ctrl1, ctrl2, val1, val2) {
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

        function OpenPopupItemChild(ctrl1, ctrl2) {
            window.open("PopUp/PopItemChild.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemChildValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
    </script>

    <h2>Parameter - Finished Goods - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Finished Goods Parent</legend>
        <br />
        <table width="100%">
             <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 149px">
                                <b>Type</b>
                            </td>
                           <td colspan="1">
                            <asp:RadioButtonList ID="rdbType" runat="server" RepeatColumns="3"  AutoPostBack ="true"
                                Width="265px">
                                <asp:ListItem Value="Parent" Selected="True">Parent</asp:ListItem>
                                <asp:ListItem Value="Child">Child</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>

              <tr style="height:30px;vertical-align:middle;">

                <td style="width: 149px"><b>FG Code</b></td>
                <td>
                            <asp:Label ID="lblItemParentCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

               <tr style="vertical-align:middle;">
                <td style="width: 149px"><b>FG Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtItemParentName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
               
                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 149px"><b>UOM<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUOMItemParent" runat="server" />
                            <asp:HiddenField ID="hfMaterialCode" runat="server" />
                            <asp:TextBox ID="txtUOMItemParent" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUOMItemParent" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 149px"><b>FG Category<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfItemType" runat="server" />
                            <asp:TextBox ID="txtItemType" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseItemType" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
            
               <%-- <tr style="vertical-align:middle;" id ="Part" runat="server">
                <td style="width: 149px"><b>Part Number</b></td>
                <td><asp:TextBox ID="txtPartNumber" Visible="false" Width="150px"  runat="server" CssClass="Txt" ></asp:TextBox>
                </td>
                 <td style="width: 149px"><b>Part Name</b><asp:TextBox ID="txtPartName" Visible="false" Width="150px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    </td>
                <td>&nbsp;</td>
            </tr>--%>

           <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 149px;"><b>Weight<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtWeight" Width="75px"  runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:TextBox ID="txtUomWeight" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowseUomWeight" runat="server" Text="..." CssClass="Btn" />
                     <asp:HiddenField ID="hfUomWeight" runat="server" />
                             <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtWeight" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    </td>             
            </tr>

            <tr style="vertical-align:middle;" id="Size" runat ="server">
                <td style="width: 149px"><b>Size<font color="#FF0000" size="2"> *</font></b></td>
                <td>L :<asp:TextBox ID="txtSizeLength" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtSizeWidth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtSizeHeight" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtSizeLength" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtSizeWidth" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtSizeHeight" 
                           FilterType="Custom, Numbers" ValidChars=",." />   
                            <asp:TextBox ID="txtUomSize" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomSize" runat="server" Text="..." CssClass="Btn" />
                       <asp:HiddenField ID="hfUomSize" runat="server" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 149px"><b>Density<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDensity" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;Gr/Lt
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" 
                                runat="server" FilterType="Numbers" TargetControlID="txtDensity" />
                </td>                            
                </tr>

                      <%--  <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Density<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDensity" runat="server" />
                            <asp:TextBox ID="txtUomDensity" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDensity" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="vertical-align:middle;" id="Color" runat ="server">
                <td style="height: 30px; width: 149px;"><b>Color</b></td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfColor" runat="server" />
                    <asp:TextBox ID="txtColor" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnBrowseColor" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            
           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 149px"><b>Volume<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="TxtVolume" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>         
                            <asp:TextBox ID="txtUomVolume" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomVolume" runat="server" Text="..." CssClass="Btn" />
                      <asp:HiddenField ID="hfUomVolume" runat="server" />
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="TxtVolume" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
                </tr>

          <%--   <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Volume <font color="#FF0000" size="2" > *</font></b></td>
                <td > <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                           
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>


                  <tr style="height:30px;vertical-align:middle;" id="Packaging" runat ="server">
                <td style="width: 149px"><b>Packaging </b></td>
                <td > <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPackaging" runat="server" />
                            <asp:TextBox ID="txtPackaging" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePackaging" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height: 30px; vertical-align: middle;" id="StatusProject" runat ="server">
                            <td style="width: 149px">
                                <b>Status Project</b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlStatusProject" runat="server" CssClass="comboBox" 
                                    Width="190px">
                                    <asp:ListItem Value="Trial">Trial</asp:ListItem>
                                    <asp:ListItem Value="Mass Production">Mass Production</asp:ListItem>
                                    <asp:ListItem Value="Active">Active</asp:ListItem>
                                    <asp:ListItem Value="Non Active">Non Active</asp:ListItem>
                                                                    
                                </asp:DropDownList>
                            </td>
                            </tr>

                  <tr style="height: 30px; vertical-align: middle;" id="FGChildPart" runat ="server">
                        <td style="width: 149px">
                            <b>FG Child Part</b>
                        </td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="rdbFGChildPart" runat="server" RepeatColumns="3" AutoPostBack="true"
                                Width="265px">
                                <asp:ListItem Value="No Child Part" Selected="True">No Child Part</asp:ListItem>
                                <asp:ListItem Value="Child Part">Child Part</asp:ListItem>   
                            </asp:RadioButtonList>
                        </td>
            </tr>

            </table>
        </fieldset>
    <br />
        <asp:Panel ID="pnlDetail" runat="server" Visible="false">
                <fieldset>
                    <legend>Finished Goods Child</legend>
                    <br />
                    <table width="100%">

                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 149px"><b>FG Child Code<font color="#FF0000" size="2"> *</font></b></td>
                <td> 
                            <asp:HiddenField ID="hfFGChildCode" runat="server" />
                            <asp:TextBox ID="txtFGChildCode" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseFGChildCode" runat="server" Text="..." CssClass="Btn" />
   </td> </tr>

                               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>FG Child Name</b></td>
                <td style="width: 669px"><asp:Label ID="lblFGChildName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[FG Child Name]</asp:Label></td>
            </tr>

                            <tr style="vertical-align:middle;">
                <td style="width: 390px; height: 30px;"><b>Weight</b></td>
                <td style="width: 669px; height: 30px;"><asp:Label ID="lblFGChildWeight" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" >[Weight]</asp:Label>
                    <asp:Label ID="lblUOMFGChildWeight" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[UOM Weight]</asp:Label>
                </td>
            </tr>

                             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Density</b></td>
                <td style="width: 669px"><asp:Label ID="lblFGChildDensity" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" >[Density]</asp:Label>
                    
                    Gr/Lt</td>
            </tr>

                  <%--      <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Weight <font color="#FF0000" size="2">*</font></b></td>
                <td><asp:TextBox ID="txtWeightChild" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtWeightChild" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
                </tr>--%>
                       
            
<%--                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Weight <font color="#FF0000" size="2">*</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomWeightChild" runat="server" />
                            <asp:TextBox ID="txtUomWeightChild" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomWeightChild" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>


                  <%--      <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Density <font color="#FF0000" size="2">*</font></b></td>
                <td><asp:TextBox ID="txtDensityChild" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" 
                                runat="server" FilterType="Numbers" TargetControlID="txtDensityChild" />
                </td>
                            
                </tr>
                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Density <font color="#FF0000" size="2">*</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDensityChild" runat="server" />
                            <asp:TextBox ID="txtUomDensityChild" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDensityChild" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>


                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Quantity <font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:TextBox ID="txtFGChildQuantity" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txtFGChildQuantity" />
                    &nbsp; Pieces</td>                
                </tr>
<%--                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Unit <font color="#FF0000" size="2">*</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomUnitChild" runat="server" />
                            <asp:TextBox ID="txtUomUnitChild" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomUnitChild" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddItemDetail" runat="server" Text="Add FG Child" CssClass="Btn" />
                    </td>
                </tr>
                        </table>
         <br />
                       <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvItem_RowEditing" OnRowDeleting="gvItem_RowDeleting" 
            OnRowDataBound="gvItem_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                
                               
                                <asp:TemplateField HeaderText="FG Child Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                             <asp:HiddenField ID="hfItemChild" runat="server" Value='<%# Eval("Fk_MsFGChild") %>'  />
                                        <asp:Label ID="lblItemChildCode" runat="server" Text='<%# Bind("itemChildCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="FG Child Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblItemChildName" runat="server" Text='<%# Bind("ItemChildName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Weight" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFGChildWeight" runat="server" Text='<%# Bind("FGChildWeight") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM Weight" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUOMFGChildWeight" runat="server" Text='<%# Bind("UOMFGChildWeight") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>

                                </asp:TemplateField>                
                <asp:TemplateField HeaderText="Density (Gr/Lt)" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFGChildDensity" runat="server" Text='<%# Bind("FGChildDensity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity (Pcs)" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFGChildQuantity" runat="server" Text='<%# Bind("FGChildQuantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    
                    </fieldset>
                     </asp:Panel>


                 <fieldset>
                    <legend>Material</legend>
                    <br />
                    <table width="100%">

                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Material Name<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMaterialName" runat="server" />
                            <asp:TextBox ID="txtMaterialName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseMaterialName" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
                        
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Density<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtValueMaterial" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="ftbValueMaterial" runat="server" TargetControlID="txtValueMaterial" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    &nbsp;Gr/Lt</td>
            </tr>
                            

                        
               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Cycle Time <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px"><asp:TextBox ID="txtCycleTime" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" 
                                runat="server" FilterType="Numbers" TargetControlID="txtCycleTime" />
                &nbsp;Second</td>   
                </tr>

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddBOMMaterial" runat="server" Text="Add Material" CssClass="Btn" />
                    </td>
                </tr>
</table>
         <br />
        <asp:GridView ID="gvMaterial" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvMaterial_RowEditing" OnRowDeleting="gvMaterial_RowDeleting" 
            OnRowDataBound="gvMaterial_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvMaterial" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvMaterial" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                                <asp:TemplateField HeaderText="Material Name" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                           <asp:HiddenField ID="hfMaterial" runat="server" Value='<%# Eval("Fk_MsMaterial") %>'  />
                                        <asp:Label ID="lblMaterialName" runat="server" Text='<%# Bind("MaterialName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMaterial" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Density (Gr/Lt)" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDensityMaterial" runat="server" Text='<%# Bind("Density") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                     <asp:TemplateField HeaderText="Cycle Time (Second)" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCycleTimeMaterial" runat="server" Text='<%# Bind("CycleTime") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </fieldset>

    

           <fieldset>
                    <legend>Purchase Part</legend>
                    <br />
                    <table width="100%">

                       <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Purchase Part Name<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPurchasePart" runat="server" />
                            <asp:TextBox ID="txtPurchasePartName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePurchasePartName" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                        
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Quantity<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtQuantityPurchasePart" MaxLength="50" Width="75px" runat="server" CssClass="Txt" ></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtQuantityPurchasePart" 
                           FilterType="Custom, Numbers" ValidChars=",." /> 
                            <asp:TextBox ID="txtUomQuantityPurchasePart" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomQuantityPurchasePart" runat="server" Text="..." CssClass="Btn" />
                        <asp:HiddenField ID="hfUomQuantityPurchasePart" runat="server" />
                </td>
            </tr>
                    

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddBOMPurchasePart" runat="server" Text="Add Purchase Part" CssClass="Btn" />
                    </td>
                </tr>
</table>
         <br />
        <asp:GridView ID="gvPurchasePart" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvPurchasePart_RowEditing" OnRowDeleting="gvPurchasePart_RowDeleting" 
            OnRowDataBound="gvPurchasePart_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvPurchasePart" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvPurchasePart" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                 <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfPurchasePart" runat="server" Value='<%# Eval("Fk_MsPurchasePart") %>'  />
                                        <asp:Label ID="lblPurchasePartName" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPurchasePart" Width="250px"></ItemStyle>
                                </asp:TemplateField>
           

                                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuantityPurchasePart" runat="server" Text='<%# Bind("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM Quantity" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomValuePurchasePart" runat="server" Value='<%# Eval("Fk_UomValue") %>'  />
                                        <asp:Label ID="lblUomValuePurchasePart" runat="server" Text='<%# Bind("UomValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPurchasePart" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>

     <fieldset>
                    <legend>Process Cost</legend>
                    <br />
                    <table width="100%">

                           
                      <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Process Cost<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfProcessCost" runat="server" />
                            <asp:TextBox ID="txtProcessCost" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseProcessCost" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                        
                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Cycle Time <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px"><asp:TextBox ID="txtCycleTimeProcess" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" 
                                runat="server" FilterType="Numbers" TargetControlID="txtCycleTimeProcess" />
                &nbsp;Second</td>   
                </tr>             

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddProcessCost" runat="server" Text="Add Process Cost" CssClass="Btn" />
                    </td>
                </tr>
</table>
         <br />
       <asp:GridView ID="gvProcessCost" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowDeleting="gvProcessCost_RowDeleting" 
            OnRowDataBound="gvProcessCost_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvProcessCost" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvProcessCost" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
               <asp:TemplateField HeaderText="Process Cost" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="400px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfProcessCost" runat="server" Value='<%# Eval("Fk_MsProcessCost") %>'  />
                                        <asp:Label ID="lblProcessCost" runat="server" Text='<%# Bind("ProcessCostName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="400px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cycle Time (Second)" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="400px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCycleTimeProcess" runat="server" Text='<%# Bind("CycleTime") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="400px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>
    
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

