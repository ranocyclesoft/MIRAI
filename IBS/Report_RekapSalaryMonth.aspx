<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_RekapSalaryMonth.aspx.vb" Inherits="IBS.Report_RekapSalaryMonth" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%-- <script type="text/javascript">

        function OpenPopupPosition(ctrl1, ctrl2) {
            window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPositionValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
           
        }

        //function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
        //    window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        //    return false;
        //}

        //function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        //    document.getElementById(ctrl1).value = val1;
        //    document.getElementById(ctrl2).value = val2;
        //    document.getElementById(ctrl3).value = val3;
        //}

    </script>--%>

    <h2>Report Daftar Salary</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <table width="100%">
        <tr style="height: 30px; vertical-align: middle;">
            <td class="style1" style="width: 352px">
                <b>Periode<font color="#FF0000" size="2">*</font></b><asp:TextBox ID="txtDateSalary" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="MMM-yyyy" runat="server"
                    TargetControlID="txtDateSalary" />
            </td>
            <%--  <td>
                    <b>Position<font color="#FF0000" size="2">*</font></b>
                            <asp:HiddenField ID="hfCode" runat="server"/>
                            <asp:TextBox ID="txtPosition" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnBrowsePosition" runat="server" Text="..."  CssClass="Btn" />
                            <asp:Label ID="lblName" runat="server"></asp:Label>
                </td>--%>
        </tr>
        <%--           <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 107px" class="style1">
                                <b>Position<font color="#FF0000" size="2">*</font></b>
                             <asp:HiddenField ID="hfCode" runat="server"/>
                             <asp:TextBox ID="txtPosition" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                             <asp:Button ID="btnBrowsePosition" runat="server" Text="..."  CssClass="Btn" />
                                <asp:Label ID="lblName" runat="server"></asp:Label>
                            </td>
                    </tr>--%>
        <tr style="height: 30px; vertical-align: middle;">
            <td colspan="2">
                <asp:Button ID="btnGenerateDaftarGaji" CssClass="Btn" Text="Generate" runat="server" Width="82px" />
            </td>
        </tr>
    </table>

    <hr />
    <div>

        <CR:CrystalReportViewer ID="ReportRekapSalaryMonth" runat="server" AutoDataBind="true" />

    </div>

</asp:Content>
