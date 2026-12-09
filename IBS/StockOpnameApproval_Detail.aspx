<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="StockOpnameApproval_Detail.aspx.vb" Inherits="IBS.StockOpnameApproval_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Warehouse - Stock Opname - Approval Detail</h2>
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
                <td style="width: 155px"><b>Stock Opname Code</b></td>
                <td>
                            <asp:Label ID="lblStockOpnameCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>


   <tr style="height:30px;vertical-align:middle;">
                <td><b>Warehouse</b></td>
                <td>
                   
                            <asp:HiddenField ID="HfWarehouse" runat="server" />
                            <asp:TextBox ID="txtWH" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnWH" runat="server" Text="..." CssClass="Btn" />
                      
                </td>
            </tr>
 
            </table>
    </fieldset>

     <br />

       <fieldset>
        <legend>List Of Item</legend>
        <br />
       
                <asp:GridView ID="gvItem" runat="server" Width="100%"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>
                       
                         <asp:TemplateField HeaderText="Stock Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblStockCode" runat="server" Text='<%# Bind("WarehouseStockCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfStockEdit" Value='<%# Eval("Pk_WarehouseStock") %>' runat="server" />
                                <asp:Label ID="txtStockCodeEdit" Width="80%" runat="server" Text='<%# Eval("WarehouseStockCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Stock Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblStockName" runat="server" Text='<%# Bind("WarehouseStockName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtStockNameEdit" Width="80%" runat="server" Text='<%# Eval("WarehouseStockName") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        

                        <asp:TemplateField HeaderText="Stock" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblStock" runat="server" Text='<%# Bind("Stock") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtStockEdit" Width="95%" runat="server" Text='<%# Eval("Stock") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Actual Stock" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblActualStock" runat="server" Text='<%# Bind("ActualStock") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                  <asp:TextBox ID="txtActualStockEdit" Width="95%" runat="server" Text='<%# Eval("ActualStock") %>'></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtActualStockEdit" FilterType="Numbers" />
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Difference" ItemStyle-CssClass="GvItem" ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblDifference" runat="server" Text='<%# Bind("Difference") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtDifferenceEdit" Width="95%" runat="server" Text='<%# Eval("Difference") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>
                    
                    </Columns>
                </asp:GridView>
                
           
    </fieldset>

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
                <td><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                <td width="200px"><b>Last Approval Remarks</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>

            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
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
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Approval Remarks</b></td>
                <td><asp:TextBox ID="txtApprovalRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" 
        TabIndex="1" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" 
        TabIndex="2" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" 
        TabIndex="3" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" 
        TabIndex="4" />
</asp:Content>

