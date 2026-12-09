<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="VehicleUsage_Delete.aspx.vb" Inherits="IBS.VehicleUsage_Delete" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">

    function OpenPopupEmployee(ctrl1, ctrl2) {
        window.open("PopUp/PopEmployee.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupVehicle(ctrl1, ctrl2) {
        window.open("PopUp/PopVehicle.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getVehicleValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }


    function OpenPopupDriver(ctrl1, ctrl2) {
        window.open("PopUp/PopDriver.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDriverGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    </script>
    <h2>HRD - Vehicle Usage - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
        <tr style="height:30px;vertical-align:middle;">

                <td class="style3" style="width: 93px"><b>Booking Code<font color="#FF0000" size="2"> *</font></b></td>
                
            
                    <td style="width: 299px">
                   
                    <asp:TextBox ID="txtCode" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            </td>
               
                </tr>
                <tr style="height:30px;vertical-align:middle;">

                <td class="style3" style="width: 93px"><b>Booking Name<font color="#FF0000" size="2"> *</font></b></td>
                
            
                    <td style="width: 299px">
                   
                    <asp:TextBox ID="txtDate" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            </td>
               
                </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td class="style3" style="width: 93px"><b>NIK<font color="#FF0000" size="2"> *</font></b></td>
                
            
                    <td style="width: 299px">
                    <asp:HiddenField ID="hfEmployee" runat="server" />
                    <asp:TextBox ID="txtNikUsage" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            <asp:Button ID="btnBrowseEmployee" runat="server" CssClass="Btn" Text="..." 
                            Visible="False" /></td>
               
                </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td class="style3" style="width: 93px"><b>Employee Name</b></td>
                
            
                    <td style="width: 299px">
                   
                    <asp:TextBox ID="txtemployee" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            </td>
               
                </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 93px"><b>Destination<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 299px">
                        <asp:TextBox ID="txtdestination" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 93px"><b>Purpose<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 299px">
                        <asp:TextBox ID="txtPurpose" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>


             <%--<tr style="height:30px;vertical-align:middle;">
             <td class="style3" style="width: 93px"><b>Necessary<font color="#FF0000" size="2"> *</font></b></td>
             <td style="width: 299px">
            <asp:RadioButtonList ID="cmbNecessary" runat="server" 
                        RepeatDirection="Horizontal" Width="200px" Enabled="False">
                        <asp:ListItem Selected="True">Office</asp:ListItem>
                                    <asp:ListItem>Personal</asp:ListItem>
                    </asp:RadioButtonList>
                    </td></tr>--%>


                    <tr id="trVehicle" runat="server" style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 93px">
                            <b>Vehicle</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 299px">
                             <asp:HiddenField ID="hfVehicle" runat="server" />
                    <asp:TextBox ID="txtVehicle" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            <asp:Button ID="btnVehicle" runat="server" CssClass="Btn" Text="..." 
                                 Visible="False" />
                            
                        </td>
                       <%--<td class="style2" style="width: 75px">
                            <b>No. Pol.</b>&nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 150px">
                        <asp:TextBox ID="txtNoPol" Width="150px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                        </td>--%>
                    </tr>
                    <tr id="trVehicle2" runat="server" style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 93px">
                            <b>Driver</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 299px">
                        <asp:HiddenField ID="hfDriver" runat="server" />
                        <asp:TextBox ID="txtDriver" Width="241px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            <asp:Button ID="btnDriver" runat="server" CssClass="Btn" Text="..." 
                                Visible="False" />
                            
                        </td>
                    <%--   <td class="style2" style="width: 75px">
                            <b>No. Reg.</b>&nbsp; 
                        </td>
                        <td style="width: 150px">
                        <asp:TextBox ID="txtNoReg" Width="150px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                        </td>--%>
                    </tr>



            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 93px">
                            <b>Leave</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 299px">
                            Date&nbsp;
                            <asp:TextBox ID="txtStarttime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="206px" Enabled="false"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtStarttime" />
                            
                        </td>
                       <td class="style2" style="width: 75px">
                            Time
                        </td>
                        <td style="width: 150px">
                        <cc1:TimeSelector ID="tpStartTime" runat="server" DisplayButtons="false" 
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" Enabled="false">
                            </cc1:TimeSelector>
                            <%--<asp:Label ID="lblTime" runat="server" Text="Label"></asp:Label>--%>

                            <%--asp:TextBox ID="txtLeaveTime" runat="server" CssClass="Txt" Enabled="false" Width="150px"></asp:TextBox>--%>

                        </td>
                         <td class="style2" style="width: 82px">
                           <b>Start KM.</b>&nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                         <asp:TextBox ID="txtStartKM" Width="150px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            <%--<asp:Label ID="lblTime" runat="server" Text="Label"></asp:Label>--%>

                        </td>
                    </tr>


            <tr id="trEndTime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 93px">
                            <b>Arrived</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 299px">
                            Date&nbsp;
                            <asp:TextBox ID="txtEndTime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="206px" Enabled="false"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtEndtime" />
                                
                        </td>
                        <td class="style2" style="width: 75px">
                            Time
                        </td>
                        <td style="width: 150px">
                            <%--<asp:TextBox ID="txtArrivedTime" Width="150px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>--%>
                        <cc1:timeselector ID="tpEndTime" runat="server"
                        style="margin-bottom: 0px" AmPm="PM" BorderColor="Silver"  Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" 
                                DisplayButtons="false" Enabled="false">
                            </cc1:timeselector>
                            <%--<asp:Label ID="lblTime1" runat="server" Text="Label"></asp:Label>--%>
                        </td>
                        <td class="style2" style="width: 82px">
                           <b>End KM.</b>&nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                         <asp:TextBox ID="txtEndKM" Width="150px"  
                            runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                            <%--<asp:Label ID="lblTime" runat="server" Text="Label"></asp:Label>--%>

                        </td>
                    </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 93px"><b>Description</b></td>
                <td style="width: 299px">
                    <asp:TextBox ID="txtDescription" Width="299px"  
                        runat="server" TextMode="MultiLine" CssClass="Txt" Height="100px" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>  
        </table>
    </fieldset>
    <br />
    &nbsp;&nbsp;<asp:Button ID="btnDelete" runat="server" Text="Delete" 
        CssClass="Btn" />
    &nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
