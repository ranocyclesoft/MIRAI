<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MatrixCosting_Edit.aspx.vb" Inherits="IBS.MatrixCosting_Edit" %>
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
        __doPostBack(ctrl2, '');
    }
   
        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }

        function OpenPopupCurrency(ctrl1, ctrl2) {
            window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }

        function OpenPopupSupplierContact(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplierContact.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getContactValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;

        }



        function OpenPopupPurchaseRequestItem(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8) {
            window.open("PopUp/PopPRItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchaseRequestItemValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, val1, val2, val3, val4, val5, val6, val7, val8) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
            document.getElementById(ctrl6).value = val6;
            document.getElementById(ctrl7).value = val7;
            document.getElementById(ctrl8).value = val8;
            //__doPostBack(ctrl4, '');
        }


        function OpenPopupCOAPlant(ctrl1, ctrl2) {
            window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCOAValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>
    <h2>Finance - Matrix Costing - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="80%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Matrix Costing Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 447px">
                            <asp:Label ID="txtCostingCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                <td style="height: 30px; width: 143px;"><b>Year<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtYear" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtYear" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>     
                                             
            
             <tr style="vertical-align:middle;">
                
                         <td style="height: 30px; width: 197px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 447px;"><asp:HiddenField ID="hfPlant" runat="server" /><asp:TextBox ID="txtPlant" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" visible="false"/>
                </td>
                 <td style="height: 30px; width: 132px;"><b>Month</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 67%;"><asp:DropDownList ID="ddlMonth" runat="server" Width="215px">
                    <asp:ListItem >January</asp:ListItem>
                    <asp:ListItem >February</asp:ListItem>
                    <asp:ListItem >March</asp:ListItem>
                    <asp:ListItem >April</asp:ListItem>
                    <asp:ListItem >May</asp:ListItem>
                    <asp:ListItem >June</asp:ListItem>
                    <asp:ListItem >July</asp:ListItem>
                    <asp:ListItem >August</asp:ListItem>
                    <asp:ListItem >September</asp:ListItem>
                    <asp:ListItem >October</asp:ListItem>
                    <asp:ListItem >November</asp:ListItem>
                    <asp:ListItem >December</asp:ListItem>
                    </asp:DropDownList></td>                
            </tr>    
             
             <tr style="vertical-align:middle;">
                   <td style="height: 30px; width: 143px;"><b>Description<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px">
                    <asp:TextBox ID="txtDescription" Width="390px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>
                </td>
                 </tr>
           </table>
        </fieldset>
        <br />

     <fieldset id="ItemRequest" runat="server">
        <legend>List Of Matrix</legend>
        <br />
        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
                    OnRowCommand="gvItem_RowCommand" OnRowEditing="gvItem_RowEditing"
                    OnRowDeleting="gvItem_RowDeleting" OnRowUpdating="gvItem_RowUpdating"
                    OnRowCancelingEdit="gvItem_RowCancelingEdit" 
                    OnRowDataBound="gvItem_RowDataBound" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>


                          <asp:TemplateField HeaderText="Costing Type" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="lblCostingType" runat="server" Text='<%# Bind("CostingType") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                               <asp:HiddenField ID="hfCostingTypeEdit" Value='<%# Eval("CostingType") %>' runat="server" />
                                
                                <asp:DropDownList ID="ddlCostingTypeEdit" runat="server" CssClass="comboBox" Text='<%# Eval("CostingType") %>'
                                    TabIndex="1" Width="200px">
                                    <asp:ListItem Selected="True">Electricity Cost</asp:ListItem>
                                    <asp:ListItem >Water Cost</asp:ListItem>
                                    <asp:ListItem >Repair & Maintenace</asp:ListItem>
                                    <asp:ListItem >Coal</asp:ListItem>
                                    <asp:ListItem >Import & Transport Cost</asp:ListItem>
                                    <asp:ListItem >Insurance</asp:ListItem>
                                    <asp:ListItem >Other Production</asp:ListItem>
                                    
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <FooterTemplate>
                               <asp:HiddenField ID="hfCostingType" runat="server" />
                                <asp:DropDownList ID="ddlCostingType" runat="server" CssClass="comboBox" 
                                    TabIndex="1" Width="200px">
                                     <asp:ListItem Selected="True">Electricity Cost</asp:ListItem>
                                    <asp:ListItem >Water Cost</asp:ListItem>
                                    <asp:ListItem >Repair & Maintenace</asp:ListItem>
                                    <asp:ListItem >Coal</asp:ListItem>
                                    <asp:ListItem >Import & Transport Cost</asp:ListItem>
                                    <asp:ListItem >Insurance</asp:ListItem>
                                    <asp:ListItem >Other Production</asp:ListItem>
                                    
                                </asp:DropDownList>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:TemplateField>

                        
                        <asp:TemplateField HeaderText="COA Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblCOA" runat="server" Text='<%# Bind("COAName") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfCOAEdit" Value='<%# Eval("Fk_MsCOA") %>' runat="server" />
                                <asp:TextBox ID="txtCOAEdit" Width="80%" runat="server" Text='<%# Eval("COAName") %>'></asp:TextBox>
                                <asp:Button ID="btnBrowseCOAEdit" runat="server" Text="..." CssClass="Btn" />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:HiddenField ID="hfCOA" runat="server" />
                                <asp:TextBox ID="txtCOA" Width="80%" runat="server"></asp:TextBox>
                                <asp:Button ID="btnBrowseCOA" runat="server" Text="..." CssClass="Btn" />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Percentage" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblPercentage" runat="server" Text='<%# Bind("PercentageCOA") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtPercentageEdit" Width="95%" runat="server" Text='<%# Eval("PercentageCOA") %>'></asp:TextBox>
                             <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtPercentageEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtPercentage" Width="95%" runat="server"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txtPercentage" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="WIP 1 EXP Balok" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP1EXPBalok" runat="server" Text='<%# Bind("WIP1EXPBalok") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP1EXPBalokEdit" Width="95%" runat="server" Text='<%# Eval("WIP1EXPBalok") %>'
                                     AutoPostBack="true" ontextchanged="txtWIP1EXPBalokEdit_TextChanged"></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID="txtWIP1EXPBalokEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP1EXPBalok" Width="95%" runat="server"></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                TargetControlID="txtWIP1EXPBalok" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="WIP 2 CETAK Balok" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP2CETAKBalok" runat="server" Text='<%# Bind("WIP2CETAKBalok") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP2CETAKBalokEdit" Width="95%" runat="server" Text='<%# Eval("WIP2CETAKBalok") %>'
                                    AutoPostBack="true" ontextchanged="txtWIP2CETAKBalokEdit_TextChanged"></asp:TextBox>

                                 <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                TargetControlID="txtWIP2CETAKBalokEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP2CETAKBalok" Width="95%" runat="server"></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                TargetControlID="txtWIP2CETAKBalok" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>


                        
                        <asp:TemplateField HeaderText="WIP 1 EXP Cetak EPS" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP1EXPCetakEPS" runat="server" Text='<%# Bind("WIP1EXPCetakEPS") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP1EXPCetakEPSEdit" Width="95%" runat="server" Text='<%# Eval("WIP1EXPCetakEPS") %>'
                                    AutoPostBack="true" ontextchanged="txtWIP1EXPCetakEPSEdit_TextChanged" ></asp:TextBox>

                                 <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                                TargetControlID="txtWIP1EXPCetakEPSEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP1EXPCetakEPS" Width="95%" runat="server"></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server"
                                TargetControlID="txtWIP1EXPCetakEPS" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>
                        
                        
                        <asp:TemplateField HeaderText="WIP 2 Cetak EPS" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP2CETAKCetakEPS" runat="server" Text='<%# Bind("WIP2CETAKCetakEPS") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP2CETAKCetakEPSEdit" Width="95%" runat="server" Text='<%# Eval("WIP2CETAKCetakEPS") %>'
                                     AutoPostBack="true" ontextchanged="txtWIP2CETAKCetakEPSEdit_TextChanged" ></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server"
                                TargetControlID="txtWIP2CETAKCetakEPSEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP2CETAKCetakEPS" Width="95%" runat="server"></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server"
                                TargetControlID="txtWIP2CETAKCetakEPS" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="WIP 3 Pack EPS" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP3PACKCetakEPS" runat="server" Text='<%# Bind("WIP3PACKCetakEPS") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP3PACKCetakEPSEdit" Width="95%" runat="server" Text='<%# Eval("WIP3PACKCetakEPS") %>'
                                    AutoPostBack="true" ontextchanged="txtWIP3PACKCetakEPSEdit_TextChanged" ></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server"
                                TargetControlID="txtWIP3PACKCetakEPSEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP3PACKCetakEPS" Width="95%" runat="server"></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server"
                                TargetControlID="txtWIP3PACKCetakEPS" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>



                        
                        <asp:TemplateField HeaderText="WIP 1 AGING Cetak EPP" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP1AGINGCetakEPP" runat="server" Text='<%# Bind("WIP1AGINGCetakEPP") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP1AGINGCetakEPPEdit" Width="95%" runat="server" Text='<%# Eval("WIP1AGINGCetakEPP") %>'
                                    AutoPostBack="true" ontextchanged="txtWIP1AGINGCetakEPPEdit_TextChanged" ></asp:TextBox>

                                 <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender30" runat="server"
                                TargetControlID="txtWIP1AGINGCetakEPPEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP1AGINGCetakEPP" Width="95%" runat="server"></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender31" runat="server"
                                TargetControlID="txtWIP1AGINGCetakEPP" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>
                        
                        
                        <asp:TemplateField HeaderText="WIP 2 Cetak EPP" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP2CETAKCetakEPP" runat="server" Text='<%# Bind("WIP2CETAKCetakEPP") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP2CETAKCetakEPPEdit" Width="95%" runat="server" Text='<%# Eval("WIP2CETAKCetakEPP") %>'
                                     AutoPostBack="true" ontextchanged="txtWIP2CETAKCetakEPPEdit_TextChanged" ></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender32" runat="server"
                                TargetControlID="txtWIP2CETAKCetakEPPEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP2CETAKCetakEPP" Width="95%" runat="server"></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender33" runat="server"
                                TargetControlID="txtWIP2CETAKCetakEPP" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="WIP 3 Pack EPP" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIP3PACKCetakEPP" runat="server" Text='<%# Bind("WIP3PACKCetakEPP") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIP3PACKCetakEPPEdit" Width="95%" runat="server" Text='<%# Eval("WIP3PACKCetakEPP") %>'
                                    AutoPostBack="true" ontextchanged="txtWIP3PACKCetakEPPEdit_TextChanged" ></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender34" runat="server"
                                TargetControlID="txtWIP3PACKCetakEPPEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIP3PACKCetakEPP" Width="95%" runat="server"></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender35" runat="server"
                                TargetControlID="txtWIP3PACKCetakEPP" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>




                        <asp:TemplateField HeaderText="WIP Craft" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblWIPCRAFT" runat="server" Text='<%# Bind("WIPCRAFT") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtWIPCRAFTEdit" Width="95%" runat="server" Text='<%# Eval("WIPCRAFT") %>'
                                    AutoPostBack="true" ontextchanged="txtWIPCRAFTEdit_TextChanged" ></asp:TextBox>

                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server"
                                TargetControlID="txtWIPCRAFTEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtWIPCRAFT" Width="95%" runat="server"></asp:TextBox>

                                 <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server"
                                TargetControlID="txtWIPCRAFT" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Recycle WIP" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblRECYCLEWIP" runat="server" Text='<%# Bind("RECYCLEWIP") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtRECYCLEWIPEdit" Width="95%" runat="server" Text='<%# Eval("RECYCLEWIP") %>'
                                    AutoPostBack="true" ontextchanged="txtRECYCLEWIPEdit_TextChanged"></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server"
                                TargetControlID="txtRECYCLEWIPEdit" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtRECYCLEWIP" Width="95%" runat="server"></asp:TextBox>
                                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" runat="server"
                                TargetControlID="txtRECYCLEWIP" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:TemplateField>


                        
                        <asp:TemplateField HeaderText="Total Percentage" ItemStyle-CssClass="GvItem" ItemStyle-Width="100px">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalPercentage" runat="server" Text='<%# Bind("TotalCostingPercent") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtTotalPercentageEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("TotalCostingPercent") %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtTotalPercentage" MaxLength="100" Width="95%" runat="server" Visible="false"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="100px" />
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
                            DeleteText="Remove" >
                        <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:CommandField>
                    </Columns>
                </asp:GridView>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    
    

    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

