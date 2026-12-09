<%@ Page Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="SalesReturn_View.aspx.vb" 
    Inherits="IBS.SalesReturn_View" 
    MasterPageFile="~/MasterPage.Master"
    MaintainScrollPositionOnPostback="true"%>

<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        var ryan = 'keren';
    </script>

    <h2>Delivery - Sales Return - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
         <legend>Search Criteria</legend>
                <table width="70%">
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 233px"><b>Sales Return Start Date</b></td>
                <td valign="bottom" style="width: 490px"><b>Sales Return End Date</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 233px">
                    <asp:TextBox ID="txtSalesReturnStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender 
                        ID="CalendarExtender1" 
                        Format="dd-MMM-yyyy" 
                        runat="server"
                        TargetControlID="txtSalesReturnStartDate" />
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtSalesReturnEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender 
                        ID="CalendarExtender2" 
                        Format="dd-MMM-yyyy" 
                        runat="server"
                        TargetControlID="txtSalesReturnEndDate" />
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 233px"><b>Sales Return Code</b></td>
                <td valign="bottom" style="width: 490px"><b>Return Code</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 233px">
                    <asp:TextBox ID="txtSalesReturnCodeSearch" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtReturnCodeSearch" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
            </tr>

            <tr><td>&nbsp;&nbsp;&nbsp;&nbsp;</td><td>&nbsp;&nbsp;&nbsp;&nbsp;</td></tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />
                </td>
            </tr>
        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>List Of Data</legend>
        <asp:GridView
            ID="gvData"
            runat="server"
            AllowSorting="true"
            AutoGenerateColumns="false"
            DataKeyNames="Pk_TrSalesReturnHeader"
            EmptyDataText="No Data Available"
            HorizontalAlign="Center"
            PageSize="50"
            Width="100%">

            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />

            <Columns>
                <asp:BoundField DataField="SalesReturnCode" HeaderText="Sales Return Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="SalesReturnCode" >
                <ItemStyle CssClass="GvItem" Width="80px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="SalesReturnDate" HeaderText="Date" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="SalesReturnDate" DataFormatString="{0:dd-MMM-yyyy}">
                <ItemStyle CssClass="GvItem" Width="80px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="ReturnCode" HeaderText="Return Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="ReturnCode" >
                <ItemStyle CssClass="GvItem" Width="80px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="CustName" HeaderText="Customer" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="200px"  SortExpression="CustName" >
                <ItemStyle CssClass="GvItem" Width="200px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="200px"  SortExpression="Description" >
                <ItemStyle CssClass="GvItem" Width="200px" HorizontalAlign="Left"/>
                </asp:BoundField>

                <asp:BoundField DataField="ApprovalStatus_SalesReturn" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="150px"  SortExpression="ApprovalStatus_SalesReturn" >
                <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="ApprovalRemarks_SalesReturn" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="150px"  SortExpression="ApprovalRemarks_SalesReturn" >
                <ItemStyle CssClass="GvItem" Width="150px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:CommandField ControlStyle-Width="40px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                <ControlStyle Width="40px" />
                <ItemStyle HorizontalAlign="Center" Width="40px"/>
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="40px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                <ControlStyle Width="40px" />
                <ItemStyle HorizontalAlign="Center" Width="40px"/>
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="40px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                <ControlStyle Width="40px" />
                <ItemStyle HorizontalAlign="Center" Width="40px"/>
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