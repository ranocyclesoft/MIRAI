<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TransType_Detail.aspx.vb" Inherits="IBS.TransType_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Transaction Type - Detail</h2>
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

                <td style="width: 159px"><b>Transaction Type Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTransCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="False" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 159px"><b>Transaction Type Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTransName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="False" ></asp:TextBox></td>
            </tr>


            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 159px"><b>Transaction Type Group <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTransGroup" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" Enabled="False"></asp:TextBox></td>
            </tr>
            

           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 159px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>

    <asp:Panel ID="pnlDetail1" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvAccNo" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvTransType" DataField="COAName" SortExpression="COAName" HeaderText="COA No" />
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

