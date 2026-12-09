<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Currency_Edit.aspx.vb" Inherits="IBS.Currency_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Parameter - Currency - Edit</h2>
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
            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 128px"><b>Currency Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCurrencyCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 128px"><b>Currency Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCurrencyName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>


            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 128px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            

           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 128px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>
    <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">
                        
                        <tr>
                            <td style="width: 171px">
                                <b>Start Date<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtStartDate" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtStartDate" />
                            </td>
                            <td style="width: 127px">
                                <b>End Date<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtEndDate" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtEndDate" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 171px">
                                <b>Exchange Rate Type<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true" style="margin-left: 15" Width="226px">
                        <asp:ListItem Text="BI Rate" Selected="True" Value="BI Rate"></asp:ListItem>
                        <asp:ListItem Text="Tax Rate" Value="Tax Rate"></asp:ListItem>
                        <asp:ListItem Text="Sold Rate" Value="Sold Rate"></asp:ListItem>
                    </asp:RadioButtonList>
                            </td>
                            <td style="width: 134px; height: 32px;">
                                <b>Rate<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 304px; height: 32px;">
                                <asp:TextBox ID="txtRate" Width="150px" runat="server" CssClass="Txt" AutoPostBack ="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtRate" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </td>
                            
                        </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
                    <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvItem_RowEditing"
                            OnRowDeleting="gvItem_RowDeleting" OnRowDataBound="gvItem_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Start Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStartDate" runat="server" Text='<%# Bind("StartDate","{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="End Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEndDate" runat="server" Text='<%# Bind("EndDate","{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Exchange Rate Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRefNo" runat="server" Text='<%# Bind("Type") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Rate" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRefAmount" runat="server" Text='<%# Eval("ValueCurrency","{0:0,0}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit"
                                            Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
