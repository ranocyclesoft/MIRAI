<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="DeliveryScheduleActual_Edit.aspx.vb" 
    Inherits="IBS.DeliveryScheduleActual_Edit"
    MasterPageFile="~/MasterPage.Master"
    MaintainScrollPositionOnPostback="true" %>
<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>
<%@ Register 
    Assembly="TimePicker" 
    Namespace="MKB.TimePicker" 
    TagPrefix="cc1"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        //ryan keren

        //pop up delivery note *start
        function OpenPopupDeliveryNote(ctrl1, ctrl2, ctrl3, ctrl4) {
            window.open(
                "PopUp/PopDeliveryNoteDeliveryActual.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }

        function getDeliveryNoteValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val4;
            __doPostBack(ctrl2, '');
        }
        //pop up delivery note *end
    </script>

    <h2>Delivery - Delivery Schedule Actual - Edit</h2>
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
                <td style="width: 50px"><b>Delivery Actual Code</b></td>
                <td style="width: 50px"><asp:Label ID="txtDeliveryActualCode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 50px"><b>Delivery Actual Date</b></td>
                <td style="width: 50px  "><asp:Label ID="txtDeliveryActualDate" Width="261px" runat="server" CssClass="LblNoWidth" Height="19px">[Auto Generate By System]</asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="50px"><b>Delivery Type<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:RadioButtonList runat="server" ID ="rbDeliveryType" RepeatDirection="Horizontal" AutoPostBack="false">
                        <asp:ListItem Text=" Internal" Selected="True" Value="Internal"></asp:ListItem>
                        <asp:ListItem Text=" Eksternal" Value="Eksternal"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 50px"><b>Description</b></td>
                <td style="width: 50px">
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="300" ></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail</legend>
        <table width="100%" style="width: 920px">

            <tr id="Tr1a" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Select Delivery Note <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfDeliveryPlanDetail" runat="server" />
                    <asp:HiddenField ID="hfDeliveryNote" runat="server" />
                    <asp:TextBox ID="txtDeliveryNoteCode" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"  OnTextChanged="txtDeliveryNoteCode_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseDeliveryNote" runat="server" Text="..." CssClass="Btn" Enabled="true" />
                </td>

                <td style="width: 400px"><b>KM Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtKM_Actual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr1b" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Trip No <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtTripNo_Actual" Width="100px"  runat="server" CssClass="Txt" Type="number"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Fuel Liter Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtFuel_LiterActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr1" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Sales Order <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfSalesOrder" runat="server" />
                    <asp:TextBox ID="txtSalesOrder" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseSalesOrder" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="width: 400px"><b>Fuel Price Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtFuel_PriceActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbFuel_PriceActual" 
                        runat="server" 
                        TargetControlID="txtFuel_PriceActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>
            
            <tr id="Tr2" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px" rowspan="4">
                    <b>Description SO</b>
                </td>
                <td style="width: 332px" rowspan="4">
                    <asp:TextBox ID="txtDescriptionSO" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="277px" ></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Price Trip Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TripActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TripActual" 
                        runat="server" 
                        TargetControlID="txtPrice_TripActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr3" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Price Toll Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TollActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TollActual" 
                        runat="server" 
                        TargetControlID="txtPrice_TollActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>               
            </tr>

            <tr id="Tr4" style="height: 32px; vertical-align: middle;" runat="server">
               <td style="width: 400px"><b>Price Fee Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_FeeActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_FeeActual" 
                        runat="server" 
                        TargetControlID="txtPrice_FeeActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr5" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 400px"><b>Price Coolie Actual <span style="color: Red">*</span></b></td>
                <td style="width: 332px">
                    <asp:TextBox ID="txtPrice_CoolieActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_CoolieActual" 
                        runat="server" 
                        TargetControlID="txtPrice_CoolieActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />  
                </td>
            </tr>

            <tr id="Tr6" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Select Item <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:TextBox ID="txtItem" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseItem" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                </td>

                <td style="width: 400px"><b>Price PJR Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_PJRActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_PJRActual" 
                        runat="server" 
                        TargetControlID="txtPrice_PJRActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr7" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Quantity Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtQuantityActual" Width="70px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                </td>

                <td style="width: 400px"><b>Price Tenure Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_TenureActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_TenureActual" 
                        runat="server" 
                        TargetControlID="txtPrice_TenureActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr8" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Customer From <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfCustomerFrom" runat="server" />
                    <asp:TextBox ID="txtCustomerFrom" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomerFrom" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="width: 400px"><b>Price Waste Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_WasteActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_WasteActual" 
                        runat="server" 
                        TargetControlID="txtPrice_WasteActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr9" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Customer To <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfCustomerTo" runat="server" />
                    <asp:TextBox ID="txtCustomerTo" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomerTo" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="width: 400px"><b>Price Assist Actual <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtPrice_AssistActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbPrice_AssistActual" 
                        runat="server" 
                        TargetControlID="txtPrice_AssistActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr10" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Destination Address <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfDestination" runat="server" />
                    <asp:TextBox ID="txtDestination" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                    <asp:Button ID="btnBrowseDestination" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="width: 400px"><b>Total Price <span style="color: Red">*</span></b></td>
                <td style="width: 460px">
                    <asp:TextBox ID="txtTotal_PriceActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ReadOnly="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbTotal_PriceActual" 
                        runat="server" 
                        TargetControlID="txtTotal_PriceActual" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>
            </tr>

            <tr id="Tr11" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Driver Actual <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfDriverActual" runat="server" />
                    <asp:TextBox ID="txtDriverActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseDriverActual" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                </td>

                <td style="width: 400px" rowspan="4">
                    <b>Description Detail</b>
                </td>
                <td style="width: 277px" rowspan="4">
                    <asp:TextBox ID="txtDescriptionDetail" runat="server" Columns="100" Rows="5" TextMode="MultiLine" CssClass="Txt" Width="242px" ></asp:TextBox>
                </td>
            </tr>

            <tr id="Tr12" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px">
                    <b>Vehicle Actual <span style="color: Red">*</span></b>
                </td>
                <td style="width: 460px">
                    <asp:HiddenField ID="hfVehicleActual" runat="server" />
                    <asp:TextBox ID="txtVehicleActual" Width="240px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                    <asp:Button ID="btnBrowseVehicleActual" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                
            </tr>

            <tr id="Tr13" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Delivery Date <span style="color: Red">*</span></b></td>
                    <td style="width: 460px">
                        <asp:TextBox ID="txtDeliveryDate" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDeliveryDate" />
                    </td>
            </tr>

            <tr id="Tr14" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Start Time</b></td>
                <td style="width: 460px">&nbsp;&nbsp;&nbsp;
                    <cc1:TimeSelector 
                        ID="tsStartTime" 
                        runat="server" 
                        style="margin-bottom: 0px" 
                        BorderColor="Silver" 
                        Date="" 
                        Hour="0" 
                        Minute="0" 
                        Second="0" 
                        SelectedTimeFormat="TwentyFour" 
                        AllowSecondEditing="true" 
                        Height="26px" 
                        Width="150px">
                     </cc1:TimeSelector>
                </td>
            </tr>

            <tr id="Tr15" style="height: 32px; vertical-align: middle;" runat="server">
                <td style="width: 100px"><b>Finish Time</b></td>
                <td style="width: 460px">&nbsp;&nbsp;&nbsp;
                    <cc1:TimeSelector 
                        ID="tsFinishTime" 
                        runat="server" 
                        style="margin-bottom: 0px" 
                        BorderColor="Silver" 
                        Date="" 
                        Hour="0" 
                        Minute="0" 
                        Second="0" 
                        SelectedTimeFormat="TwentyFour" 
                        AllowSecondEditing="true" 
                        Height="26px" 
                        Width="150px">
                     </cc1:TimeSelector>
                </td>
            </tr>

        </table>
        
        <br />
        <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />

    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Trip</legend>
        <div style="overflow-x:auto; width:1200px; overflow: scroll; height: auto">
        <asp:GridView ID="gvItem"
            runat="server"
            Width="3500px"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvItem_RowEditing"
            OnRowDeleting="gvItem_RowDeleting"
            OnRowCancelingEdit="gvItem_RowCancelingEdit" Height="141px">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Trip No" ItemStyle-CssClass="GvItem" ItemStyle-Width="175px">
                    <ItemTemplate>
                            <asp:Label ID="txtTripNo_Actual" Width="80%" runat="server" Text='<%# Bind("TripNo_Actual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="175px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDeliveryPlanDetail" Value='<%# Eval("Fk_TrDeliveryNoteHeader") %>' runat="server" />
                        <asp:HiddenField ID="hfDeliveryNote" Value='<%# Eval("Fk_TrDeliveryNoteHeader") %>' runat="server" />
                            <asp:Label ID="txtDeliveryNoteCode" Width="80%" runat="server" Text='<%# Bind("DeliveryNoteCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Sales Order" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfSalesOrder" Value='<%# Eval("Fk_TrSalesOrderHeader") %>' runat="server" />
                            <asp:Label ID="txtSalesOrder" Width="80%" runat="server" Text='<%# Bind("SalesOrderCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Item" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfItem" Value='<%# Eval("Fk_MsItem") %>' runat="server" />
                            <asp:Label ID="txtItem" Width="80%" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description SO" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionSO" Width="80%" runat="server" Text='<%# Bind("Description_SO") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtQuantity" Width="80%" runat="server" Text='<%# Bind("Quantity_Actual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer From" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfCustomerFrom" Value='<%# Eval("Fk_CustomerFrom") %>' runat="server" />
                            <asp:Label ID="txtCustomerFrom" Width="80%" runat="server" Text='<%# Bind("CustNameFrom") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Customer To" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfCustomerTo" Value='<%# Eval("Fk_CustomerTo") %>' runat="server" />
                            <asp:Label ID="txtCustomerTo" Width="80%" runat="server" Text='<%# Bind("CustNameTo") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Destination Address" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDestination" Value='<%# Eval("Fk_Destination") %>' runat="server" />
                            <asp:Label ID="txtDestination" Width="80%" runat="server" Text='<%# Bind("Destination") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Driver Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfDriverActual" Value='<%# Eval("Fk_DriverActual") %>' runat="server" />
                            <asp:Label ID="txtDriverActual" Width="80%" runat="server" Text='<%# Bind("EmployeeName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Vehicle Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfVehicleActual" Value='<%# Eval("Fk_VehicleActual") %>' runat="server" />
                            <asp:Label ID="txtVehicleActual" Width="80%" runat="server" Text='<%# Bind("VehicleCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Delivery Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                        <%--<asp:HiddenField ID="hfQuotation" Value='<%# Eval("Fk_TrSalesQuotationHeader") %>' runat="server" />--%>
                            <asp:Label ID="txtDeliveryDate" Width="80%" runat="server" Text='<%# Bind("Delivery_Date") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Start Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtStartTime" Width="80%" runat="server" Text='<%# Bind("StartTime_Actual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Finish Time" ItemStyle-CssClass="GvItem" ItemStyle-Width="175px">
                    <ItemTemplate>
                            <asp:Label ID="txtFinishTime" Width="80%" runat="server" Text='<%# Bind("FinishTime_Actual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="175px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="KM Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="175px">
                    <ItemTemplate>
                            <asp:Label ID="txtKMActual" Width="80%" runat="server" Text='<%# Bind("KM_Actual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="175px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Fuel Liter Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtFuelLiterActual" Width="80%" runat="server" Text='<%# Bind("Fuel_Actual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Fuel Price Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtFuelPriceActual" Width="80%" runat="server" Text='<%# Bind("Fuel_PriceActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Trip Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceTripActual" Width="80%" runat="server" Text='<%# Bind("Price_TripActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Toll Pan" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceTollActual" Width="80%" runat="server" Text='<%# Bind("Price_TollActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Fee Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceFeeActual" Width="80%" runat="server" Text='<%# Bind("Price_FeeActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Coolie Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceCoolieActual" Width="80%" runat="server" Text='<%# Bind("Price_CoolieActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price PJR Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPricePJRActual" Width="80%" runat="server" Text='<%# Bind("Price_PJRActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Tenure Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceTenureActual" Width="80%" runat="server" Text='<%# Bind("Price_TenureActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Waste Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceWasteActual" Width="80%" runat="server" Text='<%# Bind("Price_WasteActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price Assist Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtPriceAssistActual" Width="80%" runat="server" Text='<%# Bind("Price_AssistActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Total Price Actual" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtTotalPriceActual" Width="80%" runat="server" Text='<%# Bind("Total_PriceActual") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Detail" ItemStyle-CssClass="GvItem" ItemStyle-Width="300px">
                    <ItemTemplate>
                            <asp:Label ID="txtDescriptionDetail" Width="80%" runat="server" Text='<%# Bind("DescriptionDetail") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="450px" />
                </asp:TemplateField>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="EDIT"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="100px"></ItemStyle>
                </asp:TemplateField>
                
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="DELETE"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="100px"/>
                </asp:TemplateField>
            </Columns>

        </asp:GridView>
        </div>
    </fieldset>

    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>