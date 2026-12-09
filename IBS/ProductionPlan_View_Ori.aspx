<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionPlan_View_Ori.aspx.vb" Inherits="IBS.ProductionPlan_View_Ori" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
     <script type="text/javascript">
         function OpenPopupBranchName(ctrl1, ctrl2) {
             window.open("PopUp/PopBranchName.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
             return false;
         }

         function getBranchNameValue(ctrl1, ctrl2, val1, val2) {
             document.getElementById(ctrl1).value = val1;
             document.getElementById(ctrl2).value = val2;
         }

         function OpenPopupWorkOrderCodeSearch(ctrl1, ctrl2) {
             window.open("PopUp/PopWorkOrderCodeSearch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
             return false;
         }

         function getWorkOrderCodeSearchValue(ctrl1, ctrl2, val1, val2) {
             document.getElementById(ctrl1).value = val1;
             document.getElementById(ctrl2).value = val2;
         }

         function OpenPopupItemNameSearch(ctrl1, ctrl2) {
             window.open("PopUp/PopItemNameSearch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
             return false;
         }

         function getItemNameSearchValue(ctrl1, ctrl2, val1, val2) {
             document.getElementById(ctrl1).value = val1;
             document.getElementById(ctrl2).value = val2;
         }
           </script>

<h2>PPIC - Production Plan - View</h2>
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
                <td width="250px" valign="bottom"><b>Production Plan Code</b></td>
                <td width="250px" valign="bottom"><b>Plant</b></td>
                <td>&nbsp;</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="top"><asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox></td>
                 <td style="width: 250px">
                            <asp:HiddenField ID="hfBranchSearch" runat="server" />
                            <asp:TextBox ID="txtBranchSearch" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranchSearch" runat="server" CssClass="Btn" Text="..." />
                        </td>
                </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom"><b>Start Date</b></td>
                <td width="250px" valign="bottom"><b>End Date</b></td>
                <td>&nbsp;</td>
            </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="top"><asp:TextBox ID="txtStartDateSearch" MaxLength="50" CssClass="Txt" runat="server" autocomplete="off"></asp:TextBox><ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server" TargetControlID="txtStartDateSearch" /> </td>
                <td width="250px" valign="top"><asp:TextBox ID="txtEndDateSearch" MaxLength="50" CssClass="Txt" runat="server" autocomplete="off"></asp:TextBox><ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server" TargetControlID="txtEndDateSearch" /></td>
                </tr>
       

                <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom"><b>Work Order Code</b></td>
                <td width="250px" valign="bottom"><b>Item Name</b></td>
                <td>&nbsp;</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                      <td style="width: 250px">
                            <asp:HiddenField ID="hfWorkOrderCode" runat="server" />
                            <asp:TextBox ID="txtWorkOrderCode" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseWorkOrderCode" runat="server" CssClass="Btn" Text="..." />
                        </td>
                  <td style="width: 250px">
                            <asp:HiddenField ID="hfItem" runat="server" />
                            <asp:TextBox ID="txtitem" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseItem" runat="server" CssClass="Btn" Text="..." />
                        </td>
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
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>   
                <asp:Panel ID="gridViewPnl" runat="server" ScrollBars="Horizontal" Width="100%">
                       <asp:GridView ID="gvData" runat="server" AllowSorting="True" 
            AutoGenerateColumns="false" DataKeyNames="Pk_TrProductionPlan" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="130%" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ProductionPlanCode" SortExpression="ProductionPlanCode" 
                        HeaderText="Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ProductionPlanDate" SortExpression="ProductionPlanDate" 
                        HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}">
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="BranchName" SortExpression="BranchName" 
                        HeaderText="Plant Name" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ProductionPlanType" SortExpression="ProductionPlanType" 
                        HeaderText="Type" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ProductionPlanProcess" SortExpression="ProductionPlanProcess" 
                        HeaderText="Process" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="SalesOrderCode" SortExpression="SalesOrderCode" 
                        HeaderText="SO Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="WorkOrderCode" SortExpression="WorkOrderCode" 
                        HeaderText="WO Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="CustName" SortExpression="CustName" 
                        HeaderText="Customer Name" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ItemParentName" SortExpression="ItemParentName" 
                        HeaderText="Item Name" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="MachineName" SortExpression="MachineName" 
                        HeaderText="Machine" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ProdPlanStartDateTime" SortExpression="ProdPlanStartDateTime"  
                        HeaderText="Start"  DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}">
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="ProdPlanFinishDateTime" SortExpression="ProdPlanFinishDateTime" 
                        HeaderText="Finish" DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}">
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                        DataField="StatusProdPlan" SortExpression="StatusProdPlan" 
                        HeaderText="Status" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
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
                        ShowDeleteButton="true" visible ="true">
                        <ControlStyle Width="35px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView> 
               </asp:Panel>         
                      
               <%--  <asp:GridView ID="gvData" runat="server" AllowSorting="True" 
            AutoGenerateColumns="false" DataKeyNames="Pk_TrProductionPlan" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ProductionPlanCode" SortExpression="ProductionPlanCode" 
                            HeaderText="Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ProductionPlanDate" SortExpression="ProductionPlanDate" 
                            HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}">
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="BranchName" SortExpression="BranchName" 
                            HeaderText="Plant Name" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ProductionPlanType" SortExpression="ProductionPlanType" 
                            HeaderText="Type" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                              <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ProductionPlanProcess" SortExpression="ProductionPlanProcess" 
                            HeaderText="Process" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                         <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="SalesOrderCode" SortExpression="SalesOrderCode" 
                            HeaderText="SO Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                            <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="WorkOrderCode" SortExpression="WorkOrderCode" 
                            HeaderText="WO Code" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="CustName" SortExpression="CustName" 
                            HeaderText="Customer Name" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ItemParentName" SortExpression="ItemParentName" 
                            HeaderText="Item Name" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="MachineName" SortExpression="MachineName" 
                            HeaderText="Machine" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ProdPlanStartDateTime" SortExpression="ProdPlanStartDateTime"  
                            HeaderText="Start"  DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}">
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ProdPlanFinishDateTime" SortExpression="ProdPlanFinishDateTime" 
                            HeaderText="Finish" DataFormatString="{0:dd-MMM-yyyy HH:mm:ss}">
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                                 <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="StatusProdPlan" SortExpression="StatusProdPlan" 
                            HeaderText="Status" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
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
                    ShowDeleteButton="true" visible ="true">
                        <ControlStyle Width="35px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>--%>
             
              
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

                    <br />

                   <table>
                    <tr align="right">
                       
                        <td style="height: 32px"><asp:Button ID="btnCheckConflicted" CssClass="Btn" runat="server" Text="Check Conflicted" /></td>
                           <td >&nbsp;&nbsp;&nbsp;</td>
                         <td style="height: 32px"><asp:Button ID="btnOptimize" CssClass="Btn" Text="Optimize" runat="server" /></td>
                              <td >&nbsp;&nbsp;&nbsp;</td>
                        <td style="height: 32px"><asp:Button ID="btnSave" CssClass="Btn" Text="Save" runat="server" /></td>                      
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
