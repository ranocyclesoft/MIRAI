<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ApprovalSchema_Edit.aspx.vb" Inherits="IBS.ApprovalSchema_Edit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupAlternatePosition(ctrl1, ctrl2) {
        window.open("PopUp/PopAlternatePosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function getAlternatePositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    </script>
    <h2>Parameter - Approval Schema - Edit</h2>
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
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr>
                <td><b>Approval Type<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:DropDownList ID="ddlApprovalType" AutoPostBack="true" runat="server">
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
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Approval Level</legend>
        <%-- <table width="100%">
         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Position<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtPosition" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Alternate Position<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfAlternatePosition" runat="server" />
                            <asp:TextBox ID="txtAlternatePosition" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseAlternatePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>

                    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Day<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtdays" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>
                        <tr>
                            <td colspan="2">

                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
            </table>--%>
        <asp:GridView ID="gvApproval" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center"
            OnRowCommand="gvApproval_RowCommand" OnRowEditing="gvApproval_RowEditing"
            OnRowDeleting="gvApproval_RowDeleting" OnRowUpdating="gvApproval_RowUpdating"
            OnRowCancelingEdit="gvApproval_RowCancelingEdit" 
            OnRowDataBound="gvApproval_RowDataBound">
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

                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblPosition" runat="server" Text='<%# Bind("ApproverPosition") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfPositionEdit" Value='<%# Eval("ApproverPosition_ApprovalSchemaDetail") %>' runat="server" />
                        <asp:TextBox ID="txtPositionEdit" Width="80%" runat="server" Text='<%# Eval("ApproverPosition") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowsePositionEdit" runat="server" Text="..." CssClass="Btn" />
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:HiddenField ID="hfPosition" runat="server" />
                        <asp:TextBox ID="txtPosition" Width="80%" runat="server"></asp:TextBox>
                        <asp:Button ID="btnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                <%--<asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px" Visible ="false">
                    <ItemTemplate>
                        <asp:Label ID="lblApprovalPosition" runat="server" Text='<%# Bind("Approvelposition_ApprovalSchemaDetail") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px" Visible ="false">
                    <ItemTemplate>
                        <asp:Label ID="lblAlternatePositionApproval" runat="server" Text='<%# Bind("Alternateposition_ApprovalSchemaDetail") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>--%>
                
                <%--<asp:TemplateField HeaderText="Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblPosition" runat="server" Text='<%# Bind("ApproverPosition") %>'></asp:Label>
                    </ItemTemplate>--%>
                    
<%--<ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>--%>
                <asp:TemplateField HeaderText="Alternate Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblAlternatePosition" runat="server" Text='<%# Bind("AlternatePosition") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfAlternatePositionEdit" Value='<%# Eval("AlternatePosition_ApprovalSchemaDetail") %>' runat="server" />
                        <asp:TextBox ID="txtAlternatePositionEdit" Width="80%" runat="server" Text='<%# Eval("AlternatePosition") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowseAlternatePositionEdit" runat="server" Text="..." CssClass="Btn" />
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:HiddenField ID="hfAlternatePosition" runat="server" />
                        <asp:TextBox ID="txtAlternatePosition" Width="80%" runat="server"></asp:TextBox>
                        <asp:Button ID="btnBrowseAlternatePosition" runat="server" Text="..." CssClass="Btn" />
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Days" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                    <ItemTemplate>
                        <asp:Label ID="lblDays" runat="server" Text='<%# Eval("Days") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDaysEdit" MaxLength="25" Width="80%" runat="server" Text='<%# Eval("Days") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtDays" MaxLength="25" Width="80%" runat="server"></asp:TextBox>
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <EditItemTemplate>
                        <asp:LinkButton ID="lbUpdate" runat="server"
                            CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                        <asp:LinkButton ID="lbCancel" runat="server"
                            CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" Width ="40px"
                            CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:LinkButton ID="lbAdd" runat="server" Width ="40px"
                            CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                    </FooterTemplate>

<FooterStyle HorizontalAlign="Center"></FooterStyle>

<ItemStyle HorizontalAlign="Center" Width="100px"></ItemStyle>
                </asp:TemplateField>
                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                    DeleteText="Remove" >
<ItemStyle HorizontalAlign="Center" Width="90px"></ItemStyle>
                </asp:CommandField>
                <%--<asp:TemplateField HeaderText="Alternate Position" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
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
                                </asp:TemplateField>--%>
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
