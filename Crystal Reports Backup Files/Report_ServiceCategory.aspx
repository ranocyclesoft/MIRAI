<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_ServiceCategory.aspx.vb" Inherits="IBS.Report_ServiceCategoryy" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register assembly="DevExpress.XtraReports.v11.1.Web, Version=11.1.5.0, Culture=neutral, PublicKeyToken=b88d1754d700e49a" namespace="DevExpress.XtraReports.Web" tagprefix="dx" %>
<%@ Register assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function OpenPopupItemType(ctrl1, ctrl2) {
            window.open("PopUp/PopItemType.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemTypeValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            //document.getElementById(ctrl3).value = val3;
        }

    </script>

<h2>Service Report Category</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
        <table width="100%">
             <tr>
                    <%--<td style="width: 65px; height: 32px">
                        <asp:Label ID="lblStartDate" runat="server" CssClass="LblNoWidth" Text="Month" Width="98px" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="height: 32px; width: 11px;">:</td>
                    <td style="height: 32px; width: 269px;">
                        &nbsp<asp:DropDownList ID="ddlMonth" runat="server" Width="161px" Height="27px">
                    <asp:ListItem Value="1">January</asp:ListItem>
                    <asp:ListItem Value="2">February</asp:ListItem>
                    <asp:ListItem Value="3">March</asp:ListItem>
                    <asp:ListItem Value="4">April</asp:ListItem>
                    <asp:ListItem Value="5">May</asp:ListItem>
                    <asp:ListItem Value="6">June</asp:ListItem>
                    <asp:ListItem Value="7">July</asp:ListItem>
                    <asp:ListItem Value="8">August</asp:ListItem>
                    <asp:ListItem Value="9">September</asp:ListItem>
                    <asp:ListItem Value="10">October</asp:ListItem>
                    <asp:ListItem Value="11">November</asp:ListItem>
                    <asp:ListItem Value="12">December</asp:ListItem>
                   
                    </asp:DropDownList>
                </td>--%>

                 <%--<td style="width: 143px" class="style1">
                                <b>Category<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                             <asp:HiddenField ID="hfItemCat" runat="server" />
                             <asp:TextBox ID="txtitemcat" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                             <asp:Button ID="btnBrowseItemCat" runat="server" Text="..."  CssClass="Btn" />
                                <<asp:Label ID="lblName" runat="server"></asp:Label>
                            </td>--%>
        </tr>
        <tr>
            <td style="width: 65px; height: 32px">
                        <asp:Label ID="lblEndDate" runat="server" CssClass="LblNoWidth" Text="Year" Font-Bold="true"></asp:Label>
                    </td>
                    <td style="height: 32px; width: 11px;">:</td>
                    <td style="height: 32px; width: 269px;">&nbsp<asp:DropDownList ID="DDLYears" runat="server" CssClass="comboBox" 
                        Width="161px" Height="27px">
                        <asp:ListItem Value="0">--Pilih--</asp:ListItem>
                            </asp:DropDownList>
                </td>
           
        </tr>
                        

              <%--  <td style="width: 143px" class="style1">
                                <b>Sub Category<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td>
                             <asp:HiddenField ID="hfsubcat" runat="server" />
                             <asp:TextBox ID="txtsubcat" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                             <asp:Button ID="btnBrowseSubCat" runat="server" Text="..."  CssClass="Btn" />
                                <asp:Label ID="lblName" runat="server"></asp:Label>
                            </td>--%>
            <%--<tr>
                <td style="width: 143px" class="style1">
                                <b>Item Category Name</b>
                            </td>
                <td>
                    <asp:TextBox ID="txtname" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>--%>
  <%--<tr style="vertical-align: middle;">
<td class="style3" style="width: 107px; height: 30px;">
<b>Month<font color="#FF0000" size="2">*</font></b>
</td>
                <td valign="bottom" style="height: 30px; width: 238px;">
                    <asp:DropDownList ID="DDLMonth" runat="server" CssClass="comboBox" 
                        Width="136px">
                        <asp:ListItem Value="0">--Pilih--</asp:ListItem>
                        <asp:ListItem Value="1">Januari</asp:ListItem>
                        <asp:ListItem Value="2">Februari</asp:ListItem>
                        <asp:ListItem Value="3">Maret</asp:ListItem>
                        <asp:ListItem Value="4">April</asp:ListItem>
                        <asp:ListItem Value="5">Mei</asp:ListItem>
                        <asp:ListItem Value="6">Juni</asp:ListItem>
                        <asp:ListItem Value="7">Juli</asp:ListItem>
                        <asp:ListItem Value="8">Agustus</asp:ListItem>
                        <asp:ListItem Value="9">September</asp:ListItem>
                        <asp:ListItem Value="10">Oktober</asp:ListItem>
                        <asp:ListItem Value="11">November</asp:ListItem>
                        <asp:ListItem Value="12">Desember</asp:ListItem>
                            </asp:DropDownList>
                </td>
                <td valign="bottom" style="height: 30px; width: 8px;">
                    &nbsp;
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>
            <tr style="vertical-align: middle;">
<td class="style1" style="width: 107px; height: 30px;">
<b>Year<font color="#FF0000" size="2">*</font></b>
</td>
                <td valign="bottom" style="height: 30px; width: 238px;">
                    <asp:DropDownList ID="DDLYears" runat="server" CssClass="comboBox" 
                        Width="136px">
                        <asp:ListItem Value="0">--Pilih--</asp:ListItem>
                            </asp:DropDownList>
                </td>
                <td valign="bottom" style="height: 30px; width: 8px;">
                    &nbsp;
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>  --%>             
                <tr style="height: 30px; vertical-align: middle;">
<td colspan="2">
<asp:Button ID="btnGenerate" CssClass="Btn" Text="View Report" runat="server" Width="107px" />
</td>
</tr>
</table>

<hr />
  <div>
    
      <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true" />
    
    </div>

</asp:Content>
