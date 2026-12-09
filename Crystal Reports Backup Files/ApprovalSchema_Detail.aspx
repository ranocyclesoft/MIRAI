<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ApprovalSchema_Detail.aspx.vb" Inherits="IBS.ApprovalSchema_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <h2>Parameter - Approval Schema - Detail</h2>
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
                <td><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" Enabled= "false" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td><b>Approval Type</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlApprovalType"  Enabled="false" runat="server">
                            </asp:DropDownList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>Approval Schema Code</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>                
                            <asp:TextBox ID="txtCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="False"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Name</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" 
                                CssClass="Txt" Enabled="False"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Enabled="False" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Approval Level</legend>
        <br />
        <asp:GridView ID="gvApproval" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="Level" ItemStyle-CssClass="gvApproval" 
                                    ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLevel" runat="server" Text='<%# Bind("Level_ApprovalSchemaDetail") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvApproval" Width="100px"></ItemStyle>
                                </asp:TemplateField>
                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px" Visible ="false">
                    <ItemTemplate>
                        <asp:Label ID="lblApprovalPosition" runat="server" Text='<%# Bind("Approverposition_ApprovalSchemaDetail") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px" Visible ="false">
                    <ItemTemplate>
                        <asp:Label ID="lblAlternatePositionApproval" runat="server" Text='<%# Bind("Alternateposition_ApprovalSchemaDetail") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblPosition" runat="server" Text='<%# Bind("ApproverPosition") %>'></asp:Label>
                    </ItemTemplate>
                    
<ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Alternate Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblAlternatePosition" runat="server" Text='<%# Bind("AlternatePosition") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Day" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblDay" runat="server" Text='<%# Bind("Days") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>