<%@ Page Language="vb" AutoEventWireup="false" 
    CodeBehind="DeliveryNoteApproval_Detail.aspx.vb" 
    Inherits="IBS.DeliveryNoteApproval_Detail" 
    MasterPageFile="~/MasterPage.Master"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        //ryan keren
    </script>

    <h2>Delivery - Delivery Note - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
        <legend>Header Delivery Note</legend>
        <br />
        <table width="100%" style="width: 930px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Delivery Note Code</b></td>
                <td style="width: 388px"><asp:Label ID="txtDeliveryNoteCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Delivery Note Date</b></td>
                <td style="width: 388px"><asp:Label ID="txtDeliveryNoteDate" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Delivery Type</b></td>
                <td style="width: 388px"><asp:Label ID="txtDeliveryType" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Delivery Plan Code</b></td>
                <td style="width: 388px"><asp:Label ID="txtDeliveryPlanCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Trip No</b></td>
                <td style="width: 388px"><asp:Label ID="txtTripNo" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Customer</b></td>
                <td style="width: 388px"><asp:Label ID="txtCustomer" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Destination</b></td>
                <td style="width: 388px"><asp:Label ID="txtDestination" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Driver</b></td>
                <td style="width: 388px"><asp:Label ID="txtDriver" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Vehicle</b></td>
                <td style="width: 388px"><asp:Label ID="txtVehicle" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 75px"><b>Description</b></td>
                <td style="width: 388px"><asp:Label ID="txtDescription" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>

    <br />
    <fieldset>
        <legend>List Of Item</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: 175px">
            <asp:GridView ID="gvItem"
            runat="server"
            Width= "3000px"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            Height="50px">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" /> 

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="20px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="20px" />
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Types Of Purpose" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDeliveryPlanDetailItem" runat="server" Value='<%# Eval("Fk_TrDeliveryPlanDetailItem") %>' />
                            <asp:Label ID="txtTypesOfPurpose" Width="80%" runat="server" Text='<%# Bind("TypesOfPurpose") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtWarehouse" Width="80%" runat="server" Text='<%# Bind("WarehouseName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtSalesOrder" Width="80%" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Write Off Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtWwriteOff" Width="80%" runat="server" Text='<%# Bind("Code_WriteOff") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Mutation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtMutationCode" Width="80%" runat="server" Text='<%# Bind("Code_AssetMutation") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtDeliveryNoteCode_DND" Width="80%" runat="server" Text='<%# Bind("DeliveryNoteCode_DND") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Quotation Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtSalesQuotationCode" Width="80%" runat="server" Text='<%# Bind("SalesQuotationCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description SO" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionSO" Width="80%" runat="server" Text='<%# Bind("Description_SO") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item Parent Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtItemCode" Width="80%" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Asset Registration Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtAssetRegristation" Width="80%" runat="server" Text='<%# Eval("AssetRegistrationName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Asset Registration Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtAssetCode" Width="80%" runat="server" Text='<%# Eval("AssetRegistrationCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Exchange Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtExchangeQuantity" Width="80%" runat="server" Text='<%# Bind("Exchange_Quantity") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="lblUomName" Width="80%" runat="server" Text='<%# Bind("UomName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warehouse FG" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfWarehouseStock" runat="server" Value='<%# Eval("Fk_WarehouseStock") %>' />
                            <asp:Label ID="txtWarehouseFG" Width="80%" runat="server" Text='<%# Bind("WarehouseFG") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remark" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:Label ID="txtRemark" Width="80%" runat="server" Text='<%# Bind("Remark") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" />
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
        </div>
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
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnReject" runat="server" Text="Reject" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>