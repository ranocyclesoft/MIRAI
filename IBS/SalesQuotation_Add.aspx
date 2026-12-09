<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="SalesQuotation_Add.aspx.vb" Inherits="IBS.SalesQuotation_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    
    <script type="text/javascript">
        function OpenPopupPurchasePart(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPurchasePart.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getPurchasePartValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }
   
    </script>
    <h2>Sales - Sales Quotation - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 171px"><b>Sales Quotation Code<font color="#FF0000" size="2"> *</font></b></td>
                <td colspan="3">
                            <asp:Label ID="txtPRCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>     
           
             

            <tr style="vertical-align:middle;">
                <td style="height: 30px;width:171px;"><b>Sales Quotation Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px" colspan="3"><asp:Label ID="txtPRDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Customer<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height:30px;" colspan ="3"><asp:HiddenField ID="hfCustomer" runat="server"/><asp:TextBox ID ="txtCustomer" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox> <asp:Button ID="btnBrowseCustomer" runat="server" Text="..." CssClass="Btn" /></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Delivery Address<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height:30px;" colspan ="3"><asp:HiddenField ID="hfAddress" runat="server"/><asp:TextBox ID ="txtAddress" Width="300px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox> <asp:Button ID="btnBrowseAddress" runat="server" Text="..." CssClass="Btn" /></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Contact<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height:30px;"><asp:HiddenField ID="hfContact" runat="server"/><asp:TextBox ID ="txtContact" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox> <asp:Button ID="btnBrowseContact" runat="server" Text="..." CssClass="Btn" /></td>
                <td style="height:30px; width:197px;"><b>Format Print<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height:30px;">
                    <asp:DropDownList ID="cboPrintTemplate" Width="100px" runat="server" CssClass="dropdown-style">
                        <asp:ListItem>Type 1</asp:ListItem>
                        <asp:ListItem>Type 2</asp:ListItem>
                        <asp:ListItem>Type 3</asp:ListItem>
                        <asp:ListItem>Type 4</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Project</b></td>
                <td style="height:30px" colspan ="3"><asp:TextBox ID="txtProjectCode" runat="server" CssClass="Txt"></asp:TextBox><asp:TextBox ID ="txtProjectName" runat="server" Width="200px"></asp:TextBox></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Item<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height:30px;" colspan="3"><asp:HiddenField ID="hfItem" runat="server"/><asp:TextBox ID ="txtItem" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox> <asp:Button ID="btnBrowseItem" runat="server" Text="..." CssClass="Btn" /></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Density<font color="#FF0000" size="2"> *</font></b></td>
                
                <td style="height:30px; width:197px;"><b>Weight<font color="#FF0000" size="2"> *</font></b></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height:30px;width:171px;"><b>Quotation Template</b></td>
                <td style="height:30px;" colspan="3"><asp:HiddenField ID="hfQuotation" runat="server"/><asp:TextBox ID ="txtQuotation" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox> <asp:Button ID="btnBrowseQuotation" runat="server" Text="..." CssClass="Btn" /></td>
            </tr>
            <tr style="vertical-align:middle;">
                 <td style="height:30px;width:171px;"><b>Payment Term<font color="#FF0000" size="2"> *</font></b></td>
                 <td style="height:30px; width:197px;"><b>Term Days<font color="#FF0000" size="2"> *</font></b></td>
            
            </tr>
            <tr style="vertical-align:middle;">
                 <td style="height:30px;width:171px;"><b>Delivery Lead Time<font color="#FF0000" size="2"> *</font></b></td>
                 <td style="height:30px" colspan ="3">
                     <asp:TextBox ID="txtLeadTime" runat="server" CssClass="Txt"></asp:TextBox>
                     <asp:DropDownList ID="cboLeadTime" Width="100px" runat="server" CssClass="dropdown-style">
                        <asp:ListItem>Days</asp:ListItem>
                        <asp:ListItem>Weeks</asp:ListItem>
                        <asp:ListItem>Months</asp:ListItem>                    
                     </asp:DropDownList>
                </td>
            </tr>
            <tr style="vertical-align:middle;" >
                <td style="height: 30px;width:171px;"><b>Description</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:TextBox ID="txtDescription" Width="400px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox></td>
            </tr>
           </table>
        </fieldset>
        <br />

     <fieldset>
        <legend>Detail</legend>
        <br />
         <table width="80%">
         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Purchase Part Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPurchasePart" runat="server" />
                            <asp:TextBox ID="txtPurchasePartCode" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePP" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Purchase Part Name<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtPurchasePartName" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Quantity<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtQuantity" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtQuantity" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Needed Date<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtNeededDate" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtNeededDate" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>
                     <tr style="height:30px;vertical-align:middle;">
                <td style="width: 197px"><b>Description</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtDescriptionDetail" Width="400px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>
                            </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>
                        <tr>
                            <td colspan="2">

                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
                            </td>
                        </tr>
            </table>
         <br />
        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvItem_RowEditing" OnRowDeleting="gvItem_RowDeleting" 
            OnRowDataBound="gvItem_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="Purchase Part Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfPurchasePart" runat="server" Value='<%# Eval("Fk_MsPurchasePart") %>'  />
                                        <asp:Label ID="lblPurchasePartCode" runat="server" Text='<%# Bind("PurchasePartCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                
                                <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPurchasePartName" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Needed Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNeededDate" runat="server" Text='<%# Bind("NeededDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescriptionDetail" runat="server" Text='<%# Bind("DescriptionDetail") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

