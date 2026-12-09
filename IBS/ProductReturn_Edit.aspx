<%@ Page 
    Language="vb" 
    AutoEventWireup="false" 
    CodeBehind="ProductReturn_Edit.aspx.vb" 
    Inherits="IBS.ProductReturn_Edit"  
    MasterPageFile="~/MasterPage.Master"
    MaintainScrollPositionOnPostback="true"%>

<%@ Register 
    Assembly="AjaxControlToolkit" 
    Namespace="AjaxControlToolkit" 
    TagPrefix="ajaxToolkit" %>

<%@ Register 
    Assembly="TimePicker" 
    Namespace="MKB.TimePicker" 
    TagPrefix="cc1"%>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
          function getValue()
        {
            if ($('#<%=rbIsInsertAllItem.ClientID %> input[type=radio]:checked').val() == "Yes")
            {
                $("#hide1").hide();
                $("#hide2").hide();
                $("#hide3").hide();
                $("#hide4").hide();
            }
            else
            {
                $("#hide1").show();
                $("#hide2").show();
                $("#hide3").show();
                $("#hide4").show();
            }
          }

        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }

        function OpenPopPurchaseOrder(ctrl1, ctrl2) {
            window.open("PopUp/PopPurchaseOrder.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchaseOrderValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }

        function OpenPopPurchasePart(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
            window.open("PopUp/PopPurchasePartProdReturn.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5,
                "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPurchasePartProductReturnValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
        }
    </script>

    <h2>Delivery - Product Return - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />

    <fieldset>
         <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Product Return Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:Label ID="lblProductReturnCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Product Return Date<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                   <asp:TextBox ID="txtProductReturnDate" Width="240px" runat="server" CssClass="Txt"></asp:TextBox>
                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtProductReturnDate" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Return Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtReturnCode" Width="240px"  runat="server" CssClass="Txt" AutoPostBack="false" ReadOnly="false"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Supplier<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfSupplier" runat="server" />
                    <asp:TextBox ID="txtSupplier" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtSupplier_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowseSupplier" runat="server" Text="..." CssClass="Btn" Enabled="True"/>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Description</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescription" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ReadOnly="false"></asp:TextBox>
                </td>
            </tr>

        </table>
    </fieldset>
    <br />

    <fieldset>
        <legend>Detail Sales Return</legend>
        <table width="100%">

            <tr style="height:30px;vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Select Purchase Order<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfPurchaseOrderHeader" runat="server" />
                    <asp:TextBox ID="txtPurchaseOrderCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtPurchaseOrderCode_TextChanged"></asp:TextBox>
                    <asp:Button ID="btnBrowsePurchaseOrderHeader" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>

                <td style="height: 30px; width: 143px;">
                    &nbsp
                </td>
                <td style="height: 30px">
                    &nbsp;
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;">
                    <b>Description Purchase Order</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescriptionPO" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ReadOnly="true"></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="50px"><b>Do You Want To Insert All Items?<font color="#FF0000" size="2"></font></b></td>
                <td>
                    <asp:RadioButtonList runat="server" ID ="rbIsInsertAllItem" RepeatDirection="Horizontal" AutoPostBack="false">
                        <asp:ListItem Text=" No"  Value="No"></asp:ListItem>
                        <asp:ListItem Text=" Yes" Value="Yes"></asp:ListItem>
                    </asp:RadioButtonList>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hide1">
                <td style="height: 30px; width: 197px;">
                    <b>Select Purchase Part<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:HiddenField ID="hfPurchaseOrderDetail" runat="server" />
                    <asp:HiddenField ID="hfPurchasePart" runat="server" />
                    <asp:TextBox ID="txtPurchasePartName" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                    <asp:Button ID="btnBrowsePurchaseOrderDetail" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hide2">
                <td style="height: 30px; width: 197px;">
                    <b>Purchase Part Code<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtPurchasePartCode" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;" id="hide3">
                <td style="height: 30px; width: 197px;">
                    <b>Quantity Return<font color="#FF0000" size="2"> * </font></b>
                </td>
                <td style="height: 30px; width: 447px;">
                    <asp:TextBox ID="txtQuantity" Width="200px"  runat="server" CssClass="Txt" AutoPostBack="false" ></asp:TextBox>
                </td>
            </tr>

            <tr style="vertical-align:middle;" id="hide4">
                <td style="height: 30px; width: 197px;">
                    <b>Description Detail</b>
                </td>
                <td style="height: 30px; width: 447px; margin-left: 40px;">
                    <asp:TextBox ID="txtDescriptionDetail" Width="239px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="74px" ></asp:TextBox>
                </td>
            </tr>

            <tr><td></td></tr>
            <tr>
                <td>
                    <asp:Button ID="btnAddDetail" runat="server" Text="Add Items" CssClass="Btn" />
                </td>
            </tr>
        </table>
        <br />

        <legend id="ItemList" runat="server">List Of Product Return</legend>
        <asp:GridView ID="gvDetail" runat="server" 
            Width="100%" 
            ShowFooter="True" 
            AutoGenerateColumns="False" 
            HorizontalAlign="Center" 
            EmptyDataText="No Data Seleted"
            OnRowEditing="gvDetail_RowEditing" 
            OnRowUpdating="gvDetail_RowUpdating"
            OnRowCancelingEdit="gvDetail_RowCancelingEdit" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />

            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Purchase Order Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfPurchaseOrderHeader" runat="server" Value='<%# Eval("Fk_TrPurchaseOrderHeader") %>'/>
                        <asp:Label ID="lblPurchaseOrderCode" runat="server" Text='<%# Bind("PurchaseOrderCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description PO" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblDescriptionDetailPO" runat="server" Text='<%# Bind("DescriptionDetailPO") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Purchase Part Name" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:HiddenField ID="hfPurchaseOrderDetail" runat="server" Value='<%# Eval("Fk_TrPurchaseOrderDetail") %>'/>
                        <asp:HiddenField ID="hfPurchasePart" runat="server" Value='<%# Eval("Fk_MsPurchasePart") %>'/>
                        <asp:Label ID="lblPurchasePartName" runat="server" Text='<%# Bind("PurchasePartName") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Purchase Part Code" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblPurchasePartCode" runat="server" Text='<%# Bind("PurchasePartCode") %>'></asp:Label>
                    </ItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Quantity Return" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtQuantityEdit" Width="95%" runat="server" Text='<%# Eval("Quantity") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="Description Detail Return" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblDescriptionDetail" runat="server" Text='<%# Bind("DescriptionDetail") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtDescriptionDetailEdit" Width="95%" runat="server" Text='<%# Eval("DescriptionDetail") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>

                 <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <EditItemTemplate>
                        <asp:LinkButton ID="lbUpdate" runat="server" CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                            <asp:LinkButton ID="lbCancel" runat="server" CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                    </EditItemTemplate>
                      
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                    </ItemTemplate>
                     <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="80px" />
                </asp:TemplateField>


                <asp:TemplateField FooterStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="30px">
                    <ItemTemplate>
                        <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="True" CommandName="Delete" Text="Delete"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>

    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>