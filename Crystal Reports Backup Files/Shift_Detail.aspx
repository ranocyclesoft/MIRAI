<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Shift_Detail.aspx.vb" Inherits="IBS.Shift_Detail" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Parameter - WorkShift - Detail</h2>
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
            <%--<tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Shift Type<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 261px">
                    <asp:DropDownList ID="ddltype" runat="server" Enabled="false">
                        <asp:ListItem>Shift 1</asp:ListItem>
                        <asp:ListItem>Shift 2</asp:ListItem>
                        <asp:ListItem>Shift 3</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>--%>
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Shift Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 261px"><asp:TextBox ID="txtshiftcode" Width="240px" 
                        runat="server" CssClass="Txt" 
                        Enabled="False" ></asp:TextBox></td>
            </tr>
            
            <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Shift Name<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 261px"><asp:TextBox ID="txtShiftName" Width="240px" 
                        runat="server" CssClass="Txt" 
                        Enabled="False" ></asp:TextBox></td>
            </tr>
            
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>Start time</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 241px" runat="server">
                            Time&nbsp;
                            <cc1:TimeSelector ID="tpStartTime" runat="server"  DisplayButtons="false"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" DisplaySeconds="False">
                            </cc1:TimeSelector>
                            
                        </td>
                      
                    </tr>

            <tr id="trEndTime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>End time</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 241px">
                            Time&nbsp;
                            <cc1:TimeSelector ID="tpEndTime" runat="server"   DisplayButtons="false"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" DisplaySeconds="False">
                            </cc1:TimeSelector>                                
                        </td>
                       
                    </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td style="width: 261px"><asp:TextBox ID="txtDescription" MaxLength="100" 
                        Width="239px" runat="server" 
                        CssClass="Txt" Enabled="False" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            

           <tr style="vertical-align:middle;">
                <td style="height: 30px"></td>
                <td style="width: 261px; height: 30px">
                    </td>
            </tr>
           </table>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>