<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="DocumentReminder_View.aspx.vb" Inherits="IBS.DocumentReminder_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


<h2>Utility - Document Reminder - View</h2>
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
                <td width="250px" valign="bottom"><b>Document Code</b></td>
                <td width="250px" valign="top"><asp:TextBox ID="txtDocumentCode" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox></td>
                

                <td width="250px" valign="bottom"><b>Start Due Date</b></td>
               <td width="250px" valign="top"><asp:TextBox ID="txtStartDueDateSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtStartDueDateSearch" />
                </td>
                
                <td width="250px" valign="bottom"><b>End Due Date</b></td>                
              <td width="250px" valign="top"><asp:TextBox ID="txtEndDueDateSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtEndDueDateSearch" />
                </td>       
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom"><b>Document Name</b></td>
                <td width="250px" valign="top"><asp:TextBox ID="txtDocumentName" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox>
                </td>

              <td width="250px" valign="bottom"><b>Actual Start Date</b></td>
               <td width="250px" valign="top"><asp:TextBox ID="txtStartDateSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtStartDateSearch" />
                </td>
                
                <td width="250px" valign="bottom"><b>Actual End Date</b></td>                
              <td width="250px" valign="top"><asp:TextBox ID="txtEndDateSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtEndDateSearch" />
                </td>
                </tr>
            <tr style="height:30px;vertical-align:middle;">
                
                <td width="250px" valign="bottom"><b>Reminder To</b></td>
                <td width="250px" valign="top"><asp:TextBox ID="txtEmployeeName" MaxLength="100" CssClass="Txt" runat="server" AutoPostBack="true"></asp:TextBox> 
                </td>
                
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                    <br />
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
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                 <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_InventoryDocumentHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DocumentCode" SortExpression="DocumentCode" 
                            HeaderText="Document Code" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DocumentName" SortExpression="DocumentName" 
                            HeaderText="Document Name" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DocumentActualDate" SortExpression="DocumentActualDate" 
                            HeaderText="Actual Date" DataFormatString="{0:dd-MMM-yyyy}">
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>                     
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="EmployeeName" SortExpression="EmployeeName" 
                            HeaderText="Reminder To" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField> 
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="DepartmentName" SortExpression="DepartmentName" 
                            HeaderText="Department To" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>                          
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DocumentDueDate" SortExpression="DocumentDueDate" 
                            HeaderText="Document Due Date" DataFormatString="{0:dd-MMM-yyyy}">
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="ReminderBefore" SortExpression="ReminderBefore" 
                            HeaderText="Reminder Before">
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DocReminderDone" SortExpression="DocReminderDone" 
                            HeaderText="Reminder Done">
                        <ItemStyle CssClass="GvItem" Width="100px" />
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
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
