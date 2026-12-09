<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetRegistration_Edit.aspx.vb" Inherits="IBS.AssetRegistration_Edit" %>
<%@Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
     function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    //function OpenPopupArea(ctrl1, ctrl2) {
    //    window.open("PopUp/PopArea.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
    //    return false;
    //}

    //function getAreaValue(ctrl1, ctrl2, val1, val2) {
    //    document.getElementById(ctrl1).value = val1;
    //    document.getElementById(ctrl2).value = val2;
    //}

    </script>


    <h2>Finance & Accounting - Asset Registration - Edit</h2>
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
                            <asp:Label ID="lblAssetRegistrationCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

            <tr style="height:30px;vertical-align:middle ">
        <td style="width: 185px">
                                <b>Plant<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfBranch" runat="server" />
                                <asp:TextBox ID="txtBranch" Width="294px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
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
                        <asp:DropDownList ID="cmbItemCategory" runat="server" CssClass="comboBox" AutoPostBack ="true">
                        </asp:DropDownList>
                        
                    </td>                                      
                </tr>

            <tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 185px">
                        <b>Item Name <font color="#FF0000" size="2">*</font></b>
                    </td>
                    <td style="width: 1142px">
                        <asp:DropDownList ID="cmbItemName" runat="server" CssClass="comboBox" AutoPostBack ="true">
                        </asp:DropDownList>
                        
                    </td>                                      
                </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Asset Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtAssetRegistrationName" Width="296px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Benefit Period<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtBenefit" Width="100px"  runat="server" CssClass="Txt" ></asp:TextBox>&nbsp;Month</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Leasing Period<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtLeasing" Width="100px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>&nbsp;Month</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Acquisition Price<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtacquisition" Width="294px"  runat="server" CssClass="Txt" AutoPostBack = "true"></asp:TextBox>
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
                                    Width="190px" Enabled ="false">
                                  <asp:ListItem Value="Good">Good</asp:ListItem>
                                    <asp:ListItem Value="Broken">Broken</asp:ListItem>
                                    <asp:ListItem Value="Borrowed">Borrowed</asp:ListItem>
                                    <asp:ListItem Value="Mutated">Mutated</asp:ListItem>
                                    <asp:ListItem Value="Sold out">Sold Out</asp:ListItem>
                                    
                                    
                                </asp:DropDownList>
                            </td>
                            </tr>

           

            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 185px">
                            <b>Receive Date<font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td style="width: 1142px">
                            <asp:TextBox ID="txtDate" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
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
                <td><asp:TextBox ID="txtuser" Width="296px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 185px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="650px"  runat="server" CssClass="Txt" Columns="100" Rows="5" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            

           
           <%--  <tr style="height:30px;vertical-align:middle;">
                <td><b>Position</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtPosition" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>

            
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

