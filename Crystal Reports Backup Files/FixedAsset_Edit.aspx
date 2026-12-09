<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="FixedAsset_Edit.aspx.vb" Inherits="IBS.FixedAsset_Edit" %>
<%@Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupBranch(ctrl1, ctrl2) {
        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupArea(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function OpenPopupDriverGroup(ctrl1, ctrl2) {
        window.open("PopUp/PopAreaGroup.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getEmployeeValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

    function getDriverGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>Finance & Accounting - Asset Registration- Edit</h2>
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
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDate" />
                        </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Fixed Asset Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtfaCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Fixed Asset Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtfaName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>User<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtuser" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
                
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
        <%--<tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Last Status</b></td>
                <td>
                    <asp:DropDownList ID="DropDownList1" runat="server">
                    </asp:DropDownList>
                </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Modified Status</b></td>
                <td>
                    <asp:DropDownList ID="DropDownList2" runat="server">
                    </asp:DropDownList>
                </td>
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
                <td width="150px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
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

