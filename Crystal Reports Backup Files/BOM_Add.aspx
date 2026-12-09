<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="BOM_Add.aspx.vb" Inherits="IBS.BOM_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">


        function OpenPopupItem(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupPurchasePartMaterial(ctrl1, ctrl2) {
            window.open("PopUp/PopPurchasePartMaterial.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchasePartMaterialValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupPurchasePart(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupProcessCostNamePrice(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopProcessCostNamePrice.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getProcessCostNamePriceValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }

        function OpenPopupItemCategoryBOM(ctrl1, ctrl2) {
            window.open("PopUp/PopItemCategoryBOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemCategoryBOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }
    </script>

    <h2>NPD - Bill of Material - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
              <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>BOM Code</b></td>
                <td> <asp:Label ID="lblBOMCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
           
             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>BOM Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtBOMName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>


              <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>FG Category<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfFGCategory" runat="server" />
                            <asp:TextBox ID="txtFGCategory" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseFGCategory" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

            </table>
    </fieldset>
    <br />

                                                                  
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
                </td>
            </tr>
                               
                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Density<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomValueMaterial" runat="server" />
                            <asp:TextBox ID="txtUomValueMaterial" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomValueMaterial" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                        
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

                                <asp:TemplateField HeaderText="Density" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDensityMaterial" runat="server" Text='<%# Bind("Density") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM Density" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomDensityMaterial" runat="server" Value='<%# Eval("Fk_UomDensity") %>'  />
                                        <asp:Label ID="lblUomDensityMaterial" runat="server" Text='<%# Bind("UomDensity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMaterial" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                     <asp:TemplateField HeaderText="Cycle Time" ItemStyle-CssClass="gvMaterial" 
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
                <td style="width: 197px"><b>Purchase Part Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPurchasePart" runat="server" />
                            <asp:TextBox ID="txtPurchasePartCode" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePP" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Purchase Part Name</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPurchasePartName" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                        
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Value<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtValuePurchasePart" MaxLength="50" Width="100px" runat="server" CssClass="Txt" ></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtValuePurchasePart" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>
                               
                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Value<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomValuePurchasePart" runat="server" />
                            <asp:TextBox ID="txtUomValuePurchasePart" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomValuePurchasePart" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                        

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
                                                                
                
                                 <asp:TemplateField HeaderText="Purchase Part Code" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfPurchasePart" runat="server" Value='<%# Eval("Fk_MsPurchasePart") %>'  />
                                        <asp:Label ID="lblPurchasePartCode" runat="server" Text='<%# Bind("PurchasePartCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPurchasePart" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        
                                        <asp:Label ID="lblPurchasePartName" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPurchasePart" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValuePurchasePart" runat="server" Text='<%# Bind("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM Value" ItemStyle-CssClass="gvPurchasePart" 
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
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfProcessCost" runat="server" />
                            <asp:TextBox ID="txtProcessCost" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseProcessCost" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                        
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Value</b></td>
                <td style="width: 669px"><asp:TextBox ID="txtValueProcessCost" MaxLength="50" Width="100px" runat="server" enabled="false" CssClass="Txt" ></asp:TextBox>
                </td>
            </tr>
                               
                    <%--    <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Value<font color="#FF0000" size="2"> * </font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomValueProcessCost" runat="server" />
                            <asp:TextBox ID="txtUomValueProcessCost" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomValueProcessCost" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

                        

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddBOMProcessCost" runat="server" Text="Add Process Cost" CssClass="Btn" />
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
                                                                
                 <asp:TemplateField HeaderText="Process Cost Name" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="400px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfProcessCost" runat="server" Value='<%# Eval("Fk_MsProcessCost") %>'  />
                                        <asp:Label ID="lblProcessCost" runat="server" Text='<%# Bind("ProcessCostName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="400px"></ItemStyle>
                                </asp:TemplateField>

                 

                                <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="400px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValueProcessCost" runat="server" Text='<%# Bind("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="400px"></ItemStyle>
                                </asp:TemplateField>

         <%--       <asp:TemplateField HeaderText="UOM Value" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomValueProcessCost" runat="server" Value='<%# Eval("Fk_UomValue") %>'  />
                                        <asp:Label ID="lblUomValueProcessCost" runat="server" Text='<%# Bind("UomValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>


                             <%--   <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>--%>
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

            
        
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
