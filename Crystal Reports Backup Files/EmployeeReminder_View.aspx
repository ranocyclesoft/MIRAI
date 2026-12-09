<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="EmployeeReminder_View.aspx.vb" Inherits="IBS.EmployeeReminder_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript">
       
     function OpenPopupBranch(ctrl1, ctrl2) {
         window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
         return false;
     }

     function getBranchValue(ctrl1, ctrl2, val1, val2) {
         document.getElementById(ctrl1).value = val1;
         document.getElementById(ctrl2).value = val2;
         __doPostBack(ctrl2, '');
     }
     function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
         window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
         return false;
     }

     function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val3, val2) {
         document.getElementById(ctrl1).value = val1;
         document.getElementById(ctrl2).value = val2;
     }
       
   
    </script> 
    <h2>
        Utility - Employee Reminder - View</h2>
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
                    <b>Reminder Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Reminder End Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmpStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtEmpStartDate" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmpEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtEmpEndDate" />
                </td>
                
            </tr>

              <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Reminder Start Due Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Reminder End Due Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmpStartDueDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtEmpStartDueDate" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmpEndDueDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtEmpEndDueDate" />
                </td>
                
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Plant</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Reminder To</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                     <asp:HiddenField ID="hfPlant" runat="server" />
                    <asp:TextBox ID="txtPlant" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                </td>
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfEmployee" runat="server" />
                    <asp:TextBox ID="txtEmployee" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnBrowseEmployee" runat="server" Text="..." CssClass="Btn"/>
                </td>
                
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Employee Reminder Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Reminder Before</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEmpReminderCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                     <asp:TextBox ID="txtReminderBefore" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtReminderBefore" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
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
    <fieldset>
        <legend>List Of Data</legend>
        
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_TrEmployeeReminder" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="EmpReminderCode" HeaderText="Employee Reminder Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="EmpReminderCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="EmpReminderName" HeaderText="Employee Reminder Name" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="EmpReminderName" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="EmpReminderDate" HeaderText="Employee Reminder Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="EmpReminderDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>


                <asp:BoundField DataField="EmployeeName" HeaderText="Reminder To" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="EmployeeName" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                <asp:BoundField DataField="BranchName" HeaderText="Plant" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="BranchName" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                 <asp:BoundField DataField="EmpReminderDone" HeaderText="Reminder Done" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="EmpReminderDone" >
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
                <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                
                <ControlStyle Width="35px" />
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