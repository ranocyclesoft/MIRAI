<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionActual_View.aspx.vb" Inherits="IBS.ProductionActual_View" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        $(function () {
            $('.select2').select2();
        })

        function bindDatePicker() {
            $("#<%=gvData.ClientID %> .datepicker").focusin(function () {
                $(this).datepicker({
                    format: 'dd-M-yyyy',
                    todayHighlight: true,
                    autoclose: true,
                    changeMonth: true,
                    changeYear: true,
                    yearRange: '1950:2013',
                    yearRange: '1950:2050'
                }).attr("readonly", "readonly").css({ "cursor": "pointer", "background": "white" });
            });
        }
    </script>  
    <h2>PPIC - Production Actual - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="200px" valign="bottom"><b>Start Date</b></td>
                <td width="200px" valign="bottom"><b>End Date</b></td>
                <td width="200px" valign="bottom"><b>Machine</b></td>
                <td width="200px" valign="bottom"><b>Work Order</b></td>
                <td>&nbsp;</td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="200px" valign="top">
                    <asp:TextBox ID="txtStartDateSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtStartDateSearch" />
                </td>
                <td width="200px" valign="top">
                    <asp:TextBox ID="txtEndDateSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtEndDateSearch" />
                </td>
                <td width="200px" valign="top">
                    <asp:TextBox ID="txtMachineCode" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                </td>
                <td width="200px" valign="top">
                    <asp:TextBox ID="txtWorkOrderSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>&nbsp;</td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="4">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnAddRow" CssClass="Btn" runat="server" Text="Add" OnClick="btnAddRow_Click" />
                </td>

            </tr>
        </table>
    </fieldset>
    <asp:UpdatePanel ID="updatePanelgv" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            <br />
            <fieldset>
                <legend>List Of Data</legend>
                <div style="width: 100%; overflow-x: scroll;">
                    <asp:GridView runat="server" ID="gvData" AutoGenerateColumns="False" DataKeyNames="RowNumber" EmptyDataText="No Data Available"
                        HorizontalAlign="Center" Width="100%" ShowFooter="true" ShowHeaderWhenEmpty="True" OnRowDataBound="gvData_RowDataBound">
                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                        <Columns>
                            <asp:TemplateField HeaderText="No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNo" Text='<%# Container.DataItemIndex + 1%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PkTrProductionActual" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblPkTrProductionActual" Text='<%#Bind("Pk_TrProductionActual")%>' Visible="False"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="ProductionCode" Visible="false">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblProductionActualCode" Text='<%#Bind("ProductionActualCode")%>' Visible="False"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Proc">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblProcess" Text='<%#Bind("ProductionActualProcess") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="No. WO">
                                <ItemTemplate>
                                    <div class="custom-select-wrapper">
                                        <asp:DropDownList ID="ddlWO" runat="server" CssClass="select2" Style="width: 100%;"> 
                                        </asp:DropDownList>
                                    </div>
                                    <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfWorkOrderCode" Value='<%#Bind("WorkOrderCode") %>' />
                                    <%-- <asp:Label runat="server" ID="lblWO" Text='<%#Bind("WorkOrderCode") %>'></asp:Label>--%>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCustomer" Text='<%#Bind("Customer") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Product Name">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemName" Text='<%#Bind("ItemName") %>'></asp:Label>
                                    <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfItemParentCode" Value='<%#Bind("ItemCode") %>' />
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Stock WH">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemStockWH" Text='<%#Bind("StockWH") %>' Visible="false" CssClass="text-center"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Stock WP">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemStockWP" Text='<%#Bind("StockWP") %>' Visible="false" CssClass="text-center"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Qty WO">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblQuantity" Text='<%#Bind("Quantity") %>' Visible="false" CssClass="text-center"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Material">
                                <ItemTemplate>

                                    <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfMaterialCode" Value='<%#Bind("MaterialCode") %>' />
                                    <asp:Label runat="server" ID="lblMaterialName" Text='<%#Bind("MaterialName") %>' CssClass="text-center"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Grade">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblGrade" Text='<%#Bind("Grade") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="QTY WO">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txtQtyAdd" CssClass="Txt text-right qty-input" Text='<%#Bind("Quantity") %>' Style="width: 50px;" Visible="false" onkeypress="return isNumberKey(event);" ClientIDMode="Static"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Unit">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblUnit" Text='<%#Bind("Unit") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Male">
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingMale" Value='<%#Bind("Fk_MsMaleTooling") %>' />
                                    <asp:Label runat="server" ID="lblToolingMale" Text='<%# Bind("ToolingMale")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Female">
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingFemale" Value='<%#Bind("Fk_MsFemaleTooling") %>' />
                                    <asp:Label runat="server" ID="lblToolingFemale" Text='<%# Bind("ToolingFemale")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Chamber">
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ID="hfChamberId" ClientIDMode="Static" Value='<%# Bind("Fk_MsSteamChamber")%>' />
                                    <asp:Label runat="server" ID="lblSChamber" Text='<%# Bind("ChamberCode")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="MC">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMC" Text='<%#Bind("MC") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="CAV">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txtCav" CssClass="Txt text-center grid-startdate" Text='<%#Bind("Cavity") %>' Style="width: 100px;"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Start Date">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txtStartDateAdd" CssClass="Txt text-center grid-startdate" Text='<%#Bind("StartDate") %>' Style="width: 100px;"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Start Time">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txtStartTimeAdd" Text='<%#Bind("StartTime") %>' CssClass="Txt text-right grid-starttime" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                    <asp:HiddenField runat="server" ID="hfProdActualStartDateTime" ClientIDMode="Static" Value='<%# Bind("ProdActualStartDateTime")%>' />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Finish Date">
                                <ItemTemplate>
                                    <asp:HiddenField runat="server" ID="hfProdActualFinishDateTime" ClientIDMode="Static" Value='<%# Bind("ProdActualFinishDateTime")%>' />
                                    <asp:TextBox runat="server" ID="txtFinishDateAdd" Text='<%#Bind("FinishDate") %>' CssClass="Txt text-center grid-finishDate" Style="width: 100px;"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Finish Time">
                                <ItemTemplate>
                                    <asp:TextBox runat="server" ID="txtFinishTimeAdd" Text='<%#Bind("FinishTime") %>' CssClass="Txt text-right grid-finishtime" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Total Time">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblTotalTime" Text='<%#Bind("TotalTime") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Remark">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("Remarks") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Del" ItemStyle-CssClass="template-checkbox">
                                <ItemTemplate>
                                    <table>
                                        <tr>
                                            <td align="center">
                                                <asp:CheckBox runat="server" ID="chkproses" ClientIDMode="Static" />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>

                                <FooterStyle HorizontalAlign="Center"></FooterStyle>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:TextBox ID="txtIndexRow" runat="server" Style="visibility: hidden;"></asp:TextBox>
                </div>
                <br />

                <table>
                    <tr align="right">
                        <td style="height: 32px">
                            <asp:Button ID="btnCheckConflicted" CssClass="Btn" runat="server" Text="Check Conflicted" OnClick="btnCheckConflicted_Click" />
                        </td>
                        <td>&nbsp;&nbsp;&nbsp;</td>
                        <td style="height: 32px">
                            <asp:Button ID="btnSave" CssClass="Btn" Text="Save" runat="server" OnClick="btnSave_Click" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup WorkOrderCode -->
    <asp:UpdatePanel ID="updPnlWOCode" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeWOCode" runat="server" TargetControlID="btnMainFormHidden" CancelControlID="divWOClose" PopupControlID="Panel_Main_Form" PopupDragHandleControlID="Panel_Main_Form" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnMainFormHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="Panel_Main_Form" Width="900px" runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Work Order Code
                        </div>
                        <div class="TitlebarRight" id="divWOClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <asp:ValidationSummary ID="WOCodeValSummary" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                        <asp:CustomValidator ID="WOCodeCustomVal" runat="server" Display="None" />
                        <br />
                        <table width="100%">
                            <tr>
                                <td>Search Criteria</td>
                                <td class="style1">
                                    <asp:DropDownList ID="ddlSearchBy" runat="server" CssClass="comboBox" OnSelectedIndexChanged="ddlSearchBy_OnSelectedIndexChanged">
                                        <asp:ListItem Value="0">- All -</asp:ListItem>
                                        <asp:ListItem Value="1">WO Code</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnSearchWOCode" runat="server" CssClass="Btn" Text="Search" OnClick="btnSearchWOCode_OnClick" />
                                </td>
                            </tr>
                        </table>
                        <div style="overflow: auto;">
                            <asp:GridView ID="grvWOData" runat="server" Width="100%" DataKeyNames="Pk_TrWorkOrderHeader"
                                AllowSorting="True" AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                EmptyDataText="No Data Available" PageSize="10" OnSelectedIndexChanged="grvWOData_OnSelectedIndexChanged">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <PagerStyle CssClass="GvPager" />
                                <Columns>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WorkOrderCode"
                                        SortExpression="WorkOrderCode" HeaderText="Work Order Code">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustomerName"
                                        SortExpression="CustomerName" HeaderText="Customer Name">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode"
                                        SortExpression="ItemParentCode" HeaderText="Item Code">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName"
                                        SortExpression="ItemParentName" HeaderText="Item Name">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingMale"
                                        SortExpression="ToolingMale" HeaderText="Tooling Male">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingFemale"
                                        SortExpression="ToolingFemale" HeaderText="Tooling Female">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberName"
                                        SortExpression="ChamberName" HeaderText="Chamber Name">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                        SortExpression="MachineCode" HeaderText="Machine Code">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryDate"
                                        SortExpression="DeliveryDate" HeaderText="Delivery Date" DataFormatString="{0:dd-MMM-yyyy}">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CreatorUser"
                                        SortExpression="CreatorUser" HeaderText="Creator User">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                        SelectText="Select" ControlStyle-Width="35px">
                                        <ControlStyle Width="35px"></ControlStyle>

                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="popup_Buttons">
                        <%-- <input id="ButtonDeleleOkay" type="button" value="Okay" />
                        <input id="ButtonDeleteCancel" type="button" value="Cancel" />--%>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup Add -- End -->
</asp:Content>
