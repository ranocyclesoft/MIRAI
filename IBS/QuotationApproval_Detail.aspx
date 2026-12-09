<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="QuotationApproval_Detail.aspx.vb" Inherits="IBS.QuotationApproval_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        //ryan keren

        //pop currency
        function OpenPopupCurrency(ctrl1, ctrl2) {
            window.open(
                "PopUp/PopCurrency_Quotation.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        //pop material
        function OpenPopupMaterial(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopMaterial.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getMaterialValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;

        }

        //pop purchase part
        function OpenPopupPurchasePart(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;

        }

        //pop machine
        function OpenPopupMachine(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getMachineValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;

        }

        //pop customer
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl2, '');
        }

        //pop item
        function OpenPopupItem(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }

        //pop contact
        function OpenPopupCustomerContact(ctrl1, ctrl2) {
            window.open("PopUp/PopCustomerContact.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerContactValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            //__doPostBack(ctrl2, '');
        }

        function OpenPopupCustomerDelivery(ctrl1, ctrl2) {
            window.open("PopUp/PopCustomerDelivery.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerDeliveryValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>

    <h2>Sales - Quotation - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <%--fieldset header--%>
    <fieldset>
        <legend>Header</legend>
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Quotation Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtSQCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtSQDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Customer Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:Label ID="txtCustomerCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Customer Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtCustomerName" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>FG Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:Label ID="txtItemCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>FG Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtItemName" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Part No</b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtPartNo" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Weight (Gr)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtWeight" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Density<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtDensity" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Volume /Month<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtVolume" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Project Code</b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtProjectCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Project Name</b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtProjectName" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Cavity<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtCavity" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Print Format</b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtPrint" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Payment Term</b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtPaymentTerm" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Term Days<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtTerm" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Delivery Lead<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:Label ID="txtDelLead" Width="43px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                     &nbsp&nbsp&nbsp&nbsp
                    <asp:Label ID="txtDelLeadTime" Width="136px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Contact<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfCustContact" runat="server" />
                    <asp:Label ID="txtContact" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" rowspan="3">
                    <b>Delivery<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px" rowspan="3">
                    <asp:HiddenField ID="hfCustDelivery" runat="server" />
                    <asp:Label ID="txtDelivery" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Template</b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfTemplate" runat="server" />
                    <asp:Label ID="txtTemplate" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 145px;">
                    <b>Valid From<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtValidStart" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 145px;">
                    <b>Valid To<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:Label ID="txtValidEnd" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" rowspan="3">
                    <b>Description</b>
                </td>
                <td style="width: 316px" rowspan="3">
                    <asp:Label ID="txtDescriptionHeader" Width="200px" runat="server" CssClass="LblNoWidth" Height="70px" ></asp:Label>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <br />

    <%--fieldset specification detail--%>
    <fieldset>
        <legend>Specification Detail</legend>
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 200px" >
                    <b>Quantity Per Unit<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px" >
                    <asp:Label ID="txtQtyPerUnit" Width="120px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b></b>
                </td>
                <td style="height: 30px">
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" >
                    <b>Projected Production Unit Per Month<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px" >
                    <asp:Label ID="txtQtyUnitPerMonth" Width="120px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b></b>
                </td>
                <td style="height: 30px">
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" >
                    <b>Quantity Per Month</b>
                </td>
                <td style="width: 316px;" >
                    <asp:Label ID="txtQtyPiecePerMonth" Width="120px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b></b>
                </td>
                <td style="height: 30px">
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" >
                    <b>Material Lost<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px" >
                    <asp:Label ID="txtMaterialLost" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b></b>
                </td>
                <td style="height: 30px">
                </td>
            </tr>

        </table>
    </fieldset>
    <br />
    <br />

    <%--fieldset currency--%>
    <fieldset>
        <legend>Currency</legend>
        <asp:GridView ID="gvCurrency"
            runat="server"
            Width="68%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            >
        
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="10px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="10px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Currency Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtCurrencyName" Width="80%" runat="server" Text='<%# Bind("Curreny_Name") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Currency Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtCurrencyCode" Width="80%" runat="server" Text='<%# Bind("Curreny_Code") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Value Of Rupiah" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtValueOfRupiah" Width="80%" runat="server" Text='<%# Bind("ValueOfRupiah") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <b>Lead Time Production : </b><asp:Label ID="txtLeadTimeProd" Width="30px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label> <b>Months</b>
    </fieldset>
    <br />
    <br />

    <%--fieldset material cost--%>
    <fieldset>
        <legend>Material Cost</legend>

        <asp:GridView ID="gvMaterial"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected">
        
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="5px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="5px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Material Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:HiddenField ID="hfMaterial" runat="server" Value='<%# Eval("Fk_Material") %>'/>
                            <asp:Label ID="txtMaterialCode" Width="80%" runat="server" Text='<%# Bind("Material_Code") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Material Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtMaterialName" Width="80%" runat="server" Text='<%# Bind("Material_Name") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Consumption (kg or m2)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtConsumptionMaterial" Width="80%" runat="server" Text='<%# Bind("ConsumptionMaterial") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Currency Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfValueOfRupiahCurrencyMaterial" runat="server" Value='<%# Eval("ValueOfRupiahCurrencyMaterial") %>'/>
                            <asp:Label ID="txtCurrencyCodeMaterial" Width="80%" runat="server" Text='<%# Bind("CurrencyCodeMaterial") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Unit Cost (per kg or m2)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtUnitCostMaterial" Width="80%" runat="server" Text='<%# Bind("UnitCostMaterial") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Local / Import" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtLocalOrImport" Width="80%" runat="server" Text='<%# Bind("LocalOrImport") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Country" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtCountryMaterial" Width="80%" runat="server" Text='<%# Bind("CountryMaterial") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Amount" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountMaterial" Width="80%" runat="server" Text='<%# Bind("AmountMaterial") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Amount (Rp)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountRupiahMaterial" Width="80%" runat="server" Text='<%# Bind("AmountRupiahMaterial") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <br />

    <%--fieldset purchase part--%>
    <fieldset>
        <legend>Purchased Part Cost</legend>

        <asp:GridView ID="gvPurchasePart"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            >
        
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="5px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="5px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Purchase Part Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:HiddenField ID="hfPurchasePart" runat="server" Value='<%# Eval("Fk_PurchasePart") %>'/>
                            <asp:Label ID="txtPurchasePartCode" Width="80%" runat="server" Text='<%# Bind("PurchasePartCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtPurchasePartName" Width="80%" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtQtyPurchasePart" Width="80%" runat="server" Text='<%# Bind("QuantityPurchasePart") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Currency Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:HiddenField ID="hfValueOfRupiahCurrencyPurchasePart" runat="server" Value='<%# Eval("ValueOfRupiahCurrencyPurchasePart") %>'/>
                            <asp:Label ID="txtCurrencyPurchasePart" Width="80%" runat="server" Text='<%# Bind("CurrencyPurchasePart") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Unit Cost (per kg or m2)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtUnitCostPurchasePart" Width="80%" runat="server" Text='<%# Bind("UnitCostPurchasePart") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Amount" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountPurchasePart" Width="80%" runat="server" Text='<%# Bind("AmountPurchasePart") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                 <%--<asp:TemplateField HeaderText="Amount (Rp)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountRupiahMaterial" Width="80%" runat="server" Text='<%# Bind("AmountRupiahPurchasePart") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>--%>

                <asp:TemplateField HeaderText="Country" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtCountryPurchasePart" Width="80%" runat="server" Text='<%# Bind("CountryPurchasePart") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="V / S / N" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtVSN" Width="80%" runat="server" Text='<%# Bind("VSN") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Supplier's Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtSupplierName" Width="80%" runat="server" Text='<%# Bind("SupplierName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>
               
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <br />

    <%--fieldset manufacturing--%>
    <fieldset>
        <legend>Manufacturing Cost</legend>
   
        <asp:GridView ID="gvManufacturing"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            >
        
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="5px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="5px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Process Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtProcessName" Width="80%" runat="server" Text='<%# Bind("ProcessName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Machine Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" Value='<%# Eval("Fk_Machine") %>'/>
                            <asp:Label ID="txtMachineCode" Width="80%" runat="server" Text='<%# Bind("MachineCode") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Machine Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtMachineName" Width="80%" runat="server" Text='<%# Bind("MachineName") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="L/T Process" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtLTProcess" Width="80%" runat="server" Text='<%# Bind("LTProcess") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Unit (Hour)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtUnitHour" Width="80%" runat="server" Text='<%# Bind("UnitHour") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Unit Cost" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtUnitCostManufacturing" Width="80%" runat="server" Text='<%# Bind("UnitCostManufacturing") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Amount (RP)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountRupiahManufacturing" Width="80%" runat="server" Text='<%# Bind("AmountRupiahManufacturing") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Remark" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtRemarkManufacturing" Width="80%" runat="server" Text='<%# Bind("RemarkManufacturing") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <br />

    <%--fieldset supplier's tooling--%>
    <fieldset>
        <legend>Supplier's Tooling</legend>

        <asp:GridView ID="gvTS"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            >
        
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="5px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="5px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Tool" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtToolTS" Width="80%" runat="server" Text='<%# Bind("Tool_TS") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Location" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtLocationTS" Width="80%" runat="server" Text='<%# Bind("Location_TS") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Amount (Rp)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountRupiahTS" Width="80%" runat="server" Text='<%# Bind("AmountRupiah_TS") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Depr Qty (pcs)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtDeprQtyTS" Width="80%" runat="server" Text='<%# Bind("DeprQty_TS") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Cost /pcs (Rp)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtCostPcsTS" Width="80%" runat="server" Text='<%# Bind("CostPcs_TS") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <br />

      <%--fieldset maxfos's tooling--%>
    <fieldset>
        <legend>Maxfos's Tooling</legend>
        <asp:GridView ID="gvTM"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected">
        
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="5px" ItemStyle-HorizontalAlign="Center" >
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="5px" />
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Tool" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtToolTM" Width="80%" runat="server" Text='<%# Bind("Tool_TM") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Location" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtLocationTM" Width="80%" runat="server" Text='<%# Bind("Location_TM") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Amount (Rp)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtAmountRupiahTM" Width="80%" runat="server" Text='<%# Bind("AmountRupiah_TM") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Depr Qty (pcs)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtDeprQtyTM" Width="80%" runat="server" Text='<%# Bind("DeprQty_TM") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Cost /pcs (Rp)" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                    <ItemTemplate>
                            <asp:Label ID="txtCostPcsTM" Width="80%" runat="server" Text='<%# Bind("CostPcs_TM") %>'></asp:Label>
                        </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width= "100px" HorizontalAlign="Center"/>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <br />

    <%--summary--%>
    <fieldset>
        <legend>Summary</legend>
            
         <table style="width: 68%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Material Cost</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrMaterialCost" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Purchase Part Cost (Non V to V)</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrPurchasePartCost" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Manufacturing Cost</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrManufacturingCost" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Sub Total</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrSubTotal" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Packing Charge</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrPackingCharge" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Other Spoilage</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrOtherSpoilage" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Admin Charge</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrAdminChargePercent" Width="55px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                    <asp:Label ID="txtSmrAdminCharge" Width="130px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Profit</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrProfitPercent" Width="55px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                    <asp:Label ID="txtSmrProfit" Width="130px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>V to V Cost</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrVtoVCost" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>V to V Admin</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrVtoVAdminPercent" Width="55px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                    <asp:Label ID="txtSmrVtoVAdminInput" Width="75px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                    <asp:Label ID="txtSmrVtoVAdminValue" Width="95px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Supplier's Tooling</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrSupplierTooling" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Transportation Charge</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrTransportationCharge" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Total Price Before Tax</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrTotalPriceBeforeTax" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>State Tax</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrStateTax" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="true"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Tooling Depreciation</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrToolingDepreciation" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Cost Planning Price</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrCostPlanningPrice" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>ROUNDED</b>
                </td>
                <td style="width: 313px" >
                    <asp:Label ID="txtSmrRounded" Width="200px" runat="server" CssClass="LblNoWidth" Enabled="false"></asp:Label>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

           
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    &nbsp;
                </td>
                <td style="width: 313px" >
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

        </table>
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
                <td><b>Remarks</b><span style="color: Red">*</span></td>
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
