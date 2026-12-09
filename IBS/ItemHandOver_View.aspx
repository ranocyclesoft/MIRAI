<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ItemHandOver_View.aspx.vb" Inherits="IBS.ItemHandOver_View" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script>
        function OpenPopupDepartment(ctrl1, ctrl2) {
            window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>

    <h2>
        Transaction - Item Hand Over</h2>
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
                    <b>ItemHandOver Code</b>
                </td>
                <td width="100%" valign="bottom"><b>Department Name</b></td>
            </tr>
            <tr>
                <td>
                    <b>
                    <asp:TextBox ID="txtCodeSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    </b>
                </td>
                <td>
                <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                    <ContentTemplate>
                        <asp:HiddenField ID="hfDept" runat="server" />
                            <asp:TextBox ID="txtNameSearch" Width="297px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="BtnDept" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
                <td>
                  <br />
                    <br />
                </td>
                <td>
                </td>
                <td align="right">
                    <asp:Button ID="btnExport" CssClass="Btn" Text="Export" runat="server" Visible="False" />
                    <br />
                    <br />
                </td>
            </tr>
        </table>
    </fieldset>
    <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowPaging="False" AllowSorting="true"
            AutoGenerateColumns="false" DataKeyNames="ItemHandOvercode" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>

                
                <asp:BoundField DataField="ItemHandOvercode" HeaderText="ItemHandOver Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="ItemHandOvercode" />
                <asp:BoundField DataField="DepartmentName" HeaderText="Department Name" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="DepartmentName" />
                <asp:BoundField DataField="Description" HeaderText="Description" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="Description" />
                  <asp:BoundField DataField="Pk_MsItemHandOver" HeaderText="Pk" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="100px" SortExpression="Pk_MsItemHandOver" Visible="false"/>
                <%-- <asp:BoundField DataField="Name_Branch" HeaderText="Branch" 
                        ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                        SortExpression="Name_Branch" Visible = "false" />
                    <asp:BoundField DataField="Name_Position" HeaderText="Position" 
                        ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" 
                        SortExpression="Name_Position" Visible = "false" />--%>
                
                <asp:CommandField ControlStyle-Width="24px" ItemStyle-HorizontalAlign="Center" SelectText="View"
                    ShowSelectButton="true" />
                <asp:CommandField ControlStyle-Width="24px" EditText="Edit" ItemStyle-HorizontalAlign="Center"
                    ShowEditButton="true" />
                <asp:CommandField ControlStyle-Width="35px"  DeleteText="Delete" ItemStyle-HorizontalAlign="Center"
                    ShowDeleteButton="true" />
                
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
    </fieldset>
</asp:Content>

