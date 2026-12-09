<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Chamber_Edit.aspx.vb" Inherits="IBS.Chamber_Edit" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script type="text/javascript">

        //BY_DM
        function OpenPopupMachine(ctrl1, ctrl2) {
            window.open("PopUp/PopMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getMachineValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    </script>

    <h2>Parameter - Steam Chamber - Edit</h2>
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
            <tr style="height: 30px; vertical-align: middle;">

                <td width="150px"><b>Steam Chamber Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="lblCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px">[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px"><b>Steam Chamber Name<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:TextBox ID="txtName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>

            <tr style="vertical-align: middle;">
                <td width="150px" style="height: 30px"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtChamberLength" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtChamberWidth" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtChamberHeight" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" TargetControlID="txtChamberLength"
                        FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" TargetControlID="txtChamberWidth"
                        FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" TargetControlID="txtChamberHeight"
                        FilterType="Custom, Numbers" ValidChars=",." />
                    &nbsp;&nbsp; Milimeter
                </td>
            </tr>

            <%--  <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Material Consumption<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDimension" runat="server" />
                            <asp:TextBox ID="txtUomDimension" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDimension" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="height: 30px; vertical-align: middle;">
                <td><b>Description</b></td>
                <td>
                    <asp:TextBox ID="txtDescription" Width="400px" Rows="5" runat="server"
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>

    <fieldset>
        <legend>Machine</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 150px">
                    <asp:Button ID="btnMachine" runat="server" Text="Add Machine" CssClass="Btn" ClientIDMode="Static" OnClick="btnMachine_Click" />
                </td>
                <td colspan="3" style="width: 783px">&nbsp;</td>
            </tr>
        </table>
        <br />
        <asp:GridView ID="gvMachine" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowDeleting="gvMachine_RowDeleting">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                    ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Machine Code" ItemStyle-CssClass="gvItem"
                    ItemStyle-Width="150px">
                    <ItemTemplate>
                        <asp:Label ID="lblMachineCode" runat="server" Text='<%# Bind("MachineCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Machine Name" ItemStyle-CssClass="gvItem"
                    ItemStyle-Width="150px">
                    <ItemTemplate>
                        <asp:Label ID="lblMachineName" runat="server" Text='<%# Bind("MachineName") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle Width="150px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Machine Length" ItemStyle-CssClass="gvItem"
                    ItemStyle-Width="150px">
                    <ItemTemplate>
                        <asp:Label ID="lblMachineLength" runat="server" Text='<%# Bind("MachineLength") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Machine Width" ItemStyle-CssClass="gvItem"
                    ItemStyle-Width="150px">
                    <ItemTemplate>
                        <asp:Label ID="lblMachineWidth" runat="server" Text='<%# Bind("MachineWidth") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                </asp:TemplateField>
                <%--<asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>--%>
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
    </fieldset>


    <!-- List Popup Machine Code -->
    <asp:UpdatePanel ID="updPanelMachineCode" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeMachineCode" runat="server" TargetControlID="btnMCHidden" CancelControlID="divMCClose" PopupControlID="pnlMCForm" PopupDragHandleControlID="pnlMCForm" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnMCHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="pnlMCForm" Width="900px" runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Select Machine
                        </div>
                        <div class="TitlebarRight" id="divMCClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <asp:ValidationSummary ID="ValidationMC" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                        <asp:CustomValidator ID="CustomValidationMC" runat="server" Display="None" />
                        <br />
                        <table width="100%">
                            <tr>
                                <td>Search Criteria</td>
                                <td class="style1">
                                    <asp:DropDownList ID="ddlSearchMCCriteria" runat="server" CssClass="comboBox">
                                        <asp:ListItem Value="0">- All -</asp:ListItem>
                                        <asp:ListItem Value="1">Machine Code</asp:ListItem>
                                        <asp:ListItem Value="2">Machine Name</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMCCriteria" runat="server" CssClass="Txt"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnSearchMC" runat="server" CssClass="Btn" Text="Search" />
                                </td>
                            </tr>
                            <%--<tr>
                                <td class="style2">&nbsp;</td>
                                <td class="style1">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>--%>
                        </table>
                        <asp:GridView ID="grvMachine" runat="server" Width="100%"
                            DataKeyNames="pk_MsMachine,MachineCode,MachineName" AllowSorting="True"
                            AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                            EmptyDataText="No Data Available">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                    SortExpression="MachineCode" HeaderText="Machine Code">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineName"
                                    SortExpression="MachineName" HeaderText="Machine Name">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineLength"
                                    SortExpression="MachineLength" HeaderText="Machine Length">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineWidth"
                                    SortExpression="MachineWidth" HeaderText="Machine Width">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Choose">
                                    <ItemTemplate>
                                        <table runat="server" id="tblMC">
                                            <tr>
                                                <td align="center">
                                                    <asp:CheckBox runat="server" ID="chkRow" />

                                                </td>
                                            </tr>
                                        </table>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <%--  <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                    SelectText="Select" ControlStyle-Width="35px">
                                    <ControlStyle Width="35px"></ControlStyle>

                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="popup_Buttons">
                        <asp:Button ID="btnOk" runat="server" Text="Ok" CssClass="Btn" OnClick="btnOk_Click" />
                        <asp:Button ID="btncancel" runat="server" Text="Cancel" CssClass="Btn" OnClick="btncancel_Click" />
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup Machine Code -- End -->
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

