<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalesOrderApproval_View.aspx.vb" Inherits="IBS.SalesOrderApproval_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val3;
        }


        function OpenPopupItem(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

       
   
    </script> 
    <h2>
        Sales - Sales Order - Approval View</h2>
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
                <td valign="bottom" style="width: 255px">
                    <b>Sales Order Start Date</b>
                </td>
                <td width="250px" valign="bottom" style="width: 490px">
                    <b>Sales Order End Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 255px">
                    <asp:TextBox ID="txtSOStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtSOStartDate" />
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtSOEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtSOEndDate" />
                </td>
                
            </tr>
            <%--<tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Item Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Item Name</b>
                </td>
                
            </tr>--%>
            <%--<tr style="height: 30px; vertical-align: middle;">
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
                
            </tr>--%>

            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 255px">
                    <b>Sales Order Code</b>
                </td>
                <td width="250px" valign="bottom" style="width: 490px">
                    <b>Customer Name</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 255px">
                    <asp:TextBox ID="txtSOCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top" style="width: 490px">
                      <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:TextBox ID="txtCustomer" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnCustomer" runat="server" Text="..." CssClass="Btn" />
                    
                </td>
                
            </tr>
            
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 255px">
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    

                </td>
               
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>List Of Data</legend>
        
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="PK_TrSalesOrderHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="SalesOrderCode" HeaderText="Sales Order Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="SalesOrderCode" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                <asp:BoundField DataField="SalesOrderDate" HeaderText="Sales Order Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="SalesOrderDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                 <asp:BoundField DataField="POCode" HeaderText="PO No" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="POCode" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                <asp:BoundField DataField="CustName" HeaderText="Customer Name" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="CustName" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <%-- <asp:BoundField DataField="ItemParentName" HeaderText="Item Name" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ItemParentName" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>--%>
               

                 <asp:BoundField DataField="ApprovalStatus_SalesOrder" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ApprovalStatus_SalesOrder" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                  <asp:BoundField DataField="ApprovalRemarks_SalesOrder" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="150px" SortExpression="ApprovalRemarks_SalesOrder" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>


              

                
                  <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="Approval"
                    ShowSelectButton="true" >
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
