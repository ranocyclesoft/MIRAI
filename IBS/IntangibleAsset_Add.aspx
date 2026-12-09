<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="IntangibleAsset_Add.aspx.vb" Inherits="IBS.IntangibleAsset_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <script type="text/javascript">


        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupCOA(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCOAValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl3, '');
        }

    </script>


    <h2>Finance & Accounting - Intangible Asset - New</h2>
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
                <td width="150px"><b>Intangible Asset Code</b></td>
                  <td>
                      <asp:Label ID="lblIntangibleAssetCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>                       
                        </td>
            </tr>

             <tr style="vertical-align:middle;">

                <td style="width: 185px; height: 30px;">
                            <b>Intangible Asset Date</b>
                        </td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>
         
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Intangible Asset Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtIntangibleAssetName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Month<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtIntangibleAssetMonth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" 
                                runat="server" FilterType="Numbers" TargetControlID="txtIntangibleAssetMonth" />
                &nbsp;Month</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px"  rows="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            
             <tr>
                <td>
                            <b> Closing </b>
                        </td>
                        <td style="width: 582px">
                            <asp:RadioButtonList ID="RdbClosing" runat="server" Height="24px"  enabled ="false"
                                RepeatDirection="Horizontal" Width="171px">
                                <asp:ListItem>Yes</asp:ListItem>
                                <asp:ListItem Selected="True">No</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
            
        </table>
    </fieldset>

    <br />

                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Intangible Asset Detail Name <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtIntangibleAssetDetailName" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Quantity <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtQuantity" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtQuantity" />
                </td>
            </tr>
                               
                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Quantity <font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomQuantity" runat="server" />
                            <asp:TextBox ID="txtUomQuantity" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomQuantity" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                           <tr style="height:30px;vertical-align:middle;">
                <td style="width: 256px" class="style1"><b>COA Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCOADetail" runat="server" />
                            <asp:TextBox ID="txtCOADetail" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCOADetail" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>COA Name</b></td>
                <td><asp:TextBox ID="txtCOADetailName" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox></td>
            </tr>

                        
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Price <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtPrice" MaxLength="50" Width="200px" runat="server" CssClass="Txt" autopostback="true"></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="ftbPrice" runat="server" TargetControlID="txtPrice" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>

<tr style="height: 30px; vertical-align: middle;">
                    <td width="25%">
                    </td>
                    <td width="75%" colspan="3">
                        <asp:Button ID="btnAddIntangibleDetail" runat="server" Text="Add Intangible Asset Detail" CssClass="Btn" />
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
                                                                
                
                                <asp:TemplateField HeaderText="Intangible Asset Detail Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIntangibleAssetDetailName" runat="server" Text='<%# Bind("IntangibleAssetDetailName") %>'></asp:Label>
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

                <asp:TemplateField HeaderText="Uom Quantity" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomQuantity" runat="server" Value='<%# Eval("Fk_UomQuantity") %>'  />
                                        <asp:Label ID="lblUomQuantity" runat="server" Text='<%# Bind("UomQuantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="COA Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfCOADetail" runat="server" Value='<%# Eval("Fk_MsCOA") %>'  />
                                        <asp:Label ID="lblCOADetail" runat="server" Text='<%# Bind("COACode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="COA Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCOADetailName" runat="server" Text='<%# Bind("COAName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrice" runat="server" Text='<%# Bind("Price") %>'></asp:Label>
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

     <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial" id ="TotalPrice" runat="server" visible="false">
                <td style="width: 110px" class="style2"><b>Total Price :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalPrice" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>        

    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
