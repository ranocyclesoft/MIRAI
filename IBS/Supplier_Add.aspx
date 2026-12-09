<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Supplier_Add.aspx.vb" Inherits="IBS.Supplier_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
    function OpenPopupBank(ctrl1, ctrl2) {
        window.open("PopUp/PopBank.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBankValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function OpenPopupCurrency(ctrl1, ctrl2) {
        window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function OpenPopupBranchNew(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopBranchNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }
    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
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

    function blockSpecialChar(e) {
        var k = e.keyCode;
        return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
    }
    </script>
    <h2>Parameter - Supplier - New</h2>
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
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Supplier Code</b></td>
                <td>
                            <asp:Label ID="txtSupplierCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Supplier Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSupplierName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
           <%-- <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Supplier Type<font color="#FF0000" size="2">*</font></b></td>
               <td> 
                   <asp:DropDownList ID="ddlSupType" runat="server">
                       <asp:ListItem>Raw Material</asp:ListItem>
                       <asp:ListItem>Supporting Material</asp:ListItem>
                       <asp:ListItem>Fixed Asset</asp:ListItem>
                       <asp:ListItem>Others</asp:ListItem>
                   </asp:DropDownList>
                </td>
                </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>COA<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOASupplier" runat="server" />
                            <asp:TextBox ID="txtCoaSupplier" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>                                                  
                            <asp:Button ID="btnBrowseCoaSupplier" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Address<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtaddress" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>RT</b></td>
                <td><asp:TextBox ID="txtrt" Width="67px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>RW</b></td>
                <td><asp:TextBox ID="txtrw" Width="67px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Phone</b></td>
                <td><asp:TextBox ID="txtphone" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                    TargetControlID ="txtphone" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Fax</b></td>
                <td><asp:TextBox ID="txtfax" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                    TargetControlID ="txtfax" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Website</b></td>
                <td><asp:TextBox ID="txtwebsite" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Email</b></td>
                <td><asp:TextBox ID="txtemail" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>NPWP No</b></td>
                <td>
                    <asp:TextBox ID="txtNoNPWP" runat="server" CssClass="Txt" Width="25px"  MaxLength="2"></asp:TextBox>

                            <asp:Label ID="lblNPWP" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP1" runat="server" CssClass="Txt" Width="33px"  MaxLength="3"></asp:TextBox>

                            <asp:Label ID="lblNPWP1" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP2" runat="server" CssClass="Txt" Width="33px"  MaxLength="3"></asp:TextBox>

                            <asp:Label ID="lblNPWP2" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP3" runat="server" CssClass="Txt" Width="16px"  MaxLength="1"></asp:TextBox>

                            <asp:Label ID="lblNPWP3" runat="server" Text="-"></asp:Label>

                            <asp:TextBox ID="txtNoNPWP4" runat="server" CssClass="Txt" Width="33px"  MaxLength="3"></asp:TextBox>

                            <asp:Label ID="lblNPWP4" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP5" runat="server" CssClass="Txt" Width="33px"  MaxLength="3"></asp:TextBox>

                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender26" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP1" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender27" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP2" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender28" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP3" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender29" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP4" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender30" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP5" />

                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                 <td width="150px"><b>NPWP Name</b></td>
                <td><asp:TextBox ID="TxtNPWPName" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>NPWP Address</b></td>
                <td style="height: 30px"><asp:TextBox ID="txtNPWPAddress" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
                <tr>
            <td>
                <b>NIK </b></td>
            <td>
                <asp:TextBox ID="txtNikSupplier" runat="server" CssClass="Txt" Width="400px"></asp:TextBox></td>
            </tr>
                <tr>
            <td>
                <b>Payment Term <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:DropDownList ID="ddlPaymentTerm" runat="server" Width="215px" AutoPostBack="true">
                    <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                    <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                    <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                    <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                    </asp:DropDownList>
                       </td>
            </tr>
                <tr id="trDay" style ="height:30px;vertical-align:middle;" runat="server" visible="false">
                <td width="150px"><b>Term Days<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtdays" Width="57px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                    TargetControlID ="txtdays" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
        </table>
        </fieldset>
        <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Account</legend>
                    <br />
                    <table width="100%">
                        
                            <tr>
                            <td style="width: 127px">
                                <b>Bank<font color="#FF0000" size="2"></font></b>
                            </td>
                            <td style="width: 234px">
                                <asp:HiddenField ID="hfBank" runat="server" />
                                <asp:TextBox ID="txtbank" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseBank" runat="server" Text="..." 
                                CssClass="Btn" />
                            </td>
                            <td style="width: 127px">
                                <b>Account Name<font color="#FF0000" size="2"></font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtAccountName" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            </td>

                        </tr>
                        <tr>
                            <td style="width: 127px">
                                <b>Account No<font color="#FF0000" size="2"></font></b>
                            </td>
                            <td style="width: 234px">
                                <asp:TextBox ID="txtAccountNo" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID ="txtAccountNo" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </td>
                            
                            <td style="width: 127px">
                                <b>Branch</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtBranch" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            </td>
                            </tr>
                            <tr>
                            <td style="width: 127px">
                                <b>Currency<font color="#FF0000" size="2"></font></b>
                            </td>
                            <td style="width: 234px">
                                <asp:HiddenField ID="hfCurrency" runat="server" />
                                <asp:TextBox ID="txtcurrency" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseCurrency" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
                            </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddSup" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvSupAcc" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvSupAcc_RowEditing"
                            OnRowDeleting="gvSupAcc_RowDeleting" OnRowDataBound="gvSupAcc_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvSupAcc" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvSupAcc" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bank" ItemStyle-CssClass="gvSupAcc" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBank" runat="server" Text='<%# Bind("BankName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSupAcc" Width="250px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account No" ItemStyle-CssClass="gvSupAcc" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAccountNo" runat="server" Text='<%# Bind("AccountNo") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSupAcc" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account Name" ItemStyle-CssClass="gvSupAcc" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAccountName" runat="server" Text='<%# Bind("AccountName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSupAcc" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Branch" ItemStyle-CssClass="gvSupAcc" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblBranch" runat="server" Text='<%# Bind("Branch") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSupAcc" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Currency" ItemStyle-CssClass="gvSupAcc" 
                                    ItemStyle-Width="250px">
                                <ItemTemplate>
                                        <asp:Label ID="lblCurrency" runat="server" Text='<%# Bind("Fk_MsCurrency") %>'></asp:Label>
                                    </ItemTemplate>
                                 <ItemStyle CssClass="gvSupAcc" Width="250px"></ItemStyle>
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
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
            <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Contact</legend>
                    <br />
                    <table width="100%">
                        <tr>
                            <td style="width: 127px">
                                <b>Name<font color="#FF0000" size="2"></font></b>
                            </td>
                            <td style="width: 226px">
                            <asp:TextBox ID="TxtContactName" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            </td>
                            <td style="width: 127px">
                                <b>Phone</b>
                            </td>
                            <td>
                            <asp:TextBox ID="txtPhone1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                            TargetControlID ="txtPhone1" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </td>
                            </tr>
                            <tr>
                            <td style="width: 127px">
                                <b>Position</b>
                            </td>
                            <td style="width: 226px">
                                <asp:TextBox ID="txtposition" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                            </td>
                            <td style="width: 127px">
                                <b>Fax</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtFax1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            </tr>

                        <tr>
                            <td style="width: 127px">
                                <b>Mobile<font color="#FF0000" size="2"></font></b>
                            </td>
                            <td style="width: 226px">
                                <asp:TextBox ID="txtMobile" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                            TargetControlID ="txtMobile" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </td>
                            <td style="width: 127px">
                                <b>Email</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtEmail1" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                            </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnAddContSup" runat="server" CssClass="Btn" 
                                        Text="Add Detail" />
                                </td>
                            </tr>
                    </table>
                    <br />
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvSuppCon" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvSuppCon_RowEditing"
                            OnRowDeleting="gvSuppCon_RowDeleting" OnRowDataBound="gvSuppCon_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GridView1" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvSuppCon" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Contact" ItemStyle-CssClass="gvSuppCon" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblContactName" runat="server" Text='<%# Bind("ContactName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSuppCon" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPosition" runat="server" Text='<%# Bind("Position") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSuppCon" Width="250px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mobile" ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMobile" runat="server" Text='<%# Bind("Mobile") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSuppCon" Width="250px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Phone" ItemStyle-CssClass="gvSuppCon" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPhone" runat="server" Text='<%# Bind("Phone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSuppCon" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fax" ItemStyle-CssClass="gvSuppCon" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFax" runat="server" Text='<%# Bind("Fax") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSuppCon" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email" ItemStyle-CssClass="gvSuppCon" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvSuppCon" Width="250px"></ItemStyle>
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
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
            <%--<asp:Panel ID="Panel3" runat="server">
                <fieldset>
                    <legend>Delivery Address</legend>
                    <br />
                    <table width="100%">
                        <tr>
                            <td style="width: 127px">
                                <b>Plant<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfPlant" runat="server" />
                                <asp:TextBox ID="txtPlant" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnPlant" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
                            <td style="width: 127px">
                                <b>Phone<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                            <asp:TextBox ID="txtphonedelivery" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            </td>
                            </tr>
                            <tr>
                            <td style="width: 127px">
                                <b>Address</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtaddressdelivery" Width="469px" runat="server" CssClass="Txt" Height="99px" TextMode="MultiLine"></asp:TextBox>
                            </td>
                            <td style="width: 127px">
                                <b>Description</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtdescdelivery" Width="150px" runat="server" CssClass="Txt" 
                                    AutoPostBack="true"></asp:TextBox>
                            </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="Button1" runat="server" CssClass="Btn" 
                                        Text="Add Detail" />
                                </td>
                            </tr>
                    </table>
                    <br />
                    <asp:Panel ID="Panel4" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvdelivery" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvdelivery_RowEditing"
                            OnRowDeleting="gvdelivery_RowDeleting" OnRowDataBound="gvdelivery_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvdelivery" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvdelivery" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Plant" ItemStyle-CssClass="gvdelivery" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPlant" runat="server" Text='<%# Bind("Fk_Plant") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvdelivery" Width="250px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Address" ItemStyle-CssClass="gvdelivery" 
                                    ItemStyle-Width="350px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAddressDelivery" runat="server" Text='<%# Bind("AddressDelivery") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvdelivery" Width="350px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Phone" ItemStyle-CssClass="gvdelivery" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPhoneDelivery" runat="server" Text='<%# Bind("Phone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvdelivery" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvdelivery" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesc" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvdelivery" Width="250px"></ItemStyle>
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
                    </asp:Panel>
                </fieldset>
            </asp:Panel>--%>
            <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
