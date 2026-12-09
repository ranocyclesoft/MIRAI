<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="VendorReceived_View.aspx.vb" Inherits="IBS.VendorReceived_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
    function OpenPopupSupplier(ctrl1, ctrl2) {
        window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getSupplierValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }
         </script>
    <h2>
        Finance & Accounting - Invoice Vendor Received- View</h2>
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
            <tr style="vertical-align: middle">
               
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>Vendor Received Code</b>
                </td>
                
                 <td width="250px" valign="bottom" style="height: 30px">
                    <b>Vendor Received Date</b>
                </td>

                <td width="250px" valign="bottom" style="height: 30px">
                    <b>Supplier</b>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle">
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtCodeSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    </b>
                </td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtStartSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtStartSearch" />
                    </b>
                </td>            
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                        <asp:HiddenField ID="hfrvsupplier" runat="server"  />
                    <asp:TextBox ID="txtInvoiceCode" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    <asp:Button ID="BtnBrowsevrsupplier" runat="server" Text="..." 
                        CssClass="Btn" />
                    </b>
                </td>   
            </tr>
            <tr>
            <td>
                &nbsp;</td>
            </tr>
           
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" Visible="True" runat="server" />
                </td>
                <td>
                  <br />
                    <br />
                </td>
                <%--<td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                    <br />
                </td>--%>
            </tr>
        </table>
    </fieldset>
    <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="pk_TrVendorReceived" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                <asp:BoundField DataField="VendorReceivedCode" HeaderText="Vendor Received Code" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="VendorReceivedCode" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="VendorReceivedDate" HeaderText="Vendor Received Date" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="120px"   SortExpression="VendorReceivedDate" DataFormatString="{0:dd-MMM-yyyy}">
                  <ItemStyle CssClass="GvItem" Width="120px" />
                </asp:BoundField>
                  <asp:BoundField DataField="SupplierName" HeaderText="Supplier" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="SupplierName" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="ApprovalStatus_VendorReceived" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="ApprovalStatus_VendorReceived" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="ApprovalRemaks_VendorReceived" HeaderText="Approval Remaks" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="ApprovalRemaks_VendorReceived" >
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
                <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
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
    
</asp:Content>

