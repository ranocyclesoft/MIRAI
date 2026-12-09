<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Currency_Detail.aspx.vb" Inherits="IBS.Currency_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Parameter - Currency - Detail</h2>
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

                <td style="width: 128px"><b>Currency Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCurrencyCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 128px"><b>Currency Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCurrencyName" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>


            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 128px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" Enabled="false" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            

           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 128px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>
    
<asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvItem" DataField="StartDate" 
                                    SortExpression="StartDate" HeaderText="Start Date" 
                                    DataFormatString="{0:dd-MMM-yyyy}" >
                                <ItemStyle CssClass="gvItem" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvItem" DataField="EndDate" 
                                    SortExpression="EndDate" HeaderText="End Date" 
                                    DataFormatString="{0:dd-MMM-yyyy}" >
                                <ItemStyle CssClass="gvItem" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvItem" DataField="Type" 
                                    SortExpression="Type" HeaderText="Type" >
                                <ItemStyle CssClass="gvItem" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvItem" DataField="ValueCurrency" 
                                    SortExpression="ValueCurrency" HeaderText="Value Currency" 
                                    DataFormatString="{0:0,0}" >
                                <ItemStyle CssClass="gvItem" />
                                </asp:BoundField>
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
