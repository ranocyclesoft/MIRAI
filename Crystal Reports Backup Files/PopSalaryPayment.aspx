<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="PopSalaryPayment.aspx.vb" Inherits="IBS.PopSalaryPayment" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">


<html xmlns="http://www.w3.org/1999/xhtml">
 <head id="Head1" runat="server">
        <title>Select Salary Payment</title>
        <link rel="Stylesheet" type="text/css" href="~/CSS/Styles.css" />
                
        <script type="text/javascript" language="javascript">
            function SetSalaryPaymentValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
                window.opener.getSalaryPaymentValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4);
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
                        <asp:ListItem Value="1">Salary Code</asp:ListItem>
                        <%--<asp:ListItem Value="2">Employee</asp:ListItem>--%>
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
                    DataKeyNames="Pk_ResultPayrollProcessApprove,ResultPayrollProcessApproveCode,ResultPayrollProcessApproveDate,ResultProcessSalaryOrTHR,ResultBatch,TotalPayrollProcess" AllowSorting="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True" 
                    EmptyDataText="No Data Available" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ResultPayrollProcessApproveCode" 
                            SortExpression="ResultPayrollProcessApproveCode" HeaderText="Payroll Code" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ResultPayrollProcessApproveDate" 
                            SortExpression="ResultPayrollProcessApproveDate" HeaderText="Payroll Date" DataFormatString="{0:dd-MMM-yyyy}" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>
                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ResultProcessSalaryOrTHR" 
                            SortExpression="ResultProcessSalaryOrTHR" HeaderText="Salary / THR" >
<ItemStyle CssClass="GvItem"></ItemStyle>
                        </asp:BoundField>

                         <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ResultBatch" 
                            SortExpression="ResultBatch" HeaderText="Batch" >
<ItemStyle CssClass="GvItem"></ItemStyle>

                        </asp:BoundField>

                        <asp:BoundField ItemStyle-CssClass="GvItem" DataField="TotalPayrollProcess" 
                            SortExpression="TotalPayrollProcess" HeaderText="Payroll Total" >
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


