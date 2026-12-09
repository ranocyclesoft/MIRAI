<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MutationIn_Receive.aspx.vb" Inherits="IBS.MutationIn_Receive" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Warehouse - Mutation In - Receive</h2>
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
                <td style="width: 155px"><b>Mutation Code</b></td>
                <td>
                            <asp:Label ID="lblMutationInOutCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

             
         <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Plant <font color="#FF0000" size="2"> *</font></b></td>
             <td style="height: 30px"><asp:HiddenField ID="hfPlantName" runat="server" /><asp:Label ID="txtPlantName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td> 
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 250px">
                            <b>Source Warehouse <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfSourceWarehouse" runat="server" />
                            <asp:TextBox ID="txtSourceWarehouse" runat="server" CssClass="Txt" Width="400px" enabled ="false"></asp:TextBox>
                        </td></tr>           
 

             <tr style="height:30px;vertical-align:middle ">
        <td style="width: 250px">
                                <b>Destination Warehouse<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfDestinationWarehouse" runat="server" />
                                <asp:TextBox ID="txtDestinationWarehouse" Width="400px" runat="server" CssClass="Txt"  enabled ="false" ></asp:TextBox>
                            </td>
        </tr>

                 <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px" textmode="MultiLine" Rows="5" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>

           <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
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
                                          <asp:HiddenField ID="hfItemCode" runat="server" Value='<%# Eval("Fk_TrWarehouseStock") %>'  />
                                        <asp:Label ID="lblItemCode" runat="server" Text='<%# Bind("WarehouseStockCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Stock Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblItemName" runat="server" Text='<%# Bind("WarehouseStockName") %>'></asp:Label>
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
                                        <asp:Label ID="lblUomQuantity" runat="server" Text='<%# Bind("UomName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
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

    <br />

    <fieldset>
        <br />
        <table width="100%">
              <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Status</b></td>
                <td><asp:Label ID="lblStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Send Date</b></td>
                <td><asp:Label ID="lblSendDate" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Send Remarks</b></td>
                <td colspan="4"><asp:Label ID="lblSendRemarks" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>        
             <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Receive Date</b></td>
                <td colspan="4"><asp:Label ID="txtReceiveDate" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Receive Remarks<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtReceiveRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnReceive" runat="server" Text="Receive" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;

    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>



