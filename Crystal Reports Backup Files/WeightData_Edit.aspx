<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="WeightData_Edit.aspx.vb" Inherits="IBS.WeightData_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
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
    function OpenPopupWOWeightData(ctrl1, ctrl2, ctrl3, ctrl4) {
        window.open("PopUp/PopWOWeightData.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getWOWeightDataValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        __doPostBack(ctrl1, '');
    }
    </script>
    <h2>
        QC - Weight Data - Edit</h2>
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
            <tr>
                <asp:HiddenField ID="hfPlantReject" runat="server" Visible="false"/>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Weight Data Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtweightcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td style="height: 30px; width: 197px;"><b>Weight Data Date<font color="#FF0000" size="2"> *</font></b>

                </td>
                <td>
                <asp:TextBox ID="txtweightdate" MaxLength="50" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server" TargetControlID="txtweightdate" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantWeight" runat="server" />
                            <asp:TextBox ID="txtplantweight" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowsePlantWeight" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Work Order Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfWo" runat="server" />
                                <asp:TextBox ID="txtWoReject" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnBrowseWo" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Item Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfItemweight" runat="server" />
                                <asp:TextBox ID="txtitemweightcode" Width="150px" Enabled="false" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                               <%-- <asp:Button ID="btnBrowseItemweight" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Item Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtitemweightname" MaxLength="50" Width="150px" Enabled="false" runat="server" CssClass="Txt" ReadOnly="false"></asp:TextBox>
                </td>
            </tr>
            
        </table>
    </fieldset>
                    <br />
   <fieldset>
        <legend>Weight (gram) / No. Cavity</legend>
    </fieldset>
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
            
                        <asp:GridView ID="gvWeight" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="gvWeight_RowCommand" OnRowEditing="gvWeight_RowEditing"
            OnRowDeleting="gvWeight_RowDeleting" OnRowUpdating="gvWeight_RowUpdating" OnRowCancelingEdit="gvWeight_RowCancelingEdit" OnRowDataBound="gvWeight_RowDataBound" >
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvWeight" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvWeight" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltime" runat="server" Text='<%# Bind("TimeWeight") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtTimeEdit" runat="server" Text='<%# Eval("TimeWeight") %>'>
                                    </asp:Textbox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txttime" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="1" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl1" runat="server" Text='<%# Bind("Data1") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txt1Edit" runat="server" Text='<%# Eval("Data1") %>'
                                        AutopostBack ="true" OnTextChanged="txt1Edit_TextChanged"></asp:Textbox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                        <asp:TextBox ID="txt1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                    </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="2" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl2" runat="server" Text='<%# Bind("Data2") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt2Edit" runat="server" Text='<%# Eval("Data2") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txt2" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="3" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl3" runat="server" Text='<%# Bind("Data3") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt3Edit" runat="server" Text='<%# Eval("Data3") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txt3" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="4" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl4" runat="server" Text='<%# Bind("Data4") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt4Edit" runat="server" Text='<%# Eval("Data4") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txt4" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="5" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl5" runat="server" Text='<%# Bind("Data5") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt5Edit" runat="server" Text='<%# Eval("Data5") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txt5" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="6" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl6" runat="server" Text='<%# Bind("Data6") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt6Edit" runat="server" Text='<%# Eval("Data6") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt6" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="7" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl7" runat="server" Text='<%# Bind("Data7") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt7Edit" runat="server" Text='<%# Eval("Data7") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt7" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="8" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl8" runat="server" Text='<%# Bind("Data8") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt8Edit" runat="server" Text='<%# Eval("Data8") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt8" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="9" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl9" runat="server" Text='<%# Bind("Data9") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt9Edit" runat="server" Text='<%# Eval("Data9") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt9" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="10" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl10" runat="server" Text='<%# Bind("Data10") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt10Edit" runat="server" Text='<%# Eval("Data10") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt10" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="11" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl11" runat="server" Text='<%# Bind("Data11") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt11Edit" runat="server" Text='<%# Eval("Data11") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt11" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="12" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl12" runat="server" Text='<%# Bind("Data12") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt12Edit" runat="server" Text='<%# Eval("Data12") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt12" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="13" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl13" runat="server" Text='<%# Bind("Data13") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt13Edit" runat="server" Text='<%# Eval("Data13") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt13" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="14" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl14" runat="server" Text='<%# Bind("Data14") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt14Edit" runat="server" Text='<%# Eval("Data14") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt14" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                   <asp:TemplateField HeaderText="15" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl15" runat="server" Text='<%# Bind("Data15") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt15Edit" runat="server" Text='<%# Eval("Data15") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt15" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="16" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl16" runat="server" Text='<%# Bind("Data16") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt16Edit" runat="server" Text='<%# Eval("Data16") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt16" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="17" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl17" runat="server" Text='<%# Bind("Data17") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt17Edit" runat="server" Text='<%# Eval("Data17") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt17" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="18" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl18" runat="server" Text='<%# Bind("Data18") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt18Edit" runat="server" Text='<%# Eval("Data18") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt18" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="19" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl19" runat="server" Text='<%# Bind("Data19") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt19Edit" runat="server" Text='<%# Eval("Data19") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt19" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="20" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl20" runat="server" Text='<%# Bind("Data20") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt20Edit" runat="server" Text='<%# Eval("Data20") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt20" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="21" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl21" runat="server" Text='<%# Bind("Data21") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt21Edit" runat="server" Text='<%# Eval("Data21") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt21" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="22" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl22" runat="server" Text='<%# Bind("Data22") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt22Edit" runat="server" Text='<%# Eval("Data22") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt22" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="23" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl23" runat="server" Text='<%# Bind("Data23") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt23Edit" runat="server" Text='<%# Eval("Data23") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt23" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="24" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl24" runat="server" Text='<%# Bind("Data24") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt24Edit" runat="server" Text='<%# Eval("Data24") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt24" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="25" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl25" runat="server" Text='<%# Bind("Data25") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt25Edit" runat="server" Text='<%# Eval("Data25") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt25" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="26" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl26" runat="server" Text='<%# Bind("Data26") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt26Edit" runat="server" Text='<%# Eval("Data26") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt26" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="27" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl27" runat="server" Text='<%# Bind("Data27") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt27Edit" runat="server" Text='<%# Eval("Data27") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt27" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="28" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl28" runat="server" Text='<%# Bind("Data28") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt28Edit" runat="server" Text='<%# Eval("Data28") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt28" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="29" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl29" runat="server" Text='<%# Bind("Data29") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt29Edit" runat="server" Text='<%# Eval("Data29") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt29" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="30" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl30" runat="server" Text='<%# Bind("Data30") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt30Edit" runat="server" Text='<%# Eval("Data30") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt30" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="31" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl31" runat="server" Text='<%# Bind("Data31") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt31Edit" runat="server" Text='<%# Eval("Data31") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt31" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="32" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl32" runat="server" Text='<%# Bind("Data32") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt32Edit" runat="server" Text='<%# Eval("Data32") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt32" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="33" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl33" runat="server" Text='<%# Bind("Data33") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt33Edit" runat="server" Text='<%# Eval("Data33") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt33" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="34" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl34" runat="server" Text='<%# Bind("Data34") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt34Edit" runat="server" Text='<%# Eval("Data34") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt34" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="35" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl35" runat="server" Text='<%# Bind("Data35") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt35Edit" runat="server" Text='<%# Eval("Data35") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt35" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="36" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl36" runat="server" Text='<%# Bind("Data36") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt36Edit" runat="server" Text='<%# Eval("Data36") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt36" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="37" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl37" runat="server" Text='<%# Bind("Data37") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt37Edit" runat="server" Text='<%# Eval("Data37") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt37" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="38" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl38" runat="server" Text='<%# Bind("Data38") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt38Edit" runat="server" Text='<%# Eval("Data38") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt38" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="39" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl39" runat="server" Text='<%# Bind("Data39") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt39Edit" runat="server" Text='<%# Eval("Data39") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt39" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="40" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl40" runat="server" Text='<%# Bind("Data40") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txt40Edit" runat="server" Text='<%# Eval("Data40") %>'
                                        AutoPostBack="true" OnTextChanged="txt1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txt40" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Calculate Weight" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltotalweight" runat="server" Text='<%# Bind("TotalWeightData") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:label ID="txtTotalweightEdit" runat="server" Text='<%# Eval("TotalWeightData") %>'></asp:label>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:label ID="txtTotalweight" Width="80%" runat="server"></asp:label>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                           <FooterTemplate>
                                    <asp:LinkButton ID="lbAdd" runat="server" Width ="40px"
                            CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                           </FooterTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                                </asp:TemplateField>

                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterTemplate>
                    </FooterTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>

    <br />
            <%--</ContentTemplate>
        </asp:UpdatePanel>--%>
    
    <%--<table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalHourDetail" runat="server">
                <td style="width: 110px" class="style2"><b>Total Hour :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="txtTotal" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table> --%>     
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>