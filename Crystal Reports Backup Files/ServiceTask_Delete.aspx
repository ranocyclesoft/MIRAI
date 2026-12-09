<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ServiceTask_Delete.aspx.vb" Inherits="IBS.ServiceTask_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Service - Service Task - Delete</h2>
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
                <td width="150px"><b>Service Task Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtno" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Date Service<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:TextBox ID="txtdateservis" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Type Machine / Asset<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfType" runat="server" />
                            <asp:TextBox ID="txttipe" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseTipe" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Code Machine / Asset</b></td>
                <td><asp:TextBox ID="txttype" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Name Machine / Asset<font color="#FF0000" size="2">*</font></b></td>
                <td><asp:TextBox ID="txtNameMesin" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Service Task Type<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true" Enabled="false">
                        <asp:ListItem Text="Hour" Selected="True" Value="Hour"></asp:ListItem>
                        <asp:ListItem Text="Shot" Value="Shot"></asp:ListItem>
                        <asp:ListItem Text="KM" Value="KM"></asp:ListItem>
                    </asp:RadioButtonList>
                   </td>
                    </tr>
              <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfplanttask" runat="server" />
                            <asp:TextBox ID="txtplanttask" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="BtnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
        </table>
        </fieldset>
    
    <asp:Panel ID="PanelDay" runat="server">
                <fieldset>
                    <legend>Shot / Hour / KM</legend>
                    <br />
        <asp:Panel ID="pnlday" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvTask" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="ItemParentCode" SortExpression="ItemParentCode" HeaderText="Item Code" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="NameItem" SortExpression="NameItem" HeaderText="Item Name" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="Qty" SortExpression="Qty" HeaderText="Quantity" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="UoMName" SortExpression="UoMName" HeaderText="Unit" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="TimeService" SortExpression="TimeService" HeaderText="Time Service"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="ServiceLast" SortExpression="ServiceLast" HeaderText="Service Last" DataFormatString="{0:dd-MMM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="AgePart" SortExpression="AgePart" HeaderText="Age Part"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="AreaName" SortExpression="AreaName" HeaderText="Location"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="StatusPart" SortExpression="Status Part" HeaderText="Status Part"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="Description" SortExpression="Description" HeaderText="Description"/>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>

    <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Shot / Hour / KM (Replace)</legend>
                    <br />
        <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GridView1" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="ItemParentCode" SortExpression="ItemParentCode" HeaderText="Item Code" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="NameItem" SortExpression="NameItem" HeaderText="Item Name" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="Qty" SortExpression="Qty" HeaderText="Quantity" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="UoMName" SortExpression="UoMName" HeaderText="Unit" />
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="TimeService" SortExpression="TimeService" HeaderText="Time Service"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="ServiceLast" SortExpression="ServiceLast" HeaderText="Service Last" DataFormatString="{0:dd-MMM-yyyy}"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="AgePart" SortExpression="AgePart" HeaderText="Age Part"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="AreaName" SortExpression="AreaName" HeaderText="Location"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="StatusPart" SortExpression="Status Part" HeaderText="Status Part"/>
                                <asp:BoundField ItemStyle-CssClass="gvTask" DataField="Description" SortExpression="Description" HeaderText="Description"/>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="BtnDelete" runat="server" Text="Delete" CssClass="Btn" />&nbsp
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

