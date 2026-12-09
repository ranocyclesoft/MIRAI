<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetMutation_Detail.aspx.vb" Inherits="IBS.AssetMutation_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Finance & Accounting - Asset Mutation - Detail</h2>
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

                <td style="width: 185px"><b>Mutation Code<font color="#FF0000" size="2"> *</font></b></td>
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
                                <b>Fixed Asset Code</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfFixedAssetCode" runat="server" />
                                <asp:Label ID="lblFixedAssetCode" Width="294px" runat="server" CssClass="LblNoWidth" ></asp:Label>
                            </td>
        </tr>

            <tr style="vertical-align:middle;">
                <td style="width: 256px; height: 30px;" class="style1"><b>Fixed Asset Name</b></td>
                    <td style="height: 30px">
                       <asp:Label ID="lblFixedAssetName" Width="294px" runat="server" CssClass="LblNoWidth" ></asp:Label>
                    </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>Plant</b></td>
                    <td>
                        <asp:HiddenField ID="hfBranch" runat="server" />
                        <asp:Label ID="lblBranch" Width="294px" runat="server" CssClass="LblNoWidth" ></asp:Label>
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
                <td width="150px"><b>User</b></td>
                <td><asp:Label ID="lblUser" Width="294px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>

                    <tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Destination Plant</b>
                            </td>
                            <td>
                                 <asp:HiddenField ID="hfDestinationBranch" runat="server" />
                        <asp:Label ID="lblDestinationBranch" Width="294px" runat="server" CssClass="LblNoWidth" ></asp:Label>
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
                <td><asp:TextBox ID="txtDescription" Width="400px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine" Enabled ="false"></asp:TextBox></td>
            </tr>

                        </table>
                          
                           </fieldset></asp:Panel>

        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Created By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
                <td width="200px"><b>Last Approval Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovalStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr> 
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approved By</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Approval Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Finish Workflow</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblFinishWorflow" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />
   
       <fieldset>
        <legend>Send / Receive</legend>
        <br />
        <table width="100%">
              <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
           
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Send Date</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblSendDate" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Send Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblSendRemarks" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Receive Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblReceiveDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
                 <tr style="height:30px;vertical-align:middle;">
                <td><b>Receive Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblReceiveRemarks" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>  
        </table>
    </fieldset>

    <br />

    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
