<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="COA_Edit.aspx.vb" Inherits="IBS.COA_Edit" %>
 <%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">



<script type="text/javascript">

    function OpenPopupBranch(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupCurrency(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupCOAGrup(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopCOAGrup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getChartOfAccountGrupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>

<h2>
        Parameter - Chart Of Account - Edit </h2>
        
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
            <asp:Panel ID="PnlHeader" runat="server" Width="100%">
                <fieldset>
                    <legend>Header</legend>
                    <br />
                    <table width="100%">
                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 225px">
                                <b>COA Code</b><b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCOANo" MaxLength="50" Width="296px" runat="server" CssClass="Txt"
                                 ></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 225px">
                                <b>COA Name <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                
                                <asp:TextBox ID="txtCOAName" MaxLength="100" Width="296px" runat="server" CssClass="Txt"></asp:TextBox>
                                
                            </td>
                            </tr>
                            <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 225px">
                            <b>Plant</b><b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtBranch" runat="server" CssClass="Txt" Width="296px"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" CssClass="Btn" Text="..." />
                            </td>
                            </tr>

                           

                            <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 225px">
                            <b>Currency</b><b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                            <asp:HiddenField ID="hfCurrency" runat="server" />
                            <asp:TextBox ID="txtCurrencyCOA" runat="server" CssClass="Txt" Width="296px"></asp:TextBox>
                            <asp:Button ID="BtnBrowseCurrency" runat="server" CssClass="Btn" Text="..." />
                            </td>
                            </tr>
                           
                            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 225px">
                                <b>COA Type</b> <b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlCOAType" runat="server" CssClass="comboBox" 
                                    Width="190px">
                                    <asp:ListItem Value="Header">Header</asp:ListItem>
                                    <asp:ListItem Value="Detail">Detail</asp:ListItem>
                                   
                                </asp:DropDownList>
                            </td>
                            </tr>
                            <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 225px"><b>COA Level</b><b><font color="#FF0000" size="2">*</font></b></td>
                            <td>
                                <asp:DropDownList ID="ddlCOALevel" runat="server" AutoPostBack = "true">
                                <asp:ListItem>1</asp:ListItem>
                                <asp:ListItem>2</asp:ListItem>
                                <asp:ListItem>3</asp:ListItem>
                                <asp:ListItem>4</asp:ListItem>
                                <asp:ListItem>5</asp:ListItem>
                                <asp:ListItem>6</asp:ListItem>
                                <asp:ListItem>7</asp:ListItem>
                                <asp:ListItem>8</asp:ListItem>
                                <asp:ListItem>9</asp:ListItem>


                                </asp:DropDownList>
                            </td>
                            </tr>
                        <tr style="height: 30px; vertical-align: middle;">

                            
                            
                            <td style="width: 225px">
                                <b>COA Master No</b>
                            <b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                
                                <asp:DropDownList ID="ddlCOAMasterNo" runat="server" CssClass="comboBox" AutoPostBack ="true" 
                                    Width="190px" Enabled="false">
                                </asp:DropDownList>
                                
                            </td>
                        </tr>  

                        <tr>

                            
                            
                            <td style="width: 225px; height: 32px;">
                                <b>COA Grup<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="height: 32px">
                                
                                <asp:DropDownList ID="ddlCOAGrup" runat="server" CssClass="comboBox" 
                                    Width="190px">
                                    <asp:ListItem Value="Asset">Asset</asp:ListItem>
                                    <asp:ListItem Value="Liabilities">Liabilities</asp:ListItem>
                                    <asp:ListItem Value="Equity">Equity</asp:ListItem>
                                    <asp:ListItem Value="Revenue">Revenue</asp:ListItem>
                                    <asp:ListItem Value="Expense">Expense</asp:ListItem>
                                    <asp:ListItem Value="COGS">COGS</asp:ListItem>
                                    <asp:ListItem Value="COGM">COGM</asp:ListItem>
                                </asp:DropDownList>
                                
                            </td>
                        </tr>  

                            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 225px">
                                <b>COA Report</b> <b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlCOAReport" runat="server" CssClass="comboBox" 
                                    Width="190px">
                                    <asp:ListItem Value="Balance Sheet">Balance Sheet</asp:ListItem>
                                    <asp:ListItem Value="Profit Loss">Profit Loss</asp:ListItem>
                                   
                                </asp:DropDownList>
                            </td>
                            </tr>
                            
                            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 225px">
                                <b>COA Position</b> <b><font color="#FF0000" size="2">*</font></b>
                            </td>
                           <td>
                                <asp:DropDownList ID="ddlCOAPosition" runat="server" CssClass="comboBox" 
                                    Width="190px">
                                    <asp:ListItem Value="D">D</asp:ListItem>
                                    <asp:ListItem Value="C">C</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            </tr>


                            
                            
                     


                            </table>
                            <br />
                           </fieldset></asp:Panel>

                           <%--<asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>COA Grup</legend>
                    <br />
                    <table width="100%">
                        
                            <tr>
                            <td style="width: 127px">
                                <b>Group Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="TextBox1" Width="150px" runat="server" CssClass="Txt" ></asp:TextBox>
                                
                            </td>
                            <td style="width: 127px">
                                <b>Group Name<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlGrup" runat="server" CssClass="comboBox" 
                                    Width="190px">
                                    <asp:ListItem Value="Asset">Asset</asp:ListItem>
                                    <asp:ListItem Value="Liabilities">Liabilities</asp:ListItem>
                                    <asp:ListItem>Equity</asp:ListItem>
                                    <asp:ListItem>Revenue</asp:ListItem>
                                    <asp:ListItem>Expense</asp:ListItem>
                                    <asp:ListItem>COGS</asp:ListItem>
                                    <asp:ListItem>COGM</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddGrup" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvGrup" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvGrup_RowEditing"
                            OnRowDeleting="gvGrup_RowDeleting" OnRowDataBound="gvGrup_RowDataBound">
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
                                <asp:TemplateField HeaderText="Group Code" ItemStyle-CssClass="gvGrup" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoanogrup" runat="server" Text='<%# Bind("GrupCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvGrup" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Group Name" ItemStyle-CssClass="gvGrup" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoanamegrup" runat="server" Text='<%# Bind("GrupName") %>'></asp:Label>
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
                    <legend>COA Grup Child</legend>
                    <br />
                    <table width="100%">
                       
                            <tr>
                            <td style="width: 127px">
                                <b>Grup Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                             <asp:HiddenField ID="hfGrupCode" runat="server" />
                             <asp:TextBox ID="txtGrupCode" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                             <asp:Button ID="btnBrowseGrupCode" runat="server" Text="..."  CssClass="Btn" />
                            </td>
                            <td style="width: 127px">
                                <b>Grup Code Child<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtcodechild" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                
                            </td>
                        </tr>
                        <tr>
                        <td style="width: 127px">
                                <b>Grup Name Child<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtnamechild" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddChild" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
        <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvChild" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvChild_RowEditing"
                            OnRowDeleting="gvChild_RowDeleting" OnRowDataBound="gvChild_RowDataBound">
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
                                <asp:TemplateField HeaderText="Coa Grup" ItemStyle-CssClass="gvChild" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoacode" runat="server" Text='<%# Bind("Fk_MsCoaGrup") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvChild" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Group Child Code" ItemStyle-CssClass="gvChild" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoacodechild" runat="server" Text='<%# Bind("GrupChildCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvChild" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Group Child Name" ItemStyle-CssClass="gvChild" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoanamechild" runat="server" Text='<%# Bind("GrupChildName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvChild" Width="250px"></ItemStyle>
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
            </asp:Panel>  --%>       
            <br />
            <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />&nbsp;&nbsp;&nbsp;
            <%--<asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" Visible="false" />&nbsp;&nbsp;&nbsp;
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" Visible="false" />
            &nbsp;&nbsp;&nbsp;--%>
            <asp:Button ID="btnBack" runat="server" Text="Cancel" CssClass="Btn" />
        </ContentTemplate>
    </asp:UpdatePanel>

</asp:Content>
