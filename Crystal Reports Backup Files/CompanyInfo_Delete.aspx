<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="CompanyInfo_Delete.aspx.vb" Inherits="IBS.CompanyInfo_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Company Info - Delete</h2>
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
                    <b>RT<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtrt" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>RW<font color="#FF0000" size="2"> *</font></b>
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
                   <asp:TextBox ID="txtphone" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                   </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Fax<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                   <asp:TextBox ID="txtfax" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvAccNo" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvAccNo" DataField="AccNo" SortExpression="AccNo" HeaderText="Account Code" >
                                <ItemStyle CssClass="gvAccNo" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvAccNo" DataField="AccName" SortExpression="AccName" HeaderText="Account Name" >
                                <ItemStyle CssClass="gvAccNo" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvAccNo" DataField="BankName" SortExpression="BankName" HeaderText="Bank" >
                                <ItemStyle CssClass="gvAccNo" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvAccNo" DataField="COAName" SortExpression="COAName" HeaderText="COA Code" >
                                <ItemStyle CssClass="gvAccNo" />
                                </asp:BoundField>
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />&nbsp
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

