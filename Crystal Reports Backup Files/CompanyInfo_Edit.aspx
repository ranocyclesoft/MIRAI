<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="CompanyInfo_Edit.aspx.vb" Inherits="IBS.CompanyInfo_Edit" %>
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

    function OpenPopupCOAPlant(ctrl1, ctrl2) {
        window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCOAPlantValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>
        Parameter - Company Info - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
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
                    <b>Company Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtname" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Address 1<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtaddress1" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Address 2<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtAddress2" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>RT</b>
                </td>
                <td>
                    <asp:TextBox ID="txtrt" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>RW</b>
                </td>
                <td>
                    <asp:TextBox ID="txtrw" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Zip Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtzipcode" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Phone<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                   <asp:TextBox ID="txtphone" MaxLength="100" Width="400px" runat="server" AutoPostBack = "true" CssClass="Txt" Enabled="false"></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtphone" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Fax<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                   <asp:TextBox ID="txtfax" MaxLength="100" Width="400px" runat="server" AutoPostBack = "true" CssClass="Txt" Enabled="false"></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtfax" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Email<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtemail" runat="server" Columns="100" Rows="5"
                        MaxLength="100" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 17%; height: 32px;">

                            <b>NPWP No <font color="#FF0000" size="2"> *</font></b>

                        </td>
                      
                        <td style="height: 32px">

                            <asp:TextBox ID="txtNoNPWP" runat="server" CssClass="Txt" Width="25px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP1" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP1" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP2" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP2" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP3" runat="server" CssClass="Txt" Width="16px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP3" runat="server" Text="-"></asp:Label>

                            <asp:TextBox ID="txtNoNPWP4" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP4" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP5" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                        </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>NPWP Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtnpwpdate" runat="server" Columns="100" Rows="5"
                        MaxLength="100" CssClass="Txt" Width="123px" Enabled="false"></asp:TextBox>
                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtnpwpdate" />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>VAT Signing No<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtvatsign" runat="server" Columns="100" Rows="5"
                        MaxLength="100" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Tax No</b>
                </td>
                <td>
                    <asp:TextBox ID="txttaxno" runat="server" Columns="100" Rows="5"
                        MaxLength="100" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Account Bank</legend>
                    <br />
                    <table width="100%">
                        <tr>
                            <td style="width: 127px">
                                <b>Bank<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfBank" runat="server" />
                                <asp:TextBox ID="txtbank" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseBank" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
                            <td style="width: 127px">
                                <b>COA No<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 167px">
                                <asp:HiddenField ID="hfCOA" runat="server" />
                                <asp:TextBox ID="txtcoa" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnBrowseCoa" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
                        </tr>
                            <tr>
                            <td style="width: 127px">
                                <b>Account No<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 167px">
                                <asp:TextBox ID="txtnoacc" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                
                            </td>
                            
                        </tr>
                        <tr>
                            <td style="width: 127px">
                                <b>Account Name<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 167px">
                                <asp:TextBox ID="TextBox1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddBranch" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvAccNo" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvAccNo_RowEditing"
                            OnRowDeleting="gvAccNo_RowDeleting" OnRowDataBound="gvAccNo_RowDataBound">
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
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvAccNo" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account Code" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblaccno" runat="server" Text='<%# Bind("AccNo") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account Name" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblaccname" runat="server" Text='<%# Bind("AccName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bank" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfkbank" runat="server" Text='<%# Bind("Fk_MsBank") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Bank" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbank" runat="server" Text='<%# Bind("BankName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="COA" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfkcoa" runat="server" Text='<%# Bind("Fk_COA") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="COA No" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoano" runat="server" Text='<%# Bind("COACode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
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
    <br />
    <asp:Button ID="btnEdit" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>