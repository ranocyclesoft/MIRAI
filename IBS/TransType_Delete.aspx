<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TransType_Delete.aspx.vb" Inherits="IBS.TransType_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupWarehouse(ctrl1, ctrl2) {
        window.open("PopUp/PopArea.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupAreaGroup(ctrl1, ctrl2) {
        window.open("PopUp/PopAreaGroup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getEmployeeValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getDriverGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>Parameter - Transaction Type - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
            <tr style="vertical-align:middle;">

                <td style="height: 30px; width: 165px;"><b>Transaction Type Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtTransCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ReadOnly ="true" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 165px"><b>Transaction Type Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTransName" Width="400px" runat="server" CssClass="Txt" 
                        ReadOnly ="true" ></asp:TextBox></td>
            </tr>
          
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 165px"><b>Transaction Type Group<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtTransGroup" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" ReadOnly="true"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 165px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    
    <asp:Panel ID="pnlDetail1" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvAccNo" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvTransType" DataField="COAName" SortExpression="COAName" HeaderText="COA No" />
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
