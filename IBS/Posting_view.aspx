<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Posting_view.aspx.vb" Inherits="IBS.Posting_view" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Finance & Accounting - Posting - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Status</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Modul</b>
                </td>
                <td width="250px" valign="bottom" colspan="3">
                    <b>Period</b>
                </td>
                <td width="250px" valign="bottom"><b>No. Transaction</b></td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:DropDownList ID="cboStatus" runat="server" CssClass="comboBox"
                        Width="190px">
                        <asp:ListItem Value="0">UnPost</asp:ListItem>
                        <asp:ListItem Value="1">Post</asp:ListItem>
                    </asp:DropDownList>
                </td>
                <td width="250px" valign="top">
                    <asp:DropDownList ID="cboModule" runat="server" CssClass="comboBox"
                        Width="190px">
                    </asp:DropDownList>
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                        TargetControlID="txtStartDate" />
                </td>
                <td width="50px" valign="middle">until</td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEndDate" CssClass="Txt" runat="server" Width="180px" AutoPostBack="true" OnTextChanged="txtEndDate_TextChanged"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                        TargetControlID="txtEndDate" />
                </td>
                <td>
                    <asp:TextBox ID="txtTransNo" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="3">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                   <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnSelectAll" runat="server" Text="Select All" CssClass="Btn" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnDeselectAll" runat="server" Text="Deselect All" CssClass="Btn" />
                </td>
                <td align="right"></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List of Data </legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>

               <%-- <div style="height: 500px; overflow: scroll;">--%>
                <asp:GridView ID="gvData" runat="server" Width="100%" ShowFooter="True"
                    DataKeyNames="RefNo" AutoGenerateColumns="False"
                    HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <Columns>
                        <asp:TemplateField Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblMenuID" runat="server" Width="540px" Text='<%# Bind("RefNo") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="TableTransaction" SortExpression="TableTransaction"
                            HeaderText="Module">
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="DocNo" SortExpression="DocNo"
                            HeaderText="Transaction No.">
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="MutasiDr" SortExpression=""
                            HeaderText="Total Debet" DataFormatString="Rp. {0:#,#}">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="MutasiCr" SortExpression=""
                            HeaderText="Total Credit" DataFormatString="Rp. {0:#,#}">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="CreatedBy" SortExpression="CreatedBy"
                            HeaderText="Created By">
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px"
                            DataField="CreatorDate" SortExpression="CreatorDate"
                            HeaderText="Created Date" DataFormatString="{0:dd-MMM-yyyy}">
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>

                        <asp:TemplateField HeaderText="Post" ItemStyle-Width="73px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:CheckBox ID="chkVisible" runat="server" Checked='<%# Bind("ispost") %>' />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="73px" />
                        </asp:TemplateField>

                        <asp:CommandField ControlStyle-Width="24px" SelectText="View" ItemStyle-HorizontalAlign="Center" ShowSelectButton="true">
                            <ControlStyle Width="24px" />
                            <ItemStyle HorizontalAlign="Center" Width="75px" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
               <%-- </div>--%>

                <br />

                <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" />
                        </td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" />
                        </td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" />
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <asp:Button ID="btnProcess" runat="server" Text="Process" CssClass="Btn" />

</asp:Content>
