<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TenureAllowance_View.aspx.vb" Inherits="IBS.TenureAllowance_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>
        Parameter - Tenure Allowance - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    
    <asp:UpdatePanel ID="UpdatePanelSearchCriteria" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Search Criteria</legend>
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px" valign="bottom">
                            <b>Tenure Allowance Code</b>
                        </td>
                        <td width="250px" valign="bottom">
                            <b>Tenure Allowance Name</b>
                        </td>
                       
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px" valign="top">
                            <asp:TextBox ID="txtTenureCodeSearch" MaxLength="20" CssClass="Txt" runat="server"></asp:TextBox>
                        </td>
                        <td width="250px" valign="top">
                            <asp:TextBox ID="txtNameTenure" MaxLength="20" CssClass="Txt" runat="server"></asp:TextBox>
                        </td>
                        
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            &nbsp;
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="2">
                            <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                           <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                            &nbsp;&nbsp;&nbsp;&nbsp;
                            <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />
                        </td>
                        <td>
                            &nbsp;
                        </td>
                        <td align="right">
                        </td>
                    </tr>
                </table>
            </fieldset>
            <br />
            <fieldset>
                <legend>List Of Data</legend>
                <asp:GridView ID="gvData" runat="server" Width="100%" DataKeyNames="Pk_MsTenureAllowance"
                    AllowSorting="True" AutoGenerateColumns="False" HorizontalAlign="Center" 
                    PageSize="50" EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="AllowanceCode"
                            SortExpression="AllowanceCode" HeaderText="Tenure Allowance Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="AllowanceName"
                            SortExpression="AllowanceName" HeaderText="Tenure Allowance Name" >
                        <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="TenureAllowance"
                            SortExpression="TenureAllowance" HeaderText="Tenure Allowance Value" 
                            DataFormatString="{0:N0}" >
                        <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" SelectText="View"
                            ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowEditButton="true" EditText="Edit"
                            ControlStyle-Width="20px">
                            <ControlStyle Width="20px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                            ControlStyle-Width="20px">
                            <ControlStyle Width="20px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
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
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>
