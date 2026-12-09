<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="BOM_Delete.aspx.vb" Inherits="IBS.BOM_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>NPD - Bill of Material - Delete</h2>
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
                <td width="150px"><b>BOM Name</b></td>
                <td><asp:Label ID="lblBOMName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>    

               <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>FG Category</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfFGCategory" runat="server" />
                           <asp:Label ID="lblFGCategory" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>

            </table>
    </fieldset>
    <br />


 
    <br />

   
     <fieldset>
        <legend>Material</legend>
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
            </Columns>
        </asp:GridView>
    </fieldset>
    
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
                               

            </Columns>
        </asp:GridView>
    </fieldset>

    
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
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvProcessCost" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                 <asp:TemplateField HeaderText="Process Cost Name" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfProcessCost" runat="server" Value='<%# Eval("Fk_MsProcessCost") %>'  />
                                        <asp:Label ID="lblProcessCost" runat="server" Text='<%# Bind("ProcessCostName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 

                                <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValueProcessCost" runat="server" Text='<%# Bind("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="250px"></ItemStyle>
                                </asp:TemplateField>

              <%--  <asp:TemplateField HeaderText="UOM Value" ItemStyle-CssClass="gvProcessCost" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomValueProcessCost" runat="server" Value='<%# Eval("Fk_UomValue") %>'  />
                                        <asp:Label ID="lblUomValueProcessCost" runat="server" Text='<%# Bind("UomValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvProcessCost" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                               

            </Columns>
        </asp:GridView>
    </fieldset>

    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
