<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetWriteOff_Detail.aspx.vb" Inherits="IBS.AssetWriteOff_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Finance & Accounting - Asset Write Off - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
     <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PnlWriteOff" runat="server" Width="100%">
                <fieldset>
                    <legend>Write Off</legend>
                    <br />
                    <table width="100%">
                      <tr style="height:30px;vertical-align:middle;">

                <td style="width: 185px"><b>Write Off Code</b></td>
                <td>
                            <asp:Label ID="lblWriteOffCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

              <tr style="vertical-align:middle;">

                <td style="width: 185px; height: 30px;">
                            <b>Write Off Date</b>
                        </td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

           <tr style="vertical-align:middle;">

                <td style="width: 185px; height: 30px;">
                            <b>Write Off Type</b>
                        </td>
                <td style="height: 30px"><asp:Label ID="lblWriteOffType" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>
                       
                            </table>
                            <br />
                           </fieldset></asp:Panel>
            

            <asp:Panel ID="PnlDisposal" runat="server">
                <fieldset>
                    <legend>Asset Disposal</legend>
                    <br />
                    <table width="100%">
                      
                        
                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" class="style1"><b>Employee Code</b></td>
                <td>
                            <asp:HiddenField ID="hfEmployeeDisposal" runat="server" />
                         <asp:Label ID="lblEmployeeDisposal" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" class="style1"><b>Employee Name</b></td>
                    <td> <asp:Label ID="lblEmployeeNameDisposal" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
                            

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:TextBox ID="txtDescriptionDisposal" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>
                            
                             
                        </table>                        
                           </fieldset>
                <br />

                <fieldset>
                    <legend>Asset Disposal Detail</legend>
                    <br />
             
         <asp:GridView ID="gvDisposal" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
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

                <asp:TemplateField HeaderText="Fixed Asset Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFADisposalOut" runat="server" Value='<%# Eval("Fk_TrAssetRegistration") %>'  />
                                        <asp:Label ID="lblFADisposalOut" runat="server" Text='<%# Bind("AssetDisposalCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalName" runat="server" Text='<%# Bind("AssetDisposalName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFADisposalPlant" runat="server" Text='<%# Bind("AssetDisposalPlant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                    
                   <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalPrice" runat="server" Text='<%# Bind("AssetDisposalPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Residue Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFADisposalResidueValue" runat="server" Text='<%# Bind("AssetDisposalResidueValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                    <asp:TemplateField HeaderText="Book Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFADisposalBookValue" runat="server" Text='<%# Bind("AssetDispsoalBookValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </fieldset>

            </asp:Panel>

          

             <asp:Panel ID="pnlTrade" runat="server" visible ="false">
                <fieldset>
                    <legend>Asset Trade</legend>
                    <br />
                    <table width="100%">
                  
                             
            
           
                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" class="style1"><b>Employee Code</b></td>
                <td>
                            <asp:HiddenField ID="hfEmployeeTrade" runat="server" />
                         <asp:Label ID="lblEmployeeTrade" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" class="style1"><b>Employee Name</b></td>
                    <td> <asp:Label ID="lblEmployeeNameTrade" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
                 
                                    <tr style="height:30px;vertical-align:middle ">
        <td style="width: 200px">
                                <b>COA Code</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfCOATrade" runat="server" />
                                <asp:Label ID="lblCOATrade" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                            </td>
        </tr>     

                        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 200px">
                                <b>COA Name</b>
                            </td>
                            <td>
                                <asp:Label ID="lblCOANameTrade" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                            </td>
        </tr>     

                               <tr style="height:30px;vertical-align:middle ">
        <td style="width: 200px">
                                <b>Supplier Name</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfSupplierName" runat="server" />
                                <asp:Label ID="lblSupplierName" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                            </td>
        </tr>     

                                      
                   <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescriptionTrade" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>

                        </table>
                          
                           </fieldset>

                  <fieldset>
                    <legend>Asset Trade Out</legend>
                    <br />
             
         <asp:GridView ID="gvTradeOut" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
              <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvTradeOut" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvTradeOut" Width="30px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Fixed Asset Code" ItemStyle-CssClass="gvTradeOut" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFATradeOut" runat="server" Value='<%# Eval("Fk_TrAssetRegistration") %>'  />
                                        <asp:Label ID="lblFATradeOut" runat="server" Text='<%# Bind("AssetTradeOutCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeOutName" runat="server" Text='<%# Bind("AssetTradeOutName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                               <asp:TemplateField HeaderText="Date" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeOutDate" runat="server" Text='<%# Bind("AssetTradeOutDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblTradeOutPlant" runat="server" Text='<%# Bind("TradeOutPlant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Category" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeOutCategory" runat="server" Text='<%# Bind("AssetTradeOutCategory") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeOutPrice" runat="server" Text='<%# Bind("AssetTradeOutPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Durability" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeOutDurability" runat="server" Text='<%# Bind("AssetTradeOutDurability") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Residue Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFATradeOutResidueValue" runat="server" Text='<%# Bind("AssetTradeOutResidueValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                    <asp:TemplateField HeaderText="Book Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFATradeOutBookValue" runat="server" Text='<%# Bind("AssetTradeOutBookValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                             
            </Columns>
        </asp:GridView>
    </fieldset>

                    <table width="70%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td style="width: 220px" class="style2"><b>Total Asset Trade Out Value</b></td>
                <td class="style1" style="width: 15px">&nbsp; :</td>
                <td><asp:Label ID="lblTotalTradeOutValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>

                         <tr style="vertical-align:middle; font-family:Arial">
                <td style="width: 220px; height: 30px;" class="style2"><b>Total Asset Trade Out Residue Value </b></td>
                <td class="style1" style="width: 15px;">&nbsp; :</td>
                <td style="height: 30px"><asp:Label ID="lblTotalTradeOutResidueValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            

                         <tr style="height:30px;vertical-align:middle; font-family:Arial" >
                <td style="width: 220px" class="style2"><b>Total Asset Trade Out Book Value </b></td>
                <td class="style1" style="width: 15px">&nbsp; :</td>
                <td><asp:Label ID="lblTotalTradeOutBookValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        

                 <br />

                 <fieldset>
                    <legend>Asset Trade In</legend>
                    <br />
            
        <asp:GridView ID="gvTradeIn" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvTradeIn" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvTradeIn" Width="30px"></ItemStyle>
                                </asp:TemplateField>

          

                                <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeInName" runat="server" Text='<%# Bind("AssetTradeInName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                               <asp:TemplateField HeaderText="Date" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeInDate" runat="server" Text='<%# Bind("AssetTradeInDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfTradeInPlant" runat="server" Value='<%# Eval("Fk_MsPlant") %>'  />
                                        <asp:Label ID="lblTradeInPlant" runat="server" Text='<%# Bind("TradeInPlant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Category" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeInCategory" runat="server" Text='<%# Bind("AssetTradeInCategory") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeInPrice" runat="server" Text='<%# Bind("AssetTradeInPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Durability" ItemStyle-CssClass="gvTradeIn" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTradeInDurability" runat="server" Text='<%# Bind("AssetTradeInDurability") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                             
            </Columns>
        </asp:GridView>
    </fieldset>

                        <table width="70%">
   <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td style="width: 220px" class="style2"><b>Total Asset Trade In Value</b></td>
                <td class="style1" style="width: 15px">&nbsp; :</td>
                <td><asp:Label ID="lblTotalTradeInValue" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>     

             </asp:Panel>

             <asp:Panel ID="pnlSales" runat="server" visible ="false">
                <fieldset>
                    <legend>Asset Sales</legend>
                    <br />
                    <table width="100%">

    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" class="style1"><b>Employee Code</b></td>
                <td>
                            <asp:HiddenField ID="hfEmployeeSales" runat="server" />
                         <asp:Label ID="lblEmployeeSales" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" class="style1"><b>Employee Name</b></td>
                    <td> <asp:Label ID="lblEmployeeNameSales" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
             
                              <tr style="height:30px;vertical-align:middle ">
        <td style="width: 200px">
                                <b>COA Code</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfCOASales" runat="server" />
                                <asp:Label ID="lblCOASales" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                            </td>
        </tr>     

                        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 200px">
                                <b>COA Name</b>
                            </td>
                            <td>
                                <asp:Label ID="lblCOANameSales" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                            </td>
        </tr>     

 <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 200px">
                            <b>Customer Code </b>
                        </td>
                        <td>
                                <asp:HiddenField ID="hfCustomerCode" runat="server" />
                         <asp:Label ID="lblCustomerCode" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                        </td></tr>

            <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 200px">
                            <b>Customer Name</b>
                        </td>
                        <td>
                             <asp:Label ID="lblCustomerName" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                        </td>
                    </tr>

               <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 200px">
                            <b>Customer Contact Name </b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfCustomerContact" runat="server" />
                            <asp:Label ID="lblCustomerContact" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                        </td></tr>

            <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 200px">
                            <b>Mobile</b>
                        </td>
                        <td>
                              <asp:Label ID="lblMobile" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                        </td>
                    </tr>

                   <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescriptionSales" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>

                        </table>
                          
                           </fieldset>
                  
                 <br />
                  <fieldset>
                    <legend>Asset Sales Detail</legend>
                    <br />

                  <asp:GridView ID="gvSales" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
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

            <asp:TemplateField HeaderText="Fixed Asset Code" ItemStyle-CssClass="gvTradeOut" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFASales" runat="server" Value='<%# Eval("Fk_TrAssetRegistration") %>'  />
                                        <asp:Label ID="lblFASalesCode" runat="server" Text='<%# Bind("AssetSalesCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFASalesName" runat="server" Text='<%# Bind("AssetSalesName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFASalesPlant" runat="server" Text='<%# Bind("AssetSalesPlant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFASalesPrice" runat="server" Text='<%# Bind("AssetSalesPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Residue Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFASalesResidueValue" runat="server" Text='<%# Bind("AssetSalesResidueValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                    <asp:TemplateField HeaderText="Book Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>                    
                                        <asp:Label ID="lblFASalesBookValue" runat="server" Text='<%# Bind("AssetSalesBookValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="SubTotal" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubTotal" runat="server" Text='<%# Bind("Subtotal_AssetSales") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="PPN" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPPN" runat="server" Text='<%# Bind("PPN_AssetSales") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Grand Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGrandTotal" runat="server" Text='<%# Bind("GrandTotal_AssetSales") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
      
            </Columns>
        </asp:GridView>
    </fieldset>

             </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Created By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
                <td width="200px"><b>Last Approval Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovalStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>           
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approved By</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Approval Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Finish Workflow</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblFinishWorflow" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />
    
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
     &nbsp;&nbsp;
     <asp:Button ID="btnPrintAssetSales" runat="server" visible ="false" Text="Print Asset Sales" CssClass="Btn" />
<%--     &nbsp;&nbsp;
     <asp:Button ID="btnPrintAssetSalesDN" runat="server" visible ="false" Text="Print DN Asset Sales" CssClass="Btn" />--%>

</asp:Content>
