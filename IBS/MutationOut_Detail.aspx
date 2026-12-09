<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MutationOut_Detail.aspx.vb" Inherits="IBS.MutationOut_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<%--DM--%>
<script type="text/javascript">
    
    </script>
   <h2>Warehouse - Mutation Out - Detail</h2>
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
                <td style="width: 200px"><b>Mutation Code</b></td>
                <td>
                            <asp:Label ID="lblMutationInOutCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

         <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 200px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

                    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px"><b>Plant </b></td>
             <td style="height: 30px"><asp:HiddenField ID="hfPlantName" runat="server" /><asp:Label ID="txtPlantName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td> 
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 200px">
                            <b>Source Warehouse </b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfSourceWarehouse" runat="server" />
                            <asp:TextBox ID="txtSourceWarehouse" runat="server" CssClass="Txt" Width="400px" enabled ="false"></asp:TextBox>
                        </td></tr>           
 

             <tr style="height:30px;vertical-align:middle ">
        <td style="width: 200px">
                                <b>Destination Warehouse</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfDestinationWarehouse" runat="server" />
                                <asp:TextBox ID="txtDestinationWarehouse" Width="400px" runat="server" CssClass="Txt"  enabled ="false" ></asp:TextBox>
                            </td>
        </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px"><b>Rack</b></td>
                <td>                 
                            <asp:HiddenField ID="hfRack" runat="server" />
                            <asp:TextBox ID="txtRack" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>             
                </td>
            </tr>

                 <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px" textmode="MultiLine" runat="server" CssClass="Txt" enabled ="false" Height="72px"></asp:TextBox></td>
            </tr>

            </table>
    </fieldset>
    <br />

           
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">

                       

                        </table>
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
                                                                
                       <asp:TemplateField HeaderText="Stock Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                          <asp:HiddenField ID="hfWarehouseStock" runat="server" Value='<%# Eval("Fk_TrWarehouseStock") %>'  />
                                        <asp:Label ID="lblWarehouseStockCode" runat="server" Text='<%# Bind("WarehouseStockCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Stock Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWarehouseStockName" runat="server" Text='<%# Bind("WarehouseStockName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomQuantity" runat="server" Value='<%# Eval("Fk_UomQuantity") %>'  />
                                     <%--   <asp:Label ID="lblUomQuantity" runat="server" Text='<%# Bind("UomQuantity") %>'></asp:Label>--%>
                                           <asp:Label ID="Label1" runat="server" Text='<%# Bind("UomName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValue" runat="server" Text='<%# Bind("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Density" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDensity" runat="server" Text='<%# Bind("Density") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>


                      <asp:TemplateField HeaderText="Total Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalValue" runat="server" Text='<%# Bind("TotalValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Remarks" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="350px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRemarks" runat="server" Text='<%# Bind("Remarks") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="350px"></ItemStyle>
                                </asp:TemplateField>
                               
            </Columns>
        </asp:GridView>
    </fieldset>

    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Created By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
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
                <td><b>Last Approval Status</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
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

      <fieldset>
        <legend>Send / Receive</legend>
        <br />
        <table width="100%">
             <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Send Date</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblSendDate" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Send Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblSendRemarks" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Receive Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblReceiveDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
                 <tr style="height:30px;vertical-align:middle;">
                <td><b>Receive Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblReceiveRemarks" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>  
        </table>
    </fieldset>

    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

