<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Area_Delete.aspx.vb" Inherits="IBS.Area_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Area - Delete</h2>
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
            <tr style="vertical-align:middle;">

                <td width="150px" style="height: 30px"><b>Area Code<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:TextBox ID="txtAreaCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Area Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtAreaName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>
            <%--<tr style="height:30px;vertical-align:middle;">
                <td><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server"/>
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseBranch" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Warehouse<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfWarehouse" runat="server" />
                            <asp:TextBox ID="txtWarehouse" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseWarehouse" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Volume</b></td>
                <td><asp:TextBox ID="txtVolume" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" Enabled="false" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
