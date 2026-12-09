<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopFixedAssetWO.aspx.vb" Inherits="IBS.PopFixedAssetWO" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
 <head id="Head1" runat="server">
        <title>Select Fixed Asset</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetFixedAssetWOValue(ctrl1, ctrl2, val1, val2) {
                window.opener.getFixedAssetWOValue(ctrl1, ctrl2, val1, val2);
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
            .Btn
            {
                height: 26px;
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
                        <asp:ListItem Value="1">Fixed Asset Code</asp:ListItem>
                        <asp:ListItem Value="2">Fixed Asset Name</asp:ListItem>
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
                    DataKeyNames="Pk_TrAssetRegistration,AssetRegistrationCode,AssetRegistrationName,BranchName" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationCode" 
                            SortExpression="AssetRegistrationCode" HeaderText="Fixed Asset Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationName" 
                            SortExpression="AssetRegistrationName" HeaderText="Fixed Asset Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="BranchName" 
                            SortExpression="BranchName" HeaderText="Plant Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                  <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Price" 
                            SortExpression="Price" HeaderText="Price" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ResidueValue_AssetDepreciationHeader" 
                            SortExpression="ResidueValue_AssetDepreciationHeader" HeaderText="Residue Value" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                  <asp:BoundField ItemStyle-CssClass="GvItem" DataField="BookValue" 
                            SortExpression="BookValue" HeaderText="BookValue" >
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
