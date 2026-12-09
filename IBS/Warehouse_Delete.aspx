<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Warehouse_Delete.aspx.vb" Inherits="IBS.Warehouse_Delete" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <h2>Parameter - Warehouse - Delete</h2>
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

                <td width="150px" style="height: 30px"><b>Warehouse Code</b></td>
                <td style="height: 30px"><asp:Label ID="lblWarehouseCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Warehouse Name</b></td>
                <td><asp:TextBox ID="txtWarehouseName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled ="false" ></asp:TextBox></td>
            </tr>
     <%--       <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Type</b></td>
                <td>
                    <asp:Label ID="lblType" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            </tr>--%>
          <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Plant</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:TextBox ID="txtBranch" Width="400px" runat="server" Enabled="false" CssClass="Txt"></asp:TextBox>
                            <%--<asp:Button ID="btnBrowseBranch" runat="server" Enabled="false" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
               
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>COA</b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCoa" runat="server" />
                            <asp:TextBox ID="txtcoa" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnBrowseCOA" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
               
            </tr>
        <tr style="vertical-align:middle;" id="Size" runat ="server">
                <td style="width: 149px"><b>Volume</b></td>
                <td>L :<asp:TextBox ID="txtVolumeLength" Width="50px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtVolumeWidth" Width="50px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox>
                    &nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtVolumeHeight" Width="50px"  runat="server" CssClass="Txt"  Enabled="false"></asp:TextBox> 
                &nbsp;<asp:Label ID="LblUomVolume" runat="server"> </asp:Label>    
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width ="400px" Rows="5" runat="server" 
                        CssClass="Txt" Enabled ="false" TextMode="MultiLine"></asp:TextBox></td>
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
