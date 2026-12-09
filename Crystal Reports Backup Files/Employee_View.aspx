<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Employee_View.aspx.vb" Inherits="IBS.Employee_View" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


<h2>Parameter - Employee -  View</h2>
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
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom"><b>Employee Code</b></td>
                <td width="250px" valign="bottom"><b>Employee Name</b></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="top"><asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top"><asp:TextBox ID="txtNameSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox></td>
                
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td >&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />
                </td>
                <td>
                  <br />
                    <br />
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                    <br />
                </td>
                <td align="right">
                    
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" Width="100%" DataKeyNames="Pk_MsEmployee" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="EmployeeCode" SortExpression="EmployeeCode" HeaderText="Employee Code" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="300px" 
                            DataField="EmployeeName" SortExpression="EmployeeName" HeaderText="Employee Name" >
                        <ItemStyle CssClass="GvItem" Width="300px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="PositionName" SortExpression="PositionName" HeaderText="Position Name" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                         <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DepartmentName" SortExpression="DepartmentName" HeaderText="Department Name" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                         <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="EmployeeMobile" SortExpression="EmployeeMobile" HeaderText="Mobile" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                       <%-- <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" 
                            DataField="PositionName" SortExpression="PositionName" HeaderText="Position" >
                        <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>--%>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" 
                            SelectText="View" ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowEditButton="true" 
                            EditText="Edit" ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                            DeleteText="Delete" ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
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
