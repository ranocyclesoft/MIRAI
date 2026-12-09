<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopCustomerCategory.aspx.vb" Inherits="IBS.PopCustomerCategory" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head id="Head1" runat="server">
        <title>Select Customer Category</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetCustomerCategoryValue(ctrl1, ctrl2, val1, val2) {
                window.opener.getCustomerCategoryValue(ctrl1, ctrl2, val1, val2);
                window.close();
            }
        </script>
        <style type="text/css">
            .style2
            {
                width: 97px;
            }
            .comboBox
            {}
            .style3
            {
                width: 191px;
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
                <td class="style3">
                <asp:DropDownList ID="ddlSearhBy" runat="server" CssClass="comboBox">
                        <asp:ListItem Value="0">- All -</asp:ListItem>
                        <asp:ListItem Value="1">Cust Category Code</asp:ListItem>
                        <asp:ListItem Value="2">Cust Category Name</asp:ListItem>
                    </asp:DropDownList>&nbsp;<asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                <td>
                    <asp:Button ID="btnSearch" runat="server" CssClass="Btn" Text="Search" />
                    </td>                
                </tr>
                <tr>
                <td class="style2">&nbsp;</td>
                <td class="style3">&nbsp;</td>
                <td>&nbsp;</td>                
                </tr>
                </table>
                <asp:GridView ID="gvData" runat="server" Width="100%" 
                    DataKeyNames="Pk_MsCategoryCustomer,CategoryCustCode,CategoryCustName" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CategoryCustCode" 
                            SortExpression="CategoryCustCode" HeaderText="Customer Category Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CategoryCustName" 
                            SortExpression="CategoryCustName" HeaderText="Customer Category Name" >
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
