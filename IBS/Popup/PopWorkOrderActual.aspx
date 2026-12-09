<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopWorkOrderActual.aspx.vb" Inherits="IBS.PopWorkOrderActual" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
 <head id="Head1" runat="server">
        <title>Select Work Order</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetWorkOrderActualValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13, val14) {
                window.opener.getWorkOrderActualValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13, val14);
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
                        <asp:ListItem Value="1">WO Code</asp:ListItem>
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
                    DataKeyNames="WorkOrderCode,ItemParentCode,ItemParentName,MaterialCode,MaterialName,Grade,ToolingMale,ToolingFemale,ChamberName,MachineName,Cavity,CycleTime,DurationFinishDateTime,ProdResultCounterFinish" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProductionActualCode" 
                            SortExpression="ProductionActualCode" HeaderText="Production Actual Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="WorkOrderCode" 
                            SortExpression="WorkOrderCode" HeaderText="Work Order Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode" 
                            SortExpression="ItemParentCode" HeaderText="Item Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName" 
                            SortExpression="ItemParentName" HeaderText="Item Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MaterialCode" 
                            SortExpression="MaterialCode" HeaderText="Material Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MaterialName" 
                            SortExpression="MaterialName" HeaderText="Material Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Grade" 
                            SortExpression="Grade" HeaderText="Grade" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingMale" 
                            SortExpression="ToolingMale" HeaderText="Tooling Male" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingFemale" 
                            SortExpression="ToolingFemale" HeaderText="Tooling Female" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberName" 
                            SortExpression="ChamberName" HeaderText="Chamber Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineName" 
                            SortExpression="MachineName" HeaderText="Machine Name" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Cavity" 
                            SortExpression="Cavity" HeaderText="Cavity" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CycleTime" 
                            SortExpression="CycleTime" HeaderText="Cycle Time" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                           <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DurationStartDateTime" 
                            SortExpression="DurationStartDateTime" HeaderText="Start Date" DataFormatString="{0:dd-MMM-yyyy}">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DurationFinishDateTime" 
                            SortExpression="DurationFinishDateTime" HeaderText="Finish Date" DataFormatString="{0:dd-MMM-yyyy}">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                           <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProdResultCounterFinish" 
                            SortExpression="ProdResultCounterFinish" HeaderText="Counter Finish">
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                             <asp:BoundField ItemStyle-CssClass="GvItem" DataField="username_user" 
                            SortExpression="username_user" HeaderText="Creator User">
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
