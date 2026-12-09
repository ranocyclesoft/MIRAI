<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionPlan_Optimize.aspx.vb" Inherits="IBS.ProductionPlan_Optimize" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupMachine(ctrl1, ctrl2) {
        window.open("PopUp/PopMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getMachineValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
        </script>


    <h2>PPIC - Production Plan - Optimize</h2>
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
                <td style="width: 250px"><b>Machine Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 85%"> <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" />
                            <asp:TextBox ID="txtMachine" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseMachine" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                  <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Optimize Type</b>&nbsp;
                            </td>
                           <td colspan="1" style="width: 85%">
                            <asp:RadioButtonList ID="rdbOptimizeType" runat="server" RepeatColumns="3" 
                                Width="265px">
                                <asp:ListItem Value="Forward Date" Selected="True">Forward Date</asp:ListItem>
                                <asp:ListItem Value="Back Date">Back Date</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 34px;"><b>Optimize Hour<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 85%; height: 34px;">               
                    <asp:TextBox ID="txtOptimizeHour" Width="75px"  runat="server" CssClass="Txt"></asp:TextBox>               
                  <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtOptimizeHour" 
                           FilterType="Numbers" />
                    &nbsp;Hour</td>           
            </tr>

                        </table>
    </fieldset>

    <br />

    <asp:Button ID="btnUpdate" runat="server" Text="Optimize" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

