<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Tooling_Add.aspx.vb" Inherits="IBS.Tooling_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">

        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
        }

        function OpenPopupItemTooling(ctrl1, ctrl2, ctrl3, ctrl4) {
            window.open("PopUp/PopItemTooling.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getItemToolingValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
        }

        function OpenPopupMachine(ctrl1, ctrl2) {
            window.open("PopUp/PopMachine.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getMachineValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        </script>

    <h2>Parameter - Tooling - New</h2>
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

                <td style="width: 150px"><b>Tooling Code</b></td>
                <td>
                            <asp:Label ID="lblToolingCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            
            <tr style="vertical-align:middle;">
                <td style="width: 150px"><b>Tooling Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtToolingName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                </td>
            </tr>

<%--             <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tooling Type</b>&nbsp;
                            </td>
                           <td colspan="1">
                            <asp:RadioButtonList ID="rdbToolingMaleFemale" runat="server" RepeatColumns="3" 
                                Width="265px">
                                <asp:ListItem Value="Male" Selected="True">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>

          --%>

            <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;"><b>Tooling Date</b></td>
                <td style="height: 30px">
                      <asp:Label ID="lblToolingDate" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tooling Type</b>&nbsp;
                            </td>
                 <td style="width: 920px">
                                <asp:DropDownList ID="ddlToolingType" runat="server" CssClass="comboBox"  AutoPostBack ="true"
                                    Width="190px">
                                    <asp:ListItem Value="New Model">New Model</asp:ListItem>
                                    <asp:ListItem Value="Repair">Repair</asp:ListItem>
                                    <asp:ListItem Value="Edit">Edit</asp:ListItem>
                                    <asp:ListItem Value="Discontinue">Discontinue</asp:ListItem>                              
                                </asp:DropDownList>
                            </td>
                            </tr>

               <tr style="vertical-align:middle;">
                <td style="width: 150px"><b>Cavity <font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCavity" Width="75px"  runat="server" CssClass="Txt" ></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" TargetControlID="txtCavity" />
                &nbsp;Cavity</td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Category</b>
                            </td>
                           <td colspan="1">
                            <asp:RadioButtonList ID="rdbCategory" runat="server" RepeatColumns="3" 
                                Width="265px">
                                <asp:ListItem Value="TX" Selected="True">TX</asp:ListItem>
                                <asp:ListItem Value="TO">TO</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>

         

             <tr style="height:30px;vertical-align:middle ">
        <td style="width: 150px">
                                <b>FG Code</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfItemCode" runat="server" />
                                <asp:TextBox ID="txtItemCode" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                                <asp:Button ID="btnBrowseItemCode" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>

            <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;" class="style1"><b>FG Name</b></td>
                    <td style="height: 30px"><asp:TextBox ID="txtItemName" Width="400px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

                <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;" class="style1"><b>FG Category</b></td>
                    <td style="height: 30px"><asp:TextBox ID="txtItemCategory" Width="400px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px" class="style1"><b>Part Number</b></td>
                    <td><asp:TextBox ID="txtPartNumber" Width="400px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

              <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>Customer Code</b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfCustomerCode" runat="server" />
                            <asp:TextBox ID="txtCustomerCode" runat="server" CssClass="Txt" Width="400px"></asp:TextBox>
                            <asp:Button ID="btnBrowseCustomer" runat="server" CssClass="Btn" Text="..." />
                        </td></tr>
            <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>Customer Name</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCustomerName" runat="server" CssClass="Txt" enabled="False" Width="400px"></asp:TextBox>
                        </td>
                    </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Start Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtStartDate" Width="150px"  runat="server" CssClass="Txt" ></asp:TextBox>
                <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtStartDate" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Finish Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtFinishDate" Width="150px"  runat="server" CssClass="Txt" ></asp:TextBox>
                <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtFinishDate" />
                </td>
            </tr>

<%--            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" />
                            <asp:TextBox ID="txtMachine" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="BtnBrowseMachine" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

         
           
             <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtDimensionLength" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>        
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtDimensionWidth" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtDimensionHeight" Width="50px"  runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" TargetControlID="txtDimensionLength" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" TargetControlID="txtDimensionWidth" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" TargetControlID="txtDimensionHeight" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                </td>
            </tr>
            
             <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>UOM Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDimension" runat="server" />
                            <asp:TextBox ID="txtUomDimension" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDimension" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>


            </table>
    </fieldset>
    <br />

         
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Item Name<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px"><asp:TextBox ID="txtToolingDetailName" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
                              <%-- <tr style="height:30px;vertical-align:middle;">
                <td style="width: 390px"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 669px"><asp:TextBox ID="txtDimension" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
                     
                      
                        <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>UOM Dimension <font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomDimension" runat="server" />
                            <asp:TextBox ID="txtUomDimension" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomDimension" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>


                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Total <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px"><asp:TextBox ID="txtTotal" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" 
                                runat="server" FilterType="Numbers" TargetControlID="txtTotal" />
                </td>
                            
                </tr>
                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>UOM Total <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px"> <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfUomTotal" runat="server" />
                            <asp:TextBox ID="txtUomTotal" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseUomTotal" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>

                        
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Description </b></td>
                <td style="width: 783px"><asp:TextBox ID="txtDescription" MaxLength="100" Width="600px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

<tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 150px">
                    </td>
                    <td colspan="3" style="width: 783px">
                        <asp:Button ID="btnAddToolingDetail" runat="server" Text="Add Tooling Detail" CssClass="Btn" />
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
                                                                
                
                                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblToolingDetailName" runat="server" Text='<%# Bind("ToolingDetailName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("Total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomTotal" runat="server" Value='<%# Eval("Fk_UomTotal") %>'  />
                                        <asp:Label ID="lblUomTotal" runat="server" Text='<%# Bind("UomTotal") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="350px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="350px"></ItemStyle>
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
