<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="TemplateQuotation_View.aspx.vb" Inherits="IBS.TemplateQuotation_View" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    

    <h2>
        Parameter - Template Quotation - View</h2>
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
                    <b>Template Quotation Code</b>
                </td>
                <td width="250px" valign="bottom"><b>Template Quotation Name</b></td>
            </tr>
            <tr>
                <td>
                    <b>
                    <asp:TextBox ID="txtCodeSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox>
                    </b>
                </td>
                 <td>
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
                <td>
                </td>
             
            </tr>

              <tr>
            <td>
                &nbsp;</td>
            </tr>
        </table>
    </fieldset>

    

    <fieldset>
    <legend>List Of Data</legend>
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
        <asp:GridView ID="gvData" runat="server" AllowPaging="False" AllowSorting="true"
            AutoGenerateColumns="false" DataKeyNames="Pk_MsTemplateQuotation" EmptyDataText="No Data Available"
            HorizontalAlign="Center" PageSize="50" Width="100%">
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <PagerStyle CssClass="GvPager" />
            <Columns>

                
                <asp:BoundField DataField="TemplateQuotationCode" HeaderText="Template Quotation Code" ItemStyle-CssClass="GvItem"
                    ItemStyle-Width="300px" SortExpression="TemplateQuotationCode" />
                               
                <asp:BoundField DataField="TemplateQuotationName" HeaderText="Template Quotation Name" ItemStyle-CssClass="GvItem"
                  ItemStyle-Width="300px"   SortExpression="TemplateQuotationName" />               
                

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

