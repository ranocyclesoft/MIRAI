<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="UserAuditTrailTransaction_View.aspx.vb" Inherits="IBS.UserAuditTrailTransaction_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<h2>Security - User Transaction Audit Trail</h2>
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
            <tr style="vertical-align:middle;">
                <td valign="bottom" style="width: 79px; height: 30px"><b>Type</b></td>
                <td valign="middle" style="width: 50px; height: 30px"><b>:</b></td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <asp:DropDownList ID="cboType" runat="server" TabIndex="3" CssClass="comboBox"
                                Width="262px">
                        <asp:ListItem Text="All" Value ="All" Selected= "True"></asp:ListItem>
                       <%-- <asp:ListItem Text="Accessing Page" Value ="Accessing" ></asp:ListItem>--%>
                        <asp:ListItem Text="Create New" Value ="Create New" ></asp:ListItem>
                        <asp:ListItem Text="Edit" Value ="Edit" ></asp:ListItem>
                        <asp:ListItem Text="Deleting" Value ="Delete" ></asp:ListItem>
                    </asp:DropDownList>    
                </td>
                <td style="height: 30px"></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td valign="bottom" style="width: 79px; height: 30px"><b>User</b></td>
                <td valign="middle" style="width: 50px; height: 30px"><b>:</b></td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <asp:TextBox ID="txtUser" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                <td style="height: 30px"></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td valign="middle" style="width: 79px"><b>From</b></td>
                <td valign="middle" style="width: 50px"><b>:</b></td>
                <td width="250px" valign="bottom">
                    <asp:TextBox ID="txtDateFrom" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender12" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateFrom" /></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td valign="top" style="width: 79px">
                    &nbsp;<b>To</b></td>
                <td valign="middle" style="width: 50px">
                    <b>:</b></td>
                <td width="250px" valign="middle">
                    <asp:TextBox ID="txtDateTo" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateTo" />
                </td>
                <td>&nbsp;</td>
            </tr>
            <%--<tr style="vertical-align:middle;">
                <td valign="top" style="width: 79px; height: 30px"><b>Description</b></td>
                <td valign="middle" style="width: 50px; height: 30px"><b>:</b></td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <asp:TextBox ID="txtDescription" Width="200px" runat="server" CssClass="Txt" TextMode="MultiLine"></asp:TextBox>
                    </td>
                <td style="height: 30px"></td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 79px" >&nbsp;</td>
                <td style="width: 50px" >&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td colspan="3">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                </td>
                <td align="right">
                    
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvData" runat="server" Width="100%" DataKeyNames="Pk_AuditTrailAction" AllowSorting="true"
                    AutoGenerateColumns="false" HorizontalAlign="Center" PageSize="50" AllowPaging="False" 
                    EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="username_user" SortExpression="username_user" HeaderText="User" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="Date_AuditTrailAction" SortExpression="Date_AuditTrailAction" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Type_AuditTrailAction" SortExpression="Type_AuditTrailAction" HeaderText="Transaction Type" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="Page_AuditTrailAction" SortExpression="Page_AuditTrailAction" HeaderText="Page" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Description_AuditTrailAction" SortExpression="Description_AuditTrailAction" HeaderText="Description" />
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
