<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TransType_Add.aspx.vb" Inherits="IBS.TransType_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopupCOA(ctrl1, ctrl2) {
        window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getChartOfAccountValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>
        Parameter - Transaction Type - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Transaction Type Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtTransTypeCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Transaction Type Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtTransTYpeName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Transaction Type Group<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtTransType" MaxLength="100" Width="400px" runat="server" AutoPostBack = "true" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
                   </table>
    </fieldset>
    <br />
    <asp:Panel ID="pnlDetail1" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">
                        
                            <tr>
                            <td style="width: 127px">
                                <b>COA</b>
                            </td>
                            <td>
                             <asp:HiddenField ID="hfCoa" runat="server" />
                                <asp:TextBox ID="txtcoa" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseCoa" runat="server" Text="..."
                        CssClass="Btn" />
                            </td>
                         </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddBranch" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvTransType" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvTransType_RowEditing"
                            OnRowDeleting="gvTransType_RowDeleting" OnRowDataBound="gvTransType_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvAccNo" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvTransType" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="COA" ItemStyle-CssClass="gvTransType" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcoatrans" runat="server" Text='<%# Bind("Fk_MsCOA") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvTransType" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>