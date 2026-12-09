<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="NCR_Delete.aspx.vb" Inherits="IBS.NCR_Delete" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script type="text/javascript">
//    function OpenPopupBranch(ctrl1, ctrl2) {
//        window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
//        return false;
//    }

//    function OpenPopupWarehouse(ctrl1, ctrl2) {
//        window.open("PopUp/PopWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
//        return false;
//    }

//    function getBranchValue(ctrl1, ctrl2, val1, val2) {
//        document.getElementById(ctrl1).value = val1;
//        document.getElementById(ctrl2).value = val2;
//        
//    }

//    function getWarehouseGroupValue(ctrl1, ctrl2, val1, val2) {
//        document.getElementById(ctrl1).value = val1;
//        document.getElementById(ctrl2).value = val2;
    //}

    </script>
    <h2>Utility - Non Conformance Report - Delete</h2>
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

                <td width="150px"><b>NCR Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
            <td width="150px"><b>Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 241px">
                            <asp:TextBox ID="txtStarttime" runat="server" CssClass="Txt" MaxLength="50"
                                Width="100px" Enabled="false"></asp:TextBox>
                            &nbsp;<ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtStarttime" />
                            
                        </td>
            </tr>

          <%--  <tr style="height:30px;vertical-align:middle;">
                <td style="width: 153px" class="style1"><b>Department From<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 399px">
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDepartmentFrom" runat="server" />
                            <asp:TextBox ID="txtDepartmentFrom" runat="server" CssClass="Txt" Height="18px" Width="400px"></asp:TextBox>
                            <asp:Button ID="btnBrowseDepartmentFrom" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%>

              <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Department From<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfDepartmentFrom" runat="server" /><asp:Label ID="txtDepartmentfrom" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 157px"><b>Department To<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDepartmentTo" runat="server" />
                            <asp:TextBox ID="txtDepartmentTo" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                        <%--    <asp:Button ID="btnBrowseDepartmentTo" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 157px"><b>Description Confirmitty<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDesc" Width="400px" runat="server" CssClass="Txt" Enabled="false" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" id="RootCause" runat="server">
                <td style="width: 157px"><b>Root Cause<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtRoot" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>

                <td style="width: 47px" class="style2"><b> Date </b></td>
                <td><asp:Label ID="txtdateroot" runat="server" Text="Label"></asp:Label></td>
            </tr>
             <tr style="height:30px;vertical-align:middle;" id="Corrective" runat="server">
                <td style="width: 157px"><b>Corective Action <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCorective" MaxLength="100" Width="400px" runat="server" Enabled="false"
                        CssClass="Txt"></asp:TextBox></td>

                 <td style="width: 47px" class="style2"><b> Date </b></td>
                <td><asp:Label ID="txtdateaction" runat="server" Text="Label"></asp:Label></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 157px"><b>NCR Done</b></td>
                <td>
                    <asp:CheckBox ID="CheckBox1" runat="server" Enabled="false"/>
                </td>
            </tr>
            </table>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

