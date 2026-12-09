<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDEmployeeMutasionApproval_Detail.aspx.vb" Inherits="IBS.ApplicationApproval_Detail" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }
    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPositionValue(ctrl1, ctrl2,val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
</script>

    <h2>HRD - Promosion / Rotasion / Mutasion Request - Approval Detail</h2>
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
                <td class="style3" style="width: 37px"><b>Employee Mutasion Code</b></td>
                    <td style="width: 241px">
                        <asp:Label ID="txtCodeApproval" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 37px"><b>Description</b></td>
                    <td style="width: 241px">
                        <asp:Label ID="txtdescription" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <%--<tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 37px"><b>Requestor</b></td>
                <td>
                    <asp:Label ID="txtrequestor" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 37px"><b>Department</b></td>
                <td>
                    <asp:Label ID="txtDepartment" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 37px"><b>NIK</b></td>
                    <td style="width: 241px">
                    <asp:Label ID="txtNik" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 37px"><b>Name Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="txtName" TabIndex="2" runat="server" Width="250px" Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td class="style3" style="width: 37px"><b>Position<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="txtPosition" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td class="style3" style="width: 37px"><b>Application Type<font color="#FF0000" size="2"> *</font></b></td>
                
            <td style="width: 241px">
                    <asp:Label ID="txtType" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                </td>
                </tr>
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td class="style3" style="width: 37px">
                            <b>Date</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 241px">
                            <asp:Label ID="txtDate" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" />
                            
                        </td>
                       
                    </tr>
            <%--<tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Description</b></td>
                <td style="width: 241px">
                    <asp:Label ID="txtDesc" TabIndex="2" runat="server" Width="250px" 
                            Enabled="false" /></td>
            </tr>  --%>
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
                <td><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                <td width="200px"><b>Last Approval Remarks</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>

            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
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
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Approval Remarks</b></td>
                <td><asp:TextBox ID="txtApprovalRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" 
        TabIndex="1" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" 
        TabIndex="2" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" 
        TabIndex="3" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" 
        TabIndex="4" />
</asp:Content>
