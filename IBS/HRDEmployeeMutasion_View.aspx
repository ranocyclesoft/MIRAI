<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" 
CodeBehind="HRDEmployeeMutasion_View.aspx.vb" Inherits="IBS.HRDEmployeeMutasion_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        function OpenPopupDepartment(ctrl1, ctrl2) {
            window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupEmployee(ctrl1, ctrl2) {
            window.open("PopUp/PopEmployee.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script>

    <h2>
        HRD - Promotion / Rotation / Mutation Request - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="vertical-align:middle;">
                <td valign="bottom" style="width: 258px; height: 30px;"><b>Department</b></td>
                <td width="250px" valign="bottom" style="height: 30px"><b>Employee Name</b></td>
            </tr>
            <tr style="vertical-align: middle;">
                <td valign="top" style="width: 258px; height: 10px;">
                    <asp:HiddenField ID="hfDepartmentMutasion" runat="server" />
                    <asp:TextBox ID="txtDepartmentMutasion" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowseDepartmentMutasion" runat="server" Text="..." CssClass="Btn" />
                </td>
                <td width="250px" valign="top" style="height: 10px">
                     <asp:HiddenField ID="hfEmployeeMutasion" runat="server" />
                    <asp:TextBox ID="txtEmployeeMutasion" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowseEmployeeMutasion" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 258px">
                    <b>Employee Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Periode Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Periode End Date</b>
                </td>
                
            </tr>

            
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 258px">
                    <asp:TextBox ID="txtNik" CssClass="Txt" onkeypress="return blockSpecialChar(event)" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPriodStart" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtPriodStart" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPriodeEnd" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtPriodeEnd" />
                </td>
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
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_TrHRDEmployeeMutasionHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="CodeEmployeeMutasion" HeaderText="Employee Mutasion Code" ItemStyle-CssClass="GvItem"
                    SortExpression="CodeEmployeeMutasion" >
                <ItemStyle CssClass="GvItem" />
                </asp:BoundField>
                <asp:BoundField DataField="NIK" HeaderText="Employee Code" ItemStyle-CssClass="GvItem"
                    SortExpression="NIK" >
                <ItemStyle CssClass="GvItem" />
                </asp:BoundField>
                <asp:BoundField DataField="EmployeeName" HeaderText="Employee Name" ItemStyle-CssClass="GvItem"
                    SortExpression="EmployeeName" >
                <ItemStyle CssClass="GvItem" />
                </asp:BoundField>
                <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" ItemStyle-CssClass="GvItem"
                    SortExpression="DepartmentName" >
                <ItemStyle CssClass="GvItem" />
                </asp:BoundField>
                <asp:BoundField DataField="Date" HeaderText="Period" ItemStyle-CssClass="GvItem"
                    SortExpression="Date" DataFormatString="{0:dd-MMM-yyyy}">
                <ItemStyle CssClass="GvItem" />
                </asp:BoundField>
                <asp:BoundField DataField="MutasionType" HeaderText="Application Type" ItemStyle-CssClass="GvItem"
                    SortExpression="MutasionType" >
                <ItemStyle CssClass="GvItem" />
                </asp:BoundField>
                <asp:BoundField DataField="ApprovalStatus_EmployeeMutasion" HeaderText="Approval Status"
                    SortExpression="ApprovalStatus_EmployeeMutasion" />
                <asp:BoundField DataField="ApprovalRemaks_EmployeeMutasion" HeaderText="Approval Remaks"
                    SortExpression="ApprovalRemaks_EmployeeMutasion" />
                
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
                <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
            </Columns>
        </asp:GridView>
         </ContentTemplate>
    </asp:UpdatePanel>
        <br />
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
    </fieldset>

</asp:Content>
