<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ManualJurnal_View.aspx.vb" Inherits="IBS.ManualJurnal_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
 <script type="text/javascript">
     function OpenPopupPlant(ctrl1, ctrl2) {
         window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
         return false;
     }
     function OpenPopupCOA(ctrl1, ctrl2, ctrl3) {
         window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
         return false;
     }

     function getBranchValue(ctrl1, ctrl2, val1, val2) {
         document.getElementById(ctrl1).value = val1;
         document.getElementById(ctrl2).value = val2;
         __doPostBack(ctrl2, '');
     }

     function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
         document.getElementById(ctrl1).value = val1;
         document.getElementById(ctrl2).value = val2;
     }

    </script> 
    <h2>
        Finance & Accounting - Manual Journal - View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="40%">
             <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Manual Journal Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Manual Journal Date</b>
                </td>
                
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtStartDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <%--<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtStartDate" />--%>
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEndDate" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtEndDate" />
                </td>
                
            </tr>
            <%--<tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Plant</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>COA</b>
                </td>
                
            </tr>--%>
            <%--<tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                     <asp:HiddenField ID="hfPlant" runat="server" />
                    <asp:TextBox ID="txtPlant" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                     <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                </td>
                <td width="250px" valign="top">
                    <asp:HiddenField ID="hfCOA" runat="server" />
                    <asp:TextBox ID="txtCOAName" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                    <asp:Button ID="btnBrowseCOA" runat="server" Text="..." CssClass="Btn"/>
                </td>
                
            </tr>--%>

         <%--   <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom">
                    <b>Purchase Request Code</b>
                </td>
                <td width="250px" valign="bottom">
                    <b>Status</b>
                </td>
                
            </tr>--%>
           <%-- <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtPRCode" CssClass="Txt" runat="server" Width="180px"></asp:TextBox>
                </td>
                <td width="250px" valign="top">
                     <asp:DropDownList ID="ddlStatus" runat="server">
                         <asp:ListItem> </asp:ListItem>
                         <asp:ListItem Value="0">Unclosed</asp:ListItem>
                         <asp:ListItem Value="1">Closed</asp:ListItem>

                            </asp:DropDownList>
                    
                </td>
                
            </tr>--%>
            
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    &nbsp;
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" Visible="True" runat="server" />

                </td>
               
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>List Of Data</legend>
        
        <asp:GridView ID="gvData" runat="server" AllowSorting="True" 
            AutoGenerateColumns="False" DataKeyNames="PK_GeneralJournalHeader" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>
                
                <asp:BoundField DataField="GeneralJournalCode" HeaderText="General Journal Code" ItemStyle-CssClass="GvItem"
                   ItemStyle-Width="100px"  SortExpression="GeneralJournalCode" >
                <ItemStyle CssClass="GvItem" Width="150px" />
                </asp:BoundField>

                <asp:BoundField DataField="GeneralJournalDate" HeaderText="General Journal Date" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="GeneralJournalDate" DataFormatString="{0:dd-MMM-yyyy}" >
                <ItemStyle CssClass="GvItem" Width="125px" />
                </asp:BoundField>

                <asp:BoundField DataField="BranchCode" HeaderText="Plant" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="250px" SortExpression="BranchCode" >
                <ItemStyle CssClass="GvItem" Width="250px" />
                </asp:BoundField>

                
                <asp:BoundField DataField="Remark" HeaderText="Description" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="250px" SortExpression="Remark" >
                <ItemStyle CssClass="GvItem" Width="400px" />
                </asp:BoundField>
               <asp:TemplateField HeaderText="Post" ItemStyle-Width = "73px"  ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkVisible"  runat="server" Checked ='<%# Bind("ispost") %>' />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" Width="73px" />
                            </asp:TemplateField>

                <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View" ItemStyle-Width="50px"
                    ShowSelectButton="true" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>

                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="50px"
                    ShowEditButton="true" >
                <ControlStyle Width="24px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>
                <asp:CommandField ControlStyle-Width="35px" DeleteText="Delete" ItemStyle-HorizontalAlign="Center"  ItemStyle-Width="50px"
                    ShowDeleteButton="true" >          
                <ControlStyle Width="35px" />
                <ItemStyle HorizontalAlign="Center" />
                </asp:CommandField>       
            </Columns>
        </asp:GridView>
       
        <br />
     
                <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" />
                        </td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" />
                        </td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" />
                        </td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" />
                        </td>
                    </tr>
                </table>
          
    </fieldset>
</asp:Content>
