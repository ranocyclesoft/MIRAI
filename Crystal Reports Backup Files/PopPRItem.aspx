<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopPRItem.aspx.vb" Inherits="IBS.PopPRItem" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
 <head id="Head1" runat="server">
        <title>Select Purchase Request Per Item</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetPurchaseRequestItemValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, val1, val2, val3, val4, val5, val6, val7, val8) {
                window.opener.getPurchaseRequestItemValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, val1, val2, val3, val4, val5, val6, val7, val8);
                window.close();
            }
        </script>
        <style type="text/css">
            .style1
            {
                width: 302px;
            }
            .style2
            {
                width: 97px;
            }
        </style>
    </head>
    <body>
        <form id="form1" runat="server">
            <div>
                <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
                <br />
                <table width="100%">
                <tr>
                <td class="style2">Search Criteria</td>
                <td class="style1">
                    <asp:DropDownList ID="ddlSearhBy" runat="server" CssClass="comboBox">
                        <asp:ListItem Value="0">- All -</asp:ListItem>
                        <asp:ListItem Value="1">PurchaseRequest Code</asp:ListItem>
                        <asp:ListItem Value="2">Department</asp:ListItem>
                        <asp:ListItem Value="3">Purchase Part</asp:ListItem> 
                    </asp:DropDownList>&nbsp;<asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt"></asp:TextBox>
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
                <asp:GridView ID="gvData" runat="server" Width="100%" 
                    DataKeyNames="PK_TrPurchaseRequestHeader,PurchaseRequestCode,PRDate,DepartmentName,Pk_MsPurchasingPart,PurchasePartName,Type,BrandName" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="PurchaseRequestCode" 
                            SortExpression="PurchaseRequestCode" HeaderText="Purchase Request Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="PRDate" 
                            SortExpression="PRDate" HeaderText="Purchase Request Date" DataFormatString="{0:dd-MMM-yyyy}" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DepartmentName" 
                            SortExpression="DepartmentName" HeaderText="Department" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="PurchasePartName" 
                            SortExpression="PurchasePartName" HeaderText="Purchase Part" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Type" 
                            SortExpression="Type" HeaderText="Type" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="BrandName" 
                            SortExpression="BrandName" HeaderText="Brand" >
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

