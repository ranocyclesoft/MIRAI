<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="FixedAsset_Add.aspx.vb" Inherits="IBS.FixedAsset_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    </script>

    <h2>Finance & Accounting - Asset Registration - New</h2>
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

                <td style="width: 220px">
                            <b>Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                            <%--<input ID="btnWorkStart" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnWorkStart, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDate" />
                        </td>
            </tr>
        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>Purchase Receive<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfTrReceive" runat="server" />
                                <asp:TextBox ID="txtreceive" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowsePReceive" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>Asset Registration<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfAsset" runat="server" />
                                <asp:TextBox ID="txtasset" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseAsset" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtfaCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Fixed Asset Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtfaName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>User<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtuser" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
            </tr>
            
            <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>Branch<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfBranchAsset" runat="server" />
                                <asp:TextBox ID="txtassetbranch" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseBranch" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Acquisition Price<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtacquisition" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Benefit Period<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtbenefit" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>is Despreciate<font color="#FF0000" size="2"></font></b></td>
                <td>
                   <asp:RadioButtonList ID="rbHeadOffice" runat="server" AutoPostBack="true" RepeatDirection="Horizontal">
                   <asp:ListItem Selected="True" Value="0">No</asp:ListItem>
                   <asp:ListItem Value="1">Yes</asp:ListItem>
                   </asp:RadioButtonList>
                   </td>
            </tr>

            
        </table>
    </fieldset>
    <br />
    <%--<asp:Panel ID="pnlDetail1" runat="server">
                <fieldset>
                    <legend>FA Status</legend>
                    <br />
                    <table width="100%">
                        
                            <tr>
                            <td style="width: 127px">
                                <b>FA Status Code</b>
                                <td><asp:TextBox ID="txtfastatus" Width="200px"  runat="server" CssClass="Txt" ></asp:TextBox>
                                </td>
                            </td>
                            <td>
                                &nbsp;</td>
                                <td style="width: 127px">
                                <b>FA Status Name</b>
                                <td><asp:TextBox ID="TextBox1" Width="200px"  runat="server" CssClass="Txt" ></asp:TextBox>
                                </td>
                            </td>
                            <td>
                                &nbsp;</td>
                         </tr>
                        <tr>
                            <td colspan="4">
                                <asp:Button ID="btnAddBranch" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
                    </table>--%>
                    <br />
    <%--<asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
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
                                <asp:TemplateField HeaderText="FA Status Code" ItemStyle-CssClass="gvTransType" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfacode" runat="server" Text='<%# Bind("FAStatusCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvTransType" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="FA Status Name" ItemStyle-CssClass="gvTransType" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblfaname" runat="server" Text='<%# Bind("FAStatusName") %>'></asp:Label>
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
                    </asp:Panel>--%>
                </fieldset>
            </asp:Panel>
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
