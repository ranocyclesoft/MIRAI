<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PurchaseRequest_View.aspx.vb" Inherits="IBS.PurchaseRequest_View" %>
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

        function blockSpecialChar(e) {
            var k = e.keyCode;
            return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
        }
   
    </script> 
    <h2>
        Purchasing - Purchase Request - View</h2>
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
        <table width="40%">
             <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Purchase Request Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Purchase Request End Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPRStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtPRStartDate" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPREndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtPREndDate" />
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
                    <b>Purchase Request Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Status</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPRCode" CssClass="Txt" runat="server" Width="180px" onkeypress="return blockSpecialChar(event)"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                     <asp:DropDownList ID="ddlStatus" runat="server">
                         <asp:ListItem> </asp:ListItem>
                         <asp:ListItem Value="0">Unclosed</asp:ListItem>
                         <asp:ListItem Value="1">Closed</asp:ListItem>

                            </asp:DropDownList>
                    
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
            AutoGenerateColumns="False" DataKeyNames="PK_TrPurchaseRequestHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="PurchaseRequestCode" HeaderText="Purchase Request Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="PurchaseRequestCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="PurchaseRequestDate" HeaderText="Purchase Request Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="PurchaseRequestDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="EmployeeName" HeaderText="Requestor" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="EmployeeName" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                 <asp:BoundField DataField="ApprovalStatus_PR" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ApprovalStatus_PR" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                  <asp:BoundField DataField="ApprovalRemarks_PR" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="250px" SortExpression="ApprovalRemarks_PR" >
                <ItemStyle CssClass="GvItem" Width="200px" />
                </asp:BoundField>


                <asp:BoundField DataField="ClosingReason" HeaderText="Closed Reason" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="250px" SortExpression="ClosingReason" >
                <ItemStyle CssClass="GvItem" Width="200px" />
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
                <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                
                <asp:ButtonField ItemStyle-HorizontalAlign="Center" ButtonType="Link" CommandName="Close" Text="Close" ControlStyle-Width="20px" />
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
