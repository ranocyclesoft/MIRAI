<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PurchaseOrder_View.aspx.vb" Inherits="IBS.PurchaseOrder_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript">
        function OpenPopupPurchasePart(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }
   
        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
    </script> 
    <h2>
        Purchasing - Purchase Order - View</h2>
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
        <table width="70%">
             <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Purchase Order Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Purchase Order End Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPOStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtPOStartDate" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPOEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtPOEndDate" />
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Purchase Part Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Purchase Part Name</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                     <asp:HiddenField ID="hfItemCode" runat="server" />
                    <asp:TextBox ID="txtItemCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowseItemCode" runat="server" Text="..." CssClass="Btn" />
                </td>
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfItemName" runat="server" />
                    <asp:TextBox ID="txtItemName" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnBrowseItemName" runat="server" Text="..." CssClass="Btn" visible="false"/>
                </td>
                
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Price Minimum</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Price Maximum</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                     <asp:TextBox ID="txtPriceMin" CssClass="Txt" runat="server" Width="180px" OnTextChanged="txtPriceMin_TextChanged" AutoPostBack="true"></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtPriceMin" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
                <td width="250px" valign="top">
                  
                    <asp:TextBox ID="txtPriceMax" CssClass="Txt" runat="server" Width="180px" OnTextChanged="txtPriceMax_TextChanged" AutoPostBack="true"></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtPriceMax" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
                
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Purchase Order Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Supplier</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPOCode" CssClass="Txt" runat="server"  Width="180px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                </td>
                  <td width="250px" valign="top">
                    <asp:HiddenField ID="hfSupplier" runat="server" />
                    <asp:TextBox ID="txtSupplier" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnSupplier" runat="server" Text="..." CssClass="Btn"/>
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
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" Visible="True" runat="server" />

                </td>
               
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="PK_TrPurchaseOrderHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="PurchaseOrderCode" HeaderText="Purchase Order Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="PurchaseOrderCode" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="PurchaseOrderDate" HeaderText="Purchase Order Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="80px" SortExpression="PurchaseOrderDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="Suppliername" HeaderText="Supplier" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="Suppliername" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

               <%--  <asp:BoundField DataField="BranchName" HeaderText="Plant" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="BranchName" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>--%>

                  <asp:BoundField DataField="GrandTotal" HeaderText="Grand Total" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="GrandTotal" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                <asp:BoundField DataField="ApprovalStatus_PO" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ApprovalStatus_PO" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                  <asp:BoundField DataField="ApprovalRemarks_PO" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="ApprovalRemarks_PO" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="CancelDescription" HeaderText="Cancel Reason" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="CancelDescription" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="CloseDescription" HeaderText="Closed Reason" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="CloseDescription" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                  

                <asp:CommandField ControlStyle-Width="15px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                <ControlStyle Width="15px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>

                <asp:CommandField ControlStyle-Width="15px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                <ControlStyle Width="15px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="15px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                
                <ControlStyle Width="15px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                
                <asp:ButtonField ItemStyle-HorizontalAlign="Center" ButtonType="Link" CommandName="Cancel" Text="Cancel" ControlStyle-Width="15px" />
                 <asp:ButtonField ItemStyle-HorizontalAlign="Center" ButtonType="Link" CommandName="Close" Text="Close" ControlStyle-Width="15px" />
            </Columns>
        </asp:GridView>
       
        <br />
     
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

</asp:Content>

