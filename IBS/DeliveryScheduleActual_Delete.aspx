<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="DeliveryScheduleActual_Delete.aspx.vb" 
    Inherits="IBS.DeliveryScheduleActual_Delete" 
    MasterPageFile="~/MasterPage.Master"%>

<%@ Register
    Assembly="AjaxControlToolkit"
    Namespace="AjaxControlToolkit"
    TagPrefix="ajaxToolkit"
    %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Delivery - Delivery Schedule Actual - Delete</h2>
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

        <table width="100%" style="width: 930px">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>Delivery Actual Code</b></td>
                <td style="width: 388px"><asp:Label ID="txtDeliveryActualCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>Delivery Actual Date</b></td>
                <td style="width: 388px"><asp:Label ID="txtDeliveryActualDate" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>Delivery Plan Code</b></td>
                <td style="width: 388px">
                    <asp:HiddenField ID="hfDeliveryPlan" runat="server"/>
                    <asp:Label ID="txtDeliveryPlanCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 155px"><b>Description</b></td>
                <td style="width: 388px"><asp:Label ID="txtDescription" Width="249px" runat="server" CssClass="LblNoWidth" Height="30px" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Trip</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: 200px">
            <asp:GridView ID="gvTrip"
                runat="server"
                Width="3000px"
                ShowFooter="true"
                AutoGenerateColumns="False"
                HorizontalAlign="Center"
                EmptyDataText="No Data Selected">

                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                <AlternatingRowStyle CssClass="GvRowAlternate" />
                <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

                <Columns>
                    <asp:TemplateField HeaderText="Trip No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" >
                        <ItemTemplate>
                                <asp:Label ID="txtTripNo_Actual" Width="80%" runat="server" Text='<%# Bind("TripNo_DN") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="30px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfDeliveryNote" Value='<%# Eval("Fk_TrDeliveryNoteHeader") %>' runat="server" />
                            <asp:Label ID="txtDeliveryNote" Width="80%" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Driver Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfDriver" Value='<%# Eval("Fk_MsDriver") %>' runat="server" />
                            <asp:Label ID="txtDriver" Width="80%" runat="server" Text='<%# Bind("DriverName") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Vehicle Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfVehicle" Value='<%# Eval("Fk_MsVehicle") %>' runat="server" />
                            <asp:Label ID="txtVehicle" Width="80%" runat="server" Text='<%# Bind("VehicleCode") %>'></asp:Label>
                        </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="80px">
                        <ItemTemplate>
                                <asp:Label ID="txtDeliveryType_Actual" Width="80%" runat="server" Text='<%# Bind("DeliveryType_Actual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="80px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery To" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                                <asp:Label ID="txtCustomerTo" Width="80%" runat="server" Text='<%# Bind("CustomerToName") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Destination Address" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                        <ItemTemplate>
                                <asp:Label ID="txtDestination" Width="80%" runat="server" Text='<%# Bind("Destination") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="200px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Delivery From" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                        <ItemTemplate>
                                <asp:Label ID="txtCusrtomerFromName" Width="80%" runat="server" Text='<%# Bind("CustomerFromName") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Start Date Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtStartDateTime_Actual" Width="80%" runat="server" Text='<%# Bind("StartDateTime_Actual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Finish Date Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtFinishDateTime_Actual" Width="80%" runat="server" Text='<%# Bind("FinishDateTime_Actual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Actual Time Minute" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtActualTimeMinute" Width="80%" runat="server" Text='<%# Bind("ActualTimeMinute") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="KM Start" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                        <ItemTemplate>
                                <asp:Label ID="txtKMStart" Width="80%" runat="server" Text='<%# Bind("KM_Start") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="KM Finish" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                        <ItemTemplate>
                                <asp:Label ID="txtKMFinish" Width="80%" runat="server" Text='<%# Bind("KM_Finsih") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="KM Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="50px">
                        <ItemTemplate>
                                <asp:Label ID="txtKMActual" Width="80%" runat="server" Text='<%# Bind("KM_Actual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" />
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Fuel Liter Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtFuelLiterActual" Width="80%" runat="server" Text='<%# Bind("Fuel_LiterActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Fuel Price Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtFuelPriceActual" Width="80%" runat="server" Text='<%# Bind("Fuel_PriceActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Trip Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceTripActual" Width="80%" runat="server" Text='<%# Bind("Price_TripActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Toll Pan" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceTollActual" Width="80%" runat="server" Text='<%# Bind("Price_TollActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Fee Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceFeeActual" Width="80%" runat="server" Text='<%# Bind("Price_FeeActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Coolie Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceCoolieActual" Width="80%" runat="server" Text='<%# Bind("Price_CoolieActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price PJR Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPricePJRActual" Width="80%" runat="server" Text='<%# Bind("Price_PJRActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Tenure Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceTenureActual" Width="80%" runat="server" Text='<%# Bind("Price_TenureActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Waste Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceWasteActual" Width="80%" runat="server" Text='<%# Bind("Price_WasteActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Price Assist Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtPriceAssistActual" Width="80%" runat="server" Text='<%# Bind("Price_AssistActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Total Price Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                        <ItemTemplate>
                                <asp:Label ID="txtTotalPriceActual" Width="80%" runat="server" Text='<%# Bind("Total_PriceActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center"/>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Description Detail Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                        <ItemTemplate>
                                <asp:Label ID="txtDescriptionDetailActual" Width="80%" runat="server" Text='<%# Bind("Decription_DetailActual") %>'></asp:Label>
                            </ItemTemplate>
                        <ItemStyle CssClass="GvItem" Width="200px" />
                    </asp:TemplateField>

                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>

                    <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                        <ItemTemplate>
                            <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                        </ItemTemplate>
                        <FooterStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                    </asp:TemplateField>

                </Columns>
             </asp:GridView>
        </div>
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
                
                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
                            <asp:HiddenField ID="hfDeliveryNoteHeader"  Value='<%# Eval("Fk_DeliveryNoteHeader") %>' runat="server"/>
                            <asp:HiddenField ID="hfDeliveryNoteDetail"  Value='<%# Eval("Fk_DeliveryNoteDetail") %>' runat="server"/>
                            <asp:Label ID="txtDeliveryNoteCode" Width="80%" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Types Of Purpose" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" Visible="true">
                    <ItemTemplate>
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
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
    &nbsp;
    &nbsp;
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
</asp:Content>