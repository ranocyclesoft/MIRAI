<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="HRDEmployeeMutasion_Detail.aspx.vb" Inherits="IBS.HRDEmployeeMutasion_Detail" %>
<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>HRD - Promotion / Rotation / Mutation Request - Detail</h2>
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
                <td style="width: 170px"><b>Employee Mutasion Code<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 241px">
                            <asp:Label ID="txtNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
         <tr style="height:30px;vertical-align:middle;">
                <td class="style2" style="width: 25px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 170px"><b>NIK</b></td>
                    <td style="width: 241px"><asp:TextBox ID="txtnik" Width="241px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 170px"><b>Name Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfName" runat="server" />
                            <asp:TextBox ID="txtname" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseName" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style2" style="width: 25px"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:HiddenField ID="hfPlantMutasion" runat="server" />
                            <asp:TextBox ID="txtplantmutasion" Width="300px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowsePlantMutasion" runat="server" Text="..." CssClass="Btn" />
                                   </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 170px"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfdepartment" runat="server" />
                            <asp:TextBox ID="txtdepartment" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="BtnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 170px"><b>Position<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfposition" runat="server" />
                            <asp:TextBox ID="txtposition" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="BtnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 170px"><b>Application Type<font color="#FF0000" size="2"> *</font></b></td>
                
            <td style="width: 241px">
                    <asp:DropDownList ID="ddltype" runat="server" Enabled="false">
                        <asp:ListItem>Promosion</asp:ListItem>
                        <asp:ListItem>Rotation</asp:ListItem>
                        <asp:ListItem>Mutasion</asp:ListItem>
                    </asp:DropDownList>
                </td>
                </tr>
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 170px">
                            <b>Date</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 241px">
                            <asp:TextBox ID="txtDateApp" runat="server" CssClass="Txt" MaxLength="50" Enabled="false"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtDateApp" />
                            
                        </td>
                       
                    </tr>
            </table>
    </fieldset>
            <br />
           <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
        <br />
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>