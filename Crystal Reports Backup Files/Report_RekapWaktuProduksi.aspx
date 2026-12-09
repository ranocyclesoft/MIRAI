<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Report_RekapWaktuProduksi.aspx.vb" Inherits="IBS.Report_RekapWaktuProduksi" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.2000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

     <script type="text/javascript">
         function OpenPopupItemTypeforItem(ctrl1, ctrl2) {
             window.open("PopUp/PopItemTypeforItem.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
             return false;
         }

         function getItemTypeforItemValue(ctrl1, ctrl2, val1, val2) {
             document.getElementById(ctrl1).value = val1;
             document.getElementById(ctrl2).value = val2;
         }


         function OpenPopupItemCodeSearch(ctrl1, ctrl2) {
             window.open("PopUp/PopItemCodeSearch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
             return false;
         }

         function getItemCodeSearchValue(ctrl1, ctrl2, val1, val2) {
             document.getElementById(ctrl1).value = val1;
             document.getElementById(ctrl2).value = val2;
         }

         function OpenPopupMachineCodeSearch(ctrl1, ctrl2) {
            window.open("PopUp/PopMachineCodeSearch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

         function getMachineCodeSearchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
   
    </script> 

    <h2>Report - Production Time Recap</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
    <legend>Report Parameters</legend>
          <br />
    <table width="50%">
             <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 250px">
                    <b>Production Actual Start Date</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Production Actual End Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 250px">
                    <asp:TextBox ID="txtActualStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtActualStartDate" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtActualEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtActualEndDate" />
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 250px">
                    <b>FG Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Machine Code</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 250px">
                     <asp:HiddenField ID="hfItemCode" runat="server" />
                    <asp:TextBox ID="txtItemCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowseItemCode" runat="server" Text="..." CssClass="Btn" />
                </td>
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfMachine" runat="server" />
                    <asp:TextBox ID="txtMachineCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnBrowseMachineCode" runat="server" Text="..." CssClass="Btn" />
                </td>
                
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td valign="bottom" style="width: 250px">
                    <b>Process</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Result</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td valign="top" style="width: 250px">
                     &nbsp<asp:DropDownList ID="ddlProcess" runat="server" Width="191px" Height="30px">
                    <asp:ListItem >All</asp:ListItem>
                    <asp:ListItem >P1</asp:ListItem>
                    <asp:ListItem >P2</asp:ListItem>
                    <asp:ListItem >P3</asp:ListItem>
                    <asp:ListItem >P4</asp:ListItem>
                    <asp:ListItem >P5</asp:ListItem>
                   
                    </asp:DropDownList>
                </td>
                <td width="250px" valign="top">
                  
                    &nbsp<asp:DropDownList ID="ddlProgress" runat="server" Width="191px" Height="30px">
                    <asp:ListItem >All</asp:ListItem>
                    <asp:ListItem >Production Actual Lebih Cepat</asp:ListItem>
                    <asp:ListItem >Production Plan Lebih Cepat</asp:ListItem>
                                      
                    </asp:DropDownList>
                </td>
                
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                
                <td valign="bottom" style="width: 250px">
                    <b>Category</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
               
                  <td valign="top" style="width: 250px">
                    <asp:HiddenField ID="hfCategory" runat="server" />
                    <asp:TextBox ID="txtCategory" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnCategory" runat="server" Text="..." CssClass="Btn"/>
                </td>
                
            </tr>
            
            <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 250px">
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2" align="right">
                    <asp:Button ID="btnViewReport" CssClass="Btn" Text="View Report" runat="server" />
                    

                </td>
               
            </tr>
        </table>
    </fieldset> 
    <br />    <fieldset>
        <legend>Report View</legend>
       <CR:CrystalReportViewer ID="CrystalReportViewer1" runat="server" AutoDataBind="true"
                         DisplayPage="true" DisplayToolbar="True" HasCrystalLogo="False" HasSearchButton="False"
                        HasToggleGroupTreeButton="False" ReuseParameterValuesOnRefresh="true" ToolPanelView="None"  />
    </fieldset>
</asp:Content>
