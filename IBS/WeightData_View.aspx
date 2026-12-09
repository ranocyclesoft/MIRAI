<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="WeightData_View.aspx.vb" Inherits="IBS.WeightData_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
       <script type = "text/javascript">
        function isAlphaNumeric(keyCode)
        {
            return ((keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 90) || keyCode == 8)
        }
    </script>
    <h2>
        QC - Weight Data- View</h2>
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
                    <b>Weight Data Code</b>
                </td>
                
                 <td width="250px" valign="bottom" style="height: 30px">
                    <b>Start Date </b>
                </td>

                <td width="250px" valign="bottom" style="height: 30px">
                    <b>End Date </b>
                </td>
            </tr>
            <tr style="vertical-align: middle">
                <td width="250px" valign="bottom" style="height: 29px">
                    <b>
                    <asp:TextBox ID="txtCodeSearch" MaxLength="50" CssClass="Txt" onkeydown = "return isAlphaNumeric(event.keyCode);" runat="server"></asp:TextBox>
                    </b>
                </td>
                <td width="250px" valign="bottom" style="height: 29px">
                    <b>
                    <asp:TextBox ID="txtStartSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                                TargetControlID="txtStartSearch" />
                    </b>
                </td>            
                <td width="250px" valign="bottom" style="height: 29px">
                    <b>
                    <asp:TextBox ID="txtEndSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                                TargetControlID="txtEndSearch" />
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
            AutoGenerateColumns="False" DataKeyNames="Pk_TrWeightDataHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>

                
                <asp:BoundField DataField="WeightDataCode" HeaderText="Weight Data Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="WeightDataCode" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
               <%-- <asp:BoundField DataField="WeightDate" HeaderText="Date" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="WeightDate" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>--%>

                 <asp:BoundField DataField="WeightDate" HeaderText="Date" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="Date" DataFormatString="{0:dd-MMM-yyyy}">
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>

                <asp:BoundField DataField="WorkOrderCode" HeaderText="Work Order" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="WorkOrderCode" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="ItemParentCode" HeaderText="Item Code" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="ItemParentCode" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                  <asp:BoundField DataField="ItemParentName" HeaderText="Item Name" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="ItemParentName" >
                  <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="ApprovalStatus_WeightData" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="ApprovalStatus_WeightData" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="ApprovalRemaks_WeightData" HeaderText="Approval Remaks" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px" SortExpression="ApprovalRemaks_WeightData" >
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

