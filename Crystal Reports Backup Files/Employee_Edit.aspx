<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Employee_Edit.aspx.vb" Inherits="IBS.Employee_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


<script type="text/javascript">

    function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }


    function OpenPopupEmployeeManager(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopEmployeeManager.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeManagerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        __doPostBack(ctrl3, '');
    }

    function OpenPopupEmployeeSupervisor(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopEmployeeSupervisor.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeSupervisorValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        __doPostBack(ctrl3, '');
    }

    function OpenPopupBank(ctrl1, ctrl2) {
        window.open("PopUp/PopBank.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBankValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupCOA(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getCOAValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        __doPostBack(ctrl3, '');
    }

    </script>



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
                        <asp:TextBox ID="txtName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                
                   <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOA" runat="server" />
                            <asp:TextBox ID="txtCOA" Width="357px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCOA" runat="server" Text="..." CssClass="Btn" />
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
                        <asp:DropDownList ID="cmbPosition" runat="server" AutoPostBack="True">
                        </asp:DropDownList>
                        
                    </td>
                    
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Plant <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="ddlBranch" runat="server">
                        </asp:DropDownList>
                        
                    </td>
                    
                       <td colspan="2">
                        <b></b>
                        <asp:FileUpload ID="FUNewDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                        <asp:Button ID="btnUpload" runat="server" Text="Upload" />
                    </td>
                    
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Department <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="cmbDepartment" runat="server">
                        </asp:DropDownList>
                        
                    </td>
                    
                    
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Shift <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:DropDownList ID="ddlShift" runat="server">
                        </asp:DropDownList>
                        
                    </td>
                  
                </tr>
             <tr style="height: 30px; vertical-align: middle;">
                    
                    
               <td style="width: 150px">
                                <b>Batch</b>
                            </td>
                           <td colspan="1">
                        <asp:DropDownList ID="ddlBatch" runat="server" 
                                CssClass="comboBox" TabIndex="1" Width="150px" >
                                <asp:ListItem Value="1">1</asp:ListItem>
                                <asp:ListItem Value="2">2</asp:ListItem>
                                <asp:ListItem Value="3">3</asp:ListItem>
                                <asp:ListItem Value="4">4</asp:ListItem>
                            </asp:DropDownList>
                        </td>


                 
                    </tr>

                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Email <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 582px">
                        <asp:TextBox ID="txtEmail" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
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
                            <b>Supervisor Code</b>
                        </td>
                        <td style="width: 582px">
                            <asp:HiddenField ID="hfSupervisor" runat="server" />
                            <asp:TextBox ID="txtSupervisorCode" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <asp:Button ID="btnBrowseSupervisor" runat="server" CssClass="Btn" Text="..." />
                        </td>
                        <td style="width: 220px">
                            <b>Supervisor Name</b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtSupervisorName" runat="server" CssClass="Txt" enabled="False" Width="400px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Manager Code </b>
                        </td>
                        <td style="width: 582px">
                            <asp:HiddenField ID="HfManager" runat="server" />
                            <asp:TextBox ID="txtManagerCode" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <asp:Button ID="btnManager" runat="server" CssClass="Btn" Text="..." />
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
                            <b>Work Location</b>
                        </td>
                        <td style="width: 582px">
                         <asp:DropDownList ID="ddlLocation" runat="server" CssClass="comboBox"  
                                    Width="190px">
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
                            <asp:TextBox ID="txtStartDate" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                            <%--<input ID="btnWorkStart" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnWorkStart, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtStartDate" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Birth Place <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtBirthPlace" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                        </td>
                        <td style="width: 220px">
                            <b>Birth Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtBirthDate" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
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
                            <b>Tax Status</b>
                        </td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="rdbTaxStatus" runat="server" RepeatColumns="5" 
                                Width="252px">
                                <asp:ListItem Selected="True">TK</asp:ListItem>
                                <asp:ListItem>K0</asp:ListItem>
                                <asp:ListItem>K1</asp:ListItem>
                                <asp:ListItem>K2</asp:ListItem>
                                <asp:ListItem>K3</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Marital Status</b></td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="RdbMaritalStatusEmp" runat="server" RepeatColumns="3" 
                                Width="265px">
                                <asp:ListItem Value="1" Selected="True">Single</asp:ListItem>
                                <asp:ListItem Value="2">Married</asp:ListItem>
                                <asp:ListItem Value="3">Divorce</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                       <td>
                            <b> Status Resign</b></td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbEmpStatusResign" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem Selected="True">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Gender</b></td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbGender" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px">
                                <asp:ListItem Selected="True">Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <b>Max Cash Loan <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtCashLoan" runat="server" CssClass="Txt" Width="150px" AutoPostBack="true" MaxLength="15"></asp:TextBox>
                             <ajaxToolkit:FilteredTextBoxExtender ID="ftbCashLoan" runat="server" TargetControlID="txtCashLoan" 
                           FilterType="Custom, Numbers" ValidChars=",." /> 
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Employee Status</b></td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="rdbEmpStatus" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="162px">
                                <asp:ListItem Selected="True">Contract</asp:ListItem>
                                <asp:ListItem>Permanent</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                        <td>
                            <b> Union Labour</b></td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbEmpLabourUnion" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem Selected="True">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>House Status</b></td>
                        <td colspan="3">
                            <asp:RadioButtonList ID="RdbHouseStatus" runat="server" RepeatColumns="3" 
                                Width="205px">
                                <asp:ListItem Value="1" Selected="True">Owned</asp:ListItem>
                                <asp:ListItem Value="2">Rent</asp:ListItem>
                                <asp:ListItem Value="3">Family</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Religion</b></td>
                        <td style="width: 582px">
                            <asp:DropDownList ID="cmbReligion" runat="server" 
                                CssClass="comboBox" TabIndex="1" Width="150px">
                                <asp:ListItem Value="1">Moslem</asp:ListItem>
                                <asp:ListItem Value="2">Catholic</asp:ListItem>
                                <asp:ListItem Value="3">Christian</asp:ListItem>
                                <asp:ListItem Value="4">Buddha</asp:ListItem>
                                <asp:ListItem Value="5">Hindu</asp:ListItem>
                                <asp:ListItem Value="6">Khong Hu Chu</asp:ListItem>
                                <asp:ListItem Value="7">Other</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                        <td style="width: 220px">
                            <b>Nationality</b></td>
                        <td style="width: 402px">
                            <asp:RadioButtonList ID="rdbNationality" runat="server" Height="24px" 
                                RepeatDirection="Horizontal" Width="171px">
                                <asp:ListItem Selected="True">WNI</asp:ListItem>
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
                                MaxLength="200" Rows="5" TextMode="MultiLine" Width="400px"></asp:TextBox>
                        </td>
                        <td>
                            <b>Current Address <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td colspan="3">
                            <asp:TextBox ID="txtAddress" runat="server" Columns="100" CssClass="Txt" 
                                MaxLength="200" Rows="5" TextMode="MultiLine" Width="400px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>KTP No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtKTPNo" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" 
                                runat="server" FilterType="Numbers" TargetControlID="txtKTPNo" />
                        </td>
                        <td style="width: 100px">
                            <b>SIM No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtSIMNo" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" TargetControlID="txtSIMNo" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>BPJS No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtBPJSNo" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" 
                                runat="server" FilterType="Numbers" TargetControlID="txtBPJSNo" />
                        </td>
                        <td style="width: 100px">
                            <b>JHT No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtJamsostekNo" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" 
                                runat="server" FilterType="Numbers" TargetControlID="txtJamsostekNo" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>NPWP No</b>
                        </td>
                        <td style="width: 582px">
                             <asp:TextBox ID="txtNoNPWP" runat="server" CssClass="Txt" Width="25px" MaxLength="2"></asp:TextBox>

                            <asp:Label ID="lblNPWP" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP1" runat="server" CssClass="Txt" Width="33px" MaxLength="3"></asp:TextBox>

                            <asp:Label ID="lblNPWP1" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP2" runat="server" CssClass="Txt" Width="33px" MaxLength="3"></asp:TextBox>

                            <asp:Label ID="lblNPWP2" runat="server" Text="."></asp:Label>
                            
                            <asp:TextBox ID="txtNoNPWP3" runat="server" CssClass="Txt" Width="16px" MaxLength="1"></asp:TextBox>

                            <asp:Label ID="lblNPWP3" runat="server" Text="-"></asp:Label>

                            <asp:TextBox ID="txtNoNPWP4" runat="server" CssClass="Txt" Width="33px" MaxLength="3"></asp:TextBox>

                            <asp:Label ID="lblNPWP4" runat="server" Text="."></asp:Label>

                            <asp:TextBox ID="txtNoNPWP5" runat="server" CssClass="Txt" Width="33px" MaxLength="3"></asp:TextBox>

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
                            <b>Bank Name <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:HiddenField ID="hfBankEmp" runat="server" />
                            <asp:TextBox ID="txtBankNameEmp" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <asp:Button ID="btnBankEmp" runat="server" CssClass="Btn" Text="..." />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                       <td style="width: 100px">
                            <b>Bank Account No <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtBankAccountNoEmp" runat="server" CssClass="Txt" 
                                Width="400px"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender25" 
                                runat="server" FilterType="Numbers" TargetControlID="txtBankAccountNoEmp" />
                        </td>
                        <td style="width: 100px">
                            <b>Bank Account Name <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtBankAccountNameEmp" runat="server" CssClass="Txt" 
                                Width="400px"></asp:TextBox>
                        </td>
                        
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Mobile <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtMobilePhone" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                              <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" 
                                runat="server" FilterType="Custom, Numbers" ValidChars="+()" TargetControlID="txtMobilePhone" />
                        </td>
                        <td style="width: 100px">
                            <b>Phone No</b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" 
                                runat="server" FilterType="Custom, Numbers" ValidChars="+()" TargetControlID="txtPhone" />
                        </td>
                    </tr>
                    
                   <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b> Height <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtHeight" runat="server" CssClass="Txt" Width="75px" MaxLength="3"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                            FilterType="Numbers" TargetControlID="txtHeight" />
                            &nbsp;cm</td>
                        <td>
                            <b> Weight <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtWeight" runat="server" CssClass="Txt" Width="75px" MaxLength="3"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender22" runat="server"
                            FilterType="Numbers" TargetControlID="txtWeight" />
                            &nbsp;Kg</td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Hobby</b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtHobby" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                        </td>
                        <td>
                            <b>Description</b>
                        </td>
                        <td style="width: 582px">
                            <asp:TextBox ID="txtDescriptionEmp" runat="server" CssClass="Txt" Height="80px" 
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
                    <td width="225px">
                        <b>Level <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                        <asp:DropDownList ID="cmbEducationLevel" runat="server" CssClass="comboBox" TabIndex="1" >
                            <asp:ListItem>Primary School</asp:ListItem>
                            <asp:ListItem>Junior School</asp:ListItem>
                            <asp:ListItem>High School</asp:ListItem>
                            <asp:ListItem>Associate Degree</asp:ListItem>
                            <asp:ListItem>Bachelor Degree</asp:ListItem>
                            <asp:ListItem>Master Degree</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td style="width: 231px">
                        <b>Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEducationName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td id = "Faculty" runat = "server">
                        <b>Faculty <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px" id = "FacultyTextBox" runat = "server">
                        <asp:TextBox ID="txtEducationFaculty" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td style="width: 231px">
                        <b>Major <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEducationMajor" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Location <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                        <asp:TextBox ID="txtEducationLocation" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Year Graduate <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                        <asp:TextBox ID="txtEducationGraduate" MaxLength="4" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server"
                            TargetControlID="txtEducationGraduate" FilterType="Numbers" />
                    </td>
                    <td style="width: 231px">
                        <b>Score <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEducationScore" MaxLength="3" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server"
                            TargetControlID="txtEducationScore" FilterType="Numbers" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddEducation" runat="server" Text="Add Education" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvEducation" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvEducation_RowEditing" OnRowDeleting="gvEducation_RowDeleting" 
            OnRowDataBound="gvEducation_RowDataBound" >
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
                                    <ItemStyle HorizontalAlign="Right" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Course Name  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                        <asp:TextBox ID="txtCourseField" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                    <td style="width: 231px">
                        <b>Organizer  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtCourseOrganizer" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Course Year  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                        <asp:TextBox ID="txtCourseYear" Width="400px" runat="server" CssClass="Txt" MaxLength="4"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server"
                            TargetControlID="txtCourseYear" FilterType="Numbers" />
                    </td>
                    <td style="width: 231px">
                        <b>Course Location  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtCourseLocation" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Certificate</b>
                    </td>
                    <td style="width: 790px">
                        <asp:RadioButtonList ID="RdbCourseCertificate" runat="server" RepeatDirection="Horizontal">
                            <asp:ListItem>Yes</asp:ListItem>
                            <asp:ListItem Selected="True">No</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddCourse" runat="server" Text="Add Course" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvCourse" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvCourse_RowEditing" OnRowDeleting="gvCourse_RowDeleting" 
            OnRowDataBound="gvCourse_RowDataBound" >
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


                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                    </td>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Language Name  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                        <asp:TextBox ID="txtLanguageName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Spoken <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 790px">
                    <asp:TextBox ID="txtSpoken" Width="400px" runat="server" CssClass="Txt" MaxLength="3"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server"
                            TargetControlID="txtSpoken" FilterType="Numbers" />
                        <%--<asp:DropDownList ID="cmbLanguageOral" runat="server">
                            <asp:ListItem Value="Excellent">Excellent</asp:ListItem>
                            <asp:ListItem Value="Good">Good</asp:ListItem>
                            <asp:ListItem Value="Poor">Poor</asp:ListItem>
                        </asp:DropDownList>--%>
                    </td>
                    <td style="width: 231px">
                        <b>Written <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                    <asp:TextBox ID="txtWritten" Width="400px" runat="server" CssClass="Txt" MaxLength="3"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender16" runat="server"
                            TargetControlID="txtWritten" FilterType="Numbers" />
                        <%--<asp:DropDownList ID="cmbLanguageWritten" runat="server">
                            <asp:ListItem Value="Excellent">Excellent</asp:ListItem>
                            <asp:ListItem Value="Good">Good</asp:ListItem>
                            <asp:ListItem Value="Poor">Poor</asp:ListItem>
                        </asp:DropDownList>--%>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddLanguage" runat="server" Text="Add Language" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvLanguage" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvLanguage_RowEditing" OnRowDeleting="gvLanguage_RowDeleting" 
            OnRowDataBound="gvLanguage_RowDataBound" >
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

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                    <td style="width: 18%">
                        <b>Organization Name  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 471px">
                        <asp:TextBox ID="txtOrganizationName" runat="server" CssClass="Txt" MaxLength="50"
                            Width="400px"></asp:TextBox>
                    </td>
                    <td style="width: 82px">
                        <b>Type  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtOrganizationType" runat="server" CssClass="Txt" MaxLength="100"
                            Width="400px"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 18%">
                        <b>Position  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 471px">
                        <asp:TextBox ID="txtOrganizationPosition" runat="server" CssClass="Txt" MaxLength="100"
                            Width="400px"></asp:TextBox>
                    </td>
                    <td style="width: 82px">
                        <b>Location  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtOrganizationLocation" runat="server" CssClass="Txt" MaxLength="100"
                            Width="400px"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 18%">
                        <b>Period  <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 471px">
                        <asp:TextBox ID="txtOrganizationPeriode" runat="server" CssClass="Txt" MaxLength="100"
                            Width="400px"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender23" 
                                runat="server" FilterType="Custom, Numbers" ValidChars="-" TargetControlID="txtOrganizationPeriode" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 18%">
                    </td>
                    <td colspan="3" width="75%">
                        <asp:Button ID="btnAddOrganization" runat="server" CssClass="Btn" Text="Add Organization" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvOrganization" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvOrganization_RowEditing" OnRowDeleting="gvOrganization_RowDeleting" 
            OnRowDataBound="gvOrganization_RowDataBound" >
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


                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                            <td style="width: 150px">
                                <b>Type</b>
                            </td>
                           <td colspan="1">
                            <asp:RadioButtonList ID="rdbType" runat="server" RepeatColumns="3" 
                                Width="265px">
                                <asp:ListItem Value="Good" Selected="True">Good</asp:ListItem>
                                <asp:ListItem Value="Bad">Bad</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>
                
                 <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 19%">
                        <b>Description <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td width="75%" colspan="2">
                        <asp:TextBox ID="txtDescriptionName" MaxLength="100" Width="300px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 19%">
                    </td>
                    <td width="75%" colspan="2">
                        <asp:Button ID="btnAddDescription" runat="server" Text="Add Description" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="2" width="50%">
                          <asp:GridView ID="gvDescription" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvDescription_RowEditing" OnRowDeleting="gvDescription_RowDeleting" 
            OnRowDataBound="gvDescription_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoDescription" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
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

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                    <td>
                        <b>Relation</b></td>
                    <td>
                        <asp:DropDownList ID="cmbFamilyRelation" runat="server">
                            <asp:ListItem>Husband/Wife</asp:ListItem>
                            <asp:ListItem>Child</asp:ListItem>
                            <asp:ListItem>Parent</asp:ListItem>
                            <asp:ListItem>Siblings</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <b>Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFamilyName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                    <td>
                        <b>Gender</b>
                    </td>
                    <td>
                        <asp:RadioButtonList ID="RdbFamilyGender" runat="server" Width="150px" RepeatDirection="Horizontal">
                            <asp:ListItem Selected="True">Male</asp:ListItem>
                            <asp:ListItem>Female</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td>
                        <b>Phone No <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFamilyPhone" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender24" 
                                runat="server" FilterType="Custom, Numbers" ValidChars="+()" TargetControlID="txtFamilyPhone" />
                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                    <td>
                        <b>Birth Place <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFamilyBirthPlace" MaxLength="50" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td>
                        <b>Birth Date <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFamilyBirthDate" MaxLength="100" Width="100px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                            <%--<input ID="btnFamilyBirthdate" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnFamilyBirthdate, 'dd-mmm-yyyy')" runat="server" />--%>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtFamilyBirthDate" />
                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                    <td>
                        <b>Last Education</b>
                    </td>
                    <td>
                        <asp:DropDownList ID="cmbFamilyEducation" runat="server" CssClass="comboBox" TabIndex="1">
                            <asp:ListItem>Primary School</asp:ListItem>
                            <asp:ListItem>Junior School</asp:ListItem>
                            <asp:ListItem>High School</asp:ListItem>
                            <asp:ListItem>Associate Degree</asp:ListItem>
                            <asp:ListItem>Bachelor Degree</asp:ListItem>
                            <asp:ListItem>Master Degree</asp:ListItem>
                            
                        </asp:DropDownList>
                    </td>
                    <td>
                        <b>Occupation <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtFamilyJob" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="2">
                        <asp:Button ID="btnAddFamily" runat="server" Text="Add Family" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvFamily" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvFamily_RowEditing" OnRowDeleting="gvFamily_RowDeleting" 
            OnRowDataBound="gvFamily_RowDataBound" >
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

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                    <td>
                        <b>Relation <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmergencyRelation" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td>
                        <b>Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmergencyName" MaxLength="100" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                     <td>
                        <b>Gender</b>
                    </td>
                    <td>
                        <asp:RadioButtonList ID="RdbEmergencyGender" runat="server" Width="150px" RepeatDirection="Horizontal">
                            <asp:ListItem Selected="True">Male</asp:ListItem>
                            <asp:ListItem>Female</asp:ListItem>
                        </asp:RadioButtonList>
                    </td>
                    <td>
                        <b>Home Address <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmergencyHomeAddress" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                    <td>
                        <b>Phone No<font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmergencyPhone" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender26" 
                                runat="server" FilterType="Custom, Numbers" ValidChars="+()" TargetControlID="txtEmergencyPhone" />
                    </td>
                    <td>
                        <b>Work Address <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmergencyWorkAddress" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                        <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server"
                            TargetControlID="txtEmergencyPhone" FilterType="Numbers" />
                    </td>
                    <td width="75%" colspan="2">
                        <asp:Button ID="btnAddEmergency" runat="server" Text="Add Emergency" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvEmergency" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvEmergency_RowEditing" OnRowDeleting="gvEmergency_RowDeleting" 
            OnRowDataBound="gvEmergency_RowDataBound" >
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
                                                                
                
                                <asp:TemplateField HeaderText="Relationship" ItemStyle-CssClass="gvItem" 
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

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Company Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtExperienceName" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                    <td>
                        <b>Position <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtExperiencePosition" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                    <td>
                        <b>Start Year <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtExperienceStartYear" MaxLength="4" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                            TargetControlID="txtExperienceStartYear" FilterType="Numbers" />
                    </td>
                    <td>
                        <b>End Year <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtExperienceEndYear" MaxLength="4" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server"
                            TargetControlID="txtExperienceEndYear" FilterType="Numbers" />

                    </td>
                </tr>
                <tr style="vertical-align: middle;">
                    <td>
                        <b>Salary <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtExperienceSalary" MaxLength="50" Width="400px" runat="server" AutoPostBack="true"
                            CssClass="Txt"></asp:TextBox>
                         <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" TargetControlID="txtExperienceSalary" 
                           FilterType="Custom, Numbers" ValidChars=",." /> 
                    </td>
                    <td>
                        <b>Leaving Reason <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtExperienceReason" MaxLength="100" Width="400px" runat="server"
                            CssClass="Txt"></asp:TextBox>
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Work Description <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                        <asp:TextBox ID="txtWorkDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                            MaxLength="200" CssClass="Txt" Width="400px">
                        </asp:TextBox>
                    </td>
                    <%--<td>
                        <b>Organization Structure</b>
                    </td>
                    <td>
                        <asp:FileUpload ID="FuOrgStructure" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                    </td>--%>
                </tr>
                <tr>
                    <td>
                        &nbsp
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="2">
                        <asp:Button ID="btnAddExperience" runat="server" Text="Add History" CssClass="Btn" />
                    </td>
                </tr>
                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="4">
                        <asp:GridView ID="gvExperience" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvExperience_RowEditing" OnRowDeleting="gvExperience_RowDeleting" 
            OnRowDataBound="gvExperience_RowDataBound" >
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
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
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

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                    <td>
                        <b>Record Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                    <asp:TextBox ID="txtRecordName" MaxLength="50" Width="400px" runat="server"
                                CssClass="Txt"></asp:TextBox>
                        <%--<asp:DropDownList ID="cmbRecordName" runat="server">
                            <asp:ListItem Value="...">...</asp:ListItem>
                            <asp:ListItem Value="Part Time">Part Time</asp:ListItem>
                            <asp:ListItem Value="Contract">Contract</asp:ListItem>
                            <asp:ListItem   Value="Permanent">Permanent</asp:ListItem>
                        </asp:DropDownList>--%>
                    </td></tr>
                    <tr style="vertical-align: middle;">
                        <td>
                            <b>Start Year <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRecordStartDate" MaxLength="50" Width="400px" runat="server"
                                CssClass="Txt"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender17" 
                                runat="server" FilterType="Numbers" TargetControlID="txtRecordStartDate" />
                            <%--<ajaxToolkit:CalendarExtender ID="CalendarExtender5" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtRecordStartDate" />--%>
                        </td>
                        <td>
                            <b>End Year <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRecordEndDate" MaxLength="100" Width="380px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender18" 
                                runat="server" FilterType="Numbers" TargetControlID="txtRecordEndDate" />
                            <%--<ajaxToolkit:CalendarExtender ID="CalendarExtender6" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtRecordEndDate" />--%>
                        </td>
                    </tr>
                    <tr style="vertical-align: middle;">
                        <td>
                            <b>Evaluation Date <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRecordEvaluationDate" MaxLength="50" Width="400px" runat="server"
                                CssClass="Txt"></asp:TextBox>
                                <%--<input ID="btnEvaluationDate" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnEvaluationDate, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender7" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtRecordEvaluationDate" />
                        </td>
                        <td>
                            <b>Evaluation Score <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtRecordPresentationScore" MaxLength="100" Width="100px" runat="server"
                                CssClass="Txt">0</asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender19" 
                                runat="server" FilterType="Numbers" TargetControlID="txtRecordPresentationScore" />

                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="25%">
                        </td>
                        <td width="75%" colspan="2">
                            <asp:Button ID="btnAddRecord" runat="server" Text="Add Recruitment Record" CssClass="Btn" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:GridView ID="gvRecord" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvRecord_RowEditing" OnRowDeleting="gvRecord_RowDeleting" 
            OnRowDataBound="gvRecord_RowDataBound" >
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
                                                                
                
                                <asp:TemplateField HeaderText="Record Name" ItemStyle-CssClass="gvItem" 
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


                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Warning Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:Label ID="lblWarningCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
             
                <tr style="height: 30px; vertical-align: middle;">
                    <td>
                        <b>Warning Type <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td>
                    <%--<asp:TextBox ID="TextBox1" MaxLength="50" Width="400px" runat="server"
                                CssClass="Txt"></asp:TextBox>--%>
                        <asp:DropDownList ID="cmbWarningType" runat="server">
                            
                           
                            <asp:ListItem>First Letter</asp:ListItem>
                            <asp:ListItem>Second Letter</asp:ListItem>
                            <asp:ListItem>Third Letter</asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    
                        </tr>
                        <tr style="vertical-align: middle;">
                        <td>
                            <b>Warning Date <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtWarningDate" Width="150px" runat="server"
                                CssClass="Txt"></asp:TextBox>
                                <%--<ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" 
                                runat="server" FilterType="Numbers" TargetControlID="txtWarningDate" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender5" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtWarningDate" />
                        </td>
                        </tr>
                 <tr style="vertical-align: middle;">
                        
                        <td style="height: 33px">
                            <b>Warning Fouls<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="height: 33px">
                            <asp:TextBox ID="TxtWarningFoul" MaxLength="255" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                        </td>
                    </tr> 
                
                <tr style="vertical-align: middle;">
                        
                        <td style="height: 33px">
                            <b>Warning Effect<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="height: 33px">
                            <asp:TextBox ID="TxtWarningEffect" MaxLength="255" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                        </td>
                    </tr> 
                    <tr style="vertical-align: middle;">
                        
                        <td>
                            <b>Description</b></td>
                        <td>
                            <asp:TextBox ID="txtDescriptionWarning" MaxLength="255" Width="400px" runat="server" CssClass="Txt" TextMode="MultiLine" Height="100px"></asp:TextBox>
                            
                        </td>
                    </tr>
                <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Warning Price</b></td>
                        <td>                          
                            <asp:TextBox ID="txtWarningPrice" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="ftbWarningPrice" runat="server" TargetControlID="txtWarningPrice" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            
                        </td>
                    </tr>

                <tr runat="server" style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Warning Value</b></td>
                        <td>                          
                            <asp:TextBox ID="txtWarningValue" Width="150px" runat="server" CssClass="Txt" AutoPostBack = "true" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FtbWarningValue" runat="server" TargetControlID="txtWarningValue" 
                           FilterType="Custom, Numbers"/>
                            
                        </td>
                    </tr>

                <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Grand Total</b>
                        </td>
                        <td>
                            <asp:Label ID="lblTotal" runat="server" CssClass="LblNoWidth"> </asp:Label>
                        </td>
                    </tr>    
                    
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="25%">
                        </td>
                        <td width="75%" colspan="2">
                            <asp:Button ID="btnAddWarning" runat="server" Text="Add Warning Record" CssClass="Btn" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td colspan="4">
                            <asp:GridView ID="gvWarningEmp" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvWarningEmp_RowEditing" OnRowDeleting="gvWarningEmp_RowDeleting" 
            OnRowDataBound="gvWarningEmp_RowDataBound" >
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


                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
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
                        </td>
                    </tr>
            </table>
        </fieldset>
    </asp:Panel>
    <br />
    
    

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
            

        </tr>
    </table>
    <br />
    <br />
    <br />
    
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    <%--<asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" Visible="false" />--%>
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
