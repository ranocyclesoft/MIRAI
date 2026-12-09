<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RejectAnalysis_Add.aspx.vb" Inherits="IBS.RejectAnalysis_Add" %>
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
        __doPostBack(ctrl3, '');
    }
    //function OpenPopupMachineReject(ctrl1, ctrl2) {
    //    window.open("PopUp/PopMachineReject.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getMachineRejectValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}
    function OpenPopupPlant(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
        //__doPostBack(ctrl2, '');
    }

    function OpenPopupWorkOrderCode(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
        window.open("PopUp/PopWorkOrderCode.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getWorkOrderCodeValue(ctrl1, ctrl2,ctrl3,ctrl4,ctrl5, val1, val2, val3,val4, val5) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        document.getElementById(ctrl5).value = val5;
        __doPostBack(ctrl1, '');
    }

    function OpenPopupWarehouse(ctrl1, ctrl2) {
        window.open("PopUp/PopWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getWarehouseGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        //__doPostBack(ctrl2, '');
    }
    </script>
    <h2>
        QC - Reject Analysis - New</h2>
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
                    <b>Reject Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtrejectcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtrejectdate" MaxLength="50" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtrejectdate" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantReject" runat="server" />
                            <asp:TextBox ID="txtplantReject" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowsePlantReject" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Type<font color="#FF0000" size="2"> *</font></b>
  
                </td>
                <td>
                    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="true" style="height: 20px">
                        <asp:ListItem>Return Supplier</asp:ListItem>
                        <asp:ListItem>Titik Proses Produksi</asp:ListItem>
                        <asp:ListItem>Finished Good</asp:ListItem>
                        <asp:ListItem>Return Customer</asp:ListItem>
                        <asp:ListItem>Silo</asp:ListItem>
                        <asp:ListItem>Expander</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr id="WO" runat="server" style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Work Order Code <font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfWo" runat="server" />
                                <asp:TextBox ID="txtWoReject" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                               <asp:Button ID="btnWoReject" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td> <b>Item Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfItemReject" runat="server" />
                                <asp:TextBox ID="txtitemrejectcode" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseItemReject" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Item Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtitemrejectname" MaxLength="50" Width="150px" runat="server" CssClass="Txt" ReadOnly="false" ></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Weight<font color="#FF0000" size="2">*</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtWeight" MaxLength="50" Width="150px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <%--<tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Machine<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfMachineReject" runat="server" />
                                <asp:TextBox ID="txtmachinereject" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="BtnBrowseMachineReject" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
            <td>
            <b>Stock<font color="#FF0000" size="2"> *</font></b>
            </td>
            <td>
                <asp:RadioButtonList ID="RdbStockType" runat="server" Width="195px" RepeatDirection="Horizontal" AutoPostBack="true"
                            Height="24px">
                            <asp:ListItem Selected="True">Good</asp:ListItem>
                            <asp:ListItem>Bad</asp:ListItem>
                        </asp:RadioButtonList>
                </td>
            </tr>
            
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Destination<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:DropDownList ID="DropDownList2" runat="server">
                        <asp:ListItem>Recycle</asp:ListItem>
                        <asp:ListItem>Throw Away</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Warehouse<font color="#FF0000" size="2">*</font></b></td>
                <td>
                   
                            <asp:HiddenField ID="HfWarehouse" runat="server" />
                            <asp:TextBox ID="txtWH" Width="230px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnWH" runat="server" Text="..." CssClass="Btn" />
                      
                </td>
            </tr>
            
        </table>
    </fieldset>
     <fieldset>
        <legend>Produksi</legend>
    </fieldset>
                    <br />
        <asp:Panel ID="pnlGridview" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvReject" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="gvReject_RowCommand" OnRowEditing="gvReject_RowEditing"
            OnRowDeleting="gvReject_RowDeleting" OnRowUpdating="gvReject_RowUpdating" OnRowCancelingEdit="gvReject_RowCancelingEdit" OnRowDataBound="gvReject_RowDataBound" >
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvReject" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvReject" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltime" runat="server" Text='<%# Bind("TimeReject") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtTimeEdit" runat="server" Text='<%# Eval("TimeReject") %>'>
                                    </asp:Textbox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txttime" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Raw" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblraw" runat="server" Text='<%# Bind("Raw") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtrawEdit" runat="server" Text='<%# Eval("Raw") %>'
                                        AutopostBack ="true" OnTextChanged="txtrawEdit_TextChanged"></asp:Textbox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                        <asp:TextBox ID="txtraw" Width="80%" runat="server" Text="0"></asp:TextBox>
                                    </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Crack" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcrack" runat="server" Text='<%# Bind("Crack") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtcrackEdit" runat="server" Text='<%# Eval("Crack") %>'
                                        AutoPostBack="true"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtcrack" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Shrink" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblShrink" runat="server" Text='<%# Bind("Shrink") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtshrinkEdit" runat="server" Text='<%# Eval("Shrink") %>'
                                        AutoPostBack="true"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtshrink" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Fill" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFill" runat="server" Text='<%# Bind("Fill") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtfillEdit" runat="server" Text='<%# Eval("Fill") %>'
                                        AutoPostBack="true"></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtfill" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Inject 2x" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblinject" runat="server" Text='<%# Bind("Inject2x") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtinjectEdit" runat="server" Text='<%# Eval("Inject2x") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtinject" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Other" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOthers" runat="server" Text='<%# Bind("Other") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtothersEdit" runat="server" Text='<%# Eval("Other") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtothers" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGram" runat="server" Text='<%# Bind("Gram") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtgramEdit" runat="server" Text='<%# Eval("Gram") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtgram" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Reject" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltotalreject" runat="server" Text='<%# Bind("TotalReject") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtTotalreject" runat="server" Text='<%# Eval("TotalReject") %>'
                                        AutoPostBack="true" Enabled="false"></asp:TextBox>
                                    </EditItemTemplate>
                   
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ok" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOks" runat="server" Text='<%# Bind("Ok") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtokEdit" runat="server" Text='<%# Eval("Ok") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtok" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpcsok" runat="server" Text='<%# Bind("PcsOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtpcsokEdit" runat="server" Text='<%# Eval("PcsOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtpcsok" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramOk" runat="server" Text='<%# Bind("GramOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtGramOkEdit" runat="server" Text='<%# Eval("GramOk") %>'
                                        AutoPostBack="true" Enabled="false"></asp:TextBox>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                                <asp:TextBox ID="txtGramOk" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>--%>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="Not Ok" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNotOk" runat="server" Text='<%# Bind("NotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtnotokEdit" runat="server" Text='<%# Eval("NotOk") %>'
                                        enabled="false"></asp:TextBox>
                                    </EditItemTemplate>
                           
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpcsnotok" runat="server" Text='<%# Bind("PcsNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtpcsnotokEdit" runat="server" Text='<%# Eval("PcsNotOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtpcsnotok" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvReject" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramNotOk" runat="server" Text='<%# Bind("GramNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtGramNotOkEdit" runat="server" Text='<%# Eval("GramNotOk") %>'
                                        AutoPostBack="true" Enabled="false"></asp:TextBox>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                                <asp:TextBox ID="txtGramNotOk" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>--%>
                                    <ItemStyle CssClass="gvReject" Width="250px"></ItemStyle>
                                </asp:TemplateField>



                                 <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server"
                                    CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lbAdd" runat="server"
                                    CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                            DeleteText="Delete" >
                        <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:CommandField>     
                               
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>

    <br />
    <asp:Panel ID="Panel2" runat="server" Visible="false">
     <fieldset>
        <legend>Packing</legend>
    </fieldset>
                    <br />
        <asp:Panel runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvPacking" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="gvPacking_RowCommand" OnRowEditing="gvPacking_RowEditing"
            OnRowDeleting="gvPacking_RowDeleting" OnRowUpdating="gvPacking_RowUpdating" OnRowCancelingEdit="gvPacking_RowCancelingEdit" OnRowDataBound="gvPacking_RowDataBound" >
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvPacking" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvAccNo" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltime1" runat="server" Text='<%# Bind("TimeReject") %>'>
                                        </asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtTimeEdit1" runat="server" Text='<%# Eval("TimeReject") %>'>
                                    </asp:Textbox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txttime1" Width="80%" runat="server"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Raw" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblraw1" runat="server" Text='<%# Bind("Raw") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:Textbox ID="txtrawEdit1" runat="server" Text='<%# Eval("Raw") %>'
                                        AutopostBack ="true" ></asp:Textbox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                        <asp:TextBox ID="txtraw1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                    </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Crack" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblcrack1" runat="server" Text='<%# Bind("Crack") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtcrackEdit1" runat="server" Text='<%# Eval("Crack") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtcrack1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Shrink" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblShrink1" runat="server" Text='<%# Bind("Shrink") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtshrinkEdit1" runat="server" Text='<%# Eval("Shrink") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtshrink1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Fill" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFill1" runat="server" Text='<%# Bind("Fill") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtfillEdit1" runat="server" Text='<%# Eval("Fill") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtfill1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Inject 2x" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblinject1" runat="server" Text='<%# Bind("Inject2x") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtinjectEdit1" runat="server" Text='<%# Eval("Inject2x") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                     <FooterTemplate>
                                                <asp:TextBox ID="txtinject1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                            </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Other" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOthers1" runat="server" Text='<%# Bind("Other") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtothersEdit1" runat="server" Text='<%# Eval("Other") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtothers1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGram1" runat="server" Text='<%# Bind("Gram") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtgramEdit1" runat="server" Text='<%# Eval("Gram") %>'
                                        AutoPostBack="true" ></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtgram1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Total Reject" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lbltotalreject1" runat="server" Text='<%# Bind("TotalReject") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtTotalreject1" runat="server" Text='<%# Eval("TotalReject") %>'
                                        AutoPostBack="true" Enabled="false"></asp:TextBox>
                                    </EditItemTemplate>
                
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Ok" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOks1" runat="server" Text='<%# Bind("Ok") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtokEdit1" runat="server" Text='<%# Eval("Ok") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtok1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpcsok1" runat="server" Text='<%# Bind("PcsOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtpcsokEdit1" runat="server" Text='<%# Eval("PcsOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtpcsok1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramOk1" runat="server" Text='<%# Bind("GramOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtGramOkEdit1" runat="server" Text='<%# Eval("GramOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                                <asp:TextBox ID="txtGramOk" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>--%>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                               <asp:TemplateField HeaderText="Not Ok" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNotOk1" runat="server" Text='<%# Bind("NotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtnotokEdit1" runat="server" Text='<%# Eval("NotOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblpcsnotok1" runat="server" Text='<%# Bind("PcsNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtpcsnotokEdit1" runat="server" Text='<%# Eval("PcsNotOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                                <asp:TextBox ID="txtpcsnotok1" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramNotOk1" runat="server" Text='<%# Bind("GramNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtGramNotOkEdit1" runat="server" Text='<%# Eval("GramNotOk") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                                <asp:TextBox ID="txtGramOk" Width="80%" runat="server" Text="0"></asp:TextBox>
                                           </FooterTemplate>--%>
                                    <ItemStyle CssClass="gvPacking" Width="250px"></ItemStyle>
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
        </asp:Panel>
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
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>