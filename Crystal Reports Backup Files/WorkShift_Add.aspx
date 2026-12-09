<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="WorkShift_Add.aspx.vb" Inherits="IBS.WorkShift_Add" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="TP1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>Parameter - Shift - New</h2>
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
                <td width="150px"><b>Shift Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtShiftCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Working Time<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 150px"><TP1:TimeSelector ID="tpStart" runat="server" SelectedTimeFormat="TwentyFour" Second="00"></TP1:TimeSelector>
                    <b>Until</b><TP1:TimeSelector ID="tpEnd" runat="server" SelectedTimeFormat="TwentyFour" Second="00"></TP1:TimeSelector></td>
            </tr>
            <tr>
                <td><b>Rotate<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:RadioButtonList ID="RdbType" runat="server" Width="195px" RepeatDirection="Horizontal" AutoPostBack="true"
                            Height="24px">
                            <asp:ListItem Selected="true">Yes</asp:ListItem>
                            <asp:ListItem>No</asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td style="width: 150px"><asp:TextBox ID="txtWarehouseDescription" Width="400px"  runat="server" 
                        CssClass="Txt" TextMode="MultiLine" ></asp:TextBox></td>
            </tr>                                 
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
