<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="WorkingHour_Delete.aspx.vb" Inherits="IBS.WorkingHour_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Working Hour - Delete</h2>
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
            
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Working Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDate" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"> </asp:TextBox>
                    &nbsp;<ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDate" />
                    </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:HiddenField ID="hfDepartment" runat="server" />
                    <asp:TextBox ID="txtWorkingDepartment" runat="server" Enabled="false" CssClass="Txt" Width="400px"></asp:TextBox>
                    <asp:Button ID="btnBrowseWorkingDepart" Enabled="false" runat="server" CssClass="Btn" Text="..." />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Period<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true" Enabled="false">
                        <asp:ListItem Text="1-15" Selected="True" Value="1-15"></asp:ListItem>
                        <asp:ListItem Text="16-31" Value="16-31"></asp:ListItem>
                    </asp:RadioButtonList>
                   </td>
                    </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" Enabled="False" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
           </table>
    </fieldset>

<asp:Panel ID="Panel1_15" runat="server">
                <fieldset>
                    <legend>1-15</legend>
                    <br />
        <asp:Panel ID="pnl1_15" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gv1_15" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork1" SortExpression="DateWork1" HeaderText="Date Work 1" />
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork2" SortExpression="DateWork2" HeaderText="Date Work 2" />
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork3" SortExpression="DateWork3" HeaderText="Date Work 3" />
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork4" SortExpression="DateWork4" HeaderText="Date Work 4" />
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork5" SortExpression="DateWork5" HeaderText="Date Work 5"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork6" SortExpression="DateWork6" HeaderText="Date Work 6"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork7" SortExpression="DateWork7" HeaderText="Date Work 7"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork8" SortExpression="DateWork8" HeaderText="Date Work 8"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork9" SortExpression="DateWork9" HeaderText="Date Work 9"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork10" SortExpression="DateWork10" HeaderText="Date Work 10"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork11" SortExpression="DateWork11" HeaderText="Date Work 11"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork12" SortExpression="DateWork12" HeaderText="Date Work 12"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork13" SortExpression="DateWork13" HeaderText="Date Work 13"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork14" SortExpression="DateWork14" HeaderText="Date Work 14"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="DateWork15" SortExpression="DateWork15" HeaderText="Date Work 15"/>
                                <asp:BoundField ItemStyle-CssClass="gv1_15" DataField="Total" SortExpression="Total" HeaderText="Total"/>
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Panel ID="Panel16_31" runat="server">
                <fieldset>
                    <legend>16-31</legend>
                    <br />
        <asp:Panel ID="pnl16_31" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="Gv16_31" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork16" SortExpression="DateWork16" HeaderText="Date Work 16" />
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork17" SortExpression="DateWork17" HeaderText="Date Work 17" />
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork18" SortExpression="DateWork18" HeaderText="Date Work 18" />
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork19" SortExpression="DateWork19" HeaderText="Date Work 19" />
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork20" SortExpression="DateWork20" HeaderText="Date Work 20"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork21" SortExpression="DateWork21" HeaderText="Date Work 21"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork22" SortExpression="DateWork22" HeaderText="Date Work 22"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork23" SortExpression="DateWork23" HeaderText="Date Work 23"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork24" SortExpression="DateWork24" HeaderText="Date Work 24"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork25" SortExpression="DateWork25" HeaderText="Date Work 25"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork26" SortExpression="DateWork26" HeaderText="Date Work 26"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork27" SortExpression="DateWork27" HeaderText="Date Work 27"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork28" SortExpression="DateWork28" HeaderText="Date Work 28"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork29" SortExpression="DateWork29" HeaderText="Date Work 29"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork30" SortExpression="DateWork30" HeaderText="Date Work 30"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="DateWork31" SortExpression="DateWork31" HeaderText="Date Work 31"/>
                                <asp:BoundField ItemStyle-CssClass="Gv16_31" DataField="Total" SortExpression="Total" HeaderText="Total"/>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

