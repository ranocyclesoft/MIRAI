<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RegularServiceAC_Delete.aspx.vb" Inherits="IBS.RegularServiceAC_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
    <h2>
        Parameter - Regular Service AC - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
        <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Service Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtcode" MaxLength="50" Width="400px" runat="server" Enabled="false"
                        CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Room Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtroomname" MaxLength="50" Width="400px" runat="server" Enabled="false"
                        CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtTgl" runat="server" CssClass="Txt" MaxLength="50" Enabled="false"
                                Width="100px"></asp:TextBox>
                            &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtTgl" />
                    </b>
                </td>
            </tr>
            <tr id="trDepart" style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDepart" runat="server" />
                            <asp:TextBox ID="txtdepartemen" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseDepart" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Quantity AC<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtjmlac" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Indoor</b>
                </td>
                <td>
                    
                    <asp:CheckBox ID="chkindoor" runat="server" Enabled="false" />
                    
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Outdoor</b>
                </td>
                <td>
                    
                    <asp:CheckBox ID="chkOutdoor" runat="server" Enabled="false" />
                    
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Description</b>
                </td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine" Enabled="false"
                        MaxLength="200" CssClass="Txt"></asp:TextBox>
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
   &nbsp;&nbsp;&nbsp; <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
    </asp:Content>

