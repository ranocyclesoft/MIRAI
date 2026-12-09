<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="ItemHandOver_Delete.aspx.vb" Inherits="IBS.ItemHandOver_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <script>
        function OpenPopupDepartment(ctrl1, ctrl2) {
            window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function OpenPopupUOM(ctrl1, ctrl2) {
            window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function OpenPopupItem(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopItems.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function OpenPopupWarehouse(ctrl1, ctrl2) {
            window.open("PopUp/PopWarehouse.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }
        function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        function getUOMValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
        function getItemsValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            
        }
        function getWarehouseGroupValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }
    </script>
    <h2>Transaction - Item Hand Over - Delete</h2>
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

                <td width="150px"><b>ItemHandOver Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtItemHandOverCode" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ReadOnly="True" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>ItemHandOver Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtHandOverDate" MaxLength="100" Width="100px" runat="server"
                            CssClass="Txt" Enabled="False"></asp:TextBox> 
                         <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtHandOverDate" /></td>
                 </tr> <tr style="height:30px;vertical-align:middle;"> <td width="150px"><b>Department<font color="#FF0000" size="2"> *</font></b></td> <td> <asp:UpdatePanel ID="UpdatePanel6" runat="server"><ContentTemplate><asp:HiddenField ID="hfDept" runat="server" />
                            <asp:TextBox ID="txtDepartment" Width="297px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="BtnDept" runat="server" Text="..." CssClass="Btn" Enabled="False" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
                 </tr> <tr style="height:30px;vertical-align:middle;"> <td width="150px"><b>Warehouse<font color="#FF0000" size="2"> *</font></b></td> <td><asp:UpdatePanel ID="UpdatePanel1" runat="server"><ContentTemplate><asp:HiddenField ID="hfWarehouse" runat="server" />
                            <asp:TextBox ID="txtWarehouse" Width="297px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnWarehouse" runat="server" Text="..." CssClass="Btn" Enabled="False" />
                        </ContentTemplate>
                    </asp:UpdatePanel></td>
                 </tr> <tr style="height:30px;vertical-align:middle;"> <td width="150px"><b>Description</b></td> <td><asp:TextBox ID="txtItemHandOverDescription" Width="400px"  runat="server" CssClass="Txt" ReadOnly="True" ></asp:TextBox></td> </tr> <%--  <tr style="height:30px;vertical-align:middle;">
                <td><b>Position</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtPosition" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>--%> </table> </fieldset>
    <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">
                        <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 150px" >
                                <b>Item<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 448px">
                               <asp:UpdatePanel ID="UpdatePanel3" runat="server"><ContentTemplate><asp:HiddenField ID="hfItem" runat="server" />
                            <asp:TextBox ID="TxtItem" Width="297px" runat="server" CssClass="Txt" ReadOnly="true" ></asp:TextBox>
                            <asp:Button ID="BtnItem" runat="server" Text="..." CssClass="Btn" Enabled="False" />
                                   <asp:TextBox ID="txtItemName" Width="297px" runat="server" CssClass="Txt" ReadOnly="true" BorderStyle="None"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                            </td>
                            
                      </tr>
                      <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 150px" >
                                <b>Stock<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" >
                                <asp:TextBox ID="txtStock" Width="150px" runat="server" CssClass="Txt" ReadOnly="True" ></asp:TextBox>
                            </td>
                            
                        </tr>

                        <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 150px" >
                                <b>Quantity<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 448px">
                                <asp:TextBox ID="txtQuantity" runat="server"  CssClass="Txt" 
                                    Width="150px" ReadOnly="True"></asp:TextBox>
                                   
                                    </td>
                            </tr>
                        <tr style="height:30px;vertical-align:middle;">
                            <td style="width: 150px" >
                                <b>Unit<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 448px">
                               <asp:UpdatePanel ID="UpdatePanel4" runat="server"><ContentTemplate><asp:HiddenField ID="hfUOM" runat="server" />
                            <asp:TextBox ID="txtUOM" Width="297px" runat="server" CssClass="Txt" ReadOnly="true"></asp:TextBox>
                            <asp:Button ID="btnUOM" runat="server" Text="..." CssClass="Btn" Enabled="False" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                            </td>
                            
                      </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnAddContSup" runat="server" CssClass="Btn" 
                                        Text="Add Detail" Visible="False" /> &nbsp;
                                        </td>
                            </tr>
                    </table>
                    <asp:Panel ID="PanelDay" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvItemHandOverDetail" runat="server" Width="100%" AutoGenerateColumns="False"
                            HorizontalAlign="Center" PageSize="10">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="100px" DataField="ItemName"
                                    SortExpression="ItemName" HeaderText="Item Name">
                                    <ItemStyle CssClass="GvItem" Width="100px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Stock"
                                    SortExpression="Stock" HeaderText="Stock">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="UOMCode"
                                    SortExpression="UOMCode" HeaderText="Unit">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="225px" DataField="Quantity"
                                    SortExpression="Quantity" HeaderText="Quantity">
                                    <ItemStyle CssClass="GvItem" Width="225px" />
                                </asp:BoundField>
                                
             
                                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" DeleteText="Delete"
                                    ControlStyle-Width="20px">
                                    <ControlStyle Width="20px" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
     <br /> <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" Visible="False" />
                 &nbsp;&nbsp;&nbsp; <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

                 </table>

</asp:Content>
