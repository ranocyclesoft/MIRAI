<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="TemplateQuotation_Add.aspx.vb" Inherits="IBS.TemplateQuotation_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

       function OpenPopupPurchasePart(ctrl1, ctrl2, ctrl3) {
           window.open("PopUp/PopPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
           return false;
       }

        function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }
       
        function OpenPopupTooling(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopTooling.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getToolingValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupCurrency(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupProcessCost(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopProcessCost.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getProcessCostValue(ctrl1, ctrl2, val1, val2) {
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


        function OpenPopupWarehouseStockQuotation(ctrl1, ctrl2) {
            window.open("PopUp/PopWarehouseStockQuotation.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getWarehouseStockQuotationValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    </script>

    <h2>Parameter - Template Quotation - New</h2>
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
            <tr style="vertical-align:middle;">
                <td style="width: 174px"><b>Template Quotation Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTemplateQuotationCode" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="width: 174px"><b>Template Quotation Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTemplateQuotationName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
           

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 174px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

            </table>
    </fieldset>
    <br />


            <fieldset>
                    <legend>Material Cost</legend>
                    <br />
                    <table width="100%">
                               
                      <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b> Material<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMaterial" runat="server" />
                            <asp:TextBox ID="txtMaterial" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseMaterial" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
       
                 
                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Currency<font color="#FF0000" size="2">*</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCurrencyMaterial" runat="server" />
                            <asp:TextBox ID="txtCurrencyMaterial" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCurrencyMaterial" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                          <tr style="vertical-align:middle;">
                <td width="150px"><b>Consumption<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtConsumption" Width="200px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" TargetControlID="txtConsumption" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                &nbsp;Gram</td>
            </tr>

                         <tr style="vertical-align:middle;">
                <td width="150px"><b>Cost<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCostMaterial" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server" TargetControlID="txtCostMaterial" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>


                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Amount</b></td>
                <td><asp:TextBox ID="txtAmount" Width="400px"  runat="server" CssClass="Txt" autopostback="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server" TargetControlID="txtAmount" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddMaterial" runat="server" Text="Add Material Cost" CssClass="Btn" />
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
                                                                
                
                                  <asp:TemplateField HeaderText="Material" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfMaterial" runat="server" Value='<%# Eval("Fk_MsMaterial") %>'  />
                                        <asp:Label ID="lblMaterial" runat="server" Text='<%# Bind("MaterialName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMaterial" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Currency" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfCurrencyMaterial" runat="server" Value='<%# Eval("Fk_MsCurrency") %>'  />
                                        <asp:Label ID="lblCurrencyNameMaterial" runat="server" Text='<%# Bind("CurrencyName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMaterial" Width="250px"></ItemStyle>
                                </asp:TemplateField>

            
                 <asp:TemplateField HeaderText="Consumption" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        
                                        <asp:Label ID="lblConsumption" runat="server" Text='<%# Bind("Consumption") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Cost" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        
                                        <asp:Label ID="lblCostMaterial" runat="server" Text='<%# Bind("Cost") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Amount" ItemStyle-CssClass="gvMaterial" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        
                                        <asp:Label ID="lblAmount" runat="server" Text='<%# Bind("Amount") %>' CssClass="gridTxt"></asp:Label>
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

    <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalAmount" runat="server" visible="false">
                <td style="width: 110px" class="style2"><b>Total Amount :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalAmount" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />

                <fieldset>
                    <legend>Purchase Part</legend>
                    <br />
                    <table width="100%">
                               
                      <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Purchase Part Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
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
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPurchasePartName" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Quantity<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtQuantity" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtQuantity" />
                    </td>
                
            </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Currency<font color="#FF0000" size="2">*</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCurrencyPP" runat="server" />
                            <asp:TextBox ID="txtCurrencyPP" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCurrencyPP" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Cost / Piece<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCostPiecePurchasePart" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtCostPiecePurchasePart" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Part Value</b></td>
                <td><asp:TextBox ID="txtPartValue" Width="400px"  runat="server" CssClass="Txt" autopostback="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtPartValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddPurchasePart" runat="server" Text="Add Purchase Part Cost" CssClass="Btn" />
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
                                        <asp:Label ID="lblNoPurchasePart" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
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

                               <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfCurrencyPP" runat="server" Value='<%# Eval("Fk_MsCurrency") %>'  />
                                        <asp:Label ID="lblCurrencyNamePP" runat="server" Text='<%# Bind("CurrencyName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPurchasePart" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cost / Piece" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostPiecePP" runat="server" Text='<%# Bind("CostPiece") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Part Value" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPartValue" runat="server" Text='<%# Bind("PartValue") %>'></asp:Label>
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

      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalPartValue" runat="server" visible="false">
                <td style="width: 110px" class="style2"><b>Total Part Value :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalPartValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />

                <fieldset>
                    <legend>Manufacturing Process Cost</legend>
                    <br />
                    <table width="100%">
                             
                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Processes<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtProcesses" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                          
                      <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Process Cost<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfProcessCost" runat="server" />
                            <asp:TextBox ID="txtProcessCost" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseProcessCost" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

              <tr style="vertical-align:middle;">
                <td width="150px"><b>CT Sec<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCTSec" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtCTSec" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>UOM CT Sec<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomCTSec" runat="server" />
                            <asp:TextBox ID="txtUomCTSec" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomCTSec" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>


                        <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Cavity<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtCavity" Width="200px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" 
                                runat="server" FilterType="Numbers" TargetControlID="txtCavity" />
                    &nbsp;Cavity</td>
                
            </tr>

                

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Prepare Hour<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtPrepareHour" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtPrepareHour" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Processes Value<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtProcessesValue" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtProcessesValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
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
            OnRowEditing="gvProcessCost_RowEditing" OnRowDeleting="gvProcessCost_RowDeleting" 
            OnRowDataBound="gvProcessCost_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvProcessCost" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoProcessCost" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvProcessCost" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                   <asp:TemplateField HeaderText="Processes" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProcesses" runat="server" Text='<%# Bind("Processes") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Process Cost Name" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfProcessCost" runat="server" Value='<%# Eval("Fk_MsProcess") %>'  />
                                        <asp:Label ID="lblProcessCost" runat="server" Text='<%# Bind("ProcessCostName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="CT Sec" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCTSec" runat="server" Text='<%# Bind("CTSec") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Uom CT Sec" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomCTSec" runat="server" Value='<%# Eval("Fk_UomCTSec") %>'  />
                                        <asp:Label ID="lblUomCTSec" runat="server" Text='<%# Bind("UomCTSec") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cavity" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCavity" runat="server" Text='<%# Bind("Cavity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Prepare Hour" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrepareHour" runat="server" Text='<%# Bind("PrepareHour") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Processes Value" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblProcessesValue" runat="server" Text='<%# Bind("ProcessesValue") %>'></asp:Label>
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

      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalProcessValue" runat="server" visible="false">
                <td style="width: 151px" class="style2"><b>Total Processses Value :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalProcessValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />

      <fieldset>
                    <legend>Tooling</legend>
                    <br />
                    <table width="100%">
                             
                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>Tooling Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingCode" runat="server" />
                            <asp:TextBox ID="txtToolingCode" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseToolingCode" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>Tooling Name</b></td>
                    <td><asp:TextBox ID="txtToolingName" Width="400px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td width="150px"><b>Tooling Value<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtToolingValue" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" TargetControlID="txtToolingValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>


                         <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Month<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtMonth" Width="200px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" 
                                runat="server" FilterType="Numbers" TargetControlID="txtMonth" />
                    &nbsp;Month</td>
                
            </tr>



                             

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Depreciation<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDepreciation" Width="400px"  runat="server" CssClass="Txt" autopostback="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" TargetControlID="txtDepreciation" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Cost Piece</b></td>
                <td><asp:TextBox ID="txtCostPieceTooling" Width="400px"  runat="server" CssClass="Txt" autopostback="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" TargetControlID="txtCostPieceTooling" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddTooling" runat="server" Text="Add Tooling Cost" CssClass="Btn" />
                    </td>
                </tr>
</table>
         <br />
        <asp:GridView ID="gvTooling" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvTooling_RowEditing" OnRowDeleting="gvTooling_RowDeleting" 
            OnRowDataBound="gvTooling_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvTooling" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoTooling" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvTooling" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                 

                   <asp:TemplateField HeaderText="Tooling Code" ItemStyle-CssClass="gvTooling" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfToolingCode" runat="server" Value='<%# Eval("Fk_MsTooling") %>'  />
                                        <asp:Label ID="lblToolingCode" runat="server" Text='<%# Bind("ToolingCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvTooling" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Tooling Name" ItemStyle-CssClass="gvTooling" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblToolingName" runat="server" Text='<%# Bind("ToolingName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvTooling" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Tooling Value" ItemStyle-CssClass="gvTooling" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblToolingValue" runat="server" Text='<%# Bind("ToolingValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

           
                                <asp:TemplateField HeaderText="Month" ItemStyle-CssClass="gvTooling" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMonth" runat="server" Text='<%# Bind("Month") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Depreciation" ItemStyle-CssClass="gvTooling" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDepreciation" runat="server" Text='<%# Bind("Depreciation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Cost Piece" ItemStyle-CssClass="gvTooling" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostPieceTooling" runat="server" Text='<%# Bind("CostPiece") %>'></asp:Label>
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

      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalCostPiece" runat="server" visible="false">
                <td style="width: 110px" class="style2"><b>Total Cost Piece :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalCostPiece" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />

    <fieldset>
                    <legend>Other</legend>
                    <br />
                    <table width="100%">
                             
                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Others<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtOthers" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                          
                    

              <tr style="vertical-align:middle;">
                <td width="150px"><b>Cost<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCostOther" Width="400px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtCostOther" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Piece<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtPiece" Width="200px"  runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" 
                                runat="server" FilterType="Numbers" TargetControlID="txtPiece" />
                    &nbsp;Piece</td>
                
            </tr>

                

                           <tr style="vertical-align:middle;">
                <td width="150px"><b>Other Value</b></td>
                <td><asp:TextBox ID="txtOtherValue" Width="400px"  runat="server" CssClass="Txt" autopostback="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" TargetControlID="txtOtherValue" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

             

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddOther" runat="server" Text="Add Other Cost" CssClass="Btn" />
                    </td>
                </tr>
</table>
         <br />
        <asp:GridView ID="gvOther" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvOther_RowEditing" OnRowDeleting="gvOther_RowDeleting" 
            OnRowDataBound="gvOther_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvOther" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoOther" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvOther" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                   <asp:TemplateField HeaderText="Others" ItemStyle-CssClass="gvOther" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOthers" runat="server" Text='<%# Bind("Others") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvOther" Width="250px"></ItemStyle>
                                </asp:TemplateField>

              

                                <asp:TemplateField HeaderText="Cost" ItemStyle-CssClass="gvOther" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostOther" runat="server" Text='<%# Bind("Cost") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

           
                                <asp:TemplateField HeaderText="Pieces" ItemStyle-CssClass="gvOther" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPieces" runat="server" Text='<%# Bind("Pieces") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Other Value" ItemStyle-CssClass="gvOther" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOtherValue" runat="server" Text='<%# Bind("OtherValue") %>'></asp:Label>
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

      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalOtherValue" runat="server" visible="false">
                <td style="width: 110px" class="style2"><b>Total Other Value :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalOtherValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />
              

            
        
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
