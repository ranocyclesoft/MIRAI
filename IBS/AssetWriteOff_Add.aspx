<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetWriteOff_Add.aspx.vb" Inherits="IBS.AssetMriteOff_Add" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupFixedAssetWO(ctrl1, ctrl2) {
            window.open("PopUp/PopFixedAssetWO.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getFixedAssetWOValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }

        function OpenPopupFixedAssetTradeOut(ctrl1, ctrl2) {
            window.open("PopUp/PopFixedAssetTradeOut.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getFixedAssetTradeOutValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }

        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupPlant(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }

        //function OpenPopupCustomer(ctrl1, ctrl2, ctrl3,ctrl6,ctrl7) {
        //    window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl6=" + ctrl6,+ "&ctrl7=" + ctrl7, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        //    return false;
        //}

        //function getCustomerValue(ctrl1, ctrl2, ctrl3, ctrl6, ctrl7, val1, val2, val3, val6, val7) {
        //    document.getElementById(ctrl1).value = val1;
        //    document.getElementById(ctrl2).value = val2;
        //    document.getElementById(ctrl3).value = val3;
        //    document.getElementById(ctrl6).value = val6;
        //    document.getElementById(ctrl7).value = val7;
        //    __doPostBack(ctrl7, '');
        //}
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }
        function OpenPopupCustomerContactSales(ctrl1, ctrl2) {
            window.open("PopUp/PopCustomerContactSales.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function getCustomerContactSalesValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }

        function OpenPopupCOA(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCOAValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }

    </script>
    <h2>Finance & Accounting - Asset Write Off - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PnlWriteOff" runat="server" Width="100%">
                <fieldset>
                    <legend>Write Off</legend>
                    <br />
                    <table width="100%">
                        <tr style="height: 30px; vertical-align: middle;">

                            <td style="width: 185px"><b>Write Off Code</b></td>
                            <td>
                                <asp:Label ID="lblWriteOffCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px">[Auto Generate By System]</asp:Label>
                            </td>
                        </tr>


                        <tr style="vertical-align: middle;">

                            <td style="width: 185px; height: 30px;">
                                <b>Write Off Date</b>
                            </td>
                            <td style="height: 30px">
                                <asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td>
                                <b>Type </b>
                            </td>
                            <td style="height: 32px">
                                <asp:DropDownList ID="ddlWriteOffType" runat="server" CssClass="comboBox"
                                    Width="190px" AutoPostBack="true">
                                    <asp:ListItem Value="Disposal">Disposal</asp:ListItem>
                                    <asp:ListItem Value="Trade">Trade</asp:ListItem>
                                    <asp:ListItem Value="Sales">Sales</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>

                    </table>
                    <br />
                </fieldset>
            </asp:Panel>


            <asp:Panel ID="PnlDisposal" runat="server">
                <fieldset>
                    <legend>Asset Disposal</legend>
                    <br />
                    <table width="100%">


                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 200px" class="style1"><b>Employee Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfEmployeeDisposal" runat="server" />
                                        <asp:TextBox ID="txtEmployeeDisposal" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseEmployeeDisposal" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 200px" class="style1"><b>Employee Name</b></td>
                            <td>
                                <asp:TextBox ID="txtEmployeeNameDisposal" Width="400px" Enabled="false"
                                    runat="server" CssClass="Txt"></asp:TextBox></td>
                        </tr>


                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 180px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                            <td>
                                <asp:TextBox ID="txtDescriptionDisposal" Width="400px" runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine"></asp:TextBox></td>
                        </tr>


                    </table>
                    <fieldset>

                        <legend>Asset Disposal Detail</legend>
                        <br />
                        <table width="100%">

                            <tr style="height: 30px; vertical-align: middle">
                                <td style="width: 185px">
                                    <b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b>
                                </td>
                                <td>
                                    <asp:HiddenField ID="hfFADisposal" runat="server" />
                                    <asp:TextBox ID="txtFADisposalCode" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                    <asp:Button ID="btnBrowseFADisposal" runat="server" Text="..."
                                        CssClass="Btn" />
                                </td>
                            </tr>

                            <tr style="vertical-align: middle;">
                                <td style="width: 256px; height: 30px;" class="style1"><b>Fixed Asset Name</b></td>
                                <td style="height: 30px">
                                    <asp:Label ID="lblFADisposalName" CssClass="LblNoWidth" runat="server" Width="180px">[Fixed Asset Name]</asp:Label>
                                </td>
                            </tr>

                            <tr style="height: 30px; vertical-align: middle;">
                                <td style="width: 256px" class="style1"><b>Plant</b></td>
                                <td>
                                    <asp:Label ID="lblFADisposalBranch" CssClass="LblNoWidth" runat="server" Width="180px">[Plant]</asp:Label>
                                </td>
                            </tr>

                            <tr style="height: 30px; vertical-align: middle;">
                                <td style="width: 256px" class="style1"><b>Asset Price</b></td>
                                <td>
                                    <asp:Label ID="lblFADisposalPrice" CssClass="LblNoWidth" runat="server" Width="180px">[Asset Price]</asp:Label>
                                </td>
                            </tr>

                            <tr style="height: 30px; vertical-align: middle;">
                                <td style="width: 256px" class="style1"><b>Residue Value</b></td>
                                <td>
                                    <asp:Label ID="lblFADisposalResidueValue" CssClass="LblNoWidth" runat="server" Width="180px">[Residue Value]</asp:Label>
                                </td>
                            </tr>

                            <tr style="height: 30px; vertical-align: middle;">
                                <td style="width: 256px" class="style1"><b>Book Value</b></td>
                                <td>
                                    <asp:Label ID="lblFADisposalBookValue" CssClass="LblNoWidth" runat="server" Width="180px">[Book Value]</asp:Label>
                                </td>
                            </tr>


                            <tr style="height: 30px; vertical-align: middle;">
                                <td width="25%"></td>
                                <td width="75%" colspan="3">
                                    <asp:Button ID="btnAddDisposal" runat="server" Text="Add Asset Disposal" CssClass="Btn" />
                                </td>
                            </tr>

                        </table>
                        <br />
                        <asp:GridView ID="gvDisposal" runat="server" Width="100%" ShowFooter="True"
                            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
                            OnRowDeleting="gvDisposal_RowDeleting"
                            OnRowDataBound="gvDisposal_RowDataBound">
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

                                <asp:TemplateField HeaderText="Fixed Asset Code" ItemStyle-CssClass="gvItem"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfFADisposalOut" runat="server" Value='<%# Eval("Fk_TrAssetRegistration") %>' />
                                        <asp:Label ID="lblFADisposalOut" runat="server" Text='<%# Bind("AssetDisposalCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvItem"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalName" runat="server" Text='<%# Bind("AssetDisposalName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvItem"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalPlant" runat="server" Text='<%# Bind("AssetDisposalPlant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalPrice" runat="server" Text='<%# Bind("AssetDisposalPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Residue Value" ItemStyle-CssClass="gvItem"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalResidueValue" runat="server" Text='<%# Bind("AssetDisposalResidueValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Book Value" ItemStyle-CssClass="gvItem"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFADisposalBookValue" runat="server" Text='<%# Bind("AssetDispsoalBookValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </fieldset>

                    <br />
            </asp:Panel>



            <asp:Panel ID="pnlTrade" runat="server" Visible="false">
                <fieldset>
                    <legend>Asset Trade</legend>
                    <br />
                    <table width="100%">



                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Employee Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfEmployeeTrade" runat="server" />
                                        <asp:TextBox ID="txtEmployeeTrade" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseEmployeeTrade" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Employee Name</b></td>
                            <td>
                                <asp:TextBox ID="txtEmployeeNameTrade" Width="400px" Enabled="false"
                                    runat="server" CssClass="Txt"></asp:TextBox></td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfCOATrade" runat="server" />
                                        <asp:TextBox ID="txtCOATrade" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseCOATrade" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px"><b>COA Name</b></td>
                            <td>
                                <asp:TextBox ID="txtCOANameTrade" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle">
                            <td style="width: 185px">
                                <b>Supplier Name<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfSupplierName" runat="server" />
                                <asp:TextBox ID="txtSupplierName" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseSupplierName" runat="server" Text="..."
                                    CssClass="Btn" />
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 185px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                            <td>
                                <asp:TextBox ID="txtDescriptionTrade" Width="650px" runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine"></asp:TextBox></td>
                        </tr>

                    </table>

                </fieldset>
                <fieldset>
                    <legend>Asset Trade Out</legend>
                    <br />
                    <table width="100%">

                        <tr style="height: 30px; vertical-align: middle">
                            <td style="width: 185px">
                                <b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfFATradeOut" runat="server" />
                                <asp:TextBox ID="txtFATradeCodeOut" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseFATradeOut" runat="server" Text="..."
                                    CssClass="Btn" />
                            </td>
                        </tr>

                        <tr style="vertical-align: middle;">
                            <td style="width: 256px; height: 30px;" class="style1"><b>Fixed Asset Name</b></td>
                            <td style="height: 30px">
                                <asp:Label ID="lblFATradeNameOut" CssClass="LblNoWidth" runat="server" Width="180px">[Fixed Asset Name]</asp:Label>
                            </td>
                        </tr>

                        <tr style="vertical-align: middle;">
                            <td style="width: 256px; height: 30px;" class="style1"><b>Date</b></td>
                            <td style="height: 30px">
                                <asp:Label ID="lblTradeOutDate" CssClass="LblNoWidth" runat="server" Width="180px">[Date]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Plant</b></td>
                            <td>
                                <asp:Label ID="lblTradeOutPlant" CssClass="LblNoWidth" runat="server" Width="180px">[Plant]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Category</b></td>
                            <td>
                                <asp:Label ID="lblTradeOutCategory" CssClass="LblNoWidth" runat="server" Width="180px">[Category]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Price</b></td>
                            <td>
                                <asp:Label ID="lblTradeOutPrice" CssClass="LblNoWidth" runat="server" Width="180px">[Price]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Durability</b></td>
                            <td>
                                <asp:Label ID="lblTradeOutDurability" CssClass="LblNoWidth" runat="server" Width="180px">[Durability]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Residue Value</b></td>
                            <td>
                                <asp:Label ID="lblTradeOutResidueValue" CssClass="LblNoWidth" runat="server" Width="180px">[Residue Value]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Book Value</b></td>
                            <td>
                                <asp:Label ID="lblTradeOutBookValue" CssClass="LblNoWidth" runat="server" Width="180px">[Book Value]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="25%"></td>
                            <td width="75%" colspan="3">
                                <asp:Button ID="btnAddTradeOut" runat="server" Text="Add Asset Trade Out" CssClass="Btn" />
                            </td>
                        </tr>

                    </table>
                    <br />
                    <asp:GridView ID="gvTradeOut" runat="server" Width="100%" ShowFooter="True"
                        AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
                        OnRowDeleting="gvTradeOut_RowDeleting"
                        OnRowDataBound="gvTradeOut_RowDataBound">
                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                        <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                        <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                        <Columns>
                            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvTradeOut" ItemStyle-Width="30px"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fixed Asset Code" ItemStyle-CssClass="gvTradeOut"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfFATradeOut" runat="server" Value='<%# Eval("Fk_TrAssetRegistration") %>' />
                                    <asp:Label ID="lblFATradeOut" runat="server" Text='<%# Bind("AssetTradeOutCode") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvTradeIn"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeOutName" runat="server" Text='<%# Bind("AssetTradeOutName") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Date" ItemStyle-CssClass="gvTradeIn"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeOutDate" runat="server" Text='<%# Bind("AssetTradeOutDate") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeOutPlant" runat="server" Text='<%# Bind("TradeOutPlant") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Category" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeOutCategory" runat="server" Text='<%# Bind("AssetTradeOutCategory") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeOutPrice" runat="server" Text='<%# Bind("AssetTradeOutPrice") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Durability" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeOutDurability" runat="server" Text='<%# Bind("AssetTradeOutDurability") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Residue Value" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFATradeOutResidueValue" runat="server" Text='<%# Bind("AssetTradeOutResidueValue") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Book Value" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFATradeOutBookValue" runat="server" Text='<%# Bind("AssetTradeOutBookValue") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                        Text="Delete"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </fieldset>

                <table width="70%">
                    <tr style="height: 30px; vertical-align: middle; font-family: Arial">
                        <td style="width: 220px" class="style2"><b>Total Asset Trade Out Value</b></td>
                        <td class="style1" style="width: 15px">&nbsp; :</td>
                        <td>
                            <asp:Label ID="lblTotalTradeOutValue" runat="server" CssClass="LblNoWidth"
                                Height="16px"></asp:Label></td>
                    </tr>

                    <tr style="vertical-align: middle; font-family: Arial">
                        <td style="width: 220px; height: 30px;" class="style2"><b>Total Asset Trade Out Residue Value </b></td>
                        <td class="style1" style="width: 15px;">&nbsp; :</td>
                        <td style="height: 30px">
                            <asp:Label ID="lblTotalTradeOutResidueValue" runat="server" CssClass="LblNoWidth"
                                Height="16px"></asp:Label></td>
                    </tr>


                    <tr style="height: 30px; vertical-align: middle; font-family: Arial">
                        <td style="width: 220px" class="style2"><b>Total Asset Trade Out Book Value </b></td>
                        <td class="style1" style="width: 15px">&nbsp; :</td>
                        <td>
                            <asp:Label ID="lblTotalTradeOutBookValue" runat="server" CssClass="LblNoWidth"
                                Height="16px"></asp:Label></td>
                    </tr>

                </table>

                <br />

                <fieldset>
                    <legend>Asset Trade In</legend>
                    <br />
                    <table width="100%">

                        <tr style="vertical-align: middle;">
                            <td style="width: 256px; height: 30px;" class="style1"><b>Fixed Asset Name <font color="#FF0000" size="2">*</font></b></td>
                            <td style="height: 30px">
                                <asp:TextBox ID="txtFATradeNameIn" Width="400px"
                                    runat="server" CssClass="Txt"></asp:TextBox></td>
                        </tr>

                        <tr style="vertical-align: middle;">

                            <td style="width: 185px; height: 30px;">
                                <b>Trade Date</b>
                            </td>
                            <td style="height: 30px">
                                <asp:Label ID="lblTradeInDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;" runat="server">
                            <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfTradeInPlant" runat="server" />
                                        <asp:TextBox ID="txtTradeInplant" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseTradeInPlant" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>


                        <tr style="vertical-align: middle;">
                            <td style="width: 256px; height: 30px;" class="style1"><b>Category </b></td>
                            <td style="height: 30px">
                                <asp:DropDownList ID="ddlTradeInCategory" runat="server" AutoPostBack="true"
                                    CssClass="comboBox" TabIndex="1" Width="150px">
                                    <asp:ListItem Value="--Select Category--">--Select Category--</asp:ListItem>
                                    <asp:ListItem Value="Boiler">Boiler</asp:ListItem>
                                    <asp:ListItem Value="Factory Machine">Factory Machine</asp:ListItem>
                                    <asp:ListItem Value="Machine & Boiler Equipment">Machine & Boiler Equipment</asp:ListItem>
                                    <asp:ListItem Value="Factory Equipment">Factory Equipment</asp:ListItem>
                                    <asp:ListItem Value="Factory Tools">Factory Tools</asp:ListItem>
                                    <asp:ListItem Value="Office Inventory">Office Inventory</asp:ListItem>
                                    <asp:ListItem Value="Factory Inventory">Factory Inventory</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Price <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtTradeInPrice" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtTradeInPrice"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>

                        <tr>
                            <td style="height: 30px">
                                <b>Durability <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtTradeInDurability" Width="75px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTradeInDurability"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                                &nbsp;Month</td>
                        </tr>


                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="25%"></td>
                            <td width="75%" colspan="3">
                                <asp:Button ID="btnAddTradeIn" runat="server" Text="Add Asset Trade In" CssClass="Btn" />
                            </td>
                        </tr>

                    </table>
                    <br />
                    <asp:GridView ID="gvTradeIn" runat="server" Width="100%" ShowFooter="True"
                        AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
                        OnRowEditing="gvTradeIn_RowEditing" OnRowDeleting="gvTradeIn_RowDeleting"
                        OnRowDataBound="gvTradeIn_RowDataBound">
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



                            <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeInName" runat="server" Text='<%# Bind("AssetTradeInName") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Date" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeInDate" runat="server" Text='<%# Bind("AssetTradeInDate") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfTradeInPlant" runat="server" Value='<%# Eval("Fk_MsPlant") %>' />
                                    <asp:Label ID="lblTradeInPlant" runat="server" Text='<%# Bind("TradeInPlant") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Category" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeInCategory" runat="server" Text='<%# Bind("AssetTradeInCategory") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeInPrice" runat="server" Text='<%# Bind("AssetTradeInPrice") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Durability" ItemStyle-CssClass="gvTradeIn"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblTradeInDurability" runat="server" Text='<%# Bind("AssetTradeInDurability") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField FooterStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True"
                                        CommandName="Edit" Text="Edit"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                        Text="Delete"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </fieldset>

                <table width="70%">
                    <tr style="height: 30px; vertical-align: middle; font-family: Arial">
                        <td style="width: 220px" class="style2"><b>Total Asset Trade In Value</b></td>
                        <td class="style1" style="width: 15px">&nbsp; :</td>
                        <td>
                            <asp:Label ID="lblTotalTradeInValue" runat="server" CssClass="LblNoWidth"
                                Height="16px"></asp:Label></td>
                    </tr>

                </table>

            </asp:Panel>

            <asp:Panel ID="pnlSales" runat="server" Visible="false">
                <fieldset>
                    <legend>Asset Sales</legend>
                    <br />
                    <table width="100%">

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Employee Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfEmployeeSales" runat="server" />
                                        <asp:TextBox ID="txtEmployeeSales" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseEmployeeSales" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Employee Name</b></td>
                            <td>
                                <asp:TextBox ID="txtEmployeeNameSales" Width="400px" Enabled="false"
                                    runat="server" CssClass="Txt"></asp:TextBox></td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfCOASales" runat="server" />
                                        <asp:TextBox ID="txtCOASales" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseCOASales" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px"><b>COA Name</b></td>
                            <td>
                                <asp:TextBox ID="txtCOANameSales" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px">
                                <b>Customer Code <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfCustomerCode" runat="server" />
                                <asp:TextBox ID="txtCustomerCode" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                                <asp:Button ID="btnBrowseCustomer" runat="server" CssClass="Btn" Text="..." />
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px">
                                <b>Customer Name</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCustomerName" runat="server" CssClass="Txt" Enabled="False" Width="400px"></asp:TextBox>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px">
                                <b>Customer Contact Name </b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfCustomerContact" runat="server" />
                                <asp:TextBox ID="txtCustomerContact" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                                <asp:Button ID="btnBrowseCustomerContact" runat="server" CssClass="Btn" Text="..." />
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px">
                                <b>Mobile</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtMobile" runat="server" CssClass="Txt" Enabled="False" Width="100px"></asp:TextBox>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 185px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                            <td>
                                <asp:TextBox ID="txtDescriptionSales" Width="650px" runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine"></asp:TextBox></td>
                        </tr>

                    </table>

                </fieldset>

                <br />

                <fieldset>
                    <legend>Asset Sales Detail</legend>
                    <br />
                    <table width="100%">

                        <tr style="height: 30px; vertical-align: middle">
                            <td style="width: 185px">
                                <b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfFASales" runat="server" />
                                <asp:TextBox ID="txtFASalesCode" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseFASales" runat="server" Text="..."
                                    CssClass="Btn" />
                            </td>
                        </tr>

                        <tr style="vertical-align: middle;">
                            <td style="width: 256px; height: 30px;" class="style1"><b>Fixed Asset Name</b></td>
                            <td style="height: 30px">
                                <asp:Label ID="lblFASalesName" CssClass="LblNoWidth" runat="server" Width="180px">[Fixed Asset Name]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Plant</b></td>
                            <td>
                                <asp:Label ID="lblFASalesBranch" CssClass="LblNoWidth" runat="server" Width="180px">[Plant]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Asset Price</b></td>
                            <td>
                                <asp:Label ID="lblFASalesPrice" CssClass="LblNoWidth" runat="server" Width="180px">[Asset Price]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Residue Value</b></td>
                            <td>
                                <asp:Label ID="lblFASalesResidueValue" CssClass="LblNoWidth" runat="server" Width="180px">[Residue Value]</asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Book Value</b></td>
                            <td>
                                <asp:Label ID="lblFASalesBookValue" CssClass="LblNoWidth" runat="server" Width="180px">[Book Value]</asp:Label>
                            </td>
                        </tr>

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Sub Total<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtSubTotal" Width="120px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbSubTotal" runat="server" TargetControlID="txtSubTotal"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>PPN</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPPN" Width="40px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FtbPPN" runat="server" TargetControlID="txtPPN"
                                    FilterType="Custom, Numbers" />

                                &nbsp;%</td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Grand Total</b>
                            </td>
                            <td>
                                <asp:Label ID="lblTotal" runat="server" CssClass="LblNoWidth"> </asp:Label>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="25%"></td>
                            <td width="75%" colspan="3">
                                <asp:Button ID="btnAddSales" runat="server" Text="Add Asset Sales" CssClass="Btn" />
                            </td>
                        </tr>

                    </table>

                    <br />
                    <asp:GridView ID="gvSales" runat="server" Width="100%" ShowFooter="True"
                        AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
                        OnRowEditing="gvSales_RowEditing" OnRowDeleting="gvSales_RowDeleting"
                        OnRowDataBound="gvSales_RowDataBound">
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

                            <asp:TemplateField HeaderText="Fixed Asset Code" ItemStyle-CssClass="gvTradeOut"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfFASales" runat="server" Value='<%# Eval("Fk_TrAssetRegistration") %>' />
                                    <asp:Label ID="lblFASalesCode" runat="server" Text='<%# Bind("AssetSalesCode") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Fixed Asset Name" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFASalesName" runat="server" Text='<%# Bind("AssetSalesName") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFASalesPlant" runat="server" Text='<%# Bind("AssetSalesPlant") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFASalesPrice" runat="server" Text='<%# Bind("AssetSalesPrice") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Residue Value" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFASalesResidueValue" runat="server" Text='<%# Bind("AssetSalesResidueValue") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Book Value" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblFASalesBookValue" runat="server" Text='<%# Bind("AssetSalesBookValue") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Sub Total" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblSubTotal" runat="server" Text='<%# Bind("Subtotal_AssetSales") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="PPN" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblPPN" runat="server" Text='<%# Bind("PPN_AssetSales") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Grand Total" ItemStyle-CssClass="gvItem"
                                ItemStyle-Width="250px">
                                <ItemTemplate>
                                    <asp:Label ID="lblGrandTotal" runat="server" Text='<%# Bind("GrandTotal_AssetSales") %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                            </asp:TemplateField>

                            <asp:TemplateField FooterStyle-HorizontalAlign="Center"
                                ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True"
                                        CommandName="Edit" Text="Edit"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center"></ItemStyle>
                            </asp:TemplateField>
                            <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                        Text="Delete"></asp:LinkButton>
                                </ItemTemplate>
                                <FooterStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </fieldset>

            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
