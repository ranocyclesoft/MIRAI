<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="Quotation_Add.aspx.vb" Inherits="IBS.Quotation_Add" MasterPageFile="~/MasterPage.Master"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        //ryan keren

        //pop currency
        function OpenPopupCurrency(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCurrency_Quotation.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List",
                "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=1000,height=400");
            return false;
        }
      
        function getCurrencyValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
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

        //Popup Supplier
        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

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
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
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

        function OpenPopupTemplateQuotation(ctrl1, ctrl2) {
            window.open("PopUp/PopTemplateQuotation.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getTemplateQuotationValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>

    <h2>Sales - Quotation - New</h2>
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
                    <asp:Label ID="txtSQCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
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
                    <asp:TextBox ID="txtCustomerCode" Width="200px" runat="server" CssClass="Txt"  AutoPostBack="true" OnTextChanged="txtCustomerCode_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseCust" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Customer Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtCustomerName" Width="200px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>FG Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:HiddenField ID="hfItem" runat="server" />
                    <asp:TextBox ID="txtItemCode" Width="200px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtItemCode_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseItem" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>FG Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtItemName" Width="200px" runat="server" CssClass="Txt" Enabled="False" ReadOnly="True"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Part No</b>
                </td>
                <td style="width: 316px">
                    <asp:TextBox ID="txtPartNo" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Weight (Gr)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtWeight" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Density<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:TextBox ID="txtDensity" Width="200px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Volume<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtVolume" Width="200px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Project Code</b>
                </td>
                <td style="width: 316px">
                    <asp:TextBox ID="txtProjectCode" Width="200px" runat="server" CssClass="Txt"  ></asp:TextBox>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Project Name</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtProjectName" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Cavity</b>
                </td>
                <td style="width: 316px">
                    <asp:TextBox ID="txtCavity" Width="200px" runat="server" CssClass="Txt"  ></asp:TextBox>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Print Format</b>
                </td>
                <td style="height: 30px">
                    <asp:DropDownList ID="ddlPrint" runat="server" Width="215px" Height="20px">
                        <asp:ListItem>Type 1</asp:ListItem>
                        <asp:ListItem>Type 2</asp:ListItem>
                        <asp:ListItem>Type 3</asp:ListItem>
                        <asp:ListItem>Type 4</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Payment Term</b>
                </td>
                <td style="width: 316px">
                    <asp:DropDownList ID="ddlPaymentTerm" runat="server" Width="215px" AutoPostBack="true" Enabled="false">
                        <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                        <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                        <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                        <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                    </asp:DropDownList>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Term Days<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtTerm" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTerm" 
                        FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px">
                    <b>Delivery Lead<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px">
                    <asp:TextBox ID="txtDelLead" Width="43px" runat="server" CssClass="Txt"  ></asp:TextBox>
                     &nbsp&nbsp&nbsp&nbsp
                    <asp:DropDownList ID="ddlDelLeadTime" runat="server" Width="136px" Height="17px">
                        <asp:ListItem>Day(s)</asp:ListItem>
                        <asp:ListItem>Week(s)</asp:ListItem>
                        <asp:ListItem>Month(s)</asp:ListItem>
                        <asp:ListItem>Year(s)</asp:ListItem>
                    </asp:DropDownList>
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Contact<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfCustContact" runat="server" />
                    <asp:TextBox ID="txtContact" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnBrowseCont" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" rowspan="3">
                    <b>Delivery Address<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px" rowspan="3">
                    <asp:HiddenField ID="hfCustDelivery" runat="server" />
                    <asp:TextBox ID="txtDelivery" Width="199px" runat="server" CssClass="Txt" TextMode ="MultiLine" Height="70px"></asp:TextBox>
                    <asp:Button ID="btnBrowseDel" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                </td>

                <td style="height: 30px; width: 145px;">
                    <b>Template</b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfTemplate" runat="server" />
                    <asp:TextBox ID="txtTemplate" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false"></asp:TextBox>
                    <asp:Button ID="btnBrowseTemp" runat="server" Text="..." CssClass="Btn"  />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 145px;">
                    <b>Valid From<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtValidStart" Width="200px" runat="server" CssClass="Txt" autocomplete="false"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtValidStart" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 145px;">
                    <b>Valid To<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtValidEnd" Width="200px" runat="server" CssClass="Txt" autocomplete="false"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtValidEnd" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" rowspan="3">
                    <b>Description</b>
                </td>
                <td style="width: 316px" rowspan="3">
                    <asp:TextBox ID="txtDescriptionHeader" Width="200px" runat="server" CssClass="Txt" TextMode ="MultiLine" Height="70px"></asp:TextBox>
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
                <td style="width: 145px" >
                    <b>Quantity Per Unit<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 316px" >
                    <asp:TextBox ID="txtQtyPerUnit" Width="120px" runat="server" CssClass="Txt"></asp:TextBox>&nbsp;<b>Piece(s)</b>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbQtyPerUnit" 
                        runat="server" 
                        TargetControlID="txtQtyPerUnit" 
                        FilterType="Numbers, Custom" 
                        ValidChars=",." />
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
                    <asp:TextBox ID="txtQtyUnitPerMonth" Width="120px" runat="server" CssClass="Txt"></asp:TextBox>&nbsp;<b>Unit(s)</b>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbQtyUnitPerMonth" 
                        runat="server" 
                        TargetControlID="txtQtyUnitPerMonth" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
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
                    <asp:TextBox ID="txtQtyPiecePerMonth" Width="120px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>&nbsp;<b>Piece(s)/Month</b>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbQtyPiecePerMonth" 
                        runat="server" 
                        TargetControlID="txtQtyPiecePerMonth" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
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
                    <b>%</b> &nbsp;
                    <asp:TextBox ID="txtMaterialLost" Width="100px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbMaterialLost" 
                        runat="server" 
                        TargetControlID="txtMaterialLost" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>

                <td style="height: 30px; width: 145px;">
                    <b></b>
                </td>
                <td style="height: 30px">
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 145px" >
                    <asp:Button ID="btnSetSpecification" runat="server" Text="Set Specification" CssClass="Btn" />
                </td>
                <td style="width: 145px" >
                    <asp:Button ID="btnResetSpecification" runat="server" Text="Reset Specification" CssClass="Btn" />
                </td>
                <td style="width: 316px" >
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
        <table style="width: 71%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Currency Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtCurrencyName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Currency Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfVRupiahCurrency" runat="server" />
                    <asp:TextBox ID="txtCurrencyCode" Width="159px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnCurrency" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Value Of Rupiah (IDR)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtValueOfRupiah" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender 
                        ID="ftbValueOfRupiah" 
                        runat="server" 
                        TargetControlID="txtValueOfRupiah" 
                        FilterType="Custom, Numbers" 
                        ValidChars=",." />
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Lead Time Production</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtLeadTimeProduction" Width="200px" runat="server" CssClass="Txt"></asp:TextBox><b> Days</b>
                </td>
            </tr>

            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>
            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                </td>
                <td style="width: 313px" >
                    
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px; text-align: right;">
                    <asp:Button ID="btnAddCurrency" runat="server" Text="Add Currency" CssClass="Btn" />
                </td>
            </tr>
        </table>
        <asp:GridView ID="gvCurrency"
            runat="server"
            Width="68%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvCurrency_RowEditing"
            OnRowDeleting="gvCurrency_RowDeleting"
            OnRowDataBound="gvCurrency_RowDataBound">
        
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
    </fieldset>
    <br />
    <br />

    <%--fieldset material cost--%>
    <fieldset>
        <legend>Material Cost</legend>
        <table style="width: 68%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Select Material<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:HiddenField ID="hfMaterial" runat="server" />
                    <asp:TextBox ID="txtMaterialCode" Width="200px" runat="server" CssClass="Txt"  ></asp:TextBox>
                    <asp:Button ID="BtnBrowseMaterial" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Material Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtMaterialName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Consumption (kg or m<sup>2</sup>)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtConsumptionMaterial" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Select Currency</b><font color="#FF0000" size="2"> *</font>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfValueOfRupiahCurrencyMaterial" runat="server" />
                    <asp:TextBox ID="txtCurrencyCodeMaterial" Width="160px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseCurrencyMaterial" runat="server" Text="..." CssClass="Btn" />
                    <asp:HiddenField ID="hfCurrencyNameMaterial" runat="server"/>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Unit Cost (per kg or m<sup>2</sup>)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtUnitCostMaterial" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Amount</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtAmountMaterial" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Local / Import</b>
                </td>
                <td style="width: 313px" >
                    <asp:RadioButtonList runat="server" ID ="rbLocalOrImport" RepeatDirection="Horizontal" AutoPostBack="false">
                        <asp:ListItem Text=" Local"  Value="Local">&nbsp; Local &nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                        <asp:ListItem Text=" Import" Value="Import">&nbsp; Import </asp:ListItem>
                    </asp:RadioButtonList>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Country</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtCountryMaterial" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Amount (Rp)</b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtAmountRupiahMaterial" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtAmountRupiahMaterialFilter" runat="server" TargetControlID="txtAmountRupiahMaterial" 
                                                         FilterType="Numbers, Custom" ValidChars=".," />
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>
            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                </td>
                <td style="width: 313px" >
                    
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px; text-align: right;">
                    <asp:Button ID="btnAddMaterial" runat="server" Text="Add Material" CssClass="Btn" />
                </td>
            </tr>
        </table>

        <asp:GridView ID="gvMaterial"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvMaterial_RowEditing"
            OnRowDeleting="gvMaterial_RowDeleting"
            OnRowDataBound="gvMaterial_RowDataBound">
        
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
    </fieldset>
    <br />
    <br />

    <%--fieldset purchase part--%>
    <fieldset>
        <legend>Purchased Part Cost</legend>
        <table style="width: 68%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Select Purchase Part<font color="#FF0000" size="2"> </font></b>
                </td>
                <td style="width: 313px" >
                    <asp:HiddenField ID="hfPurchasePart" runat="server" />
                    <asp:TextBox ID="txtPurchasePartCode" Width="200px" runat="server" CssClass="Txt"  ></asp:TextBox>
                    <asp:Button ID="btnBrowsePurchasePart" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Purchase Part Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtPurchasePartName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Quantity<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtQtyPurchasePart" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Select Currency</b><font color="#FF0000" size="2"> *</font>
                </td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfValueOfRupiahCurrencyPurchasePart" runat="server" />
                    <asp:TextBox ID="txtCurrencyPurchasePart" Width="160px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseCurrency" runat="server" Text="..." CssClass="Btn" />
                    <asp:HiddenField ID="hfCurrencyNamePurchasePart" runat="server"/>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Unit Cost (per kg or m<sup>2</sup>)<font color="#FF0000" size="2">*</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtUnitCostPurchasePart" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Amount</b><font color="#FF0000" size="2"> *</font>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtAmountPurchasePart" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Country</b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtCountryPurchasePart" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>V / S / N</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtVSN" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Supplier's Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:HiddenField id="hfSupplier" runat="server" /> 
                    <asp:TextBox ID="txtSupplierName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseSupplier" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>
            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                </td>
                <td style="width: 313px" >
                    
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px; text-align: right;">
                    <asp:Button ID="btnAddPurchasePart" runat="server" Text="Add Purchase Part" CssClass="Btn" />
                </td>
            </tr>
        </table>

        <asp:GridView ID="gvPurchasePart"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvPurchasePart_RowEditing"
            OnRowDeleting="gvPurchasePart_RowDeleting"
            OnRowDataBound="gvPurchasePart_RowDataBound"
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
    </fieldset>
    <br />
    <br />

    <%--fieldset manufacturing--%>
    <fieldset>
        <legend>Manufacturing Cost</legend>
        <table style="width: 68%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Process Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtProcessName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Select Machine<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px; width: 225px;">
                    <asp:HiddenField ID="hfMachine" runat="server" />
                    <asp:TextBox ID="txtMachineCode" Width="160px" runat="server" CssClass="Txt"  ></asp:TextBox>
                    <asp:Button ID="btnBrowseMachine" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Machine Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                     <%--get machine name from asset regis--%>
                    <asp:TextBox ID="txtMachineName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>L/T Process<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px; width: 225px;">
                    <asp:TextBox ID="txtLTProcess" Width="114px" runat="server" CssClass="Txt"></asp:TextBox><b> Second/Detik</b>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtLTProcessExtender" runat="server" FilterType="Numbers, Custom"
                                                 TargetControlID="txtLTProcess" ValidChars="." />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Unit (Hour)</b><font color="#FF0000" size="2"> *</font>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtUnitHour" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Unit Cost</b>
                </td>
                <td style="height: 30px; width: 225px;">
                    <asp:TextBox ID="txtUnitCostManufacturing" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtUnitCostManufacturingExt" runat="server" FilterType="Numbers, Custom"
                                                         TargetControlID="txtUnitCostManufacturing" ValidChars="." />
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Amount (RP)</b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtAmountRupiahManufacturing" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtAmountRupiahManufacturingFilter" runat="server" TargetControlID="txtAmountRupiahManufacturing" 
                                                         FilterType="Numbers, Custom" ValidChars=".," />
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Remark</b>
                </td>
                <td style="height: 30px; width: 225px;">
                    <asp:TextBox ID="txtRemarkManufacturing" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td></td><td></td><td></td><td style="width: 225px"></td>
            </tr>
            <tr>
                <td></td><td></td><td></td><td style="width: 225px"></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                </td>
                <td style="width: 313px" >
                    
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px; text-align: right; width: 225px;">
                    <asp:Button ID="btnAddManufacturing" runat="server" Text="Add Manufacturing" CssClass="Btn" />
                </td>
            </tr>
        </table>

        <asp:GridView ID="gvManufacturing"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvManufacturing_RowEditing"
            OnRowDeleting="gvManufacturing_RowDeleting"
            OnRowDataBound="gvManufacturing_RowDataBound">
        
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
    </fieldset>
    <br />
    <br />

    <%--fieldset supplier's tooling--%>
    <fieldset>
        <legend>Supplier's Tooling</legend>
        <table style="width: 68%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Tool<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:RadioButtonList runat="server" ID ="rbToolTS" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbToolTS_SelectedIndexChanged">
                        <asp:ListItem Text=" Dies"  Value="Dies">&nbsp; Dies &nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                        <asp:ListItem Text=" Interest" Value="Interest">&nbsp; Interest </asp:ListItem>
                    </asp:RadioButtonList>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Location</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtLocationTS" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Amount (Rp)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtAmountRupiahTS" Width="200px" runat="server" CssClass="Txt"  ></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Depr Qty (pcs)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtDeprQtyTS" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtDeprQtyTSFilter" runat="server" TargetControlID="txtDeprQtyTS" 
                                                         FilterType="Numbers" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Cost /pcs (Rp)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtCostPcsTS" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtCostPcsTSFilter" runat="server" TargetControlID="txtCostPcsTS" 
                                                         FilterType="Numbers, Custom" ValidChars=".," />
                </td>
            </tr>

            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>
            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                </td>
                <td style="width: 313px" >
                    
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px; text-align: right;">
                    <asp:Button ID="btnAddToolingTS" runat="server" Text="Add Supplier's Tooling" CssClass="Btn" />
                </td>
            </tr>
        </table>

        <asp:GridView ID="gvTS"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvTS_RowEditing"
            OnRowDeleting="gvTS_RowDeleting"
            OnRowDataBound="gvTS_RowDataBound">
        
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

        <table>
            <tr>
                <td><b>Total : </b></td>
                <td> <asp:TextBox ID="txtTotalToolSupplier" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <br />

      <%--fieldset maxfos's tooling--%>
    <fieldset>
        <legend>Maxfos's Tooling</legend>
        <table style="width: 68%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Tool<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:RadioButtonList runat="server" ID ="rbToolTM" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="rbToolTM_SelectedIndexChanged">
                        <asp:ListItem Text=" Dies"  Value="Dies">&nbsp; Dies &nbsp;&nbsp;&nbsp&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                        <asp:ListItem Text=" Interest" Value="Interest">&nbsp; Interest </asp:ListItem>
                    </asp:RadioButtonList>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Location</b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtLocationTM" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Amount (Rp)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtAmountRupiahTM" Width="200px" runat="server" CssClass="Txt"  ></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                    <b>Depr Qty (pcs)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtDeprQtyTM" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtDeprQtyTMFilter" runat="server" TargetControlID="txtDeprQtyTM" 
                                                         FilterType="Numbers" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Cost /pcs (Rp)<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtCostPcsTM" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="txtCostPcsTMFilter" runat="server" TargetControlID="txtCostPcsTM" 
                                                         FilterType="Numbers, Custom" ValidChars=".," />
                </td>
            </tr>

            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>
            <tr>
                <td></td><td></td><td></td><td></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                </td>
                <td style="width: 313px" >
                    
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px; text-align: right;">
                    <asp:Button ID="btnAddToolingTM" runat="server" Text="Add Maxfos's Tooling" CssClass="Btn" />
                </td>
            </tr>
        </table>

        <asp:GridView ID="gvTM"
            runat="server"
            Width="100%"
            ShowFooter="true"
            AutoGenerateColumns="False"
            HorizontalAlign="Center"
            EmptyDataText="No Data Selected"
            OnRowEditing="gvTM_RowEditing"
            OnRowDeleting="gvTM_RowDeleting"
            OnRowDataBound="gvTM_RowDataBound">
        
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
         <table>
            <tr>
                <td><b>Total : </b></td>
                <td> <asp:TextBox ID="txtTotalToolMaxfos" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox></td>
            </tr>
        </table>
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
                    <asp:TextBox ID="txtSmrMaterialCost" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrPurchasePartCost" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrManufacturingCost" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrSubTotal" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrPackingCharge" Width="200px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrOtherSpoilage" Width="200px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrAdminChargePercent" Width="35px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
                    <b>%</b>
                    <asp:TextBox ID="txtSmrAdminCharge" Width="130px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrProfitPercent" Width="35px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
                    <b>%</b>
                    <asp:TextBox ID="txtSmrProfit" Width="130px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrVtoVCost" Width="200px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrVtoVAdminPercent" Width="35px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
                    <b>%</b>
                    <asp:TextBox ID="txtSmrVtoVAdminInput" Width="75px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
                    <asp:TextBox ID="txtSmrVtoVAdminValue" Width="95px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>

                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <b>Supplier's Tooling</b>
                </td>
                <td style="width: 313px" >
                    <asp:TextBox ID="txtSmrSupplierTooling" Width="200px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrTransportationCharge" Width="200px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrTotalPriceBeforeTax" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrStateTax" Width="200px" runat="server" CssClass="Txt" Enabled="true"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrToolingDepreciation" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrCostPlanningPrice" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                    <asp:TextBox ID="txtSmrRounded" Width="200px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>

                <td style="height: 30px; width: 158px;">
                </td>
                <td style="height: 30px">
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <asp:Button ID="bntCountSummary" runat="server" Text="Count All" CssClass="Btn" />
                </td>
                <td style="width: 313px" >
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

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 158px" >
                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
                         <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
                </td>
        </table>

    </fieldset>

</asp:Content>