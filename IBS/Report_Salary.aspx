<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_Salary.aspx.vb" Inherits="IBS.Report_Salary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

    </script>

    <h2>Report Salary</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <table width="100%">
        <%-- <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 107px" class="style1">
                                <b>Employee Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                             <asp:HiddenField ID="hfName" runat="server" />
                             <asp:TextBox ID="txtcode" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                             <asp:Button ID="btnBrowseName" runat="server" Text="..."  CssClass="Btn" />
                                <asp:Label ID="lblName" runat="server"></asp:Label>
                            </td>
                    </tr>
            <tr>
                <td style="width: 107px" class="style1">
                                <b>Employee Name</b>
                            </td>
                <td>
                    <asp:TextBox ID="txtname" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>--%>
        <tr style="height: 30px; vertical-align: middle;">
            <td class="style1" style="width: 352px">
                <b>Salary Periode<asp:TextBox ID="txtDateSalary" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="MMM-yyyy" runat="server"
                        TargetControlID="txtDateSalary" />
                </b></td>
            <td style="width: 402px">&nbsp;</td>

        </tr>
        <%--<tr style="vertical-align: middle;">
<td class="style3" style="width: 107px; height: 30px;">
<b>Month<font color="#FF0000" size="2">*</font></b>
</td>
                <td valign="bottom" style="height: 30px; width: 238px;">
                    <asp:DropDownList ID="DDLMonth" runat="server" CssClass="comboBox" 
                        Width="136px">
                        <asp:ListItem Value="0">--Pilih--</asp:ListItem>
                        <asp:ListItem Value="1">Januari</asp:ListItem>
                        <asp:ListItem Value="2">Februari</asp:ListItem>
                        <asp:ListItem Value="3">Maret</asp:ListItem>
                        <asp:ListItem Value="4">April</asp:ListItem>
                        <asp:ListItem Value="5">Mei</asp:ListItem>
                        <asp:ListItem Value="6">Juni</asp:ListItem>
                        <asp:ListItem Value="7">Juli</asp:ListItem>
                        <asp:ListItem Value="8">Agustus</asp:ListItem>
                        <asp:ListItem Value="9">September</asp:ListItem>
                        <asp:ListItem Value="10">Oktober</asp:ListItem>
                        <asp:ListItem Value="11">November</asp:ListItem>
                        <asp:ListItem Value="12">Desember</asp:ListItem>
                            </asp:DropDownList>
                </td>
                <td valign="bottom" style="height: 30px; width: 8px;">
                    &nbsp;
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>
            <tr style="vertical-align: middle;">
<td class="style1" style="width: 107px; height: 30px;">
<b>Year<font color="#FF0000" size="2">*</font></b>
</td>
                <td valign="bottom" style="height: 30px; width: 238px;">
                    <asp:DropDownList ID="DDLYears" runat="server" CssClass="comboBox" 
                        Width="136px">
                        <asp:ListItem Value="0">--Pilih--</asp:ListItem>
                            </asp:DropDownList>
                </td>
                <td valign="bottom" style="height: 30px; width: 8px;">
                    &nbsp;
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>  --%>
        <tr style="height: 30px; vertical-align: middle;">
            <td colspan="2">
                <asp:Button ID="btnGenerate" CssClass="Btn" Text="Generate" runat="server" Width="82px" />
            </td>
        </tr>
    </table>

    <hr />
    <div>

        <CR:CrystalReportViewer ID="ReportSalary" runat="server" AutoDataBind="true" ReuseParameterValuesOnRefresh="false" />

    </div>

</asp:Content>
