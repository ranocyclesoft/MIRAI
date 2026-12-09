<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="MutationOut_Edit.aspx.vb" Inherits="IBS.MutationOut_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <%-- DM--%>
<script type="text/javascript">
    function OpenPopupWarehouseIn(ctrl1, ctrl2) {
        window.open("PopUp/PopWarehouseIn.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getWarehouseInValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }

    function OpenPopupWarehouse(ctrl1, ctrl2) {
        window.open("PopUp/PopWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getWarehouseGroupValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
    }

    function OpenPopupWarehouseMutationOut(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7) {
        window.open("PopUp/PopWarehouseMutationOut.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }
    function getWarehouseMutationOutValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, val1, val2, val3, val4, val5, val6, val7) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        document.getElementById(ctrl4).value = val4;
        document.getElementById(ctrl5).value = val5;
        document.getElementById(ctrl6).value = val6;
        document.getElementById(ctrl7).value = val7;
        __doPostBack(ctrl7, '');
    }

    function OpenPopupRackWarehouse(ctrl1, ctrl2) {
        window.open("PopUp/PopRackWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getRackWarehouseValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }

        </script>
    <h2>Warehouse - Mutation Out - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
     <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Mutation Code</b></td>
                <td>
                            <asp:Label ID="lblMutationInOutCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 250px;"><b>Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

                    <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Plant </b></td>
             <td style="height: 30px"><asp:HiddenField ID="hfPlantName" runat="server" /><asp:Label ID="txtPlantName" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td> 
            </tr>

           
                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>Source Warehouse</b></td>
                <td style="width: 79%; height: 32px;">
                      <asp:HiddenField ID="hfSourceWarehouse" runat="server" />
                    <asp:Label ID="lblSourceWarehouse" CssClass="LblNoWidth" runat="server" Width="180px">[Source Warehouse]</asp:Label>
                </td>
            </tr>
 

             <tr style="height:30px;vertical-align:middle ">
        <td style="width: 250px">
                                <b>Destination Warehouse</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfDestinationWarehouse" runat="server" />
                                 <asp:Label ID="lblDestinationWarehouse" CssClass="LblNoWidth" runat="server" Width="180px">[Destination Warehouse]</asp:Label>
                              <%--  <asp:Button ID="btnBrowseDestinationWarehouse" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
        </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Rack<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                   
                            <asp:HiddenField ID="hfRack" runat="server" />
                            <asp:TextBox ID="txtRack" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseRack" runat="server" Text="..." CssClass="Btn" />
                      
                </td>
            </tr>

               <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Description<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px" textmode="MultiLine" runat="server" CssClass="Txt" height="72px"></asp:TextBox></td>
            </tr>

            </table>
    </fieldset>
    <br />

         
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">

                     <tr style="height:30px;vertical-align:middle ">
        <td style="width: 250px">
                                <b>Stock Code<font color="#FF0000" size="2"> *</font></b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfStockCode" runat="server" />
                                <asp:TextBox ID="txtStockCode" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                                <asp:Button ID="btnBrowseStockCode" runat="server" Text="..." 
                        CssClass="Btn" />
                            </td>
        </tr>

            <tr style="vertical-align:middle;">
                <td style="width: 250px; height: 30px;" class="style1"><b>Stock Name</b></td>
                    <td style="height: 30px"><asp:TextBox ID="txtStockName" Width="400px" Enabled="false"
                            runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>

                             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>Stock Quantity</b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblStockQuantity" CssClass="LblNoWidth" runat="server" Width="180px">[Quantity]</asp:Label>
                </td>
            </tr>

                        <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Quantity <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px"><asp:TextBox ID="txtQuantity" MaxLength="50" Width="75px" runat="server" CssClass="Txt" Autopostback="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" 
                                runat="server" FilterType="Numbers" TargetControlID="txtQuantity" />
                </td>                   
                </tr>
 
                          <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>UOM</b></td>
                <td style="width: 79%; height: 32px;">
                      <asp:HiddenField ID="hfUom" runat="server" />
                    <asp:Label ID="lblUOM" CssClass="LblNoWidth" runat="server" Width="180px">[UOM]</asp:Label>
                </td>
            </tr>

                         <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>Value</b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblValue" CssClass="LblNoWidth" runat="server" Width="180px">[Value]</asp:Label>
                </td>
            </tr>

                          <tr style="vertical-align:middle;">
                <td style="width: 250px; height: 30px;"><b>Density <font color="#FF0000" size="2"> *</font></b></td>
                <td style="width: 783px; height: 30px;"><asp:TextBox ID="txtDensity" MaxLength="50" Width="75px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" 
                                runat="server" FilterType="Numbers" TargetControlID="txtDensity" />
                &nbsp;Gr/Lt</td>                   
                </tr>

                         <tr style="vertical-align:middle;">
                <td style="width: 250px; height: 32px;"><b>Total Value</b></td>
                <td style="width: 79%; height: 32px;"><asp:Label ID="lblTotalValue" CssClass="LblNoWidth" runat="server" Width="180px">[TotalValue]</asp:Label>
                </td>
            </tr>

                 <tr style="height:30px;vertical-align:middle;">
                <td style="width: 250px"><b>Remarks<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtRemarks" Width="400px" textmode="MultiLine" runat="server" CssClass="Txt" height="72px"></asp:TextBox></td>
            </tr>


<tr style="height: 30px; vertical-align: middle;">
                    <td style="width: 250px">
                    </td>
                    <td colspan="3" style="width: 783px">
                        <asp:Button ID="btnAddMutationInOutDetail" runat="server" Text="Add Mutation Out Detail" CssClass="Btn" />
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
                                                               

             <asp:TemplateField HeaderText="Stock Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                          <asp:HiddenField ID="hfWarehouseStock" runat="server" Value='<%# Eval("Fk_TrWarehouseStock") %>'  />
                                        <asp:Label ID="lblWarehouseStockCode" runat="server" Text='<%# Bind("WarehouseStockCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                 <asp:TemplateField HeaderText="Stock Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblWarehouseStockName" runat="server" Text='<%# Bind("WarehouseStockName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomQuantity" runat="server" Value='<%# Eval("Fk_UomQuantity") %>'  />
                                        <asp:Label ID="lblUomQuantity" runat="server" Text='<%# Bind("UomName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValue" runat="server" Text='<%# Bind("Value") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                      <asp:TemplateField HeaderText="Density" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDensity" runat="server" Text='<%# Bind("Density") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>


                      <asp:TemplateField HeaderText="Total Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalValue" runat="server" Text='<%# Bind("TotalValue") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="center" Width="150px"></ItemStyle>
                                </asp:TemplateField>


                                <asp:TemplateField HeaderText="Remarks" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="350px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRemarks" runat="server" Text='<%# Bind("Remarks") %>'></asp:Label>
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
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

