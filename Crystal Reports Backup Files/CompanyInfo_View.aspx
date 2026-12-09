<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="CompanyInfo_View.aspx.vb" Inherits="IBS.CompanyInfo_View" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        Parameter - Company Info - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_MsCompanyProfile" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                <asp:BoundField DataField="CompanyName" HeaderText="Company Name" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="CompanyName" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="CompanyAddress1" HeaderText="Address 1" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="CompanyAddress1" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                  <asp:BoundField DataField="CompanyAddress2" HeaderText="Address 2" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="CompanyAddress2" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                  <asp:BoundField DataField="CompanyZipCode" HeaderText="Zip Code" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="CompanyZipCode" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="CompanyPhoneNo" HeaderText="Phone" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="CompanyPhoneNo" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="CompanyFaxNo" HeaderText="Fax" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="CompanyFaxNo" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="CompanyEmail" HeaderText="Email" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="CompanyEmail" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
               
                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
               <%-- <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>--%>
                
            </Columns>
        </asp:GridView>
         </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" Visible="True" runat="server" />
                </td>
         &nbsp;&nbsp;&nbsp;&nbsp;
                <%--<td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                   
                  <br />
                    <br />
                </td>--%>
            </tr>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" />
                        </td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" />
                        </td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" />
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    
</asp:Content>

