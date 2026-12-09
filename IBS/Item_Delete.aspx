<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Item_Delete.aspx.vb" Inherits="IBS.Item_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Finished Goods - Delete</h2>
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
                           <td> <asp:Label ID="lblType" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                            </tr>

           <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>FG Code</b></td>
                <td>
                            <asp:Label ID="lblItemParentCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>FG Name</b></td>
                <td> <asp:Label ID="lblItemParentName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label> </td>
            </tr>

           <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUOMItemParent" runat="server" />
                              <asp:Label ID="lblUOMItemParent" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>       
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>FG Category</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfItemType" runat="server" />
                              <asp:Label ID="lblItemType" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>       
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;" id ="PartNumber" runat="server">
                <td width="150px"><b>Part Number</b></td>
                <td> <asp:Label ID="lblPartNumber" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

          
             
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Weight</b></td>
                <td> <asp:Label ID="lblWeight" Width="60px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    &nbsp;<asp:Label ID="LblUomWeight" runat="server"> </asp:Label> 
                    </td>       
            </tr>
            

         <tr style="height:30px;vertical-align:middle;" id="Size" runat ="server">
                <td width="150px"><b>Size</b></td>
                <td>L :<asp:TextBox ID="txtSizeLength" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtSizeWidth" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtSizeHeight" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;<asp:Label ID="LblUomSize" runat="server"> </asp:Label> 
                </td>
            </tr>
  
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Density</b></td>
                <td><asp:Label ID="lblDensity" Width="60px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    &nbsp;<asp:Label ID="LblUomDensity" runat="server"> </asp:Label> 
                </td>
                            
                </tr>
                        

       <tr style="height:30px;vertical-align:middle;"  id="Color" runat ="server">
                <td style="width: 150px;"><b>Color</b></td>
                <td>
                    <asp:HiddenField ID="hfColor" runat="server" />
                    <asp:Label ID="lblColor" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
            
           <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Volume</b></td>
                <td><asp:Label ID="lblVolume" Width="60px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    &nbsp;<asp:Label ID="LblUomVolume" runat="server"> </asp:Label>                  
                </td>
                </tr>

      <tr style="height:30px;vertical-align:middle;" id="Packaging" runat ="server">
                <td width="150px"><b>Packaging </b></td>
                <td > <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPackaging" runat="server" />
                             <asp:Label ID="lblPackaging" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
      
            <tr style="height: 30px; vertical-align: middle;" id="StatusProject" runat ="server">
                            <td width="150px">
                                <b>Status Project</b>
                            </td>
                            <td>
                                 <asp:Label ID="lblStatusProject" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                            </td>
                            </tr> 

             <tr style="height: 30px; vertical-align: middle;" id="FGChildPart" runat ="server">
                        <td>
                            <b>FG Child Part</b>
                       </td>
                            <td>
                                 <asp:Label ID="lblFGChildPart" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                            </td>
            </tr>
            </table>
    </fieldset>
    <br />


    <asp:Panel ID="pnlDetail" runat="server">
   <fieldset>
        <legend>Finished Goods Child</legend>
        <br />
        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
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
            </Columns>
        </asp:GridView>
    </fieldset>
            </asp:Panel>

        <br />

     <fieldset>
           <legend>Material</legend>
        <br />
            <asp:GridView ID="gvMaterial" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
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
            </Columns>
        </asp:GridView>
    </fieldset>

            <br />

     <fieldset>
                    <legend>Purchase Part</legend>
                    <br />
               
        <asp:GridView ID="gvPurchasePart" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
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

            </Columns>
        </asp:GridView>
    </fieldset>

          <br />

     <fieldset>
                    <legend>Process Cost</legend>
                    <br />
                 
       <asp:GridView ID="gvProcessCost" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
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

            </Columns>
        </asp:GridView>
    </fieldset>

    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
