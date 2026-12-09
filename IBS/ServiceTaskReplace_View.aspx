<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ServiceTaskReplace_View.aspx.vb" Inherits="IBS.ServiceTaskReplace_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        Service - Service Task Replace</h2>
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
            <tr runat="server" style="height: 30px; vertical-align: middle;">
                <td width="150px">
                            <b>Service Task Code</b>
                        </td>
                        <td style="width: 241px">
                            <asp:TextBox ID="txtCodeTask" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                        </td>
                <td width="150px">
                            <b>Service Task Date</b>
                        </td>
                        <td style="width: 241px">
                            <asp:TextBox ID="txtdate" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtdate" />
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
                <td class="style1" style="width: 98px">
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
            AutoGenerateColumns="False" DataKeyNames="Pk_TrServiceTaskReplace" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="CodeServiceTask" HeaderText="Service Task Code " ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="CodeServiceTask" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <%--<asp:BoundField DataField="Cate" HeaderText="Date Service Task" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="DateServiceTask" DataFormatString="{0:dd-MMM-yyyy}">
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>--%>
                <asp:BoundField DataField="MachineType" HeaderText="Machine Type" 
                    SortExpression="MachineType" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="300px" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="CodeMachine" HeaderText="Machine Code" 
                    SortExpression="CodeMachine" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="300px" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="NameMachine" HeaderText="Machine Name" 
                    SortExpression="NameMachine" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="300px" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <%--<asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>--%>
                <asp:CommandField ControlStyle-Width="24px" EditText="Replace" ItemStyle-HorizontalAlign="Center"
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
    
        </table>
    
        </table>
    
</asp:Content>

