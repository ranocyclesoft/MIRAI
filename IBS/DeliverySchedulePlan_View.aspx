<%@ Page
    Language="vb"
    AutoEventWireup="false"
    MasterPageFile="~/MasterPage.Master"
    CodeBehind="DeliverySchedulePlan_View.aspx.vb"
    Inherits="IBS.DeliverySchedulePlan_View"
    MaintainScrollPositionOnPostback="true" %>

<%@ Register
    Assembly="AjaxControlToolkit"
    Namespace="AjaxControlToolkit"
    TagPrefix="ajaxToolkit" %>
<%@ Register
    Assembly="TimePicker"
    Namespace="MKB.TimePicker"
    TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">
        var ryan = 'keren';
    </script>

    <h2>Delivery - Delivery Schedule Plan - View</h2>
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
                <td valign="bottom" style="width: 233px"><b>Delivery Plan Start Date</b></td>
                <td valign="bottom" style="width: 490px"><b>Delivery Plan End Date</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 233px">
                    <asp:TextBox ID="txtDeliveryPlanStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender
                        ID="CalendarExtender1"
                        Format="dd-MMM-yyyy"
                        runat="server"
                        TargetControlID="txtDeliveryPlanStartDate" />
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtDeliveryPlanEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender
                        ID="CalendarExtender2"
                        Format="dd-MMM-yyyy"
                        runat="server"
                        TargetControlID="txtDeliveryPlanEndDate" />
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 233px"><b>Delivery Plan Code</b></td>
                <td valign="bottom" style="width: 490px"><b>Delivery Type</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 233px">
                    <asp:TextBox ID="txtDeliveryPlanCodeSearch" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtDeliveryTypeSearch" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td>&nbsp;&nbsp;&nbsp;&nbsp;</td>
                <td>&nbsp;&nbsp;&nbsp;&nbsp;</td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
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

        <asp:GridView ID="gvData"
            runat="server"
            AllowSorting="true"
            AutoGenerateColumns="false"
            DataKeyNames="Pk_TrDeliveryPlanHeader"
            EmptyDataText="<br /><b>No Data Available</b><br />&nbsp;"
            HorizontalAlign="Center"
            PageSize="50"
            Width="100%">

            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />

            <Columns>
                <asp:BoundField DataField="DeliveryPlanCode" HeaderText="Delivery Plan Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="DeliveryPlanCode">
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryPlanDate" HeaderText="Delivery Plan Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="DeliveryPlanDate" DataFormatString="{0:dd-MMM-yyyy}">
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:BoundField DataField="BranchName" HeaderText="Plant" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="50px" SortExpression="BranchName">
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:BoundField DataField="EmployeeName" HeaderText="Driver Name" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="EmployeeName">
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:BoundField DataField="VehicleCode" HeaderText="Vehicle Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="VehicleCode">
                    <ItemStyle CssClass="GvItem" Width="100px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="300px" SortExpression="A.[Description]">
                    <ItemStyle CssClass="GvItem" Width="300px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:BoundField DataField="isCreatedNextProcess" HeaderText="Is Used" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="50px" SortExpression="isCreatedNextProcess" Visible="true">
                    <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" />
                </asp:BoundField>

                <asp:CommandField ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true">
                    <ControlStyle Width="30px" />
                    <ItemStyle HorizontalAlign="Center" Width="30px" />
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="30px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true">
                    <ControlStyle Width="30px" />
                    <ItemStyle HorizontalAlign="Center" Width="30px" />
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="30px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true">
                    <ControlStyle Width="30px" />
                    <ItemStyle HorizontalAlign="Center" Width="30px" />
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
