<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetRegistrationApproval_Detail.aspx.vb" Inherits="IBS.AssetRegistrationApproval_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>General Affair - Asset Registration - Detail</h2>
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

                <td style="width: 185px"><b>FA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:Label ID="lblAssetRegistrationCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System] </asp:Label>
                        </td>
            </tr>

            <tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Plant<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfBranch" runat="server" />
                                <asp:TextBox ID="txtBranch" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <asp:Button ID="btnBrowseBranch" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>

            <%--<tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Area<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfArea" runat="server" />
                                <asp:TextBox ID="txtArea" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseArea" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>--%>

            <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 185px">
                        <b>Item Category <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 1142px">
                        <asp:DropDownList ID="cmbItemCategory" runat="server" CssClass="comboBox" AutoPostBack ="true" Enabled="false">
                        </asp:DropDownList>
                        
                    </td>                                      
                </tr>

            <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 185px">
                        <b>Item Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 1142px">
                        <asp:DropDownList ID="cmbItemName" runat="server" CssClass="comboBox" AutoPostBack ="true" Enabled="false">
                        </asp:DropDownList>
                        
                    </td>                                      
                </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Asset Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtAssetRegistrationName" Width="296px"  runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
                
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Benefit Period<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtBenefit" Width="100px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>&nbsp;Month</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Leasing Period<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtLeasing" Width="100px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>&nbsp;Month</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Acquisition Price<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtacquisition" Width="294px"  runat="server" CssClass="Txt" AutoPostBack = "true" Enabled="false"></asp:TextBox>
                <ajaxToolkit:FilteredTextBoxExtender ID="ftbacquisition" runat="server" TargetControlID="txtacquisition" 
                           FilterType="Custom, Numbers" ValidChars=",." />                   
           </td>
                     </tr>

            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 185px">
                                <b>Status</b> <b><font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="comboBox" 
                                    Width="190px" Enabled="false">
                                  
                                    
                                </asp:DropDownList>
                            </td>
                            </tr>

           

            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 185px">
                            <b>Receive Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 1142px">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="Txt" Width="100px" Enabled ="false"></asp:TextBox>
                            <%--<input ID="btnWorkStart" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnWorkStart, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDate" />
                        </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>User<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtuser" Width="296px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
                
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>
            

           <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>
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
                <td><b>PIC Name</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblPICName" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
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
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Remarks<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>



