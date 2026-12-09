<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ServiceTask_Edit.aspx.vb" Inherits="IBS.ServiceTask_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupMachineTask(ctrl1, ctrl2, ctrl3, ctrl4) {
        window.open("PopUp/PopMachineTask.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getMachineTaskValue(ctrl1, ctrl2, ctrl3, ctrl4,val1, val2, val3, val4) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
    }
    function OpenPopupArea(ctrl1, ctrl2) {
        window.open("PopUp/PopArea.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getAreaValue(ctrl1, ctrl2, val1, val2) {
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
    function OpenPopupItem(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getItemValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }
    function OpenPopupPlant(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        //__doPostBack(ctrl2, '');
    }
</script>
    <h2>Service - Service Task- Replace</h2>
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
            <%--<tr>
                <td>
                    <asp:HiddenField ID="hfPlantTask" runat="server" Visible="false"/>
                </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Status Machine</b></td>
                <td>
                    <asp:DropDownList ID="DropDownList1" runat="server">
                        <asp:ListItem>Active</asp:ListItem>
                        <asp:ListItem>Non Active</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service Task Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtno" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
                
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service Date<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:TextBox ID="txtdatetask" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtdatetask" />
                            </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Type Machine / Asset<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfType" runat="server" />
                            <asp:TextBox ID="txttipeMesin" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseTipe" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Code Machine / Asset</b></td>
                <td><asp:TextBox ID="txtCodeMesin" Width="400px"  runat="server" CssClass="Txt" ReadOnly="false"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Name Machine / Asset</b></td>
                <td><asp:TextBox ID="txtNameMesin" Width="400px"  runat="server" CssClass="Txt" ReadOnly="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service Task Type<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true">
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
                   <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Shot / Hour / KM</legend>
                    <br />
                    <table width="100%">
                        <tr>
                            <td style="width: 83px" class="style3">
                                <b>Item Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 113px">
                                <asp:HiddenField ID="hfItemTask" runat="server" />
                            <asp:TextBox ID="Txtitemcode" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnBrowseItemTask" runat="server" Text="..." CssClass="Btn" />
                            </td>
                            <td style="width: 108px" class="style1">
                                <b>Name Item</b>
                            </td>
                            <td style="width: 113px">
                            <asp:TextBox ID="txtnameitem" Width="150px" runat="server" CssClass="Txt" ReadOnly="false"></asp:TextBox>
                            </td>
                      </tr>
                      <tr>
                            <td style="width: 83px" class="style3">
                                <b>Qty<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 113px">
                                <asp:TextBox ID="txtqty" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtqty" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </td>
                            <td style="width: 108px" class="style1">
                                <b>Unit<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                            <asp:HiddenField ID="hfUnit" runat="server" />
                                <asp:TextBox ID="txtunit" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                <asp:Button ID="BtnBrowseUnit" runat="server" Text="..." CssClass="Btn" />
                            </td>
                        </tr>

                        <tr>
                            <td style="width: 83px" class="style3">
                                <b>Time Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 113px">
                                <asp:TextBox ID="txttimeservice" runat="server" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txttimeservice" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                                    </td>

                            <td style="width: 108px" class="style1">
                                <b>Service Last<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                                <asp:TextBox ID="txtservis" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtservis" />
                            </td>
                            </tr>
                            <tr>
                            <td style="width: 83px" class="style3">
                                <b>Age Part<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 113px">
                                <asp:TextBox ID="txtage" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                &nbsp;/ Month</td>
                            <td style="width: 108px" class="style1">
                                <b>Location<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                            <asp:HiddenField ID="hfLokasi" runat="server" />
                                <asp:TextBox ID="txtlokasi" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                                <asp:Button ID="BtnBrowseLokasi" runat="server" Text="..." CssClass="Btn" />
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 83px" class="style3">
                                <b>Status Part<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 113px">
                                <asp:DropDownList ID="DropDownList2" runat="server">
                                    <asp:ListItem>New</asp:ListItem>
                                    <asp:ListItem>Replace</asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td style="width: 108px" class="style1">
                                <b>Description Part<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                                <asp:TextBox ID="txtdescpart" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            </td>
                        </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnAddTask" runat="server" CssClass="Btn" 
                                        Text="Add Detail" /> &nbsp;
                                        </td>
                            </tr>
                    </table>
                    <asp:Panel ID="PanelDay" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvServiceTask" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvServiceTask_RowEditing"
                            OnRowDeleting="gvServiceTask_RowDeleting" OnRowDataBound="gvServiceTask_RowDataBound">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvServiceTask" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvServiceTask" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Item Code" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFkItem" runat="server" Text='<%# Bind("Fk_Item") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Item Code" ItemStyle-CssClass="gvServiceTask"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfitemTask" runat="server" Value='<%# Eval("Fk_Item") %>'  />
                                        <asp:Label ID="lblItemCode" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNameItem" runat="server" Text='<%# Bind("NameItem") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblqty" runat="server" Text='<%# Bind("Qty") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Unit" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUnit" runat="server" Text='<%# Bind("Fk_UOM") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Unit" ItemStyle-CssClass="gvServiceTask"
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfunit" runat="server" Value='<%# Eval("Fk_UOM") %>'  />
                                        <asp:Label ID="lblUomCode" runat="server" Text='<%# Bind("UoMName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time Service" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTimeService" runat="server" Text='<%# Bind("TimeService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Service Last" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblServiceLast" runat="server" Text='<%# Bind("ServiceLast", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Age Part" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAgePart" runat="server" Text='<%# Bind("AgePart") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Location" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLokasi" runat="server" Text='<%# Bind("Fk_Location") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Location Code" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfArea" runat="server" Value='<%# Eval("Fk_Location") %>'  />
                                        <asp:Label ID="lblLokasiCode" runat="server" Text='<%# Bind("AreaName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status Part" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStatPart" runat="server" Text='<%# Bind("StatusPart") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description Part" ItemStyle-CssClass="gvServiceTask" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescPart" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvServiceTask" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Replace"></asp:LinkButton>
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
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" Height="30px" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
