<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="COA_Delete.aspx.vb" Inherits="IBS.COA_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Chart Of Account - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="vertical-align:middle;">

                <td style="height: 30px; width: 225px;"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtCOACode" MaxLength="50" Width="296px" runat="server" CssClass="Txt" ReadOnly ="true" enabled ="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>COA Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCOAName" Width="296px" runat="server" CssClass="Txt" 
                        ReadOnly ="true" enabled ="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:HiddenField ID="hfBranch" runat="server" />
                    <asp:TextBox ID="txtbranch" Width="296px" runat="server" CssClass="Txt" 
                        ReadOnly ="true" enabled ="false" ></asp:TextBox>
                        
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 225px">
                            <b>Currency</b><b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                            <asp:HiddenField ID="hfCurrency" runat="server" />
                            <asp:TextBox ID="txtCurrencyCOA" runat="server" CssClass="Txt" Width="296px" ReadOnly="true" enabled ="false"></asp:TextBox>
                            
                            </td>
                            </tr>
          
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>Level<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:DropDownList ID="ddllevel" runat="server" Enabled="false">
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

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>COA Type</b></td>
                <td>
                    <asp:DropDownList ID="ddltypecoa" runat="server" Enabled="false">
                        <asp:ListItem>Header</asp:ListItem>
                        <asp:ListItem>Detail</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>COA Master No<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:DropDownList ID="ddlmasterno" runat="server" Enabled="false">
                    </asp:DropDownList>
                </td>
            </tr>
            
            
            <tr>
                            
                            <td style="width: 225px; height: 32px;">
                                <b>COA Grup<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="height: 32px">
                                
                                <asp:DropDownList ID="ddlCOAGrup" runat="server" CssClass="comboBox" 
                                    Width="190px" Enabled="false">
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

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>COA Report</b></td>
                <td>
                    <asp:DropDownList ID="ddlCOAReport" runat="server" CssClass="comboBox" 
                                    Width="190px" Enabled="false">
                                    <asp:ListItem Value="Balance Sheet">Balance Sheet</asp:ListItem>
                                    <asp:ListItem Value="Profit Loss">Profit Loss</asp:ListItem>
                                   
                                </asp:DropDownList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px"><b>COA Position</b></td>
                <td>
                    <asp:DropDownList ID="ddlpositioncoa" runat="server" Enabled="false">
                        <asp:ListItem>D</asp:ListItem>
                        <asp:ListItem>C</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            
            

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 225px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <%--<asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>COA Grup</legend>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvGrup" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvGrup" DataField="GrupCode" SortExpression="GrupCode" HeaderText="Grup Code" />
                                <asp:BoundField ItemStyle-CssClass="gvGrup" DataField="GrupName" SortExpression="GrupName" HeaderText="Grup Name" />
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
        <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GvGrupChild" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvGrupChild" ItemStyle-Width="75px" 
                                    DataField="Fk_MsCoaGrup" SortExpression="Fk_MsCoaGrup" HeaderText="Grup Code" >
                                <ItemStyle CssClass="GvGrupChild" Width="75px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvGrupChild" ItemStyle-Width="75px" 
                                    DataField="GrupChildCode" SortExpression="GrupChildCode" 
                                    HeaderText="Grup Code Child" >
                                <ItemStyle CssClass="GvGrupChild" Width="75px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvGrupChild" ItemStyle-Width="75px" 
                                    DataField="GrupChildName" SortExpression="GrupChildName" 
                                    HeaderText="Grup Name Child" >
                                <ItemStyle CssClass="GvGrupChild" Width="75px" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>--%>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
