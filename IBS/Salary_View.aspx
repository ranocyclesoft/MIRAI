<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Salary_View.aspx.vb" Inherits="IBS.Salary_View" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }

    </script>
    <h2>Parameter - Salary - View</h2>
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
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom"><b>Employee Code</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmployeeCodeSalary" MaxLength="100" CssClass="Txt" runat="server" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>


                <td width="250px" valign="bottom"><b>Basic Salary Min</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtBasicSalaryMin" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="ftbCooperativeAllowance" runat="server" TargetControlID="txtBasicSalaryMin"
                        FilterType="Custom, Numbers" ValidChars=",." />
                </td>

                <td width="250px" valign="bottom"><b>Basic Salary Max</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtBasicSalaryMax" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtBasicSalaryMax"
                        FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom"><b>Position Allowance</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPositionAllowance" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtPositionAllowance"
                        FilterType="Custom, Numbers" ValidChars=",." />
                </td>

                <td width="250px" valign="bottom"><b>Total Salary Min</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtTotalSalaryMin" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtTotalSalaryMin"
                        FilterType="Custom, Numbers" ValidChars=",." />
                </td>

                <td width="250px" valign="bottom"><b>Total Salary Max</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtTotalSalaryMax" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" TargetControlID="txtTotalSalaryMax"
                        FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">

                <td width="250px" valign="bottom"><b>Premi Allowance</b></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPremiAllowance" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" TargetControlID="txtPremiAllowance"
                        FilterType="Custom, Numbers" ValidChars=",." />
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
                    <br />
                    <br />
                </td>
                <td>
                    <br />
                    <br />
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
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" AllowSorting="True"
                    AutoGenerateColumns="False" DataKeyNames="Pk_MsSalary" EmptyDataText="No Data Available"
                    HorizontalAlign="Center" PageSize="50" Width="100%" RowDataBound="gvData_DataBound">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="SalaryCode" SortExpression="SalaryCode"
                            HeaderText="Salary Code">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="DateSalary" SortExpression="DateSalary"
                            HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="EmployeeCode" SortExpression="EmployeeCode"
                            HeaderText="Employee Code">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px"
                            DataField="EmployeeName" SortExpression="EmployeeName"
                            HeaderText="Employee Name">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:TemplateField HeaderText="Basic Salary" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="BasicSalary">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblBasicSalary"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <%-- <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="BasicSalary" SortExpression="BasicSalary"
                            HeaderText="Basic Salary" DataFormatString="Rp. {0:N2}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Position Allowance" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="PositionAllowance">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPositionAllowance"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>
                       <%-- <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="PositionAllowance" SortExpression="PositionAllowance"
                            HeaderText="Position Allowance" DataFormatString="Rp. {0:N2}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Premi Allowance" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="PremiAllowance">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblPremiAllowance"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Right" />
                        </asp:TemplateField>
                       <%-- <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="PremiAllowance" SortExpression="PremiAllowance"
                            HeaderText="Premi Allowance" DataFormatString="Rp. {0:N2}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="THR Allowance" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="THRAllowance">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTHRAllowance"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <%--<asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="THRAllowance" SortExpression="THRAllowance"
                            HeaderText="THR Allowance" DataFormatString="Rp. {0:N2}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>--%>
                        <asp:TemplateField HeaderText="Total Salary" ItemStyle-CssClass="GvItem"
                            ItemStyle-Width="100px" SortExpression="TotalSalary">
                            <ItemTemplate>
                                <asp:Label runat="server" ID="lblTotalSalary"></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Right" />
                        </asp:TemplateField>
                        <%--<asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="TotalSalary" SortExpression="TotalSalary" 
                            HeaderText="Total Salary" DataFormatString="Rp. {0:N2}">
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>--%>


                        <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                            ShowSelectButton="true">
                            <ControlStyle Width="24px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                            ShowEditButton="true">
                            <ControlStyle Width="24px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                        <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                            ShowDeleteButton="true">
                            <ControlStyle Width="35px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
                <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" /></td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" /></td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" /></td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" /></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
