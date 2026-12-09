<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="AssetMutation_View.aspx.vb" Inherits="IBS.AssetMutation_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


<h2>Finance & Accounting - Asset Mutation -  View</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Search Criteria</legend>
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="bottom"><b>Mutation Code</b></td>
                <td width="250px" valign="bottom"><b>Date Start</b></td>
                <td width="250px" valign="bottom"><b>Date End</b></td>
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="top"><asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top"><asp:TextBox ID="txtDateStartSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateStartSearch" />
                </td>
                <td width="250px" valign="top"><asp:TextBox ID="txtDateEndSearch" MaxLength="100" CssClass="Txt" runat="server"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDateEndSearch" />
                </td>
               
                <td>&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td >&nbsp;</td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" runat="server" />
                </td>
                <td>
                  <br />
                    <br />
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" visible ="false"/>
                    <br />
                    <br />
                </td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
                 <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Pk_TrAssetMutation" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="Code_AssetMutation" SortExpression="Code_AssetMutation" 
                            HeaderText="Mutation Code" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="AssetRegistrationName" SortExpression="AssetRegistrationName" 
                            HeaderText="FA Name" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>                       
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="Date_AssetMutation" SortExpression="Date_AssetMutation" 
                            HeaderText="Mutation Date" DataFormatString="{0:dd-MMM-yyyy}"> 
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>                     
                         <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="SourcePlant" SortExpression="SourcePlant" 
                            HeaderText="Source Plant" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>                     
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="DestinationPlant" SortExpression="DestinationPlant" 
                            HeaderText="Destination Plant" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="SendDate_AssetMutation" SortExpression="SendDate_AssetMutation" 
                            HeaderText="Send Date" DataFormatString="{0:dd-MMM-yyyy}"> 
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="ReceiveDate_AssetMutation" SortExpression="ReceiveDate_AssetMutation" 
                            HeaderText="Received Date" DataFormatString="{0:dd-MMM-yyyy}"> 
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>                  
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="Status_AssetMutation" SortExpression="Status_AssetMutation" 
                            HeaderText="Status" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                            DataField="ApprovalStatus_AssetMutation" SortExpression="ApprovalStatus_AssetMutation" 
                            HeaderText="Approval Status" >
                        <ItemStyle CssClass="GvItem" Width="100px" />
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" 
                            DataField="ApprovalRemarks_AssetMutation" SortExpression="ApprovalStatusRemarks_AssetMutation" 
                            HeaderText="Approval Remarks" >
                        <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:BoundField>
                      

                    <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" >
                        <ControlStyle Width="24px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" >
                        <ControlStyle Width="35px" />
                        <ItemStyle HorizontalAlign="Center" />
                        </asp:CommandField>
                    
                    <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Button ID="btnSend" runat="server" Font-Size="Smaller" Height="23px" Text="Send" autopostback ="true"
                                                    CommandArgument='<%# Eval("Pk_TrAssetMutation") %>'
                                                    Width="75px" ToolTip="Send" OnClick="btnSend_Click"/>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="2%" Wrap="False" />
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="2%" Wrap="False" />
                                        </asp:TemplateField>                                            
                                           <asp:TemplateField>
                                            <ItemTemplate>
                                                <asp:Button ID="btnReceive" runat="server" Height="23px" Font-Size="Smaller" Width="85px" Text="Receive" autopostback ="true"
                                                    CommandArgument='<%# Eval("Pk_TrAssetMutation") %>'
                                                     ToolTip="Receive" OnClick="btnReceive_Click"/>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Top" Width="2%" Wrap="False" />
                                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="2%" Wrap="False" />
                                        </asp:TemplateField>
                    
                    </Columns>
                </asp:GridView>
                <table>
                    <tr align="right">
                        <td><asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" /></td>
                        <td><asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" /></td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="Label"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td><asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" /></td>
                        <td><asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" /></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

</asp:Content>
