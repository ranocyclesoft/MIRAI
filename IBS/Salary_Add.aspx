<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Salary_Add.aspx.vb" Inherits="IBS.Salary_Add" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
            window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
        }

        //function OpenPopupOvertimeSalary(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
        //    window.open("PopUp/PopOvertimeSalary.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        //    return false;
        //}

        //function getOvertimeSalaryValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
        //    document.getElementById(ctrl1).value = val1;
        //    document.getElementById(ctrl2).value = val2;
        //    document.getElementById(ctrl3).value = val3;
        //    document.getElementById(ctrl4).value = val4;
        //    document.getElementById(ctrl5).value = val5;
        //}
    </script>
    <h2>Parameter - Salary - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PnlHeader" runat="server" Width="100%">
                <fieldset>
                    <legend>Header</legend>
                    <br />
                    <table width="100%">
                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Employee Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfEmployeeCodeSalary" runat="server" />
                                        <asp:HiddenField ID="hfEmployee" runat="server" />
                                        <asp:HiddenField ID="hfPosition" runat="server" />
                                        <asp:HiddenField ID="hfBranch" runat="server" />
                                        <asp:TextBox ID="txtEmployeeCodeSalary" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseEmployeeCodeSalary" runat="server" Text="..." CssClass="Btn" />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 256px" class="style1"><b>Employee Name</b></td>
                            <td>
                                <asp:TextBox ID="txtEmployeeNameSalary" Width="400px" Enabled="false"
                                    runat="server" CssClass="Txt"></asp:TextBox></td>
                        </tr>

                        <tr style="height: 30px; vertical-align: middle;">

                            <td width="150px"><b>Salary Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td>
                                <asp:Label ID="lblSalaryCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px">[Auto Generate By System]</asp:Label>
                            </td>
                        </tr>

                        <tr style="vertical-align: middle;">
                            <td class="style1" style="width: 256px">
                                <b>Date <font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDateSalary" MaxLength="50" Width="400px" runat="server" Enabled="false"
                                    CssClass="Txt"></asp:TextBox>
                                <ajaxToolkit:CalendarExtender ID="CalendarExtender7" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtDateSalary" />
                            </td>
                        </tr>

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td class="style1" style="width: 256px">
                                <b>THR Only</b>
                            </td>
                            <td>
                                <asp:CheckBox ID="CbTHROnly" runat="server" Text="Yes" AutoPostBack="true" />
                            </td>
                        </tr>


                    </table>
                    <br />
                </fieldset>
            </asp:Panel>


            <asp:Panel ID="PnlSalary" runat="server">
                <fieldset>
                    <legend>Salary Form</legend>
                    <br />
                    <table width="100%">

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="150px">
                                <b>Basic Salary<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtBasicSalary" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbBasicSalary" runat="server" TargetControlID="txtBasicSalary"
                                    FilterType="Custom, Numbers" ValidChars=",." />
                            </td>

                        </tr>

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Contract Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtContractAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbContractAllowance" runat="server" TargetControlID="txtContractAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Meal Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtMealAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbMealAllowance" runat="server" TargetControlID="txtMealAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>
                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Employment Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtEmploymentAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbEmploymentAllowance" runat="server" TargetControlID="txtEmploymentAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>
                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Position Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPositionAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbPositionAllowance" runat="server" TargetControlID="txtPositionAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>
                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Premi Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtPremiAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbPremiAllowance" runat="server" TargetControlID="txtPremiAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />

                            </td>
                        </tr>



                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Other Allowance</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtOthersAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbOthersAllowance" runat="server" TargetControlID="txtOthersAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>


            <%--  <asp:Panel ID="pnlOvertime" runat="server" >
                <fieldset>
                    <legend>Overtime</legend>
                    <br />
                    <table width="100%">
                        
                         <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Overtime Code<span style="color:Red">*</span></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfOvertime" runat="server" />
                            <asp:TextBox ID="txtOvertime" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseOvertime" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
                        
                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Overtime Start</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtOvertimeStart" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Overtime End</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtOvertimeEnd" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Total Hour</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtOvertimeTotalHour" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

                        <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddOvertime" runat="server" Text="Add Overtime" CssClass="Btn" />
                    </td>
                </tr>

                         </table>
         <br />
        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowDeleting="gvItem_RowDeleting" OnRowDataBound="gvItem_RowDataBound" >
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
                                                                
                
                            <asp:TemplateField HeaderText="Overtime Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfOvertime" runat="server" Value='<%# Eval("Fk_TrHRDEmployeeOvertimeHeader") %>'  />
                                        <asp:Label ID="lblOvertimeCode" runat="server" Text='<%# Bind("OvertimeNo") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Overtime Start" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOvertimeStart" runat="server" Text='<%# Bind("PlantoStartOvertime") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

              
                                <asp:TemplateField HeaderText="Overtime End" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOvertimeEnd" runat="server" Text='<%# Bind("PlantoEndOvertime") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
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
    </fieldset>

                   
                   
            
                 
               
                   <br>
               
                   <fieldset>
                       <table width="100%">
                           <tr style="vertical-align: middle;">
                               <td style="height: 30px" width="150px"><b>Overtime Hour 1</b> </td>
                               <td style="height: 30px">
                                   <asp:TextBox ID="TxtOvertimeHour1" runat="server" AutoPostBack="true" CssClass="Txt" Width="150px" ></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FtbOvertimeHour" runat="server" FilterType="Numbers" TargetControlID="txtOvertimeHour1" />
                                   &nbsp;Hour</td>
                           </tr>
                           <tr runat="server" style="height: 30px; vertical-align: middle;">
                               <td width="250px"><b>Overtime Allowance 1</b> </td>
                               <td>
                                   <asp:TextBox ID="txtOvertimeAllowance1" runat="server" AutoPostBack="true" CssClass="Txt" Width="400px" ></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="ftbOvertimeAllowance" runat="server" FilterType="Custom, Numbers" TargetControlID="txtOvertimeAllowance1" ValidChars=",." />
                               </td>
                           </tr>
                           <tr style="height: 30px; vertical-align: middle;">
                               <td width="150px"><b>Overtime Hour 2</b> </td>
                               <td>
                                   <asp:TextBox ID="TxtOvertimeHour2" runat="server" AutoPostBack="true" CssClass="Txt" Width="150px" ></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="TxtOvertimeHour2" />
                                   &nbsp;Hour</td>
                           </tr>
                           <tr runat="server" style="height: 30px; vertical-align: middle;">
                               <td width="250px"><b>Overtime Allowance 2</b> </td>
                               <td>
                                   <asp:TextBox ID="txtOvertimeAllowance2" runat="server" AutoPostBack="true" CssClass="Txt" Width="400px" ></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Custom, Numbers" TargetControlID="txtOvertimeAllowance2" ValidChars=",." />
                               </td>
                           </tr>
                           <tr style="height: 30px; vertical-align: middle;">
                               <td width="150px"><b>Overtime Hour 3</b> </td>
                               <td>
                                   <asp:TextBox ID="TxtOvertimeHour3" runat="server" AutoPostBack="true" CssClass="Txt" Width="150px"></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="TxtOvertimeHour3" />
                                   &nbsp;Hour</td>
                           </tr>
                           <tr runat="server" style="height: 30px; vertical-align: middle;">
                               <td width="250px"><b>Overtime Allowance 3</b> </td>
                               <td>
                                   <asp:TextBox ID="txtOvertimeAllowance3" runat="server" AutoPostBack="true" CssClass="Txt" Width="400px" ></asp:TextBox>
                                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Custom, Numbers" TargetControlID="txtOvertimeAllowance3" ValidChars=",." />
                               </td>
                           </tr>
                       </table>
                   </fieldset>
            </asp:Panel>--%>

            <asp:Panel ID="pnlDetail" runat="server">
                <fieldset>
                    <legend></legend>
                    <br />
                    <table width="100%">

                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>COS Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCOSAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbCOSAllowance" runat="server" TargetControlID="txtCOSAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />
                            </td>
                        </tr>
                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Jamsostek Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtJamsostekAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbJamsostekAllowance" runat="server" TargetControlID="txtJamsostekAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />
                            </td>
                        </tr>
                        <tr runat="server" style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Cooperative Allowance<span style="color: Red">*</span></b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtCooperativeAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbCooperativeAllowance" runat="server" TargetControlID="txtCooperativeAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>


            <asp:Panel ID="PnlTHR" runat="server" Visible="false">
                <fieldset>
                    <legend>THR Form</legend>
                    <br />
                    <table width="100%">

                        <tr>

                            <td style="width: 250px" class="style1">
                                <b>THR Allowance</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtTHRAllowance" Width="400px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" TargetControlID="txtTHRAllowance"
                                    FilterType="Custom, Numbers" ValidChars=",." />
                            </td>
                        </tr>
                    </table>
                </fieldset>
            </asp:Panel>

            <asp:Panel ID="pnlTotalSalary" runat="server">
                <fieldset>
                    <legend>Total Salary</legend>
                    <br />
                    <table width="100%">

                        <tr style="height: 30px; vertical-align: middle;">
                            <td width="250px">
                                <b>Total</b>
                            </td>
                            <td>
                                <asp:Label ID="lblTotalSalary" runat="server" CssClass="LblNoWidth"> </asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 30px; vertical-align: middle;">
                            <td>
                                <b>Description</b>
                            </td>
                            <td>
                                <asp:TextBox ID="txtDescription" Width="600px" runat="server" TextMode="MultiLine"
                                    MaxLength="200" CssClass="Txt"></asp:TextBox>
                            </td>
                        </tr>
                    </table>

                </fieldset>
            </asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
