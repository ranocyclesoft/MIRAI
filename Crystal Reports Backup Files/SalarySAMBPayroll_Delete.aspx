<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalarySAMBPayroll_Delete.aspx.vb" Inherits="IBS.SalarySAMBPayroll_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
    </script>
    <h2>
        Parameter - Employee - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
    <fieldset>
                <legend>Header Form</legend>
                <br />
                <table cellpadding="0" cellspacing="0" border="0">

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>NIK<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:TextBox ID="txtNIK" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
                </tr>

                <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>Employee Name<font color="#FF0000" size="2"> *</font></b></td>
                    <td><asp:TextBox ID="txtEmployeeName" Width="400px"
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>                

                           <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Position<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtPosition" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tax Status</b>
                            </td>
                           <td colspan="1">
                            <asp:RadioButtonList ID="rdbTaxStatus" runat="server" RepeatColumns="3" Enabled="false"
                                Width="265px">
                                <asp:ListItem Value="TK" Selected="True">TK</asp:ListItem>
                                <asp:ListItem Value="K0">K0</asp:ListItem>
                                <asp:ListItem Value="K1">K1</asp:ListItem>
                                <asp:ListItem Value="K2">K2</asp:ListItem>
                                <asp:ListItem Value="K3">K2</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>

                         <tr>
                         <td style="width: 150px; height: 22px;">
                                <b>Batch</b>
                            </td>
                           <td colspan="1" style="height: 22px">
                        <asp:DropDownList ID="ddlBatch" runat="server" Enabled="false"
                                CssClass="comboBox" TabIndex="1" Width="150px">
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                       </tr>

                            </table>
                            <br />
                           </fieldset>
            

           
                <fieldset>
                    <legend>Salary Form</legend>
                    <br />
                    <table width="100%">
                        
                            <tr style="height: 30px; vertical-align: middle;">
                        <td width="150px">
                            <b>Basic Salary<span style="color:Red">*</span></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtBasicSalary" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbBasicSalary" runat="server" TargetControlID="txtBasicSalary" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                        </td>
                        
                    </tr>                   

                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Contract Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtContractAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbContractAllowance" runat="server" TargetControlID="txtContractAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>

                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Meal Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtMealAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbMealAllowance" runat="server" TargetControlID="txtMealAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>
                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Employment Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtEmploymentAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbEmploymentAllowance" runat="server" TargetControlID="txtEmploymentAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>
                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Position Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtPositionAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbPositionAllowance" runat="server" TargetControlID="txtPositionAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>
                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Premi Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtPremiAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbPremiAllowance" runat="server" TargetControlID="txtPremiAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>

                       <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Overtime Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtOvertimeAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbOvertimeAllowance" runat="server" TargetControlID="txtOvertimeAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>
              
                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Other Allowance</b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtOthersAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbOthersAllowance" runat="server" TargetControlID="txtOthersAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />                          
                        </td>
                    </tr>
                        </table>                        
                           </fieldset>
 
                <fieldset>
                    <legend></legend>
                    <br />
                    <table width="100%">
                        
                    <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Jamsostek Allowance<span style="color:Red">*</span></b>
                        </td>
                        <td>                          
                            <asp:TextBox ID="txtJamsostekAllowance" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbJamsostekAllowance" runat="server" TargetControlID="txtJamsostekAllowance" 
                           FilterType="Custom, Numbers" ValidChars=",." />                          
                        </td>
                    </tr>
                    
                        </table>
                        </fieldset>
       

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
                    <asp:TextBox ID="txtDescription" width="600px" runat="server" TextMode="MultiLine" Enabled="false"
                        MaxLength="200" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
                        </table>
                          
                           </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>