<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="GoodsReceive_View.aspx.vb" Inherits="IBS.GoodsReceive_View" %>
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
   
    </script> 
    <h2>
        Purchasing - Goods Receive - View</h2>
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
                    <b>Goods Receive Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Goods Receive End Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtGRStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtGRStartDate" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtGREndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtGREndDate" />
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
                    <b>Goods Receive Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Supplier Name</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtGRCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                      <asp:HiddenField ID="hfSupplier" runat="server" />
                    <asp:TextBox ID="txtSupplier" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnSupplier" runat="server" Text="..." CssClass="Btn" />
                    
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
            AutoGenerateColumns="False" DataKeyNames="PK_TrGoodReceiveHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="GoodReceiveCode" HeaderText="Goods Receive Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="150px"  SortExpression="GoodReceiveCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="GoodReceiveDate" HeaderText="Goods Receive Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="GoodReceiveDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="PurchaseOrderCode" HeaderText="Purchase Order Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="PurchaseOrderCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="SupplierName" HeaderText="Supplier Name" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="250px" SortExpression="SupplierName" >
                <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:BoundField>

                 <asp:BoundField DataField="ApprovalStatus_GR" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ApprovalStatus_GR" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                  <asp:BoundField DataField="ApprovalRemarks_GR" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="250px" SortExpression="ApprovalRemarks_GR" >
                <ItemStyle CssClass="GvItem" Width="250px" />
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
                <asp:CommandField ControlStyle-Width="24px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                
               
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
