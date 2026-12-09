<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="DeliveryScheduleActual_View.aspx.vb" Inherits="IBS.DeliveryScheduleActual_View" 
    MasterPageFile="~/MasterPage.Master"%>

<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>
<%@ Register 
    Assembly="TimePicker" 
    Namespace="MKB.TimePicker" 
    TagPrefix="cc1"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        var ryan = 'keren';
    </script>

    <h2>Delivery - Delivery Schedule Actual - View</h2>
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
                <td valign="bottom" style="width: 233px"><b>Delivery Actual Start Date</b></td>
                <td valign="bottom" style="width: 490px"><b>Delivery Actual End Date</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 233px">
                    <asp:TextBox ID="txtDeliveryActualStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender 
                        ID="CalendarExtender1" 
                        Format="dd-MMM-yyyy" 
                        runat="server"
                        TargetControlID="txtDeliveryActualStartDate" />
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtDeliveryActualEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender 
                        ID="CalendarExtender2" 
                        Format="dd-MMM-yyyy" 
                        runat="server"
                        TargetControlID="txtDeliveryActualEndDate" />
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 233px"><b>Delivery Actual Code</b></td>
                <td valign="bottom" style="width: 490px"><b>Delivery Type</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 233px">
                    <asp:TextBox ID="txtDeliveryActualCodeSearch" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top" style="width: 490px">
                    <asp:TextBox ID="txtDeliveryTypeSearch" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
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
        <asp:GridView ID="gvData" 
            runat="server" 
            AllowSorting="true" 
            AutoGenerateColumns="false" 
            DataKeyNames="Pk_TrDeliveryActualHeader"
            EmptyDataText="<br /><b>No Data Available</b><br />&nbsp;" 
            HorizontalAlign="Center" 
            PageSize="50" 
            Width="100%">

            <RowStyle CssClass="GvRow" VerticalAlign="Middle"/>
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle"/>
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />

            <Columns>
                <asp:BoundField DataField="DeliveryActualCode" HeaderText="Delivery Actual Code" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="70px" SortExpression="DeliveryActualCode">
                    <ItemStyle CssClass="GvItem" Width="70px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryActualDate" HeaderText="Delivery Actual Date" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="70px" SortExpression="DeliveryActualDate" DataFormatString="{0:dd-MMM-yyyy}">
                    <ItemStyle CssClass="GvItem" Width="70px" HorizontalAlign="Center"/>
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryPlanCode" HeaderText="Delivery Plan Code" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="70px" SortExpression="DeliveryPlanCode">
                    <ItemStyle CssClass="GvItem" Width="70px" HorizontalAlign="Center"/>
                </asp:BoundField> 
                
                <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-CssClass="GvItem" 
                    ItemStyle-Width="400px" SortExpression="Description">
                    <ItemStyle CssClass="GvItem" Width="400px" HorizontalAlign="Left"/>
                </asp:BoundField> 

                <asp:CommandField ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                <ControlStyle Width="30px" />
                <ItemStyle HorizontalAlign="Center" Width="30px"/>
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="30px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                <ControlStyle Width="30px" />
                <ItemStyle HorizontalAlign="Center" Width="30px"/>
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="30px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                <ControlStyle Width="30px" />
                <ItemStyle HorizontalAlign="Center" Width="30px"/>
                </asp:CommandField>
            </Columns>
        </asp:GridView>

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