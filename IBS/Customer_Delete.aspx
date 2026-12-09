<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Customer_Delete.aspx.vb" Inherits="IBS.Customer_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<h2>Parameter - Customer - Delete</h2>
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
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Customer Category<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCustCat" runat="server" />
                            <asp:TextBox ID="txtCustCat" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseCustCat" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>COA<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCoaCust" runat="server" />
                            <asp:TextBox ID="txtCoaCust" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseCoaCust" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
            <td>
            <b>Customer Type <font color="#FF0000" size="2"> *</font></b>
            </td>
            <td>
                <asp:RadioButtonList ID="RdbCustType" runat="server" Width="195px" RepeatDirection="Horizontal" AutoPostBack=true
                            Height="24px">
                            <asp:ListItem Selected="True">PT</asp:ListItem>
                            <asp:ListItem>CV</asp:ListItem>
                            <asp:ListItem>Kawasan Berikat</asp:ListItem>
                        </asp:RadioButtonList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Customer Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:Label ID="txtCustomerCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Customer Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCustomerName" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px" colspan="2">
                    
                    <asp:Panel ID="PnlNPWP" runat="server" Width="1100px" GroupingText="Tax ID">
                     <table id="tblNPWP" width="1100px">
                        <tr>
                        <td style="width: 23.5%; height: 32px;">

                            <b>Number <font color="#FF0000" size="2"> *</font></b>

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
                         <tr style="height:30px;vertical-align:middle;">
                             <td style="width: 23.5%">
                                 <b>Name <font color="#FF0000" size="2"> *</font></b>
                             </td>
                             <td>
                                 <asp:TextBox ID="TxtNameNPWP" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox>
                             </td>
                         </tr>
                         <tr style="height:30px;vertical-align:middle;">
                             <td style="width: 23.5%">
                                 <b>Address <font color="#FF0000" size="2"> *</font></b></td>
                             <td>
                                 <asp:TextBox ID="TxtAddressNPWP" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox>
                             </td>
                         </tr>
                     </table>
                    </asp:Panel>
                    
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
            <td style="height: 34px">
                <b>NIK </b></td>
            <td style="height: 34px">
                <asp:TextBox ID="txtNikCust" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox></td>
            </tr>
           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>VAT <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                
                    <asp:RadioButtonList ID="rdbPPN" runat="server" RepeatDirection="Horizontal" Enabled="false">
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                
                </td>
            </tr>

           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Score <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:TextBox ID="TxtScore" runat="server" CssClass="Txt" Width="57px" Enabled="false"></asp:TextBox></td>
            </tr>

           
            <tr>
            <td style="height: 34px">
               <b>WebSite </b></td>
            <td style="height: 34px">
                <asp:TextBox ID="TxtWebSite" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox></td>
            </tr>

           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Email<font color="#FF0000" size="2"></font></b></td>
            <td>
                <asp:TextBox ID="TxtEmail" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox></td>
            </tr>

           
            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Payment Term <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:DropDownList ID="ddlPaymentTerm" runat="server" Width="215px"  AutoPostBack="true" Enabled="false">
                    <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                    <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                    <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                    <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                    </asp:DropDownList>
                       </td>

                 <td>
                <b>Term Days <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:TextBox ID="txtterm" runat="server" CssClass="Txt" Width="57px" Enabled="false"></asp:TextBox>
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
            <td><b>Receivable Limit<font color="#FF0000" size="2"></font></b></td>
            <td>
                <asp:TextBox ID="TxtReceivableLimit" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Blacklist<font color="#FF0000" size="2"></font></b></td>
            <td>
                
                    <asp:RadioButtonList ID="rdbblacklist" runat="server" Enabled="false"
                    RepeatDirection="Horizontal">
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                
                </td>
                    </tr>

             <tr id="trReason" style="height:30px;vertical-align:middle;" runat="server">
                <td width="150px" style="height: 30px"><b>Reason<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtreason" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
            <td>
                <b>Print Format<font color="#FF0000" size="2"> *</font></b></td>
            <td>
                
                <asp:DropDownList ID="DropDownList1" runat="server" Enabled="false">
                    <asp:ListItem>Type 1</asp:ListItem>
                    <asp:ListItem>Type 2</asp:ListItem>
                    <asp:ListItem>Type 3</asp:ListItem>
                    <asp:ListItem>Type 4</asp:ListItem>
                </asp:DropDownList>
                
                    
                
                </td>
                    </tr>
                    
        </table>
    </fieldset>
    <br />
    <asp:Panel ID="Panel1" runat="server">
    <fieldset>
            <legend>Customer Contact</legend>
            <br />
            <table width="100%">
                
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="GridView1" runat="server" Width="100%" AutoGenerateColumns="False"
                            HorizontalAlign="Center">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="ContactName"
                                    SortExpression="ContactName" HeaderText="Contact Name">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Phone"
                                    SortExpression="Phone" HeaderText="Phone">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Fax"
                                    SortExpression="Fax" HeaderText="Fax">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Mobile"
                                    SortExpression="Mobile" HeaderText="Mobile">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Email"
                                    SortExpression="Email" HeaderText="Email">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
           
           </table>
    </fieldset>
    </asp:Panel>
    <br />
    <asp:Panel ID="Panel3" runat="server">
    <fieldset>
            <legend>Customer Office Address</legend>
            <br />
            <table width="100%">
                
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="GridView3" runat="server" Width="100%" AutoGenerateColumns="False"
                            HorizontalAlign="Center">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="Address"
                                    SortExpression="Address" HeaderText="Address">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="RT"
                                    SortExpression="RT" HeaderText="RT">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="RW"
                                    SortExpression="RW" HeaderText="RW">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Phone"
                                    SortExpression="Phone" HeaderText="Phone">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Fax"
                                    SortExpression="Fax" HeaderText="Fax">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
           
           </table>
    </fieldset>
    </asp:Panel>
    <br />
    <asp:Panel ID="Panel2" runat="server">
    <fieldset>
            <legend>Customer Delivery Address</legend>
            <br />
            <table width="100%">
                
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="GridView2" runat="server" Width="100%" AutoGenerateColumns="False"
                            HorizontalAlign="Center">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="Address"
                                    SortExpression="Address" HeaderText="Address">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="RT"
                                    SortExpression="RT" HeaderText="RT">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="2250px" DataField="RW"
                                    SortExpression="RW" HeaderText="RW">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Phone"
                                    SortExpression="Phone" HeaderText="Phone">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Fax"
                                    SortExpression="Fax" HeaderText="Fax">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
           
           </table>
    </fieldset>
    </asp:Panel>
    <br />
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" /> &nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" /> 
    
</asp:Content>
