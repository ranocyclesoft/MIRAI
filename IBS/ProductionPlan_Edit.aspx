<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionPlan_Edit.aspx.vb" Inherits="IBS.ProductionPlan_Edit" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupSalesOrderPPIC(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, ctrl15) {
        window.open("PopUp/PopSalesOrderPPIC.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7 + "&ctrl8=" + ctrl8 + "&ctrl9=" + ctrl9 + "&ctrl10=" + ctrl10 + "&ctrl11=" + ctrl11 + "&ctrl12=" + ctrl12 + "&ctrl13=" + ctrl13 + "&ctrl14=" + ctrl14 + "&ctrl15=" + ctrl15, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getSalesOrderPPICValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, ctrl8, ctrl9, ctrl10, ctrl11, ctrl12, ctrl13, ctrl14, ctrl15, val1, val2, val3, val4, val5, val6, val7, val8, val9, val10, val11, val12, val13, val14, val15) {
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
        __doPostBack(ctrl15, '');
    }

    function OpenPopupBOMMaterialPPIC(ctrl1, ctrl2, ctrl3, ctrl4) {
        window.open("PopUp/PopMaterialPPIC.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getBOMMaterialPPICValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
    }

    function OpenPopupUOM(ctrl1, ctrl2) {
        window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getUOMValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupToolingMale(ctrl1, ctrl2) {
        window.open("PopUp/PopToolingMale.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getToolingMaleValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupToolingFemale(ctrl1, ctrl2) {
        window.open("PopUp/PopToolingFemale.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getToolingFemaleValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupChamber(ctrl1, ctrl2) {
        window.open("PopUp/PopChamber.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getChamberValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function OpenPopupMachine(ctrl1, ctrl2) {
        window.open("PopUp/PopMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getMachineValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
        </script>


    <h2>PPIC - Production Plan - Edit</h2>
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

                <td style="width: 155px"><b>Production Plan Code</b></td>
                <td>
                            <asp:Label ID="lblProductionPlanCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            
                <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Plant </b></td>
             <td style="height: 30px"><asp:HiddenField ID="hfPlantName" runat="server" /><asp:Label ID="txtPlantName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td> 
            </tr>

                           <tr>
                            <td style="width: 250px; height: 32px;">
                                <b>Production Plan Type</b>
                            </td>
                            <td style="height: 32px">
                                <asp:DropDownList ID="ddlProductionPlanType" runat="server" CssClass="comboBox" 
                                    Width="190px" AutoPostBack="true">
                                    <asp:ListItem Value="EPS Shape Moulding">EPS Shape Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPP Shape Moulding">EPP Shape Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPS Block Moulding">EPS Block Moulding</asp:ListItem>
                                    <asp:ListItem Value="EPS Craft">EPS Craft</asp:ListItem>
                                    <asp:ListItem Value="EPP Craft">EPP Craft</asp:ListItem>
                                </asp:DropDownList>               
                            </td>
                        </tr>    

                        <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Production Plan Process</b></td>
                <td style="height: 30px"><asp:Label ID="lblProductionPlanProcess" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

                  <tr style="height:30px;vertical-align:middle;" id="WOCodeP1" runat="server">
                <td style="width: 250px"><b>WO Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%">
                           <asp:Label ID="lblWOCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

                  <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>SO Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfSalesOrder" runat="server" />
                            <asp:TextBox ID="txtSalesOrder" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseSalesOrder" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Customer</b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCustomer" runat="server" />
                          <asp:Label ID="lblCustomer" CssClass="LblNoWidth" runat="server" Width="180px">[Customer Name]</asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>FG Code</b></td>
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
                            <asp:TextBox ID="txtMaterialCode" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnBrowseMaterialCode" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

        <tr style="height:30px;vertical-align:middle;" id="MaterialName" runat="server" visible="false">
                <td style="width: 250px"><b>Material Name</b></td>
                <td style="width: 79%"><asp:Label ID="lblMaterialName" CssClass="LblNoWidth" runat="server" Width="180px">[Material Name]</asp:Label>
                </td>
            </tr>
              
               <tr style="height:30px;vertical-align:middle;" id="MaterialGrade" runat="server" visible="false">
                <td style="width: 250px; height: 32px;"><b>Grade</b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblGrade" CssClass="LblNoWidth" runat="server" Width="180px">[Grade]</asp:Label>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Stock</b></td>
                <td style="width: 79%"><asp:Label ID="lblStock" CssClass="LblNoWidth" runat="server" Width="180px">[Stock]</asp:Label>
                </td>
            </tr>
            
                  <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 34px;"><b>Quantity<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%; height: 34px;">               
                    <asp:TextBox ID="txtQuantity" Width="150px"  runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>               
                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtQuantity" 
                           FilterType="Custom, Numbers" />
                    </td>      
                     
            </tr>
                                                 
           <tr style="height:30px;vertical-align:middle;" id="QuantityInfo" runat="server" visible="false">
                <td style="width: 250px; height: 34px;"><b>Quantity Info</b></td>
                <td style="width: 79%; height: 34px;">               
                  <asp:Label ID="lblQuantityFromP1" runat="server" Text="Remaining Quantity (From P1) : " Visible="false"></asp:Label>
                    <asp:Label ID="lblQuantityP1" runat="server" Text="Quantity" Visible="false"></asp:Label>
                    &nbsp;
                    <br />
                    <asp:Label ID="lblQuantityFromSO" runat="server" Text="Total Quantity From SO : " Visible="false"></asp:Label>                
                     <asp:Label ID="lblQuantitySO" runat="server" Text="QuantitySO" Visible="false"></asp:Label>
                    <br />
                     <asp:Label ID="lblQuantityMaxFromSO" runat="server" Text="Max Quantity From SO (+10%) : " Visible="false"></asp:Label>                
                     <asp:Label ID="lblQuantityMaxSO" runat="server" Text="QuantityMaxSO" Visible="false"></asp:Label>
                    <br />
                    </td>      
                     
            </tr>
                                       

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>UOM Quantity </b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomQuantity" runat="server" />
                           <asp:Label ID="lblUomQuantity" CssClass="LblNoWidth" runat="server" Width="180px">[UOM]</asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling Male <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingMale" runat="server" />
                            <asp:TextBox ID="txtToolingMale" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseToolingMale" runat="server" Text="..." CssClass="Btn"/>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling Female <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingFemale" runat="server" />
                            <asp:TextBox ID="txtToolingFemale" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnBrowseToolingFemale" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Chamber Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfChamber" runat="server" />
                            <asp:TextBox ID="txtChamber" Width="400px" runat="server" CssClass="Txt"  ></asp:TextBox>
                            <asp:Button ID="btnBrowseChamber" runat="server" Text="..." CssClass="Btn"  />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Machine Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" />
                            <asp:TextBox ID="txtMachine" Width="400px" runat="server" CssClass="Txt"  ></asp:TextBox>
                            <asp:Button ID="btnBrowseMachine" runat="server" Text="..." CssClass="Btn"  />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Cavity</b></td>
                <td style="width: 79%">
                    <asp:Label ID="lblCavity" CssClass="LblNoWidth" runat="server" Width="75px">[Cavity]</asp:Label>
                &nbsp;Cavity
                </td>

            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Cycle Time</b></td>
                <td style="height: 34px; width: 79%;"><asp:Label ID="lblCycleTime" CssClass="LblNoWidth" runat="server" Width="75px">[CycleTime]</asp:Label>
                &nbsp;Second</td>
            </tr>

             <tr style="vertical-align:middle;" id="TotalTimeProd" runat="server" visible="false">
                <td style="height: 34px; width: 250px;"><b>Total Time Production</b></td>
                <td style="height: 34px; width: 79%;"><asp:Label ID="lblTotalTimeProd" CssClass="LblNoWidth" runat="server" Width="200px">[Total Time Production]</asp:Label>
                 </td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Production Plan Start Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><asp:TextBox ID="txtProdPlanStartDate" Width="150px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtProdPlanStartDate" />
                </td>
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Production Plan Start Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><cc1:TimeSelector ID="tsProdStartTime" runat="server" ReadOnly ="true"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour"  AllowSecondEditing="true" Height="26px" Width="150px">
                            </cc1:TimeSelector>
                </td>
            </tr>

                        <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Production Plan End Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><asp:TextBox ID="txtProdPlanEndDate" Width="150px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                     <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtProdPlanEndDate" />
                </td>
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="width: 250px"><b>Production Plan End Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><cc1:TimeSelector ID="tsProdEndTime" runat="server" ReadOnly ="true"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour"  AllowSecondEditing="true" Height="26px" Width="150px">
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
            
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Delivery Date</b></td>
                <td style="width: 79%"><asp:Label ID="lblDeliveryDate" CssClass="LblNoWidth" runat="server" Width="200px">[Delivery Date]</asp:Label>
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

    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

