<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="WorkingHour_Edit.aspx.vb" Inherits="IBS.WorkingHour_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>
        Parameter - Working Hour - Edit</h2>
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
                <td width="150px">
                    <b>Working Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtdateworking" MaxLength="50" Width="157px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtdateworking" />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Department<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfdepartworking" runat="server" />
                                <asp:TextBox ID="txtdepartworking" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowsedepartworking" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Period<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                   <asp:RadioButtonList ID="rbHeadOffice" runat="server" AutoPostBack="true" RepeatDirection="Horizontal">
                   <asp:ListItem Selected="True" Value="1-15">1-15</asp:ListItem>
                   <asp:ListItem Value="16-31">16-31</asp:ListItem>
                   </asp:RadioButtonList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px"  runat="server" 
                        CssClass="Txt" TextMode="MultiLine" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvAccNo" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="gvAccNo_RowCommand" OnRowEditing="gvAccNo_RowEditing"
            OnRowDeleting="gvAccNo_RowDeleting" OnRowUpdating="gvAccNo_RowUpdating"
            OnRowCancelingEdit="gvAccNo_RowCancelingEdit" 
            OnRowDataBound="gvAccNo_RowDataBound" >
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
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvAccNo" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 1" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork1" runat="server" Text='<%# Bind("DateWork1") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtDateWork1Edit" runat="server" Text='<%# Eval("DateWork1") %>'
                                        AutopostBack ="true" OnTextChanged="txtDateWorkEdit_TextChanged">
                                    </asp:Textbox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork1" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 2" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="txtDateWork2" runat="server" Text='<%# Bind("DateWork2") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtDateWork2Edit" runat="server" Text='<%# Eval("DateWork2") %>'
                                        AutopostBack ="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:Textbox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                        <asp:TextBox ID="txtDateWork2" Width="80%" runat="server"></asp:TextBox>
                                    </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 3" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="txtDateWork3" runat="server" Text='<%# Bind("DateWork3") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork3Edit" runat="server" Text='<%# Eval("DateWork3") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork3" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 4" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="txtDateWork4" runat="server" Text='<%# Bind("DateWork4") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork4Edit" runat="server" Text='<%# Eval("DateWork4") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork4" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 5" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="txtDateWork5" runat="server" Text='<%# Bind("DateWork5") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork5Edit" runat="server" Text='<%# Eval("DateWork5") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork5" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 6" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork6" runat="server" Text='<%# Bind("DateWork6") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork6Edit" runat="server" Text='<%# Eval("DateWork6") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork6" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 7" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork7" runat="server" Text='<%# Bind("DateWork7") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork7Edit" runat="server" Text='<%# Eval("DateWork7") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork7" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 8" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork8" runat="server" Text='<%# Bind("DateWork8") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork8Edit" runat="server" Text='<%# Eval("DateWork8") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork8" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 9" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork9" runat="server" Text='<%# Bind("DateWork9") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork9Edit" runat="server" Text='<%# Eval("DateWork9") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork9" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 10" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork10" runat="server" Text='<%# Bind("DateWork10") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork10Edit" runat="server" Text='<%# Eval("DateWork10") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork10" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 11" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork11" runat="server" Text='<%# Bind("DateWork11") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork11Edit" runat="server" Text='<%# Eval("DateWork11") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork11" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 12" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork12" runat="server" Text='<%# Bind("DateWork12") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtDateWork12Edit" runat="server" Text='<%# Eval("DateWork12") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:Textbox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork12" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 13" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork13" runat="server" Text='<%# Bind("DateWork13") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork13Edit" runat="server" Text='<%# Eval("DateWork13") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                               <asp:TextBox ID="txtDateWork13" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 14" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork14" runat="server" Text='<%# Bind("DateWork14") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork14Edit" runat="server" Text='<%# Eval("DateWork14") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork14" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 15" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork15" runat="server" Text='<%# Bind("DateWork15") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork15Edit" runat="server" Text='<%# Eval("DateWork15") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWorkEdit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork15" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="gvAccNo" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbtotal" runat="server" Text='<%# Bind("Total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtTotal" runat="server" Text='<%# Eval("Total") %>'
                                        AutoPostBack="true"></asp:TextBox>
                                    </EditItemTemplate>
                                     <%--<FooterTemplate>
                                                <asp:TextBox ID="txtDateWork15" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>--%>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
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
    <br />
    <asp:Panel ID="Panel1" runat="server" ScrollBars="Horizontal" Style="width: auto" visible="false">
                        <asp:GridView ID="gvWorking" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="gvWorking_RowCommand" OnRowEditing="gvWorking_RowEditing"
            OnRowDeleting="gvWorking_RowDeleting" OnRowUpdating="gvWorking_RowUpdating"
            OnRowCancelingEdit="gvWorking_RowCancelingEdit" 
            OnRowDataBound="gvWorking_RowDataBound" >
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
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvWorking" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 16" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork16" runat="server" Text='<%# Bind("DateWork16") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork16Edit" runat="server" Text='<%# Eval("DateWork16") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork16" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 17" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork17" runat="server" Text='<%# Bind("DateWork17") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork17Edit" runat="server" Text='<%# Eval("DateWork17") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork17" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 18" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork18" runat="server" Text='<%# Bind("DateWork18") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork18Edit" runat="server" Text='<%# Eval("DateWork18") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork18" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 19" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork19" runat="server" Text='<%# Bind("DateWork19") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork19Edit" runat="server" Text='<%# Eval("DateWork19") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork19" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 20" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork20" runat="server" Text='<%# Bind("DateWork20") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork20Edit" runat="server" Text='<%# Eval("DateWork20") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork20" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 21" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork21" runat="server" Text='<%# Bind("DateWork21") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork21Edit" runat="server" Text='<%# Eval("DateWork21") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork21" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 22" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork22" runat="server" Text='<%# Bind("DateWork22") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork22Edit" runat="server" Text='<%# Eval("DateWork22") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                               <asp:TextBox ID="txtDateWork22" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 23" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork23" runat="server" Text='<%# Bind("DateWork23") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork23Edit" runat="server" Text='<%# Eval("DateWork23") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork23" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 24" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork24" runat="server" Text='<%# Bind("DateWork24") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork24Edit" runat="server" Text='<%# Eval("DateWork24") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork24" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 25" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork25" runat="server" Text='<%# Bind("DateWork25") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork25Edit" runat="server" Text='<%# Eval("DateWork25") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork25" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 26" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork26" runat="server" Text='<%# Bind("DateWork26") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork26Edit" runat="server" Text='<%# Eval("DateWork26") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork26" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 27" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork27" runat="server" Text='<%# Bind("DateWork27") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork27Edit" runat="server" Text='<%# Eval("DateWork27") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork27" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 28" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork28" runat="server" Text='<%# Bind("DateWork28") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork28Edit" runat="server" Text='<%# Eval("DateWork28") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork28" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 29" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork29" runat="server" Text='<%# Bind("DateWork29") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork29Edit" runat="server" Text='<%# Eval("DateWork29") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork29" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Date Work 30" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork30" runat="server" Text='<%# Bind("DateWork30") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork30Edit" runat="server" Text='<%# Eval("DateWork30") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                               <asp:TextBox ID="txtDateWork30" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Date Work 31" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblwork31" runat="server" Text='<%# Bind("DateWork31") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork31Edit" runat="server" Text='<%# Eval("DateWork31") %>'
                                        AutoPostBack="true" OnTextChanged="txtDateWork1Edit_TextChanged"></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtDateWork31" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvWorking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="gvWorking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbtotal" runat="server" Text='<%# Bind("Total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtTotal1" runat="server" Text='<%# Eval("Total") %>'
                                        AutoPostBack="true"></asp:TextBox>
                                    </EditItemTemplate>
                                     <%--<FooterTemplate>
                                                <asp:TextBox ID="txtDateWork15" Width="80%" runat="server"></asp:TextBox>
                                            </FooterTemplate>--%>
                                    <ItemStyle CssClass="gvAccNo" Width="250px"></ItemStyle>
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
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="Tr1" runat="server" visible ="false">
                <td style="width: 110px" class="style2"><b>Total Hour :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="txtTotal1" runat="server" CssClass="LblNoWidth" Text='<%# Bind("Total")%>'
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>   --%>   
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>