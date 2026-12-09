<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="TransportAllowance_View.aspx.vb" Inherits="IBS.TransportAllowance_View" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <h2>
        Parameter - Transport Allowance - View</h2>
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
        <table width="100%">
            <tr style="vertical-align: middle">
               
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>Transport Allowance Code</b>
                </td>
                
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>Transport Allowance Name</b>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle">
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtCodeSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    </b>
                </td>
                <td width="250px" valign="bottom" style="height: 30px">
                    <b>
                    <asp:TextBox ID="txtNameSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    </b>
                </td>
            </tr>
            <tr>
            <td>
                &nbsp;</td>
            </tr>
           
            <tr style="height: 30px; vertical-align: middle;">
                <td colspan="2">
                    <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                    &nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="btnNew" CssClass="Btn" Text="Create New" Visible="True" runat="server" />
                </td>
                <td>
                  <br />
                    <br />
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" />
                    <br />
                    <br />
                </td>
            </tr>
        </table>
    </fieldset>
    <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowSorting="True"
            AutoGenerateColumns="False" DataKeyNames="Allowancecode" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>

                
                <asp:BoundField DataField="Allowancecode" HeaderText="Transport Allowance Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Allowancecode" >
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>
                <asp:BoundField DataField="Allowancename" HeaderText="Transport Allowance Name" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="Allowancename" >
                <ItemStyle CssClass="GvItem" Width="300px" />
                </asp:BoundField>
                <asp:BoundField DataField="TransportAllowance" HeaderText="Transport Allowance Value"   
                    SortExpression="TransportAllowance" DataFormatString="{0:n}" />
                  <asp:BoundField DataField="Pk_TransportAllowance" HeaderText="Pk" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Pk_TransportAllowance" Visible="false">
                <ItemStyle CssClass="GvItem" Width="100px" />
                </asp:BoundField>
                <%-- <asp:BoundField DataField="Name_Branch" HeaderText="Branch" 
                        ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                        SortExpression="Name_Branch" Visible = "false" />
                    <asp:BoundField DataField="Name_Position" HeaderText="Position" 
                        ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                        SortExpression="Name_Position" Visible = "false" />--%>
                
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
                
            </Columns>
        </asp:GridView>
         </ContentTemplate>
    </asp:UpdatePanel>
        <br />
        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
            <ContentTemplate>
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
            </ContentTemplate>
        </asp:UpdatePanel>
    
</asp:Content>

