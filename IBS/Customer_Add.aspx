<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Customer_Add.aspx.vb" Inherits="IBS.Customer_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupCustomerCategory(ctrl1, ctrl2) {
        window.open("PopUp/PopCustomerCategory.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCustomerCategoryValue(ctrl1, ctrl2, val1, val2) {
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
        //__doPostBack(ctrl2, '');
    }

    function blockSpecialChar(e) {
        var regex = new RegExp("^[0-9a-zA-Z \b]+$");
        var key = String.fromCharCode(!event.charCode ? event.which : event.charCode);
        if (!regex.test(key)) {
            event.preventDefault();
            return false;
        }
    }

    </script>
    <h2>Parameter - Customer - New</h2>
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
                <td><b>Customer Category<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCustCat" runat="server" />
                            <asp:TextBox ID="txtCustCat" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCustCat" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
       <%--     <tr style="height:30px;vertical-align:middle;">
                <td><b>COA</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOACust" runat="server" />
                            <asp:TextBox ID="txtCoaCust" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseCoaCust" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
            <td>
            <b>Customer Type</b>
            </td>
            <td>
                <asp:RadioButtonList ID="RdbCustType" runat="server" Width="230px" RepeatDirection="Horizontal" AutoPostBack=true
                            Height="24px">
                            <asp:ListItem Selected="True">PT</asp:ListItem>
                            <asp:ListItem>CV</asp:ListItem>
                            <asp:ListItem>Kawasan Berikat</asp:ListItem>
                            <asp:ListItem>Individu</asp:ListItem>
                        </asp:RadioButtonList>
                </td>
            </tr>
           <%-- <tr style="vertical-align:middle;">

                <td width="150px" style="height: 30px"><b>Customer Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">
                            <asp:Label ID="txtNo" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Customer Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCustomerName" Width="400px"  runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" runat="server"  width="400px" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px" colspan="2">
                    
                    <asp:Panel ID="PnlNPWP" runat="server" Width="1160px" GroupingText="Tax ID">
                     <table id="tblNPWP" width="1160px">
                        <tr>
                        <td style="width: 17%; height: 32px;">

                            <b>Number <font color="#FF0000" size="2"> *</font></b>

                        </td>
                      
                        <td style="height: 32px">

                            <asp:TextBox ID="txtNoNPWP" runat="server" CssClass="Txt" Width="25px"></asp:TextBox>

                            <asp:Label ID="lblNPWP" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP1" runat="server" CssClass="Txt" Width="33px"></asp:TextBox>

                            <asp:Label ID="lblNPWP1" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP2" runat="server" CssClass="Txt" Width="33px"></asp:TextBox>

                            <asp:Label ID="lblNPWP2" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP3" runat="server" CssClass="Txt" Width="16px"></asp:TextBox>

                            <asp:Label ID="lblNPWP3" runat="server" Text="-"></asp:Label>

                            <asp:TextBox ID="txtNoNPWP4" runat="server" CssClass="Txt" Width="33px"></asp:TextBox>

                            <asp:Label ID="lblNPWP4" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP5" runat="server" CssClass="Txt" Width="33px"></asp:TextBox>

                        </td>
                        </tr>
                         <tr style="height:30px;vertical-align:middle;">
                             <td style="width: 17%">
                                 <b>Name <font color="#FF0000" size="2"> *</font></b>
                             </td>
                             <td>
                                 <asp:TextBox ID="TxtNameNPWP" runat="server" CssClass="Txt" Width="400px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                             </td>
                         </tr>
                         <tr style="height:30px;vertical-align:middle;">
                             <td style="width: 17%">
                                 <b>Address <font color="#FF0000" size="2"> *</font></b></td>
                             <td>
                                 <asp:TextBox ID="TxtAddressNPWP" runat="server" CssClass="Txt" Width="400px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                             </td>
                         </tr>
                     </table>
                    </asp:Panel>
                    
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>NIK </b></td>
            <td>
                <asp:TextBox ID="txtNikCust" runat="server" CssClass="Txt" Width="400px"></asp:TextBox></td>
            </tr>
           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>VAT</b></td>
            <td>
                
                    <asp:RadioButtonList ID="rdbPPN" runat="server" RepeatDirection="Horizontal">
                        <asp:ListItem Text="No" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Yes" Selected="True" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                
                </td>
            </tr>

           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Score</b></td>
            <td>
                <asp:TextBox ID="TxtScore" runat="server" CssClass="Txt" Width="58px" Enabled="false"></asp:TextBox>
                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                 TargetControlID="txtScore" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
            </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
            <td style="height: 34px">
               <b>WebSite </b></td>
            <td style="height: 34px">
                <asp:TextBox ID="TxtWebSite" runat="server" CssClass="Txt" Width="400px" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>

           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Email<font color="#FF0000" size="2"></font></b></td>
            <td>
                <asp:TextBox ID="TxtEmail" runat="server" CssClass="Txt" Width="400px"></asp:TextBox></td>
            </tr>

           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Payment Term <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:DropDownList ID="ddlPaymentTerm" runat="server" Width="215px">
                    <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                    <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                    <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                    <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                    </asp:DropDownList>
                       </td>

                <td>
                <b>Term Days <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:TextBox ID="txtterm" runat="server" CssClass="Txt" Width="57px"></asp:TextBox>
                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server"
                 TargetControlID="txtterm" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                       </td>

            </tr>

           <%-- <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Payment Type <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:RadioButtonList ID="RadioButtonList1" runat="server" RepeatDirection="Horizontal">
                    <asp:ListItem Selected="True" Text="Invoice Date" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Delivery Note" Value="-1"></asp:ListItem>
                </asp:RadioButtonList>
                       </td>
            </tr>--%>

           
            <tr style="height:30px;vertical-align:middle;">
            <td><b>Receivable Limit<font color="#FF0000" size="2">*</font></b></td>
            <td>
                <asp:TextBox ID="TxtReceivableLimit" runat="server" CssClass="Txt" Width="169px" AutoPostBack="true"></asp:TextBox>

                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                 TargetControlID ="txtReceivableLimit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
            </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Blacklist<font color="#FF0000" size="2"></font></b></td>
            <td>
                
                    <asp:RadioButtonList ID="rdbblacklist" runat="server" 
                    RepeatDirection="Horizontal">
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                
                </td>
                    </tr>
              <tr id="trReason" style="height:30px;vertical-align:middle;" runat="server">
                <td width="150px" style="height: 30px"><b>Reason<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtreason" runat="server" width="400px" Rows="5" TextMode="MultiLine"
                                MaxLength="400" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Print Format<font color="#FF0000" size="2"> *</font></b></td>
            <td>
                
                <asp:DropDownList ID="DropDownList1" runat="server">
                    <asp:ListItem>Type 1</asp:ListItem>
                    <asp:ListItem>Type 2</asp:ListItem>
                    <asp:ListItem>Type 3</asp:ListItem>
                    <asp:ListItem>Type 4</asp:ListItem>
                </asp:DropDownList>
                
                </td>
                    </tr>
                
            </table>
        </fieldset>
            <asp:Panel ID="Panel1" runat="server">
    <fieldset>
            <legend>Customer Contact</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td1" runat = "server" style="width: 51px">
                        <b>Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 781px" id = "Td2" runat = "server">
                        <asp:TextBox ID="txtcontact" MaxLength="100" Width="362px" runat="server"
                            CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                    </td>
                    <td style="width: 249px">
                        <b>Phone</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtphone" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                        TargetControlID ="txtphone" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td3" runat = "server" style="width: 51px">
                        <b>Fax </b>
                    </td>
                    <td style="width: 781px" id = "Td4" runat = "server">
                        <asp:TextBox ID="txtfax" MaxLength="100" Width="362px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                        TargetControlID ="txtfax" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                    <td style="width: 249px">
                        <b>Mobile</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtmobile" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                        TargetControlID ="txtmobile" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td5" runat = "server" style="width: 51px">
                        <b>Email</b>
                    </td>
                    <td style="width: 781px" id = "Td6" runat = "server">
                        <asp:TextBox ID="txtemal" MaxLength="100" Width="362px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                            <td colspan="4">
                                <asp:Button ID="btnContact" runat="server" Text="Add Contact" CssClass="Btn" />
                            </td>
                        </tr>
                <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvcontact" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvcontact_RowEditing"
                            OnRowDeleting="gvcontact_RowDeleting" OnRowDataBound="gvcontact_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvcontact" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Name" ItemStyle-CssClass="gvcontact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcontact" runat="server" Text='<%# Bind("ContactName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvcontact" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Phone" ItemStyle-CssClass="gvcontact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblphone" runat="server" Text='<%# Bind("Phone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvcontact" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fax" ItemStyle-CssClass="gvcontact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfax" runat="server" Text='<%# Bind("Fax") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvcontact" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Mobile" ItemStyle-CssClass="gvcontact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmobile" runat="server" Text='<%# Bind("Mobile") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvcontact" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email" ItemStyle-CssClass="gvcontact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblemail" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvcontact" Width="250px"></ItemStyle>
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
                </table>
                </fieldset>
            </asp:Panel>
    <asp:Panel ID="Panel3" runat="server">
    <fieldset>
            <legend>Customer Office Address</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td11" runat = "server" class="style1" style="width: 106px">
                        <b>Address<font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px" id = "Td12" runat = "server">
                        <asp:TextBox ID="txtaddressoffice" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                    </td>
                    <td id = "Td15" runat = "server" class="style1" style="width: 106px">
                        <b>Fax </b>
                    </td>
                    <td style="width: 790px" id = "Td16" runat = "server">
                        <asp:TextBox ID="txtfaxoffice" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                        TargetControlID ="txtfaxoffice" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td13" runat = "server" class="style1" style="width: 106px">
                        <b>RT</b>
                    </td>
                    <td style="width: 790px" id = "Td14" runat = "server">
                        <asp:TextBox ID="txtrt" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td style="width: 231px">
                        <b>Phone</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtphoneoffice" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                        TargetControlID ="txtphoneoffice" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr>
                    <td style="width: 231px">
                        <b>RW</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtrw" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                            <td colspan="4">
                                <asp:Button ID="btnOffice" runat="server" Text="Add Office" CssClass="Btn" />
                            </td>
                        </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="GridView2" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="GridView2_RowEditing"
                            OnRowDeleting="GridView2_RowDeleting" OnRowDataBound="GridView2_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvAccNo" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Address" ItemStyle-CssClass="GridView2" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbladdress1" runat="server" Text='<%# Bind("Address") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView2" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RT" ItemStyle-CssClass="GridView2" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrt" runat="server" Text='<%# Bind("RT") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView2" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RW" ItemStyle-CssClass="GridView2" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrw" runat="server" Text='<%# Bind("RW") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView2" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Phone" ItemStyle-CssClass="GridView2" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblphone2" runat="server" Text='<%# Bind("Phone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView2" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fax" ItemStyle-CssClass="GridView2" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfax2" runat="server" Text='<%# Bind("Fax") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView2" Width="250px"></ItemStyle>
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
                    </td>
                </tr>
           
           </table>
    </fieldset>
    </asp:Panel>
    <asp:Panel ID="Panel2" runat="server">
    <fieldset>
            <legend>Customer Delivery Address</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td7" runat = "server" class="style3" style="width: 137px">
                        <b>Address</b>
                    </td>
                    <td style="width: 790px" id = "Td8" runat = "server">
                        <asp:TextBox ID="txtaddressdelivery" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                    </td>
                    <td id = "Td9" runat = "server" class="style3" style="width: 137px">
                        <b>Fax </b>
                    </td>
                    <td style="width: 790px" id = "Td10" runat = "server">
                        <asp:TextBox ID="txtfaxdelivery" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                        TargetControlID ="txtfaxdelivery" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Td17" runat = "server" class="style3" style="width: 137px">
                        <b>RT</b>
                    </td>
                    <td style="width: 790px" id = "Td18" runat = "server">
                        <asp:TextBox ID="txtrtdelivery" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td style="width: 231px">
                        <b>Phone No<font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtphonedelivery" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server"
                        TargetControlID ="txtphonedelivery" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    </td>
                </tr>
                <tr>
                    <td style="width: 231px">
                        <b>RW</b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtrwdelivery" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddress" runat="server" Text="Add Delivery" CssClass="Btn" />
                            </td>
                        </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="GridView1" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="GridView1_RowEditing"
                            OnRowDeleting="GridView1_RowDeleting" OnRowDataBound="GridView1_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvAccNo" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Address" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbladdress" runat="server" Text='<%# Bind("Address") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RT" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrt1" runat="server" Text='<%# Bind("RT") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="RW" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblrw1" runat="server" Text='<%# Bind("RW") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Phone No" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblphone1" runat="server" Text='<%# Bind("Phone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Fax" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfax1" runat="server" Text='<%# Bind("Fax") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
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
                    </td>
                </tr>
           
           </table>
    </fieldset>
    </asp:Panel>
    <br />
    <asp:Button ID="btnSave" runat="server"
     Text="Save" CssClass="Btn" style="width: 59px" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

&nbsp;
    &nbsp;&nbsp;
    
</asp:Content>
