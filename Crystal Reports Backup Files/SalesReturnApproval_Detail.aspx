<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="SalesReturnApproval_Detail.aspx.vb" Inherits="IBS.SalesReturnApproval_Detail" MasterPageFile="~/MasterPage.Master"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script type="text/javascript">
        //ryan keren
    </script>

    <h2>Delivery - Sales Return - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
        <legend>Header Sales Return</legend>
        <br />

        <table width="100%" style="width: 930px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 115px" class="style1"><b>Sales Return Code</b></td>
                <td style="width: 388px"><asp:Label ID="txtSalesReturnCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" style="margin-left: 0" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 115px" class="style1"><b>Sales Return Date</b></td>
                <td style="width: 388px"><asp:Label ID="txtSalesReturnDate" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 115px" class="style1"><b>Return Code</b></td>
                <td style="width: 388px"><asp:Label ID="txtReturnCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>


            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 115px" class="style1"><b>Customer</b></td>
                <td style="width: 388px"><asp:Label ID="txtCustomer" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 115px" class="style1"><b>Description</b></td>
                <td style="width: 388px">
                    <asp:Label ID="txtDescription" Width="240px"  runat="server" CssClass="LblNoWidth"></asp:Label>
                </td>
            </tr>
        </table>
    </fieldset>

    <br />
    <fieldset>
        <legend>List Of Item Sales Return</legend>
        <br />
        <asp:GridView ID="gvDN" runat="server" 
            Width="100%" 
            ShowFooter="True" 
            AutoGenerateColumns="False" 
            HorizontalAlign="Center" 
            EmptyDataText="No Data Seleted" Height="100px" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>

                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDeliveryNoteHeader" runat="server" Value='<%# Eval("Fk_TrDeliveryNoteHeader") %>'  />
                        <asp:HiddenField ID="hfDeliveryNoteDetail" runat="server" Value='<%# Eval("Fk_TrDeliveryNoteDetail") %>'  />
                        <asp:Label ID="lblDeliveryNoteCode" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Purchase Order" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblDescriptionDN" runat="server" Text='<%# Bind("Description_DetailDN") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrder" runat="server" Value='<%# Eval("Fk_TrSalesOrderHeader") %>'  />
                        <asp:Label ID="lblSalesOrderCode" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Quotation Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesQuotation" runat="server" Value='<%# Eval("Fk_TrSalesQuotationHeader") %>'  />
                        <asp:Label ID="lblSalesQuotationCode" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfItem" runat="server" Value='<%# Eval("Fk_MsItem") %>'  />
                        <asp:Label ID="lblItemParentName" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblItemParentCode" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Part Number" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblPartNumber" runat="server" Text='<%# Bind("PartNumber") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity Return" ItemStyle-CssClass="gvItem" ItemStyle-Width="15px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtQuantityEdit" Width="95%" runat="server" Text='<%# Eval("Quantity") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="15px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Return Detail" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblDescription_DetailSRD" runat="server" Text='<%# Bind("Description_DetailSRD") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDescription_DetailSRDEdit" Width="95%" runat="server"  Text='<%# Eval("Description_DetailSRD") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfWarehouse" runat="server" Value='<%# Eval("Fk_MsWarehouse") %>'  />
                        <asp:Label ID="lblWarehouse" runat="server" Text='<%# Bind("WarehouseName") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfWarehouseEdit" runat="server" Value='<%# Eval("Fk_MsWarehouse") %>'/>
                        <asp:TextBox ID="txtWarehouseEdit" Width="100px"  runat="server" CssClass="Txt" Text='<%# Eval("WarehouseName") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowseWarehouseEdit" runat="server" Text="..." CssClass="Btn" Enabled="true"/>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <%--<asp:TemplateField HeaderText="Stock Condition" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:Label ID="lblStockCondition" runat="server" Text='<%# Bind("StockCondition") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfStockConditionEdit" Value='<%# Eval("StockCondition") %>' runat="server" />
                            <asp:DropDownList ID="ddlStockConditionEdit" runat="server" CssClass="ComboBox" AutoPostBack="false" Text='<%# Eval("StockCondition") %>' TabIndex="1" Width="100px">
                                <asp:ListItem Selected="True">Good Stock</asp:ListItem>
                                <asp:ListItem>Bad Stock</asp:ListItem>
                            </asp:DropDownList>
                    </EditItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="30px" />
                </asp:TemplateField>--%>
            </Columns>
        </asp:GridView>
    </fieldset>

     <br />

    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 151px"><b>Created By</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            </tr>

             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 151px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnReject" runat="server" Text="Reject" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>