<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopItemAndAsset_DeliveryNote.aspx.vb" Inherits="IBS.PopItemAndAsset_DeliveryNote" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
     <head runat="server">
        <title>Select Item And Asset</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
        <script type="text/javascript" language="javascript">
            function SetItemAndAsset(ctrl1, ctrl2, val1, val2)
            {
                window.opener.getItemAndAssetValues(ctrl1, ctrl2, val1, val2);
                window.close();
            }
            //aa
        </script>
        <style type="text/css">
            .style1 {width: 500px;}
            .style2 {width: 97px;}
            .auto-style1 {width: 500px;}
        </style>
    </head>
    <body>
        <form id="form1" runat="server">
            <div>
                <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
                <br />
            </div>

            <table width="100%">
                <tr>
                    <td class="style2">Search Criteria</td>
                    <td class="style1">
                        <asp:DropDownList ID="ddlSearhBy" runat="server" CssClass="comboBox">
                            <asp:ListItem Value="0">- All -</asp:ListItem>
                            <asp:ListItem Value="1">Delivery Plan Code</asp:ListItem>
                        </asp:DropDownList>
                         &nbsp;
                        <asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt" Width="183px"></asp:TextBox>
                    </td>
                    <td>
                        <asp:Button ID="btnSearch" runat="server" CssClass="Btn" Text="Search" />
                    </td>
                </tr>

                <tr>
                    <td class="style2">&nbsp;</td>
                    <td class="style1">&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
            </table>
            <div >
                <asp:GridView ID="gvData" 
                    runat="server" 
                    Width="100%" 
                    DataKeyNames="Pk_TrDeliveryPlanDetailItem, TripNo_Plan, DeliveryType_Plan, TypesOfPurpose, WarehouseName, SalesOrderCode, 
                    Code_WriteOff, Code_AssetMutation, DeliveryNoteCode, SalesQuotationCode, ItemParentName, ItemParentCode, AssetRegistrationName, AssetRegistrationCode,
                    Quantity_Plan, UoMName, Description_SO, CustomerToName, Destination"  
                    AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="<center><b> No Data Available </b></center>">
                
                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                <AlternatingRowStyle CssClass="GvRowAlternate" />
                <PagerStyle CssClass="GvPager" />

                <Columns>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="TripNo_Plan" SortExpression="TripNo_Plan" HeaderText="Trip Plan No" Visible="false">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryType_Plan" SortExpression="DeliveryType_Plan" HeaderText="Delivery Type" Visible="false">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="TypesOfPurpose" SortExpression="TypesOfPurpose" HeaderText="Types Of Purpose" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WarehouseName" SortExpression="WarehouseName" HeaderText="Warehouse" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesOrderCode" SortExpression="SalesOrderCode" HeaderText="Sales Order Code">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Code_WriteOff" SortExpression="Code_WriteOff" HeaderText="Code WriteOff" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Code_AssetMutation" SortExpression="Code_AssetMutation" HeaderText="Code AssetMutation" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryNoteCode" SortExpression="DeliveryNoteCode" HeaderText="Delivery Note Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesQuotationCode" SortExpression="SalesQuotationCode" HeaderText="Sales Quotation Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName" SortExpression="ItemParentName" HeaderText="Item Parent Name" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode" SortExpression="ItemParentCode" HeaderText="Item Parent Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationName" SortExpression="AssetRegistrationName" HeaderText="Asset Name" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationCode" SortExpression="AssetRegistrationCode" HeaderText="Asset Code" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Quantity_Plan" SortExpression="Quantity_Plan" HeaderText="Quantity Plan" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="UoMName" SortExpression="UoMName" HeaderText="UOM Name" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Description_SO" SortExpression="Description_SO" HeaderText="Description SO" >
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustomerToName" SortExpression="CustomerToName" HeaderText="Customer Name" Visible="false">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Destination" SortExpression="Destination" HeaderText="Destination" Visible="false">
                            <ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                     <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" 
                            SelectText="Select" ControlStyle-Width="35px" >
<ControlStyle Width="35px"></ControlStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:CommandField>
                </Columns>

            </asp:GridView>
            </div>
        </form>
    </body>
</html>