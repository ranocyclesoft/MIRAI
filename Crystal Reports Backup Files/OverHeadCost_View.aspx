<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="OverHeadCost_View.aspx.vb" Inherits="IBS.OverHeadCost_View" %>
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
             //__doPostBack(ctrl2, '');
         }

        
    </script> 
    <h2>
        Parameter - Overhead Cost - View</h2>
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
                    <b>Over Head Cost Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Over Head Cost End Date</b>
                </td>
                
            </tr>
            <tr style="vertical-align: middle;">
                <td width="250px" valign="top" style="height: 30px">
                    <asp:TextBox ID="txtOHStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtOHStartDate" />
                </td>
                <td width="250px" valign="top" style="height: 30px">
                    <asp:TextBox ID="txtOHEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtOHEndDate" />
                </td>
                
            </tr>
            <tr style="vertical-align: middle;">
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>Over Head Cost Code</b>
                </td>
                
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtOHCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                   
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
            AutoGenerateColumns="False" DataKeyNames="Pk_TrOverHeadCost" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="OverHeadCode" HeaderText="Over Head Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="OverHeadCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="OverHeadDate" HeaderText="Over Head Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="OverHeadDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="DepartmentName" HeaderText="Department" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="DepartmentName" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>

                <asp:BoundField DataField="OverHeadAmount" HeaderText="Amount" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="OverHeadAmount" >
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
