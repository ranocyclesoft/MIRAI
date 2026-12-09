<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Plant_Add.aspx.vb" Inherits="IBS.Plant_Add" %>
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

    function OpenPopupEmployeePlant(ctrl1, ctrl2, ctrl3,ctrl4) {
        window.open("PopUp/PopEmployeePlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeePlantValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        //document.getElementById(ctrl4).value = val4;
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
    <h2>
        Parameter - Plant - New</h2>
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
                    <b>Plant Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtBranchCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Plant Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtBranchName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Address<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtAddress" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Village</b>
                </td>
                <td>
                    <asp:TextBox ID="txtvillage" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Sub District</b>
                </td>
                <td>
                    <asp:TextBox ID="txtsubdistrict" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>City</b>
                </td>
                <td>
                    <asp:TextBox ID="txtcity" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Zip Code</b>
                </td>
                <td>
                    <asp:TextBox ID="txtzipcode" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Fax</b>
                </td>
                <td>
                    <asp:TextBox ID="txtfax" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Phone No</b>
                </td>
                <td>
                    <asp:TextBox ID="txtphone" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Head Office<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                   <asp:RadioButtonList ID="rbHeadOffice" runat="server" AutoPostBack="true" RepeatDirection="Horizontal">
                   <asp:ListItem Selected="True" Value="0">No</asp:ListItem>
                   <asp:ListItem Value="1">Yes</asp:ListItem>
                   </asp:RadioButtonList>
                   </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Description</b>
                </td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Account</legend>
                    <br />
                    <table width="100%">
                        
                          <tr>
                              <td style="127px; width: 130px;" class="style1">
                                <b>Bank<font color="#FF0000" size="2">*</font></b>
                            </td>
                              <td>
                                <asp:HiddenField ID="hfBank" runat="server" />
                                <asp:TextBox ID="txtbank" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseBank" runat="server" Text="..." 
                                 CssClass="Btn" />
                            </td>
                          </tr>
                              
                              <tr>
                                  <td style="127px; width: 130px;" class="style1"><b>Account No<font color="#FF0000" size="2">*</font></b> </td>
                                  <td>
                                      <asp:TextBox ID="txtnoacc" runat="server" AutoPostBack="true" CssClass="Txt" Width="150px"></asp:TextBox>
                                  </td>
                              </tr>
                              <tr>
                                  <td style="127px; width: 130px;" class="style1"><b>COA<font color="#FF0000" size="2">*</font></b> </td>
                                  <td>
                                      <asp:HiddenField ID="hfCOA" runat="server" />
                                      <asp:TextBox ID="txtcoa" runat="server" AutoPostBack="true" CssClass="Txt" Width="150px"></asp:TextBox>
                                      <asp:Button ID="btnBrowseCOA" runat="server" CssClass="Btn" Text="..." />
                                  </td>
                              </tr>
                              <tr>
                                  <td colspan="2">
                                      <asp:Button ID="btnAddBranch" runat="server" CssClass="Btn" Text="Add Detail" />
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
                                <asp:TemplateField HeaderText="Bank" ItemStyle-CssClass="gvAccNo" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblbbranch" runat="server" Text='<%# Bind("Fk_MsBank") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Account No" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblaccno" runat="server" Text='<%# Bind("AccountNo") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="COA" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoa" runat="server" Text='<%# Bind("Fk_MsCOA") %>'></asp:Label>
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
    <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>PIC</legend>
                    <br />
                    <table width="100%">
                        
                            <tr>
                            <td style="width: 127px">
                                <b>Name<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                             <asp:HiddenField ID="hfName" runat="server" />
                             <asp:TextBox ID="txtnamecontact" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                             <asp:Button ID="btnBrowseName" runat="server" Text="..."  CssClass="Btn" />
                            </td>
                            <%--<td style="width: 127px">
                                <b>Fax</b>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>--%>
                        </tr>
                        <tr>
                            <td style="width: 127px">
                                <b>Mobile<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtMobile" Width="150px" runat="server" CssClass="Txt" ></asp:TextBox>
                                
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 127px">
                                <b>Email<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtEMail" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" ></asp:TextBox>
                            </td>
                           <%-- <td style="width: 127px">
                                <b>Phone No</b>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox1" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                
                            </td>--%>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddBranch1" runat="server" Text="Add Detail" 
                                    CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
        <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GvContact" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="GvContact_RowEditing"
                            OnRowDeleting="GvContact_RowDeleting" OnRowDataBound="GvContact_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvContact" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" CssClass="GridView1" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Name" ItemStyle-CssClass="GvContact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNameBranch" runat="server" Text='<%# Bind("Fk_MsEmployee") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Phone No" ItemStyle-CssClass="GvContact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPhone" runat="server" Text='<%# Bind("Phone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvContact" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                                <%--<asp:TemplateField HeaderText="Fax" ItemStyle-CssClass="GvContact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFax" runat="server" Text='<%# Bind("Fax") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvContact" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Mobile" ItemStyle-CssClass="GvContact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMobile" runat="server" Text='<%# Bind("Mobile") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvContact" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email" ItemStyle-CssClass="GvContact" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmail" runat="server" Text='<%# Bind("Email") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvContact" Width="250px"></ItemStyle>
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
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>