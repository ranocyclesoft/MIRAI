<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopAsset_DeliverySchedulePlan.aspx.vb" Inherits="IBS.PopAsset_DeliverySchedulePlan" %>

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title>Select Asset</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
        <script type="text/javascript" language="javascript">
            function setAsset(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
                window.opener.getAssetValue(ctrl1, ctrl2, ctrl3, val1, val2, val3);
                window.close();
            }
        </script>
        <style type="text/css">
        .style1 {width: 302px;}
        .style2 {width: 97px;}
        .auto-style1 {width: 378px;}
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
                                <asp:ListItem Value="1">Asset Registration Code</asp:ListItem>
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

                <asp:GridView ID="gvData" 
                    runat="server" 
                    Width="100%" 
                    DataKeyNames="Pk_TrAssetSalesDetail, Pk_TrAssetRegistration, AssetRegistrationCode, AssetRegistrationName, Category, AssetRegistrationStatus, ModifiedStatus, BranchCode, Pk_TrAssetMutation, Code_WriteOff, Code_AssetMutation" 
                    AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />

                    <Columns>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Code_WriteOff" SortExpression="Code_WriteOff" HeaderText="Write Off Code" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Code_AssetMutation" SortExpression="Code_AssetMutation" HeaderText="Mutation Code" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationCode" SortExpression="AssetRegistrationCode" HeaderText="Asset Regristtration Code" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle>
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationName" SortExpression="AssetRegistrationName" HeaderText="Asset Regristration Name" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle >
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Category" SortExpression="Category" HeaderText="Category" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle >
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="AssetRegistrationStatus" SortExpression="AssetRegistrationStatus" HeaderText="Asset Registration Status" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle >
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ModifiedStatus" SortExpression="ModifiedStatus" HeaderText="Modified Status" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle >
                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="BranchCode" SortExpression="BranchCode" HeaderText="BranchCode" >
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center"></ItemStyle >
                        </asp:BoundField>

                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" SelectText="Select" ControlStyle-Width="35px" >
                            <ControlStyle Width="35px"></ControlStyle>
                            <ItemStyle HorizontalAlign="Center"></ItemStyle>
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>

            </div>
        </form>
    </body>
</html>