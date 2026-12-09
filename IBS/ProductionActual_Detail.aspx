<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionActual_Detail.aspx.vb" Inherits="IBS.ProductionActual_Detail" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>PPIC - Production Actual - Detail</h2>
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
                <td style="height: 30px; width: 197px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Plant </b></td>
             <td style="height: 30px"><asp:HiddenField ID="hfPlantName" runat="server" /><asp:Label ID="txtPlantName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td> 
            </tr>

                        <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Production Actual Type</b></td>
                <td style="height: 30px"><asp:Label ID="lblProductionActualType" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

                        <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Production Actual Process</b></td>
                <td style="height: 30px"><asp:Label ID="lblProductionActualProcess" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

                       <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>WO Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfWOCode" runat="server" />
                            <asp:Label ID="lblWOCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>


                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Item Code </b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfItemCode" runat="server" />
                          <asp:Label ID="lblItemCode" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px" class="style1"><b>Item Name</b></td>
                    <td style="width: 79%">
                        <asp:Label ID="lblItemName" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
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
                             <asp:Label ID="lblMaterialCode" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

        <tr style="height:30px;vertical-align:middle;" id="MaterialName" runat="server" visible="false">
                <td style="width: 250px"><b>Material Name</b></td>
                <td style="width: 79%">
                     <asp:Label ID="lblMaterialName" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                </td>
            </tr>
              
               <tr style="height:30px;vertical-align:middle;" id="MaterialGrade" runat="server" visible="false">
                <td style="width: 250px"><b>Grade</b></td>
                <td style="width: 79%">
                    <asp:Label ID="lblGrade" CssClass="LblNoWidth" runat="server" Width="75px"></asp:Label>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfTooling" runat="server" />
                             <asp:Label ID="lblTooling" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                            <%--<asp:TextBox ID="txtTooling" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>--%>                           
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>
              <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tooling Gender</b>&nbsp;
                            </td>
                 <td style="width: 920px">
                        <asp:Label ID="lblToolingGender" CssClass="LblNoWidth" runat="server" Width="75px"></asp:Label>
                            <%--<asp:TextBox ID="txtToolingGender" Width="117px" runat="server" CssClass="Txt"></asp:TextBox>--%>
                </td>
             </tr>
           <%-- <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling Male <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingMale" runat="server" />
                             <asp:Label ID="lblToolingMale" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Tooling Female <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfToolingFemale" runat="server" />
                             <asp:Label ID="lblToolingFemale" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Chamber Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfChamber" runat="server" />
                         <asp:Label ID="lblChamber" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Machine Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"> <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" />
                          <asp:Label ID="lblMachine" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Cavity</b></td>
                <td style="width: 79%">
                    <asp:Label ID="lblCavity" CssClass="LblNoWidth" runat="server" Width="75px">[Cavity]</asp:Label>
                &nbsp;Cavity
                </td>

            </tr>
            
             <tr style="height:30px;vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Cycle Time</b></td>
                <td style="height: 34px; width: 79%;"><asp:Label ID="lblCycleTime" CssClass="LblNoWidth" runat="server" Width="75px">[CycleTime]</asp:Label>
                &nbsp;Second</td>
            </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Duration Start Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><asp:Label ID="lblDurationStartDate" CssClass="LblNoWidth" runat="server" Width="200px"></asp:Label>
                </td>
            </tr>
            
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Duration Start Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><cc1:TimeSelector ID="tsDurationStartTime" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" Enabled="false" ReadOnly="true">
                            </cc1:TimeSelector>
                </td>
            </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Duration End Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><asp:Label ID="lblDurationEndDate" CssClass="LblNoWidth" runat="server" Width="200px"></asp:Label>
                </td>
            </tr>
            
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Duration End Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 79%"><cc1:TimeSelector ID="tsDurationEndTime" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" Enabled="false" ReadOnly="true">
                            </cc1:TimeSelector>
                </td>
            </tr>

                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Total Time</b></td>
                <td style="width: 79%"><asp:Label ID="lblTotalTime" CssClass="LblNoWidth" runat="server" Width="80px"></asp:Label>
                &nbsp;/ Hour</td>
            </tr>
            
             <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result Counter Start<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="lblProdResultCounterStart" Width="150px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result Counter Finish<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="lblProdResultCounterFinish" Width="150px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>Quantity from Production Plan </b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblQuantityPlan" CssClass="LblNoWidth" runat="server" Width="180px">[Quantity]</asp:Label>
                </td>
            </tr>

            
            <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result FG<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="lblProdResultFG" Width="150px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 34px; width: 250px;"><b>Production Result NG<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 34px; width: 79%;"><asp:TextBox ID="lblProdResultNG" Width="150px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Remarks </b></td>
                <td style="width: 79%"><asp:TextBox ID="txtRemarks" MaxLength="100" Width="600px" runat="server" Enabled="false"
                        CssClass="TxtRemarks" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

                        </table>
    </fieldset>



    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

