<%@ Page Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Chamber_Add.aspx.vb" Inherits="IBS.Chamber_Add" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        //BY_DM   
        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

    </script>

    <h2>Parameter - Steam Chamber - New</h2>

    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <contenttemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </contenttemplate>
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
                    <asp:TextBox ID="txtName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>

            <tr style="vertical-align: middle;">
                <td width="150px" style="height: 30px"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtChamberLength" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtChamberWidth" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtChamberHeight" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxtoolkit:filteredtextboxextender id="FilteredTextBoxExtender7" runat="server" targetcontrolid="txtChamberLength"
                        filtertype="Custom, Numbers" validchars=",." />
                    <ajaxtoolkit:filteredtextboxextender id="FilteredTextBoxExtender8" runat="server" targetcontrolid="txtChamberWidth"
                        filtertype="Custom, Numbers" validchars=",." />
                    <ajaxtoolkit:filteredtextboxextender id="FilteredTextBoxExtender9" runat="server" targetcontrolid="txtChamberHeight"
                        filtertype="Custom, Numbers" validchars=",." />
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="200px"><b>UOM Material Consumption<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <contenttemplate>
                            <asp:HiddenField ID="hfUomDimension" runat="server" />
                            <asp:TextBox ID="txtUomDimension" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDimension" runat="server" Text="..." CssClass="Btn" />
                        </contenttemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>


            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:TextBox ID="txtDescription" Width="400px" Rows="5" runat="server" CssClass="Txt" TextMode="MultiLine"></asp:TextBox>
                </td>
            </tr>


        </table>
    </fieldset>
    <fieldset>
        <legend>Machine</legend>
        <br />
        <table width="100%">


            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 150px">
                    <asp:Button ID="btnMachine" runat="server" Text="Add Machine" CssClass="Btn" OnClick="btnMachine_Click" ClientIDMode="Static" />
                </td>
                <td colspan="3" style="width: 783px">&nbsp;</td>
            </tr>
        </table>
        <br />
        <asp:GridView ID="gvMachine" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowDataBound="gvMachine_RowDataBound">
            <rowstyle cssclass="GvRow" verticalalign="Middle" />
            <headerstyle cssclass="GvHeader" verticalalign="Middle" />
            <alternatingrowstyle cssclass="GvRowAlternate" />
            <footerstyle cssclass="GvRow" verticalalign="Middle" />
            <columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvMachine" ItemStyle-Width="30px"
                    ItemStyle-HorizontalAlign="Center">
                    <itemtemplate>
                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </itemtemplate>
                    <itemstyle horizontalalign="Center" cssclass="gvMachine" width="30px"></itemstyle>
                </asp:TemplateField>


                <%-- <asp:TemplateField HeaderText="Machine Code" ItemStyle-CssClass="gvMachine" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMachineCode" runat="server" Text=""></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMachine" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Machine Name" ItemStyle-CssClass="gvMachine" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblMachineName" runat="server" Text=""></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="350px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Machine Length" ItemStyle-CssClass="gvMachine" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>                                      
                                        <asp:Label ID="lbllength" runat="server" Text=""></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMachine" Width="150px"></ItemStyle>
                                </asp:TemplateField>--%>
                <asp:BoundField DataField="MachineCode" HeaderText="Machine Code" ItemStyle-Width="150" />
                <asp:BoundField DataField="MachineName" HeaderText="Machine Name" ItemStyle-Width="150" />
                <asp:BoundField DataField="MachineLength" HeaderText="Machine Length" ItemStyle-Width="150" />
                <asp:BoundField DataField="MachineWidth" HeaderText="Machine Width" ItemStyle-Width="150" />
                <%--  <asp:TemplateField HeaderText="Machine Width" ItemStyle-CssClass="gvMachine" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWidth" runat="server" Text=""></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvMachine" Width="350px"></ItemStyle>
                                </asp:TemplateField>--%>

                <asp:TemplateField FooterStyle-HorizontalAlign="Center"
                    ItemStyle-HorizontalAlign="Center">
                    <itemtemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True"
                            CommandName="Edit" Text="Edit">
                        </asp:LinkButton>
                    </itemtemplate>
                    <footerstyle horizontalalign="Center" />
                    <itemstyle horizontalalign="Center"></itemstyle>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <itemtemplate>
                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                            Text="Delete">
                        </asp:LinkButton>
                    </itemtemplate>
                    <footerstyle horizontalalign="Center" />
                    <itemstyle horizontalalign="Center" />
                </asp:TemplateField>
            </columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

    <!-- List Popup Machine Code -->
    <asp:UpdatePanel ID="updPanelMachineCode" UpdateMode="Conditional" runat="server">
        <contenttemplate>
            <ajaxtoolkit:modalpopupextender id="mpeMachineCode" runat="server" targetcontrolid="btnMCHidden" cancelcontrolid="divMCClose" popupcontrolid="pnlMCForm" popupdraghandlecontrolid="pnlMCForm" drag="true" dropshadow="true" backgroundcssclass="ModalPopupBG" />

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
                            DataKeyNames="pk_MsMachine,MachineCode,MachineName,MachineLength,MachineWidth" AllowSorting="True"
                            AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                            EmptyDataText="No Data Available">
                            <rowstyle cssclass="GvRow" verticalalign="Middle" />
                            <headerstyle cssclass="GvHeader" forecolor="White" verticalalign="Middle" />
                            <alternatingrowstyle cssclass="GvRowAlternate" />
                            <pagerstyle cssclass="GvPager" />
                            <columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                    SortExpression="MachineCode" HeaderText="Machine Code">
                                    <itemstyle cssclass="GvItem"></itemstyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineName"
                                    SortExpression="MachineName" HeaderText="Machine Name">
                                    <itemstyle cssclass="GvItem"></itemstyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineLength"
                                    SortExpression="MachineLength" HeaderText="Machine Length">
                                    <itemstyle cssclass="GvItem"></itemstyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineWidth"
                                    SortExpression="MachineWidth" HeaderText="Machine Width">
                                    <itemstyle cssclass="GvItem"></itemstyle>
                                </asp:BoundField>
                                <asp:TemplateField HeaderText="Choose">
                                    <itemtemplate>
                                        <table runat="server" id="tblMC">
                                            <tr>
                                                <td align="center">
                                                    <asp:CheckBox runat="server" ID="chkRow" />

                                                </td>
                                            </tr>
                                        </table>
                                    </itemtemplate>
                                </asp:TemplateField>

                                <%--  <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                    SelectText="Select" ControlStyle-Width="35px">
                                    <ControlStyle Width="35px"></ControlStyle>

                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:CommandField>--%>
                            </columns>
                        </asp:GridView>
                    </div>
                    <div class="popup_Buttons">
                        <asp:Button ID="btnOk" runat="server" Text="Ok" OnClick="btnOk_Click" CssClass="Btn" />
                        <asp:Button ID="btncancel" runat="server" Text="Cancel" OnClick="btncancel_Click" CssClass="Btn" />
                    </div>
                </div>
            </asp:Panel>
        </contenttemplate>
    </asp:UpdatePanel>
    <!-- List Popup Machine Code -- End -->

</asp:Content>
