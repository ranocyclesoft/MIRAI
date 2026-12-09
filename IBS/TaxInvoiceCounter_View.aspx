<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TaxInvoiceCounter_View.aspx.vb" Inherits="IBS.TaxInvoiceCounter_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


<h2>Parameter - Tax Invoice Counter -  View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="vertical-align:middle;">
                <td valign="bottom" style="height: 30px; width: 209px;"><b>Start Date</b></td>
                <td valign="bottom" style="height: 30px; width: 185px;"><b>End Date</b></td>
                <td style="height: 30px"></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td valign="top" style="width: 209px">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server" Width="122px"></asp:TextBox>

                    <ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtIDSearch" />
                </td>
                <td valign="top" style="width: 185px">
                    <asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>

                    <ajaxtoolkit:calendarextender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtNameSearch" />
                </td>
                
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 209px" >&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnCreate" CssClass="Btn" Text="Create New" runat="server" />
                    </td>
                <td>
                  <br />
                    <br />
                </td>
                <%--<td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                </td>--%>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                 <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_MsTaxInvoiceCounter" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" 
                            DataField="TaxInvoiceCode" SortExpression="TaxInvoiceCode" 
                            HeaderText="Tax Invoice No" >
                        <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" 
                            DataField="TaxInvoiceNoStart" SortExpression="TaxInvoiceNoStart" 
                            HeaderText="Tax Invoice No Start" >
                        <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" 
                            DataField="TaxInvoiceNoEnd" SortExpression="TaxInvoiceNoEnd" 
                            HeaderText="Tax Invoice No End" >
                        <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" 
                            DataField="StarDate" SortExpression="StarDate" DataFormatString="{0:dd-MMM-yyyy}"
                            HeaderText="Start Date" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" 
                            DataField="EndDate" SortExpression="EndDate" DataFormatString="{0:dd-MMM-yyyy}"
                            HeaderText="End Date" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>

                    <%--<asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>--%>
                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                        <ControlStyle Width="35px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
                <table>
                    <tr align="right">
                        <td><asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" /></td>
                        <td><asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" /></td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td><asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" /></td>
                        <td><asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" /></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
