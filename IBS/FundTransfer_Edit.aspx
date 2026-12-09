<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="FundTransfer_Edit.aspx.vb" Inherits="IBS.FundTransfer_Edit" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupCurrency(ctrl1, ctrl2) {
            window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }
        function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }
        function OpenPopupCOAPlant(ctrl1, ctrl2) {
            window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCOAValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>
    <h2>FInance & Accounting - Fund Transfer - Edit</h2>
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
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Fund Transfer Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtftcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px">[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">

                <td width="150px"><b>Fund Transfer Date<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:TextBox ID="txtFundDate" MaxLength="50" Width="250px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                        TargetControlID="txtFundDate" />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 70px"><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantTransfer" runat="server" />
                            <asp:TextBox ID="txtplanttransfer" Width="297px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnPlantTransfer" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Type Fund Transfer<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 237px">
                    <asp:RadioButtonList runat="server" ID="rbtype" RepeatDirection="Horizontal" AutoPostBack="true">
                        <asp:ListItem Text="Cash" Selected="True" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Transfer" Value="2"></asp:ListItem>
                        <%--  <asp:ListItem Text="Giro" Value="3"></asp:ListItem>--%>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">

                <td width="150px"><b>Document Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:TextBox ID="txtdocumentno" MaxLength="50" Width="250px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px" style="height: 30px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                        MaxLength="200" CssClass="Txt"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>

    <asp:Panel ID="pnlDetail" runat="server">
        <fieldset>
            <legend>Detail</legend>
            <br />
            <table width="100%">
                <tr>

                    <td style="width: 112px" class="style1"><b>Type</b></td>
                    <td style="width: 155px">
                        <asp:DropDownList ID="cmbSourceDestination" runat="server"
                            CssClass="comboBox" Width="200px">
                            <asp:ListItem Value="1">Debit</asp:ListItem>
                            <asp:ListItem Value="2">Credit</asp:ListItem>
                        </asp:DropDownList>
                    </td>

                    <td style="width: 70px"><b>Currency <font color="#FF0000" size="2">*</font></b></td>

                    <td>
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hfCurrencyTransfer" runat="server" />
                                <asp:TextBox ID="txtcurrencytransfer" Width="297px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnCurrencyTransfer" runat="server" Text="..." CssClass="Btn" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>
                </tr>
                <tr>
                    <td style="width: 112px" class="style1"><b>Bank<font color="#FF0000" size="2">*</font></b> </td>
                    <td>
                        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                            <ContentTemplate>
                                <asp:HiddenField ID="hfBankTransfer" runat="server" />
                                <asp:TextBox ID="txtbanktransfer" Width="297px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnBankTransfer" runat="server" Text="..." CssClass="Btn" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </td>

                    <td style="width: 112px" class="style1"><b>Rate <font color="#FF0000" size="2">*</font></b></td>
                    <td style="width: 155px">
                        <asp:TextBox ID="txtRate" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                            TargetControlID="txtRate" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr>

                    <td style="width: 70px"><b>Amount <font color="#FF0000" size="2">*</font></b></td>
                    <td style="width: 399px">
                        <asp:TextBox ID="txtAmount" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="ftbAmount" runat="server" TargetControlID="txtAmount"
                            FilterType="Custom, Numbers" ValidChars=",." />
                    </td>

                    <td style="width: 70px"><b>Total Amount <font color="#FF0000" size="2">*</font></b></td>
                    <td style="width: 399px">
                        <asp:TextBox ID="txttotal" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txttotal"
                            FilterType="Custom, Numbers" ValidChars=",." />
                    </td>
                </tr>
                <%--<tr>
                <td style="width: 112px; height: 48px;" class="style1"><b>Total Amount <font color="#FF0000" size="2">*</font></b></td>
                <td style="width: 155px; height: 48px;">
                    <asp:TextBox ID="txttotal" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txttotal" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
                </tr>--%>
                <tr>
                    <td colspan="4">
                        <asp:Button ID="btnAddFund" runat="server" Text="Add Detail" CssClass="Btn" />
                    </td>
                </tr>
            </table>
            <br />
            <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                <asp:GridView ID="gvFund" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                    HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvFund_RowEditing"
                    OnRowDeleting="gvFund_RowDeleting" OnRowDataBound="gvFund_RowDataBound">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvFund" ItemStyle-Width="30px"
                            ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Type" ItemStyle-CssClass="gvFund"
                            ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblType" runat="server"></asp:Label>
                                <%--<asp:Label ID="lblType" runat="server" Text='<%# Bind("Type")  %>'></asp:Label>--%>
                            </ItemTemplate>
                            <ItemStyle CssClass="gvFund" Width="100px"></ItemStyle>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvFund" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPlant" runat="server" Text='<%# Bind("FkPlant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvFund" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Bank" ItemStyle-CssClass="gvFund"
                            ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfcoa" runat="server" Value='<%# Eval("FkBank") %>' />
                                <asp:Label ID="lblCOA" runat="server" Text='<%# Bind("COAName") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="gvFund" Width="200px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Currency" ItemStyle-CssClass="gvFund"
                            ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:HiddenField ID="hfcurrency" runat="server" Value='<%# Eval("FkCurrency") %>' />
                                <asp:Label ID="lblcurrency" runat="server" Text='<%# Bind("CurrencyCode") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="gvFund" Width="100px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Rate" ItemStyle-CssClass="gvFund"
                            ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblrate" runat="server" Text='<%# Bind("Rate") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="gvFund" Width="100px" HorizontalAlign="Right"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Amount" ItemStyle-CssClass="gvFund"
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblamount" runat="server" Text='<%# Bind("Amount", "{0:0,0}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="gvFund" Width="150px" HorizontalAlign="Right"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Amount" ItemStyle-CssClass="GridView2"
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lbltotal" runat="server" Text='<%# Bind("TotalAmount", "{0:0,0}") %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="gvFund" Width="150px" HorizontalAlign="Right"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField FooterStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True"
                                    CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="50px"></ItemStyle>
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center" ItemStyle-Width="50px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                    Text="Delete"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="50px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="PkId" ItemStyle-CssClass="gvFund" ItemStyle-Width="50px" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblPk_TrFundTransferDetail" runat="server" Text='<%# Bind("Pk_TrFundTransferDetail", "{0:0}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </asp:Panel>
        </fieldset>
    </asp:Panel>

    <br />
    <asp:Button ID="btnEdit" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

