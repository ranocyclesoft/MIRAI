<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TemplateQuotation_Delete.aspx.vb" Inherits="IBS.TemplateQuotation_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Template Quotation - Delete</h2>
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
                <td><asp:TextBox ID="txtTemplateQuotationCode" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="width: 174px"><b>Template Quotation Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTemplateQuotationName" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>
           

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 174px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" enabled ="false"></asp:TextBox></td>
            </tr>

            </table>
    </fieldset>
    <br />


            <fieldset>
                    <legend>Material Cost</legend>
                    <br />
                  
      
       <asp:GridView ID="gvMaterial" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
          >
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
                                        
                                        <asp:Label ID="lblAmount" runat="server" Text='<%# Bind("Amount") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      

            </Columns>
        </asp:GridView>
    </fieldset>

       <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalAmount" runat="server" >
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
                  
      
        <asp:GridView ID="gvPurchasePart" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
           >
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
                                        <asp:HiddenField ID="hfCurrency" runat="server" Value='<%# Eval("Fk_MsCurrency") %>'  />
                                        <asp:Label ID="lblCurrencyName" runat="server" Text='<%# Bind("CurrencyName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPurchasePart" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Cost / Piece" ItemStyle-CssClass="gvPurchasePart" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCostPiece" runat="server" Text='<%# Bind("CostPiece") %>'></asp:Label>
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
            </Columns>
        </asp:GridView>
    </fieldset>

    
      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalPartValue" runat="server" >
                <td style="width: 110px" class="style2"><b>Total Part Value :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalPartValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />

                <fieldset>
                    <legend>Process Cost</legend>
                    <br />
                  
     
        <asp:GridView ID="gvProcessCost" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
             >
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
                                        <asp:HiddenField ID="hfUomValuePurchasePart" runat="server" Value='<%# Eval("Fk_UomCTSec") %>'  />
                                        <asp:Label ID="lblUomValuePurchasePart" runat="server" Text='<%# Bind("UomCTSec") %>'></asp:Label>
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
            </Columns>
        </asp:GridView>
    </fieldset>

      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalProcessValue" runat="server" >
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
        <asp:GridView ID="gvTooling" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
           >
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
                                        <asp:Label ID="lblCostPiece" runat="server" Text='<%# Bind("CostPiece") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                               

            </Columns>
        </asp:GridView>
    </fieldset>

     <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalCostPiece" runat="server" >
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
                  
         <br />
        <asp:GridView ID="gvOther" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            >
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
                                        <asp:Label ID="lblCost" runat="server" Text='<%# Bind("Cost") %>'></asp:Label>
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

            </Columns>
        </asp:GridView>
    </fieldset>

      <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalOtherValue" runat="server" >
                <td style="width: 110px" class="style2"><b>Total Other Value :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalOtherValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        
    <br />
              
             
    
    
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
