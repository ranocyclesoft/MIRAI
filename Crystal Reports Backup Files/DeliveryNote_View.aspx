<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="DeliveryNote_View.aspx.vb" 
    Inherits="IBS.DeliveryNote_View" 
    MasterPageFile="~/MasterPage.Master"
    MaintainScrollPositionOnPostback="true"%>
<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        //code js
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomer.aspx?src=delinote&ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            console.log(ctrl1);
            console.log(document.getElementById(ctrl1));
            document.getElementById(ctrl1).value = val1;
            console.log('setelah set value');
            console.log(document.getElementById(ctrl1).value);
            document.getElementById(ctrl2).value = val3;
        }
        //pop up select customer from and customer to *end

        function OpenPopupDestination(ctrl1, ctrl2, ctrl3) {
            window.open(
                "PopUp/PopCustomerDeliveryAddress.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerDeliveryAddressValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>

    <h2>Delivery - Delivery Note - View</h2>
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
                    <b>Delivery Note Start Date</b>
                </td>

                <td width="250px" valign="bottom">
                    <b>Delivery Note End Date</b>
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtDeliveryNoteStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender 
                        ID="CalendarExtender1" 
                        Format="dd-MMM-yyyy" 
                        runat="server"
                        TargetControlID="txtDeliveryNoteStartDate" />
                </td>

                <td width="250px" valign="top">
                    <asp:TextBox ID="txtDeliveryNoteEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender 
                        ID="CalendarExtender2" 
                        Format="dd-MMM-yyyy" 
                        runat="server"
                        TargetControlID="txtDeliveryNoteEndDate" />
                </td>
           </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Customer</b>
                </td>

                <td width="250px" valign="bottom">
                    <b>Destination</b>
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:TextBox ID="txtCustomer" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnBrowseCustomer" runat="server" Text="..." CssClass="Btn" />
                </td>

                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfDestination" runat="server" />
                    <asp:TextBox ID="txtDestination" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnBrowseDestination" runat="server" Text="..." CssClass="Btn" />
                </td>
           </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td>&nbsp;</td>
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

        <asp:GridView
            ID="gvData"
            runat="server"
            AllowSorting="true"
            AutoGenerateColumns="false"
            DataKeyNames="Pk_TrDeliveryNoteHeader"
            EmptyDataText="No Data Available"
            HorizontalAlign="Center"
            PageSize="50"
            Width="100%">

            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />

            <Columns>
                <asp:BoundField DataField="DeliveryNoteCode" HeaderText="Delivery Note Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="DeliveryNoteCode" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="CustName" HeaderText="Customer" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="150px"  SortExpression="CustName" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryNoteDate" HeaderText="Date" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="DeliveryNoteDate" DataFormatString="{0:dd-MMM-yyyy}">
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryPlanCode" HeaderText="Delivery Plan Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="40px"  SortExpression="DeliveryPlanCode" >
                <ItemStyle CssClass="GvItem" Width="40px" />
                </asp:BoundField>

                <asp:BoundField DataField="TripNo_DN" HeaderText="Trip No" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="40px"  SortExpression="TripNo_DN" >
                <ItemStyle CssClass="GvItem" Width="40px" />
                </asp:BoundField>

                <asp:BoundField DataField="ApprovalStatus_DN" HeaderText="Approval Status" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="ApprovalStatus_DN" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="ApprovalRemarks_DN" HeaderText="Approval Remarks" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="ApprovalRemarks_DN" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryNote_Cancel_Desc" HeaderText="Cancel Reason" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="80px"  SortExpression="DeliveryNote_Cancel_Desc" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:BoundField DataField="DeliveryNote_Close_Desc" HeaderText="Finished Note" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="80px" SortExpression="DeliveryNote_Close_Desc" >
                <ItemStyle CssClass="GvItem" Width="80px" />
                </asp:BoundField>

                <asp:CommandField ControlStyle-Width="35px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" Width="35px"/>
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="35px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" Width="35px"/>
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" Width="35px"/>
                </asp:CommandField>

                <asp:ButtonField ItemStyle-HorizontalAlign="Center" ButtonType="Link" CommandName="Cancel" Text="Cancel" ControlStyle-Width="35px" ItemStyle-Width="35px"/>
                <asp:ButtonField ItemStyle-HorizontalAlign="Center" ButtonType="Link" CommandName="Close" Text="Finish" ControlStyle-Width="35px" ItemStyle-Width="35px"/>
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