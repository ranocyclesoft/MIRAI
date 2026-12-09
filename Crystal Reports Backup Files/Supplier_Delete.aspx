<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Supplier_Delete.aspx.vb" Inherits="IBS.Supplier_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Parameter - Supplier - Delete</h2>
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

                <td width="150px" style="height: 30px"><b>Supplier Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">
                            <asp:Label ID="txtSupplierCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Supplier Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtSupplierName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
           <%-- <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Supplier Type<font color="#FF0000" size="2"> *</font></td>
                <td> 
                   <asp:DropDownList ID="ddlSupType" runat="server" Enabled="false">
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
                            <asp:TextBox ID="txtCoaSupplier" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseCoaSupplier" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Address<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtaddress" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>RT<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtrt" Width="67px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>RW<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtrw" Width="67px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Phone</b></td>
                <td><asp:TextBox ID="txtphone" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Fax</b></td>
                <td><asp:TextBox ID="txtfax" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Website</b></td>
                <td><asp:TextBox ID="txtwebsite" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Email</b></td>
                <td><asp:TextBox ID="txtemail" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>NPWP No</b></td>
                <td><asp:TextBox ID="txtNoNPWP" runat="server" CssClass="Txt" Width="25px" Enabled="false"></asp:TextBox>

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
                <td width="150px"><b>NPWP Name</b></td>
                <td><asp:TextBox ID="txtnpwpname" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>NPWP Address</b></td>
                <td><asp:TextBox ID="txtnpwpaddress" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr>
            <td>
                <b>NIK </b></td>
            <td>
                <asp:TextBox ID="txtNikSupplier" runat="server" CssClass="Txt" Width="400px" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr>
            <td>
                <b>Payment Term <font color="#FF0000" size="2"> *</font></b></td>
            <td>
                <asp:DropDownList ID="ddlPaymentTerm" runat="server" AutoPostBack="true" Width="215px" Enabled="false">
                    <asp:ListItem Value="1">Cash Before Delivery</asp:ListItem>
                    <asp:ListItem Value="2">Cash On Delivery</asp:ListItem>
                    <asp:ListItem Value="3">Due Date After Invoice</asp:ListItem>
                    <asp:ListItem Value="4">Due Date On Delivery Note</asp:ListItem>
                </asp:DropDownList>
                       </td>
            </tr>
                <tr id="trDay" style="height:30px;vertical-align:middle;" runat="server">
                <td width="150px"><b>Term Days<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtdays" Width="57px"  runat="server" CssClass="Txt" Enable="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Account</legend>
                    <br />
                    <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvSupAcc" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:BoundField DataField="BankName" HeaderText="Bank" ItemStyle-CssClass="gvSupAcc" SortExpression="BankName">
                                <ItemStyle CssClass="gvSupAcc" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvSupAcc" DataField="AccountNo" SortExpression="AccountNo" HeaderText="Account No" >
                                <ItemStyle CssClass="gvSupAcc" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvSupAcc" DataField="AccountName" SortExpression="AccountName" HeaderText="Account Name" >
                                <ItemStyle CssClass="gvSupAcc" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvSupAcc" DataField="Branch" SortExpression="Branch" HeaderText="Branch" >
                                <ItemStyle CssClass="gvSupAcc" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvSupAcc" DataField="CurrencyName" SortExpression="CurrencyName" HeaderText="Currency" >
                                <ItemStyle CssClass="gvSupAcc" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
                </asp:Panel>
                    <br />
                    <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Contact</legend>
                    <br />
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvSuppCon" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="75px" DataField="ContactName" SortExpression="ContactName" HeaderText="Contact Name" />
                                <asp:BoundField ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="75px" DataField="Phone" SortExpression="Phone" HeaderText="Phone" />
                                <asp:BoundField ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="75px" DataField="Fax" SortExpression="Fax" HeaderText="Fax" />
                                <asp:BoundField ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="75px" DataField="Mobile" SortExpression="Mobile" HeaderText="Mobile" />
                                <asp:BoundField ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="75px" DataField="Email" SortExpression="Email" HeaderText="Email" />
                                <asp:BoundField ItemStyle-CssClass="gvSuppCon" ItemStyle-Width="75px" DataField="Position" SortExpression="Position" HeaderText="Position" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
            <%--<asp:Panel ID="Panel3" runat="server">
                <fieldset>
                    <legend>Delivery Address</legend>
                    <br />
                    <asp:Panel ID="Panel4" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GridView1" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GridView1" ItemStyle-Width="75px" DataField="BranchCode" SortExpression="BranchCode" HeaderText="Plant" />
                                <asp:BoundField ItemStyle-CssClass="GridView1" ItemStyle-Width="150px" DataField="AddressDelivery" SortExpression="AddressDelivery" HeaderText="Address" />
                                <asp:BoundField ItemStyle-CssClass="GridView1" ItemStyle-Width="75px" DataField="Phone" SortExpression="Phone" HeaderText="Phone" />
                                <asp:BoundField ItemStyle-CssClass="GridView1" ItemStyle-Width="75px" DataField="Description" SortExpression="Description" HeaderText="Description" />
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
