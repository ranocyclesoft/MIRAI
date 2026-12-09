<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="HRDEmployeeMutasion_Edit.aspx.vb" Inherits="IBS.HRDEmployeeMutasion_Edit" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
            window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) { 
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
            
        }

        function OpenPopupPosition(ctrl1, ctrl2) {
            window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPositionValue(ctrl1, ctrl2, val1, val2) {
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
        function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>
    <h2>HRD - Promotion / Rotation / Mutation Request - Edit</h2>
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
            <tr style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px"><b>Employee Mutation Code</b></td>
                <td style="width: 241px">
                    <asp:Label ID="txtNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <%--<tr style="height:30px;vertical-align:middle;">
                <td style="width: 167px"><b>Date</b></td>
                    <td style="width: 241px">
                        <asp:Label ID="txtdateleave" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px"></asp:Label>
                </td>
            </tr>--%>
            <tr style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px"><b>Description </b></td>
                <td>
                    <asp:TextBox ID="txtDescription" runat="server" Columns="100" Rows="5" TextMode="MultiLine"
                        MaxLength="200" CssClass="Txt"></asp:TextBox> 
                </td>
            </tr>
            <%--<tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Requestor<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:HiddenField ID="hfRequestor" runat="server" /><asp:Label ID="txtRequestor" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>--%>

            <tr id="trName" runat="server" style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px">
                    <b>NIK</b>
                </td>
                <td>
                    <asp:TextBox ID="txtEmployeeCode" MaxLength="100" Width="300px" runat="server" CssClass="Txt" Font-Bold="true"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px"><b>Name Employee<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:HiddenField ID="hfFkEmployee" runat="server" />
                    <asp:HiddenField ID="hfPositionOld" runat="server" />
                    <asp:HiddenField ID="hfBranch" runat="server" />
                    <asp:TextBox ID="txtEmployeeName" Width="300px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnEmployee" runat="server" Text="..." CssClass="Btn" AutoPostBack="true" />
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:HiddenField ID="hfPlantMutasion" runat="server" />
                    <asp:TextBox ID="txtplantmutasion" Width="300px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlantMutasion" runat="server" Text="..." CssClass="Btn" />
                </td>
            </tr>
            <tr style="vertical-align: middle;">
                <td style="height: 30px; width: 197px;"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfDepartment" runat="server" />
                    <asp:TextBox ID="txtdepartment" Width="300px" runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />

                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px"><b>Position<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfposition" runat="server" />
                            <asp:TextBox ID="txtposition" Width="300px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">

                <td class="style2" style="width: 25px"><b>Application Type<font color="#FF0000" size="2"> *</font></b></td>

                <td style="width: 241px">
                    <asp:DropDownList ID="ddltype" runat="server">
                        <asp:ListItem>Promotion</asp:ListItem>
                        <asp:ListItem>Rotation</asp:ListItem>
                        <asp:ListItem>Mutation</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                <td class="style2" style="width: 25px">
                    <b>Date</b><span style="color: red"><b>*</b></span>
                </td>
                <td style="width: 241px">
                    <asp:TextBox ID="txtDateApp" runat="server" CssClass="Txt" MaxLength="50"
                        Width="100px"></asp:TextBox>
                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                        TargetControlID="txtDateApp" />

                </td>

            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

