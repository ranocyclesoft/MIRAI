<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Employee_Detail.aspx.vb" Inherits="IBS.Employee_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>
        Parameter - Employee -
        <asp:Label ID="lbljudul" runat="server"></asp:Label></h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:Panel ID="Panel1" runat="server">
        <fieldset>
            <legend>Detail</legend>
            <br />
            <table width="100%">
                <tr style="vertical-align: middle;">
                    <td width="150px"><b>Employee Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:Label ID="lblEmployeeCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
                    <td rowspan="5" colspan="2">
                        <asp:Image ID="ImagePhoto" runat="server" Height="300px" Width="400px" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Employee Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" CssClass="Txt" ReadOnly ="true" Enabled="False"></asp:TextBox>
                    </td>
                </tr>
                
                 <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOA" runat="server" />
                            <asp:TextBox ID="txtCOA" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>COA Name</b></td>
                <td><asp:TextBox ID="txtCOAName" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>

                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Position <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="cmbPosition" runat="server" AutoPostBack="True" Enabled="False">
                        </asp:DropDownList>
                        
                    </td>
                    
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Plant <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="ddlBranch" runat="server" Enabled="False">
                        </asp:DropDownList>
                        
                    </td>
                    
                      <td colspan="2">
                        <b></b>
                        <asp:FileUpload ID="FUNewDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" visible="false"/>
                        <asp:Button ID="btnUpload" runat="server" Text="Upload" visible="false"/>
                    </td>

                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Department <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="cmbDepartment" runat="server" Enabled="False">
                        </asp:DropDownList>
                        
                    </td>
                    
                    
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Shift <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="ddlShift" runat="server"  Enabled="False">
                        </asp:DropDownList>
                        
                    </td>
                    
                    
                </tr>

                 <tr style="height: 30px; vertical-align: middle;">
                    
                    
           <td style="width: 150px">
                                <b>Batch</b>
                            </td>
                           <td colspan="1">
                        <asp:DropDownList ID="ddlBatch" runat="server" 
                                CssClass="comboBox" TabIndex="1" Width="150px" Enabled="false">
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                            </asp:DropDownList>
                        </td>

                  
                    </tr>
                   <%-- <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 220px">
                            <b>Grade</b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtGrade" runat="server" CssClass="Txt" Width="400px" MaxLength="2"></asp:TextBox>
                        </td>
                    </tr>--%>

                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Email <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:TextBox ID="txtEmail" MaxLength="100" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    </td>
                </tr> 
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Supervisor Code </b>
                        </td>
                        <td style="width: 582px">
                            <asp:HiddenField ID="hfSupervisor" runat="server" />
                            <asp:TextBox ID="txtSupervisorCode" runat="server" CssClass="Txt" Width="400px" ReadOnly ="true" Enabled="False"></asp:TextBox>
                            
                        </td>
                        <td style="width: 220px">
                            <b>Supervisor Name</b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtSupervisorName" runat="server" CssClass="Txt" enabled="False" Width="400px" ></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Manager Code </b>
                        </td>
                        <td style="width: 582px">
                            <asp:HiddenField ID="HfManager" runat="server" />
                            <asp:TextBox ID="txtManagerCode" runat="server" CssClass="Txt" Width="400px" ReadOnly ="true" Enabled="False"></asp:TextBox>
                            
                        </td>
                        <td style="width: 220px">
                            <b>Manager Name</b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtManagerName" runat="server" CssClass="Txt" Enabled="False" 
                                Width="400px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Work Location </b>
                        </td>
                        <td style="width: 582px">
                          <asp:DropDownList ID="ddlLocation" runat="server" CssClass="comboBox"  
                                    Width="190px" Enabled="false">
                               <asp:ListItem Value="None">None</asp:ListItem>
                                    <asp:ListItem Value="WIP 1">WIP 1</asp:ListItem>
                                    <asp:ListItem Value="WIP 2">WIP 2</asp:ListItem>
                                    <asp:ListItem Value="WIP 3">WIP 3</asp:ListItem>
                                    <asp:ListItem Value="WIP 4">WIP 4</asp:ListItem>
                                     <asp:ListItem Value="WIP 5">WIP 5</asp:ListItem>
                                     <asp:ListItem Value="WIP 6">WIP 6</asp:ListItem>
                                      <asp:ListItem Value="WIP 7">WIP 7</asp:ListItem>
                                </asp:DropDownList>
                        </td>
                        <td style="width: 220px">
                            <b>Work Start Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="Txt" Width="100px" Enabled="False"></asp:TextBox>
                            <%--<input ID="btnWorkStart" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnWorkStart, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server" Enabled="False"
                            TargetControlID="txtStartDate" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Birth Place <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtBirthPlace" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                        </td>
                        <td style="width: 220px">
                            <b>Birth Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtBirthDate" runat="server" CssClass="Txt" Width="100px" Enabled="False"></asp:TextBox>
                            <%--<input ID="btnBirthDate" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnBirthDate, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" Format="d-MMM-yyyy"
                            TargetControlID="txtBirthDate" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Tax Status </b>
                        </td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="rdbTaxStatus" runat="server" RepeatColumns="5" 
                                Width="220px" Enabled="False">
                                <asp:ListItem>TK</asp:ListItem>
                                <asp:ListItem>K0</asp:ListItem>
                                <asp:ListItem>K1</asp:ListItem>
                                <asp:ListItem>K2</asp:ListItem>
                                <asp:ListItem>K3</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Marital Status </b>
                        </td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="RdbMaritalStatusEmp" runat="server" RepeatColumns="3" 
                                Width="265px" Enabled="False">
                                <asp:ListItem Value="1">Single</asp:ListItem>
                                <asp:ListItem Value="2">Married</asp:ListItem>
                                <asp:ListItem Value="3">Divorce</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <b>Status Resign </b>
                        &nbsp;</td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbEmpStatusResign" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px" Enabled="False">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem>No</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Gender </b>
                        </td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbGender" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px" Enabled="False">
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <b>Max Cash Loan <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtCashLoan" runat="server" CssClass="Txt" Width="150px" Enabled ="false"></asp:TextBox>
                        </td>
                    </tr>

                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Employee Status </b>
                        </td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="rdbEmpStatus" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="162px" Enabled="False">
                                <asp:ListItem>Contract</asp:ListItem>
                                <asp:ListItem>Permanent</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <b>Union Labour</b>
                        </td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbEmpLabourUnion" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px" Enabled="False">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem>No</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>House Status </b>
                        &nbsp;</td>
                        <td colspan="3">
                            <asp:RadioButtonList ID="RdbHouseStatus" runat="server" RepeatColumns="3" 
                                Width="205px" Enabled="False">
                                <asp:ListItem Value="1">Owned</asp:ListItem>
                                <asp:ListItem Value="2">Rent</asp:ListItem>
                                <asp:ListItem Value="3">Family</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Religion </b>
                        </td>
                        <td style="width: 582px">
                            <asp:DropDownList ID="cmbReligion" runat="server" 
                                CssClass="comboBox" TabIndex="1" Width="150px" Enabled="False">
                                <asp:ListItem Value="1">Moslem</asp:ListItem>
                                <asp:ListItem Value="2">Catholic</asp:ListItem>
                                <asp:ListItem Value="3">Christen</asp:ListItem>
                                <asp:ListItem Value="4">Buddha</asp:ListItem>
                                <asp:ListItem Value="5">Hindu</asp:ListItem>
                                <asp:ListItem Value="6">Khong Hu Chu</asp:ListItem>
                                <asp:ListItem Value="7">Other</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 220px">
                            <b>Nationality </b>
                        </td>
                        <td style="width: 402px">
                            <asp:RadioButtonList ID="rdbNationality" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px" Enabled="False">
                                <asp:ListItem>WNI</asp:ListItem>
                                <asp:ListItem>WNA</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>KTP Address <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAddressKTP" runat="server" Columns="100" CssClass="Txt" 
                                MaxLength="200" Rows="5" TextMode="MultiLine" Width="400px" Enabled="False"></asp:TextBox>
                        </td>
                        <td>
                            <b>Current Address <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtAddress" runat="server" Columns="100" CssClass="Txt" 
                                MaxLength="200" Rows="5" TextMode="MultiLine" Width="400px" Enabled="False"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>KTP No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtKTPNo" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" 
                                runat="server" FilterType="Numbers" TargetControlID="txtKTPNo" />
                        </td>
                        <td style="width: 100px">
                            <b>SIM No <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtSIMNo" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" TargetControlID="txtSIMNo" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>BPJS No <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtBPJSNo" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" 
                                runat="server" FilterType="Numbers" TargetControlID="txtBPJSNo" />
                        </td>
                        <td style="width: 100px">
                            <b>JHT No <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtJamsostekNo" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" 
                                runat="server" FilterType="Numbers" TargetControlID="txtJamsostekNo" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>NPWP No </b>
                        </td>
                        <td style="width: 582px">
                             <asp:TextBox ID="txtNoNPWP" runat="server" CssClass="Txt" Width="25px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP1" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP1" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP2" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP2" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP3" runat="server" CssClass="Txt" Width="16px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP3" runat="server" Text="-"></asp:Label>

                            <asp:TextBox ID="txtNoNPWP4" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <asp:Label ID="lblNPWP4" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP5" runat="server" CssClass="Txt" Width="33px" Enabled="false"></asp:TextBox>

                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender27" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP1" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender28" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP2" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender29" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP3" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender30" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP4" />
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender31" 
                                runat="server" FilterType="Numbers" TargetControlID="txtNoNPWP5" />
                        </td>
                        <td>
                            <b>Bank Name <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:HiddenField ID="hfBankEmp" runat="server" />
                            <asp:TextBox ID="txtBankNameEmp" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                            
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                       <td style="width: 100px">
                            <b>Bank Account No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtBankAccountNoEmp" runat="server" CssClass="Txt" Enabled="False"
                                Width="400px"></asp:TextBox>
                        </td>
                        <td style="width: 100px">
                            <b>Bank Account Name <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtBankAccountNameEmp" runat="server" CssClass="Txt" Enabled="False"
                                Width="400px"></asp:TextBox>
                        </td>
                        
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Mobile <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtMobilePhone" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                        </td>
                        <td style="width: 100px">
                            <b>Phone No <font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                            <%--<ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                            FilterType="Numbers" TargetControlID="txtPhone" />--%>
                        </td>
                    </tr>
                    
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b> Height <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="Txt" Width="75px" MaxLength="3" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                            FilterType="Numbers" TargetControlID="txtHeight" />
                            &nbsp;cm</td>
                        <td>
                            <b> Weight <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtWeight" runat="server" CssClass="Txt" Width="75px" MaxLength="3" Enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                            FilterType="Numbers" TargetControlID="txtWeight" />
                            &nbsp;Kg</td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Hobby </b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtHobby" runat="server" CssClass="Txt" Width="400px" Enabled="False"></asp:TextBox>
                        </td>
                        <td>
                            <b>Description</b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtDescriptionEmp" runat="server" CssClass="Txt" Height="80px" Enabled="False"
                                TextMode="MultiLine" Width="400px"></asp:TextBox>
                        </td>
                    </tr>
                    
                    
                
            </table>
        </fieldset>
        <br />
        <fieldset>
            <legend>Education History</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvEducation" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                               <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoEducation" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Level" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationlevel" runat="server" Text='<%# Bind("EmployeeEducationLevel") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationName" runat="server" Text='<%# Bind("EmployeeEducationName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Faculty" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationFaculty" runat="server" Text='<%# Bind("EmployeeEducationFaculty") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Major" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationMajor" runat="server" Text='<%# Bind("EmployeeEducationMajor") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Location" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationLocation" runat="server" Text='<%# Bind("EmployeeEducationLocation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Year Graduate" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationYearGraduate" runat="server" Text='<%# Bind("EmployeeEducationYearGraduate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Score" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEducationScore" runat="server" Text='<%# Bind("EmployeeEducationScore") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right"  Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <%--<asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>

            
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvCourse" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoCourse" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Course Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCourseName" runat="server" Text='<%# Bind("EmployeeCourseName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Organiser" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCourseOrganiser" runat="server" Text='<%# Bind("EmployeeCourseOrganiser") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Course Year" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCourseYear" runat="server" Text='<%# Bind("EmployeeCourseYear") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Course Location" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCourseLocation" runat="server" Text='<%# Bind("EmployeeCourseLocation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Certificate" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCourseCertificate" runat="server" Text='<%# Bind("EmployeeCourseCertificate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>
                
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvLanguage" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoLanguage" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Language Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLanguageName" runat="server" Text='<%# Bind("EmployeeLanguageName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Spoken Score" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLanguageSpokenScore" runat="server" Text='<%# Bind("EmployeeLanguageSpokenScore") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Written Score" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblLanguageWrittenScore" runat="server" Text='<%# Bind("EmployeeLanguageWrittenScore") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                               <%-- <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="false" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </fieldset>
        &nbsp;&nbsp;&nbsp;
        <br />
        <fieldset>
            <legend>Organization Activity</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvOrganization" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoOrganisation" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Organisation Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrganisationName" runat="server" Text='<%# Bind("EmployeeOrganisationName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Type" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrganisationType" runat="server" Text='<%# Bind("EmployeeOrganisationType") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrganisationPosition" runat="server" Text='<%# Bind("EmployeeOrganisationPosition") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Location" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrganisationLocation" runat="server" Text='<%# Bind("EmployeeOrganisationLocation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Period" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOrganisationPeriod" runat="server" Text='<%# Bind("EmployeeOrganisationPeriod") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:CommandField ControlStyle-Width="20px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                                    ShowDeleteButton="true">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="width: 18%">
                        &nbsp;
                    </td>
                </tr>
            </table>
        </fieldset>
        <br />
        <fieldset runat="server" id="fsSelfDesc" >
            <legend>Self Description</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="2" width="50%">
                        <asp:GridView ID="gvDescription" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoGoodDescription" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                  <asp:TemplateField HeaderText="Type" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeSelfDescType" runat="server" Text='<%# Bind("EmployeeSelfDescType") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeSelfDescDescription" runat="server" Text='<%# Bind("EmployeeSelfDescDescription") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td style="width: 19%">
                        &nbsp
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <asp:Panel ID="Panel2" runat="server" Visible="false">
        <br />
        <fieldset>
            <legend>Family Structure</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvFamily" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoFamily" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Relation" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyType" runat="server" Text='<%# Bind("EmployeeFamilyType") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyName" runat="server" Text='<%# Bind("EmployeeFamilyName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Phone No" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyPhone" runat="server" Text='<%# Bind("EmployeeFamilyPhone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Gender" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyGender" runat="server" Text='<%# Bind("EmployeeFamilyGender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Birth Place" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyBirthPlace" runat="server" Text='<%# Bind("EmployeeFamilyBirthPlace") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Birth Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyBirthDate" runat="server" Text='<%# Bind("EmployeeFamilyBirthDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Last Education" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyEducation" runat="server" Text='<%# Bind("EmployeeFamilyEducation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Occupation" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFamilyOccupation" runat="server" Text='<%# Bind("EmployeeFamilyOccupation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                               <%-- <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="10px">
                                    <ControlStyle Width="10px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>
            </table>
        </fieldset>
        <br />
        <fieldset>
            <legend>Emergency Contact</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvEmergency" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoOrganisation" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Relation" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmergencyRelation" runat="server" Text='<%# Bind("EmployeeEmergencyRelation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmergencyName" runat="server" Text='<%# Bind("EmployeeEmergencyName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Gender" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmergencyGender" runat="server" Text='<%# Bind("EmployeeEmergencyGender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Home Address" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmergencyHomeAddress" runat="server" Text='<%# Bind("EmployeeEmergencyHomeAddress") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Phone No" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmergencyPhone" runat="server" Text='<%# Bind("EmployeeEmergencyPhone") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Work Address" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmergencyWorkAddress" runat="server" Text='<%# Bind("EmployeeEmergencyWorkAddress") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                               <%-- <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="10px">
                                    <ControlStyle Width="10px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>
            </table>
        </fieldset>
        <br />
    </asp:Panel>
    <asp:Panel ID="Panel3" runat="server" Visible="false">
        <fieldset>
            <legend>Work Experience</legend>
            <br />
            <table width="100%">
                
                <tr style="height: 30px; vertical-align: middle;" id="Exp5" runat="server" visible= "false">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="2">
                        <asp:Button ID="btnAddExperience" runat="server" Text="Add Experience" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvExperience" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoExperience" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Company Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExperienceCompanyNm" runat="server" Text='<%# Bind("EmployeeExperienceCompanyNm") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblExperiencePosition" runat="server" Text='<%# Bind("EmployeeExperiencePosition") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Start Year" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStartYear" runat="server" Text='<%# Bind("EmployeeStartYear") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="End Year" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEndYear" runat="server" Text='<%# Bind("EmployeeEndYear") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Salary" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSalary" runat="server" Text='<%# Bind("EmployeeSalary") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Leaving Reason" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblReason" runat="server" Text='<%# Bind("EmployeeReason") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Work Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWorkDesc" runat="server" Text='<%# Bind("EmployeeWorkDesc") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Organization Structure" ItemStyle-CssClass="GvItem"
                                    ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="LnkDocument" Text='<%# Eval("ExperienceOrgStructureName") %>'
                                            OnClick="LnkDocument_Click" runat="server">LinkButton</asp:LinkButton>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="20%" Wrap="False" />
                                </asp:TemplateField>--%>
                               <%-- <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="10px">
                                    <ControlStyle Width="10px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>--%>
                            </Columns>
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <br />
    <asp:Panel ID="Panel4" runat="server" Visible="false">
        <fieldset>
            <legend>Recruitment Record</legend>
            <br />
            <table width="100%">
                
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:GridView ID="gvRecord" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                    <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoRecord" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                
                                <asp:TemplateField HeaderText="Relation" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeRecordName" runat="server" Text='<%# Bind("EmployeeRecordName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Start Year" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeStartYear" runat="server" Text='<%# Bind("EmployeeStartYear") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

           
                <asp:TemplateField HeaderText="End Year" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEmployeeEndYear" runat="server" Text='<%# Bind("EmployeeEndYear") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Evaluation Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEvaluationDate" runat="server" Text='<%# Bind("EmployeeEvaluationDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Evaluation Score" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEvaluationScore" runat="server" Text='<%# Bind("EmployeeEvaluationScore") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                   <%-- <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                        ControlStyle-Width="10px">
                                        <ControlStyle Width="10px" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:CommandField>--%>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <br />
    <asp:Panel ID="Panel5" runat="server" Visible="false">
        <fieldset>
            <legend>Employee Warning</legend>
            <br />
            <table width="100%">
                
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:GridView ID="gvWarningEmp" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected" DataKeyNames="Pk_MsEmployeeHistoryWarning"
           >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                    <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoWarning" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                

                                <asp:TemplateField HeaderText="Warning Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningCode" runat="server" Text='<%# Bind("EmployeeHWarningCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

              <asp:TemplateField HeaderText="Warning Type" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningType" runat="server" Text='<%# Bind("EmployeeHWarningType") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Warning Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningDate" runat="server" Text='<%# Bind("EmployeeHWarningDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Warning Fouls" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningFoul" runat="server" Text='<%# Bind("EmployeeHWarningFoul") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                
                <asp:TemplateField HeaderText="Warning Effect" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningEffect" runat="server" Text='<%# Bind("EmployeeHWarningEffect") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningDescription" runat="server" Text='<%# Bind("EmployeeHWarningDescription") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningPrice" runat="server" Text='<%# Bind("EmployeeHWarningPrice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningValue" runat="server" Text='<%# Bind("EmployeeHWarningValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Grand Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblHWarningGrandTotal" runat="server" Text='<%# Bind("EmployeeHWarningGrandTotal") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

               <%-- <asp:TemplateField>
                        <ItemTemplate>
                                <asp:Button ID="btnPrint" runat="server" Height="23px" Font-Size="Smaller" Width="85px" Text="Print" autopostback ="true"
                                 CommandArgument='<%# Eval("RegistrationNo") %>'
                                 ToolTip="Print" OnClick="btnPrint_Click"/>
                          </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="2%" Wrap="False" />
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="2%" Wrap="False" />
                         </asp:TemplateField>--%>

                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" 
                            SelectText="Print" ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>

                                   <%-- <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" 
                            SelectText="View" ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>--%>
                                   
                                    <%--<asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                        ControlStyle-Width="10px">
                                        <ControlStyle Width="10px" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:CommandField>--%>
                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <br />

     <asp:Panel ID="Panel6" runat="server" Visible="false">
        <fieldset>
            <legend>Mutation</legend>
            <br />
            <table width="100%">
               
                
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:GridView ID="gvMutation" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected" DataKeyNames="Pk_MsEmployeeMutation"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                    <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoMutation" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                                                
                                <asp:TemplateField HeaderText="Start Date Mutation" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblStartDateMutation" runat="server" Text='<%# Bind("EmployeeStartDateMutation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Position" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfposition" runat="server" Value='<%# Eval("Fk_MsPosition") %>'  />
                                        <asp:Label ID="lblposition" runat="server" Text='<%# Bind("PositionName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Position Mutation" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfpositionmutation" runat="server" Value='<%# Eval("PositionMutation") %>'  />
                                        <asp:Label ID="lblpositionmutation" runat="server" Text='<%# Bind("PositionMutationName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="350px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescriptionMutation" runat="server" Text='<%# Bind("DescriptionMutation") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="350px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true" 
                            SelectText="Print" ControlStyle-Width="20px" >
                        <ControlStyle Width="20px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>                  

                                </Columns>
                            </asp:GridView>
                        </td>
                    </tr>
            </table>
        </fieldset>
    </asp:Panel>
    
    <table width="100%">
        <tr>
            <td>
                <asp:Button ID="btnPanel1" runat="server" Text="Identity" CssClass="Btn" />
            </td>
            <td>
                <asp:Button ID="btnPanel2" runat="server" Text="Family" CssClass="Btn" />
            </td>
            <td>
                <asp:Button ID="btnPanel3" runat="server" Text="Work History" CssClass="Btn" />
            </td>
            <td>
                <asp:Button ID="btnPanel4" runat="server" Text="Recruitment Record" CssClass="Btn" />
            </td>
            <td>
                <asp:Button ID="btnPanel5" runat="server" Text="Warning Record" CssClass="Btn" />
            </td>
            <td>
                <asp:Button ID="btnPanel6" runat="server" Text="Position Mutation" CssClass="Btn" />
            </td>
        </tr>
    </table>
    <br />
    <br />
    <br />
    
   
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
