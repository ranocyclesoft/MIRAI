<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Closing_Detail.aspx.vb" Inherits="IBS.Closing_Detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>
        Finance & Accounting - Closing - <asp:Label ID="lblJudul" runat="server" /></h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelDetail" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Header</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Plant<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPlant" runat="server" CssClass="Txt" Width="190px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Period<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPeriod" runat="server" CssClass="Txt" Width="100px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                </table>
            </fieldset>
            <br />
           
        <asp:Panel ID="Panel2" runat="server" >
            <br />
            <fieldset>
                <legend>Detail</legend>
                <br />
                <table width="100%">
                
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:GridView ID="GvPosting" runat="server" Width="100%" AutoGenerateColumns="False"
                                HorizontalAlign="Center" PageSize="10">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <PagerStyle CssClass="GvPager" />
                                <Columns>                               
                                    <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="325px" DataField="COA"
                                        SortExpression="COA" HeaderText="COA">
                                        <ItemStyle CssClass="GvItem" Width="325px" />
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Value"
                                        SortExpression="Value" HeaderText="Value">
                                        <ItemStyle CssClass="GvItem" Width="100px" />
                                    </asp:BoundField>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            &nbsp
                        </td>
                    </tr>
                </table>
            </fieldset>
            <br />
        </asp:Panel>
            <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    


</asp:Content>
