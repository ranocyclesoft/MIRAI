<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ScheduleService_Detail.aspx.vb" Inherits="IBS.ScheduleService_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Service - Schedule Service - Detail</h2>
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

                <td width="150px"><b>Schedule Service Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtservicecode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtservice" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service Type<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txttypeservis" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Period Service<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true" Enabled="false">
                        <asp:ListItem Text="Time / Day" Selected="True" Value="Time / Day"></asp:ListItem>
                        <asp:ListItem Text="Hour / Shot" Value="Hour / Shot"></asp:ListItem>
                        <asp:ListItem Text="KM + Time" Value="KM + Time"></asp:ListItem>
                    </asp:RadioButtonList>
                   </td>
                    </tr>
           </table>
    </fieldset>

<asp:Panel ID="PanelDay" runat="server">
                <fieldset>
                    <legend>Time / Day</legend>
                    <br />
        <asp:Panel ID="pnlday" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvDay" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="AssetCode" SortExpression="AssetCode" HeaderText="Asset Code" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="NameAsset" SortExpression="NameAsset" HeaderText="Asset Name" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="DescService" SortExpression="DescService" HeaderText="Description Service" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="TimeService" SortExpression="TimeService" HeaderText="Time" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="Time" SortExpression="Time" HeaderText="Time (Day)" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="KM" SortExpression="KM" HeaderText="KM" />
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="PlanService" SortExpression="PlanService" HeaderText="Plan Service" DataFormatString="{0:dd-MMM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="gvDay" DataField="ActualService" SortExpression="ActualService" HeaderText="Actual Service" DataFormatString="{0:dd-MMM-yyyy}"/>
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Panel ID="PanelHour" runat="server">
                <fieldset>
                    <legend>Hour / Shot</legend>
                    <br />
        <asp:Panel ID="pnlHour" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GvHour" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="AssetCode" SortExpression="AssetCode" HeaderText="Asset Code" />
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="NameAsset" SortExpression="NameAsset" HeaderText="Asset Name" />
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="DescService" SortExpression="DescService" HeaderText="Description Service" />
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="TimeService" SortExpression="TimeService" HeaderText="Time" />
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="Time" SortExpression="Time" HeaderText="Time (Hour)" />
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="KM" SortExpression="KM" HeaderText="KM" />
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="PlanService" SortExpression="PlanService" HeaderText="Plan Service" DataFormatString="{0:dd-MMM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="GvHour" DataField="ActualService" SortExpression="ActualService" HeaderText="Actual Service" DataFormatString="{0:dd-MMM-yyyy}"/>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Panel ID="PanelKM" runat="server">
                <fieldset>
                    <legend>KM + Time</legend>
                    <br />
        <asp:Panel ID="pnlKM" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvKM" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="AssetCode" SortExpression="AssetCode" HeaderText="Asset Code" />
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="NameAsset" SortExpression="NameAsset" HeaderText="Asset Name" />
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="DescService" SortExpression="DescService" HeaderText="Description Service" />
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="TimeService" SortExpression="TimeService" HeaderText="Time" />
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="Time" SortExpression="Time" HeaderText="Time (KM)" />
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="KM" SortExpression="KM" HeaderText="KM" />
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="PlanService" SortExpression="PlanService" HeaderText="Plan Service" DataFormatString="{0:dd-MMM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="gvKM" DataField="ActualService" SortExpression="ActualService" HeaderText="Actual Service" DataFormatString="{0:dd-MMM-yyyy}"/>
                                </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

