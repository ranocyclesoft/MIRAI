<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="FixedAsset_Delete.aspx.vb" Inherits="IBS.FixedAsset_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Finance & Accounting - Asset Registration - Delete</h2>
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

                <td style="width: 220px">
                            <b>Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 402px">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                            <%--<input ID="btnWorkStart" style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid;
                        font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid;
                        height: 17px; background-image: url(images/cal.gif); width: 16px;" type="button"
                        onclick="popUpCalendar(this, form1.btnWorkStart, 'dd-mmm-yyyy')" runat="server" />--%>
                            <ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDate" />
                        </td>
            </tr>
        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>Purchase Receive<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfTrReceive" runat="server" />
                                <asp:TextBox ID="txtreceive" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowsePReceive" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>Asset Registration<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfAsset" runat="server" />
                                <asp:TextBox ID="txtasset" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseAsset" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtFACode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ReadOnly ="true" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Fixed Asset Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtFAName" Width="400px" runat="server" CssClass="Txt" 
                        ReadOnly ="true" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>Branch<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfBranchAsset" runat="server" />
                                <asp:TextBox ID="txtassetbranch" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseBranch" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
        <tr style="height:30px;vertical-align:middle ">
        <td style="width: 127px">
                                <b>FA Status <font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfFA" runat="server" />
                                <asp:TextBox ID="txtfa" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowseFA" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>
        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Last Status</b></td>
                <td><asp:TextBox ID="txtlast" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Modified Status</b></td>
                <td><asp:TextBox ID="txtmodified" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Acquisition Price<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtacquisition" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Benefit Period<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtbenefit" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" ReadOnly="true" TextMode="MultiLine"></asp:TextBox></td>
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
