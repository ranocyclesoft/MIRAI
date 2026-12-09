<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ProductionActual_Add.aspx.vb" Inherits="IBS.ProductionActual_Add" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">


    function OpenPopupMaterialPPIC(ctrl1, ctrl2, ctrl3, ctrl4) {
        window.open("PopUp/PopMaterialPPIC.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getMaterialPPICValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        __doPostBack(ctrl4, '');
    }
          
    //function OpenPopupToolingMale(ctrl1, ctrl2) {
    //    window.open("PopUp/PopToolingMale.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getToolingMaleValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}

    //function OpenPopupToolingFemale(ctrl1, ctrl2) {
    //    window.open("PopUp/PopToolingFemale.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getToolingFemaleValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}

    //function OpenPopupChamber(ctrl1, ctrl2) {
    //    window.open("PopUp/PopChamber.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getChamberValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}

    //function OpenPopupMachine(ctrl1, ctrl2) {
    //    window.open("PopUp/PopMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getMachineValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}

    function OpenPopupWorkOrderProduction(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13) {
        window.open("PopUp/PopWorkOrderProduction.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8 + "&ctrl9=" + ctrl9 + "&ctrl10=" + ctrl10 + "&ctrl11=" + ctrl11 + "&ctrl12=" + ctrl12 + "&ctrl13=" + ctrl13, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

    function getWorkOrderProductionValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
            document.getElementById(ctrl6).value = val6;
            document.getElementById(ctrl7).value = val7;
            document.getElementById(ctrl8).value = val8;
            document.getElementById(ctrl9).value = val9;
            document.getElementById(ctrl10).value = val10;
            document.getElementById(ctrl11).value = val11;
            document.getElementById(ctrl12).value = val12;
            document.getElementById(ctrl13).value = val13;
            __doPostBack(ctrl13, '');
    }

    function OpenPopupWorkOrderEPSBlock(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, ctrl15, ctrl16) {
        window.open("PopUp/PopWorkOrderEPSBlock.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8 + "&ctrl9=" + ctrl9 + "&ctrl10=" + ctrl10 + "&ctrl11=" + ctrl11 + "&ctrl12=" + ctrl12 + "&ctrl13=" + ctrl13 + "&ctrl14=" + ctrl14 + "&ctrl15=" + ctrl15 + "&ctrl16=" + ctrl16, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getWorkOrderEPSBlockValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, ctrl15, ctrl16, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13, val14, val15, val16) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        document.getElementById(ctrl5).value = val5;
        document.getElementById(ctrl6).value = val6;
        document.getElementById(ctrl7).value = val7;
        document.getElementById(ctrl8).value = val8;
        document.getElementById(ctrl9).value = val9;
        document.getElementById(ctrl10).value = val10;
        document.getElementById(ctrl11).value = val11;
        document.getElementById(ctrl12).value = val12;
        document.getElementById(ctrl13).value = val13;
        document.getElementById(ctrl14).value = val14;
        document.getElementById(ctrl15).value = val15;
        document.getElementById(ctrl16).value = val16;
        __doPostBack(ctrl16, '');
    }

    function OpenPopupWorkOrderActual(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14) {
        window.open("PopUp/PopWorkOrderActual.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8 + "&ctrl9=" + ctrl9 + "&ctrl10=" + ctrl10 + "&ctrl11=" + ctrl11 + "&ctrl12=" + ctrl12 + "&ctrl13=" + ctrl13 + "&ctrl14=" + ctrl14, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getWorkOrderActualValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13, val14) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        document.getElementById(ctrl5).value = val5;
        document.getElementById(ctrl6).value = val6;
        document.getElementById(ctrl7).value = val7;
        document.getElementById(ctrl8).value = val8;
        document.getElementById(ctrl9).value = val9;
        document.getElementById(ctrl10).value = val10;
        document.getElementById(ctrl11).value = val11;
        document.getElementById(ctrl12).value = val12;
        document.getElementById(ctrl13).value = val13;
        document.getElementById(ctrl14).value = val14;
        __doPostBack(ctrl14, '');
    }
        </script>

    <h2>PPIC - Production Actual - New</h2>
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
       <table width="100%">
            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 155px"><b>Production Actual Code</b></td>
                <td>
                            <asp:Label ID="lblProductionActualCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            
              <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 250px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Plant</b></td>
             <td style="height: 30px"><asp:HiddenField ID="hfPlantName" runat="server" /><asp:Label ID="txtPlantName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td> 
            </tr>

                          <tr>
                            <td style="width: 250px; height: 32px;">
                                <b>Production Actual Type</b>
                            </td>
                            <td style="height: 32px">
                                <asp:DropDownList ID="ddlProductionActualType" runat="server" CssClass="comboBox" 
                                    Width="190px" AutoPostBack="true">
                                    <asp:ListItem Value="EPS Shape Moulding">EPS Shape Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPP Shape Moulding">EPP Shape Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPS Block Moulding">EPS Block Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPS Craft">EPS Craft</asp:ListItem>
                                    <asp:ListItem Value="EPP Craft">EPP Craft</asp:ListItem>
                                </asp:DropDownList>               
                            </td>
                        </tr>   


                          <tr>
                            <td style="width: 250px; height: 32px;">
                                <b>Production Process </b>
                            </td>
                            <td style="height: 32px; width: 79%;">
                                <asp:DropDownList ID="ddlProductionActualProcess" runat="server" CssClass="comboBox" 
                                    Width="190px" AutoPostBack="true">
                                    <asp:ListItem Value="P1">P1</asp:ListItem>
                                    <asp:ListItem Value="P2">P2</asp:ListItem>
                                    <asp:ListItem Value="P3">P3</asp:ListItem>
                                    <asp:ListItem Value="P4">P4</asp:ListItem>
                                    <asp:ListItem Value="P5">P5</asp:ListItem>
                                </asp:DropDownList>               
                            </td>
                        </tr> 

                        <tr style="height:30px;vertical-align:middle;" id="WOCodeP1" runat="server">
                            <td style="width: 250px"><b>WO Code<font color="#FF0000" size="2"> *</font></b></td>
                            <td style="width: 79%"> 
                                <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                    <ContentTemplate>
                                        <asp:HiddenField ID="hfWOCodeP1" runat="server" />
                                        <asp:TextBox ID="txtWOCodeP1" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                                        <asp:Button ID="btnBrowseWOCodeP1" runat="server" Text="..." CssClass="Btn"  />
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td> 
                        </tr>

               <tr style="height:30px;vertical-align:middle;" id="WOCodeP2toP5" runat="server" visible="false">
                <td style="width: 250px"><b>WO Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtWOCodeP2toP5" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnBrowseWOCodeP2toP5" runat="server" Text="..." CssClass="Btn"/>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;" id="WOCodeEPSBlock" runat="server" visible="false">
                <td style="width: 250px"><b>WO Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                             <asp:HiddenField ID="hfWOCodeEPSBlock" runat="server" />
                            <asp:TextBox ID="txtWOCodeEPSBlock" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnBrowseWOCodeEPSBlock" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>FG Code <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfItemCode" runat="server" />
                            <asp:Label ID="lblItemCode" CssClass="LblNoWidth" runat="server" Width="180px">[FG Code]</asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px" class="style1"><b>FG Name</b></td>
                    <td style="width: 79%"><asp:Label ID="lblItemName" CssClass="LblNoWidth" runat="server" Width="400px">[FG Name]</asp:Label>
                    </td>
            </tr>    

                    <tr style="height:30px;vertical-align:middle;" id="Condition" runat ="server" Visible="false">
                <td style="width: 250px" class="style1"><b>Condition</b></td>
                    <td style="width: 79%">  
                        <asp:Label ID="lblCondition" CssClass="LblNoWidth" runat="server" Width="180px" >[Condition]</asp:Label>
                    </td>
            </tr>    
                     
            <tr style="height:30px;vertical-align:middle;" id="MaterialCode" runat="server" visible="false">
                <td style="width: 250px"><b>Material Code <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMaterialCode" runat="server" />
                            <asp:TextBox ID="txtMaterialCode" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseMaterialCode" runat="server" Text="..." CssClass="Btn" visible="false"/>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

        <tr style="height:30px;vertical-align:middle;" id="MaterialName" runat="server" visible="false">
                <td style="width: 250px"><b>Material Name</b></td>
                <td style="width: 79%"><asp:Label ID="lblMaterialName" CssClass="LblNoWidth" runat="server" Width="180px">[Material Name]</asp:Label>
                </td>
            </tr>
              
               <tr style="height:30px;vertical-align:middle;" id="MaterialGrade" runat="server" visible="false"  >
                <td style="width: 250px; height: 32px;"><b>Grade</b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblGrade" CssClass="LblNoWidth" runat="server" Width="180px">[Grade]</asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfTooling" runat="server" />
                            <asp:TextBox ID="txtTooling" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseTooling" runat="server" Text="..." CssClass="Btn" Visible="false"/>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
               
            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tooling Gender</b>&nbsp;
                            </td>
                 <td style="width: 920px">
                            <asp:TextBox ID="txtToolingGender" Width="117px" runat="server" CssClass="Txt"></asp:TextBox>
                            </td>
                            </tr>
          <%-- <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling Male <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingMale" runat="server" />
                            <asp:TextBox ID="txtToolingMale" Width="400px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseToolingMale" runat="server" Text="..." CssClass="Btn"  Visible="false"/>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling Female <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingFemale" runat="server" />
                            <asp:TextBox ID="txtToolingFemale" Width="400px" runat="server" CssClass="Txt"  ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseToolingFemale" runat="server" Text="..." CssClass="Btn" Visible="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Chamber Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfChamber" runat="server" />
                            <asp:TextBox ID="txtChamber" Width="400px" runat="server" CssClass="Txt"  ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseChamber" runat="server" Text="..." CssClass="Btn" Visible="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Machine Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" />
                            <asp:TextBox ID="txtMachine" Width="400px" runat="server" CssClass="Txt"  ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseMachine" runat="server" Text="..." CssClass="Btn" Visible="false" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Cavity</b></td>
                <td style="width: 79%">
              <asp:TextBox ID="txtCavity" Width="75px"  runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" TargetControlID="txtCavity"/>
                &nbsp;Cavity
                </td>

            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Cycle Time</b></td>
                <td style="height: 34px; width: 79%;">  
                    <asp:TextBox ID="txtCycleTime" Width="75px"  runat="server" CssClass="Txt"  ReadOnly="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" 
                                runat="server" FilterType="Numbers" TargetControlID="txtCycleTime"/>
                &nbsp;Second</td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Duration Start Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><asp:TextBox ID="txtDurationStartDate" Width="150px"  runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDurationStartDate" />
                </td>
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Duration Start Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><cc1:TimeSelector ID="tsDurationStartTime" runat="server" ReadOnly="true"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" AllowSecondEditing="true" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                </td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Duration End Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><asp:TextBox ID="txtDurationEndDate" Width="150px"  runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                     <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDurationEndDate" />
                </td>
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Duration End Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><cc1:TimeSelector ID="tsDurationEndTime" runat="server" ReadOnly="true"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" AllowSecondEditing="true" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                </td>
            </tr>

              <tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnGetTotalTime" runat="server" Text="Get Total Time" CssClass="Btn" Visible="false" />
                         <asp:Button ID="btnReset" runat="server" Text="Reset" CssClass="Btn"/>
                 &nbsp;<asp:Label style="color : red" ID="lblNotif" runat="server" Text="Must Click Get Total Time to Save" Visible="false"></asp:Label>            
                    </td>
                </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Total Time</b></td>
                <td style="width: 79%"><asp:Label ID="lblTotalTime" CssClass="LblNoWidth" runat="server" Width="70px">[Total Time]</asp:Label>
                &nbsp;Hour</td>
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result Counter Start<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="txtProdResultCounterStart" Width="80px"  runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtProdResultCounterStart" />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result Counter Finish<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="txtProdResultCounterFinish" Width="80px"  runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" 
                                runat="server" FilterType="Numbers" TargetControlID="txtProdResultCounterFinish" />
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>Quantity from Production Plan </b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblQuantityPlan" CssClass="LblNoWidth" runat="server" Width="180px">[Quantity]</asp:Label>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result FG<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="txtProdResultFG" Width="80px"  runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" 
                                runat="server" FilterType="Numbers" TargetControlID="txtProdResultFG" />
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result NG<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="txtProdResultNG" Width="80px"  runat="server" CssClass="Txt"  ReadOnly="true"></asp:TextBox>
                          <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" 
                                runat="server" FilterType="Numbers" TargetControlID="txtProdResultNG" />
                </td>
            </tr>

         
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Remarks </b></td>
                <td style="width: 79%"><asp:TextBox ID="txtRemarks" MaxLength="100" Width="600px" runat="server" 
                        CssClass="TxtRemarks" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

                        </table>
    </fieldset>
           
    <br />


    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
