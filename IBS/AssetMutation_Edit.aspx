<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetMutation_Edit.aspx.vb" Inherits="IBS.AssetMutation_Edit" %>
<%@Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupFixedAsset(ctrl1, ctrl2, ctrl3, ctrl4) {
        window.open("PopUp/PopFixedAsset.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getFixedAssetValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        __doPostBack(ctrl4, '');
    }

    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }

    </script>

    <h2>Finance & Accounting - Asset Mutation- Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
         </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <asp:Panel ID="PnlDetail" runat="server" Width="100%">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">
                       <tr style="height:30px;vertical-align:middle;">

                <td style="width: 185px"><b>Mutation Code</b></td>
                <td>
                            <asp:Label ID="lblAssetMutationCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>


               <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 250px;"><b>Mutation Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

            <tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfFixedAssetCode" runat="server" />
                                <asp:TextBox ID="txtFixedAssetCode" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseFixedAsset" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>

            <tr style="vertical-align:middle;">
                <td style="width: 256px; height: 30px;" class="style1"><b>Fixed Asset Name</b></td>
                    <td style="height: 30px"><asp:TextBox ID="txtFixedAssetName" Width="294px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>Plant</b></td>
                    <td>
                        <asp:HiddenField ID="hfBranch" runat="server" />
                         <asp:TextBox ID="txtBranch" Width="294px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox>
                   </td>
            </tr>
                       
                            </table>
                            <br />
                           </fieldset></asp:Panel>
            

            <asp:Panel ID="PnlDestination" runat="server" >
                <fieldset>
                    <legend>Destination</legend>
                    <br />
                    <table width="100%">
                        
                            <tr style="vertical-align:middle;">
                <td width="150px"><b>User<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtUser" Width="294px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
                    <tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Destination Plant<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfDestinationBranch" runat="server" />
                                <asp:TextBox ID="txtDestinationBranch" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseDestinationBranch" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
                        </table>                        
                           </fieldset>
            </asp:Panel>

          

             <asp:Panel ID="pnlDescription" runat="server" >
                <fieldset>
                    <legend>Description</legend>
                    <br />
                    <table width="100%">
                        
                          
                   <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

                        </table>
                          
                           </fieldset></asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

