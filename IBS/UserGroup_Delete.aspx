<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="UserGroup_Delete.aspx.vb" Inherits="IBS.UserGroup_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        Security - User Group - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>User Group Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>User Group Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" CssClass="Txt" ReadOnly ="true"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Description</b>
                </td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                        MaxLength="200" CssClass="Txt" ReadOnly = "true"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSelectAll" runat="server" Text="Select All" CssClass="Btn" Enabled = "false"/>
    &nbsp;&nbsp;
    <asp:Button ID="btnDeselectAll" runat="server" Text="Deselect All" CssClass="Btn" Enabled ="false" />
    <fieldset>
        <legend>Menu</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                
                <div style="height: 500px; overflow: scroll;">
                     <asp:GridView ID="gvData" runat="server" Width="100%" ShowFooter="True" 
                         DataKeyNames="Pk_Menu" Enabled ="False"
                        AutoGenerateColumns="False" HorizontalAlign="Center" 
                         EmptyDataText="No Data Seleted">
                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                        <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                        <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                        <Columns>
                            <asp:TemplateField Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblMenuID" runat="server" Text='<%# Bind("Pk_Menu") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Menu Name" ItemStyle-Width = "385px" ItemStyle-CssClass="GvItem">
                                <ItemTemplate>
                                    <asp:Label ID="lblMenuName" runat="server" Text='<%# Bind("Name_Menu") %>' Font-Bold='<%# IIf(Eval("Level_Menu").ToString().Equals("1"), True, False) %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle CssClass="GvItem" Width="385px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Visible" ItemStyle-Width = "73px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkVisible" Visible='<%# Bind("HasView_Menu") %>' Checked='<%# Bind("isView_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="New" ItemStyle-Width = "73px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkAdd" Visible='<%# Bind("HasAdd_Menu") %>' Checked='<%# Bind("isAdd_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Edit" ItemStyle-Width = "73px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkEdit" Visible='<%# Bind("HasEdit_Menu") %>' Checked='<%# Bind("isEdit_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete" ItemStyle-Width = "73px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkDelete" Visible='<%# Bind("HasDelete_Menu") %>' Checked='<%# Bind("isDelete_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>
                            <%--<asp:TemplateField HeaderText="Print" ItemStyle-Width = "73px"   ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkPrint" Visible='<%# Bind("HasPrint_Menu") %>' Checked='<%# Bind("isPrint_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>--%>
                            <asp:TemplateField HeaderText="Approve" ItemStyle-Width = "73px" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkApprove" Visible='<%# Bind("HasApprove_Menu") %>' Checked='<%# Bind("isApprove_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Cancel" ItemStyle-Width = "73px"  
                                ItemStyle-HorizontalAlign="Center" Visible="true"
                                HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkCancel" Visible='<%# Bind("HasCancel_Menu") %>' Checked='<%# Bind("isCancel_GroupAccess") %>'
                                        runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
