<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Position_Delete.aspx.vb" Inherits="IBS.Position_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<h2>
        Parameter - Position - <asp:Label ID="lblJudul" runat="server" /></h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanelDetail" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Detail</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 167px">
                            <b>Position Code<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionCode" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 167px">
                            <b>Position Name<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPositionName" runat="server" CssClass="Txt" Width="190px"></asp:TextBox>
                        </td>
                    </tr>

                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Department<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfDepartment" runat="server" />
                            <asp:TextBox ID="txtDepartment" runat="server" CssClass="Txt" Width="190px" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseDepartment" runat="server" Text="..." CssClass="Btn" Visible="false" />
                        </td>
                    </tr>

                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Head Position<font color="#FF0000" size="2"> *</font></b>
                        &nbsp;</td>
                        <td>
                            <asp:HiddenField ID="hfPositionHead" runat="server" />
                            <asp:TextBox ID="txtPositionHead" runat="server" CssClass="Txt" Width="190px" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowsePositionHead" runat="server" Text="..." CssClass="Btn" Visible="false" />
                        </td>
                    </tr>


                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Subordinate Position</b>
                        &nbsp;</td>
                        <td>
                            <asp:HiddenField ID="hfSubordinate" runat="server" />
                            <asp:TextBox ID="txtSubordinat" runat="server" CssClass="Txt" Width="190px" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowsePositionSub" runat="server" Text="..." CssClass="Btn" Visible="false" />
                        </td>
                    </tr>

                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 167px">
                            <b>Description</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                                MaxLength="200" CssClass="Txt"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 154px">
                            <b>Vehicle Usage</b>
                        </td>
                        <td>
                            
                            <asp:CheckBox ID="CheckBox1" runat="server" Enabled="false"/>
                            
                        </td>
                    </tr>
                    
                </table>
                
            </fieldset>
            <br />
           
            <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />&nbsp&nbsp&nbsp
            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" />
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    
</asp:Content>
