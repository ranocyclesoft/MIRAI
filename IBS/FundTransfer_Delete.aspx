<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="FundTransfer_Delete.aspx.vb" Inherits="IBS.FundTransfer_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Finance & Accounting - Fund Transfer - Delete</h2>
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
                    <b>Fund Transfer Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtftcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Fund Transfer Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtFundDate" MaxLength="50" Width="250px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                   <%-- <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtFundDate" />--%>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
            <td style="width:70px"><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantTransfer" runat="server" />
                            <asp:TextBox ID="txtplanttransfer" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                           <%-- <asp:Button ID="BtnPlantTransfer" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </td>
                </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Type Fund Transfer<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td style="width: 237px">
                                <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" Enabled="false">
                        <asp:ListItem Text="Cash" Selected="True" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Cheque" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Giro" Value="3"></asp:ListItem>
                    </asp:RadioButtonList>
                            </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Document Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtdocumentno" MaxLength="50" Width="250px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            </table>
    </fieldset>

<asp:Panel ID="PanelDay" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
        <asp:Panel ID="pnlday" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvFund" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="Type" SortExpression="Type" HeaderText="Type" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="COAName" SortExpression="COAName" HeaderText="Bank"/>
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="CurrencyCode" SortExpression="CurrencyCode" HeaderText="Currency" ItemStyle-HorizontalAlign="Center" />    
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="Rate" SortExpression="Rate" HeaderText="Rate" ItemStyle-HorizontalAlign="Right" />  
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="Amount" SortExpression="Amount" HeaderText="Amount" ItemStyle-HorizontalAlign="Right"/>    
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="TotalAmount" SortExpression="TotalAmount" HeaderText="Total Amount" ItemStyle-HorizontalAlign="Right"/>    
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

