<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Plant_Delete.aspx.vb" Inherits="IBS.Plant_Delete" %>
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
    <h2>Parameter - Plant - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="vertical-align:middle;">

                <td width="150px" style="height: 30px"><b>Plant Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtBranchCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Plant Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtBranchName" Width="400px" runat="server" CssClass="Txt" 
                        enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Address<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtaddress" Width="400px" runat="server" CssClass="Txt" 
                        enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Village</b>
                </td>
                <td>
                    <asp:TextBox ID="txtvillage" Width="400px" runat="server" AutoPostBack = "true" 
                        CssClass="Txt" enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Sub District</b>
                </td>
                <td>
                    <asp:TextBox ID="txtsubdistrict" Width="400px" runat="server" 
                        AutoPostBack = "true" CssClass="Txt" enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>City</b>
                </td>
                <td>
                    <asp:TextBox ID="txtcity" Width="400px" runat="server" AutoPostBack = "true" 
                        CssClass="Txt" enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Zip Code</b>
                </td>
                <td>
                    <asp:TextBox ID="txtzipcode" Width="400px" runat="server" AutoPostBack = "true" 
                        CssClass="Txt" enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Fax</b>
                </td>
                <td>
                    <asp:TextBox ID="txtfax" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Phone No</b>
                </td>
                <td>
                    <asp:TextBox ID="txtphone" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Head Office<font color="#FF0000" size="2"> *</font></b>
                </td>
<td>
                    <asp:RadioButtonList ID="rdbHeadOffice" runat="server" RepeatDirection="Horizontal" Enabled ="false">
                        <asp:ListItem Text="No" Value="0" Selected="True"></asp:ListItem>
                        <asp:ListItem Text="Yes" Value="1"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
       
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Width ="400px" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Account</legend>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvAccNo" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enable="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvAccNo" DataField="AccountNo" SortExpression="AccountNo" HeaderText="Account Code" >
                                <ItemStyle CssClass="GvAccNo" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvAccNo" DataField="BankName" SortExpression="BankName" HeaderText="Bank" >
                                <ItemStyle CssClass="GvAccNo" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="gvAccNo" DataField="COAName" SortExpression="COAName" HeaderText="COA" >
                                <ItemStyle CssClass="gvAccNo" />
                                </asp:BoundField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Contact</legend>
                    <br />
        <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GvContact" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="False">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvContact" ItemStyle-Width="75px" DataField="EmployeeName" SortExpression="EmployeeName" HeaderText="Name" />
                              <%--  <asp:BoundField ItemStyle-CssClass="GvContact" ItemStyle-Width="75px" DataField="Phone" SortExpression="Phone" HeaderText="Phone" />
                                <asp:BoundField ItemStyle-CssClass="GvContact" ItemStyle-Width="75px" DataField="Fax" SortExpression="Fax" HeaderText="Fax" />--%>
                                <asp:BoundField ItemStyle-CssClass="GvContact" ItemStyle-Width="75px" DataField="Mobile" SortExpression="Mobile" HeaderText="Mobile" />
                                <asp:BoundField ItemStyle-CssClass="GvContact" ItemStyle-Width="75px" DataField="Email" SortExpression="Email" HeaderText="Email" />
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
