<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ProductionPlan_View.aspx.vb" Inherits="IBS.ProductionPlan_View" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit, Version=3.5.40412.0, Culture=neutral, PublicKeyToken=28f01b0e84b6d53e" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<script src="Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>
<script src="Scripts/ScrollableGridViewPlugin_ASP.NetAJAXmin.js" type="text/javascript"></script>
<%--<script type="text/javascript">
    $(document).ready(function () {
        $('#<%=gvData.ClientID %>').Scrollable({
            ScrollHeight: 50,
            IsInUpdatePanel: false
        });
    });
</script>--%>
    

    <h2>Production Plan</h2>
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
            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="bottom"><b>Sales Order Code</b></td>
                <td width="250px" valign="bottom"><b>Start Date</b></td>
                <td width="250px" valign="bottom"><b>End Date</b></td>
                <td width="250px" valign="bottom"><b>Machine Code</b></td>
                <td>&nbsp;</td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtIDSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox></td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtStartDateSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox><ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server" TargetControlID="txtStartDateSearch" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtEndDateSearch" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox><ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server" TargetControlID="txtEndDateSearch" />
                </td>
                <td width="250px" valign="top">
                    <asp:TextBox ID="txtMachineCode" MaxLength="50" CssClass="Txt" runat="server"></asp:TextBox></td>
                <tr style="height: 30px; vertical-align: middle;">
                    <td>&nbsp;</td>
                </tr>

                <tr style="height: 30px; vertical-align: middle;">
                    <td colspan="2">
                        <asp:Button ID="btnSearch" CssClass="Btn" Text="Search" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnClear" CssClass="Btn" Text="Clear" runat="server" />
                        &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnAddRow" CssClass="Btn" Text="Add" runat="server" />
                         &nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="btnDelete" CssClass="Btn" Text="Delete" runat="server" />
                    </td>
                    <td>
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
                <div style="width: 85%; overflow-x: scroll;">
               
                    <asp:GridView runat="server" ID="gvData" AutoGenerateColumns="False" DataKeyNames="Pk_TrProductionPlan" EmptyDataText="No Data Available"
                        HorizontalAlign="Center" Width="100%" ShowFooter="true"  ShowHeaderWhenEmpty="True" OnRowCommand="gvData_OnRowCommand"
                        OnRowEditing="gvData_RowEditing"   >
                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                       <%-- <PagerStyle CssClass="GvPager" />
                        <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />--%>
                        <Columns>
                            <asp:TemplateField HeaderText="No">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblNo" Text='<%# Container.DataItemIndex + 1%>'></asp:Label>
                                    <asp:Label runat="server" ID="lblPkTrProductionPlanId" Text='<%#Bind("Pk_TrProductionPlan")%>' Visible="False"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Process">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblProcess" Text='<%#Bind("ProductionPlanProcess") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:DropDownList runat="server" ID="ddlProcessAdd" CssClass="ComboBox" ClientIDMode="Static" AutoPostBack="True" OnSelectedIndexChanged="ddlProcessAdd_OnSelectedIndexChanged">
                                        <asp:ListItem Value="P1" Selected="True">P1</asp:ListItem>
                                        <asp:ListItem Value="P2">P2</asp:ListItem>
                                        <asp:ListItem Value="P3">P3</asp:ListItem>
                                        <asp:ListItem Value="P4">P4</asp:ListItem>
                                        <asp:ListItem Value="P5">P5</asp:ListItem>
                                    </asp:DropDownList>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="No. Sales Order">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSalesOrderNo" Text='<%#Bind("SalesOrderCode") %>'></asp:Label>
                                    <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfPlanCode" Value='<%#Bind("ProductionPlanCode") %>' />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtSalesOrderNoAdd" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfPkSOId" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnSalesOrderNoAdd" CommandName="SOCodeAdd" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Customer">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCustomer" Text='<%#Bind("Customer") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtCustomerAdd" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static" Visible="false">
                                                </asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfCustomerAddCode" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Item Name">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemParentName" Text='<%#Bind("ItemName") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtItemParentNameAdd" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfItemParentCode" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Stock WH">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemStockWH" Text='<%#Bind("StockWH") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <%--<asp:TextBox runat="server" ID="txtStockWh" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>--%>
                                                 <asp:Label runat="server" ID="lblStockWh" CssClass="Lbl" Style="width: 95px;" ClientIDMode="Static"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>
                             <asp:TemplateField HeaderText="Stock WP">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemStockWP" Text='<%#Bind("StockWP") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label runat="server" ID="lblStockWP" CssClass="Lbl" Style="width: 95px;" ClientIDMode="Static"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>
                              <asp:TemplateField HeaderText="Qty SO">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblItemStockSO" Text='<%#Bind("StockSO") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label runat="server" ID="lblStockSO" CssClass="Lbl" Style="width: 95px;" ClientIDMode="Static"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Code">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCode" Text='<%#Bind("MaterialCode") %>'></asp:Label>
                                    <table runat="server" id="tblEditCode" visible="false">
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtCodeEdit" Text='<%# Bind("MaterialCode")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnCodeEdit" />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtMaterialCodeAdd" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static" Visible="False"></asp:TextBox></td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnMaterialCodeAdd" ClientIDMode="Static" Visible="False" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Name">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblName" Text='<%#Bind("MaterialName") %>'></asp:Label>
                                    <asp:Label runat="server" ID="lblNameEdit" Text='<%#Bind("MaterialName") %>'  Style="width: 95px;" Visible="False"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="lblMaterialNameAdd"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Grade">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblGrade" Text='<%#Bind("Grade") %>'></asp:Label>
                                    <asp:Label runat="server" ID="lblGradeEdit" Text='<%#Bind("Grade") %>'  Style="width: 95px;" Visible="False"></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label runat="server" ID="lblGradeAdd"></asp:Label>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="QTY">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblQty" Text='<%#Bind("Quantity") %>' ></asp:Label>
                                    <asp:TextBox runat="server" ID="txtQtyEdit" Text='<%#Bind("Quantity") %>'  Visible="false"  OnTextChanged="txtQtyEdit_TextChanged" AutoPostBack="true" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtQtyAdd" CssClass="Txt" Style="width: 75px;" OnTextChanged="txtQtyAdd_TextChanged" AutoPostBack="true" ClientIDMode="Static" Visible="False"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Unit">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblUnit" Text='<%#Bind("Unit") %>'></asp:Label>
                                    <table runat="server" visible="false" id="tblUnit">
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtUnitEdit" Text='<%# Bind("Unit")%>' CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnUnitEdit" />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtUnitAdd" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox></td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnUnitAdd" ClientIDMode="Static" Visible="False" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Male">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMale" Text='<%# Bind("ToolingMale")%>' ></asp:Label>
                                    <table runat="server"  id="tblToolingMale" Visible="false">
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtMaleEdit" Text='<%# Bind("ToolingMale")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static" ></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" Value='<%# Bind("ToolingMale")%>' ID="hfToolingIdMaleEdit" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnMaleEdit" ClientIDMode="Static" CommandName="MaleToolingEdit" CommandArgument='<%# Container.DataItemIndex %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtMaleAdd" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdMale" Value='<%# Bind("ToolingFemale")%>' />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnMaleAdd" ClientIDMode="Static" Visible="False" CommandName="Male Tooling" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Female">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFemale" Text='<%# Bind("ToolingFemale")%>' ></asp:Label>
                                    <table runat="server"  id="tblToolingFemale" Visible="false" >
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtFemaleEdit" Text='<%# Bind("ToolingFemale")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdFemaleEdit" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnFemaleEdit" ClientIDMode="Static" CommandName="FemaleToolingEdit" CommandArgument='<%# Container.DataItemIndex %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtFemaleAdd" CssClass="Txt" Style="width: 95px;" Visible="false"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdFemale" />
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfToolingIdFemaleEdit" />
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfLengthTooling" />
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfWidthTooling" />
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfHeigthTooling" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnFemaleAdd" ClientIDMode="Static" Visible="False" CommandName="Female Tooling" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="S. Chamber">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblSChamber" Text='<%# Bind("ChamberCode")%>' ></asp:Label>
                                    <table runat="server"  id="tblSChamber" Visible="false">
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtSChamberEdit" Text='<%# Bind("ChamberCode")%>' CssClass="Txt" Style="width: 95px;" ClientIDMode="Static"></asp:TextBox>
                                                <asp:HiddenField runat="server" ID="hfChamberIdEdit" ClientIDMode="Static" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnSChamberEdit"   CommandName="ChamberEdit" ClientIDMode="Static" CommandArgument='<%# Container.DataItemIndex %>' />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtSChamberAdd" CssClass="Txt" Style="width: 95px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                                <asp:HiddenField runat="server" ID="hfChamberId" ClientIDMode="Static" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnSChamberAdd" CommandName="ChamberAdd" Visible="False" ClientIDMode="Static" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="M/C">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblMc" Text='<%#Bind("MC") %>'></asp:Label>
                                    <table runat="server" id="tblMC" Visible="false">
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtMcEdit" Text='<%# Bind("MC")%>' CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfMCIdEdit" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnMCEdit" CommandName="MCEdit"  ClientIDMode="Static" />
                                            </td>
                                        </tr>
                                    </table>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtMcAdd" CssClass="Txt" Style="width: 75px;" Visible="false"></asp:TextBox>
                                                <asp:HiddenField runat="server" ClientIDMode="Static" ID="hfMCId" />
                                            </td>
                                            <td>
                                                <asp:Button runat="server" Text="..." ID="btnMCAdd" CommandName="MCAdd" Visible="False" ClientIDMode="Static" />
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="CAV">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCav" Text='<%#Bind("Cavity") %>'></asp:Label>
                                    <asp:TextBox runat="server" ID="txtCavEdit" Text='<%#Bind("Cavity") %>' CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="False"></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtCavAdd" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="C/T">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblCt" Text='<%#Bind("CycleTime") %>'></asp:Label>
                                    <asp:TextBox runat="server" ID="txtCtEdit" Text='<%#Bind("CycleTime") %>'  CssClass="Txt" Style="width: 75px;"  Visible="false"></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtCtAdd" CssClass="Txt" Style="width: 75px;" Visible="false"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Start Date">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblStartDate" Text='<%#Bind("StartDate") %>' ></asp:Label>
                                    <asp:TextBox runat="server" ID="txtStartDateEdit" Text='<%#Bind("StartDate") %>' Visible="false" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"  OnTextChanged="txtStartDateEdit_OnTextChanged" AutoPostBack="True"></asp:TextBox>
                                    <ajaxToolkit:CalendarExtender ID="calexStartDateEdit" Format="d-MMM-yyyy" runat="server" TargetControlID="txtStartDateEdit" />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtStartDateAdd" CssClass="Txt" Style="width: 75px;" AutoPostBack="True" ClientIDMode="Static"  Visible="false"></asp:TextBox>
                                    <ajaxToolkit:CalendarExtender ID="calexStartDateAdd" Format="d-MMM-yyyy" runat="server" TargetControlID="txtStartDateAdd" />
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Start Time">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblStartTime" Text='<%#Bind("StartTime") %>'></asp:Label>
                                    <asp:TextBox runat="server" ID="txtStartTimeEdit" Text='<%# Bind("StartTime")  %>'    Visible="false" DataFormatString="{0:MM-dd-yyyy hh:mm tt}" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" ></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtStartTimeAdd" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" OnTextChanged="txtStartTimeAdd_TextChanged"   AutoPostBack="true" Visible="false"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Finish Date">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFinishDate" Text='<%#Bind("FinishDate") %>' ></asp:Label>
                                    <asp:TextBox runat="server" ID="txtFinishDateEdit" Text='<%#Bind("FinishDate") %>' Visible="false" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" ></asp:TextBox>
                                    <ajaxToolkit:CalendarExtender ID="calexFinishDateEdit" Format="d-MMM-yyyy" runat="server" TargetControlID="txtFinishDateEdit" />
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtFinishDateAdd" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                    <ajaxToolkit:CalendarExtender ID="calexFinishDateAdd" Format="d-MMM-yyyy" runat="server" TargetControlID="txtFinishDateAdd" />
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Finish Time">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblFinishTime" Text='<%#Bind("FinishTime") %>' ></asp:Label>
                                    <asp:TextBox runat="server" ID="txtFinishTimeEdit" Text='<%#Bind("FinishTime") %>'  Visible="false" OnTextChanged="txtFinishTimeEdit_TextChanged" AutoPostBack="true" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" ></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtFinishTimeAdd" AutoPostBack="true" OnTextChanged="txtFinishTimeAdd_TextChanged" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Total Time">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblTotalTime" Text='<%#Bind("TotalTime") %>' ></asp:Label>
                                    <asp:TextBox runat="server" ID="txtTotalTimeEdit" Text='<%#Bind("TotalTime") %>' Visible="false" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static"></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtTotalTimeAdd" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Delivery Date">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblDeliveryDate" Text='<%#Bind("DeliveryDate") %>'></asp:Label>
                                    <asp:TextBox runat="server" ID="txtDeliveryDateEdit" Text='<%#Bind("DeliveryDate") %>' CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="False"></asp:TextBox>
                                    <%--<ajaxToolkit:CalendarExtender ID="calexDeliveryDateEdit" Format="d-MMM-yyyy" runat="server" TargetControlID="txtDeliveryDateEdit" />--%>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtDeliveryDateAdd" CssClass="Txt" Style="width: 75px;" ClientIDMode="Static" Visible="false"></asp:TextBox>
                                    <%--<ajaxToolkit:CalendarExtender ID="calexDeliveryDateAdd" Format="d-MMM-yyyy" runat="server" TargetControlID="txtDeliveryDateAdd" />--%>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Remark">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lblRemark" Text='<%#Bind("Remarks") %>'></asp:Label>
                                    <asp:TextBox runat="server" ID="txtRemarkEdit" Text='<%#Bind("Remarks") %>' CssClass="TxtRemarks" ClientIDMode="Static" Visible="False"></asp:TextBox>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:TextBox runat="server" ID="txtRemarkAdd" CssClass="TxtRemarks" Visible="false" ClientIDMode="Static"></asp:TextBox>
                                </FooterTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderText="Action">
                                <ItemTemplate>
                                    <asp:LinkButton runat="server" ID="lnkBtnEdit" CssClass="linkButton" Text="Edit" ClientIDMode="Static" CommandName="Edit" CommandArgument='<%# Container.DataItemIndex%>'></asp:LinkButton>
                                    <asp:LinkButton runat="server" ID="lnkBtnUpdate" CssClass="linkButton" Text="Save" ClientIDMode="Static" CommandName="UpdateProductionPlan" Visible="False" CommandArgument='<%# Container.DataItemIndex%>'></asp:LinkButton>
                                    <asp:LinkButton runat="server" ID="lnkBtnCancel" CssClass="linkButton" Text="Cancel" ClientIDMode="Static" CommandName="CancelProductionPlan" Visible="False" CommandArgument='<%# Container.DataItemIndex%>'></asp:LinkButton>                              
                                </ItemTemplate>
                               <FooterTemplate>
                                    <asp:LinkButton runat="server" ID="lnkBtnCancelAdd" CssClass="linkButton" Text="Cancel" ClientIDMode="Static" CommandName="CancelProductionPlan"  CommandArgument='<%# Container.DataItemIndex%>'></asp:LinkButton>                              
                                    <%--<asp:LinkButton runat="server" ID="lnkBtnAdd" CssClass="linkButton" Text="Add" ClientIDMode="Static" CommandName="AddProductionPlan"></asp:LinkButton>--%>
                                </FooterTemplate>
                                <FooterStyle HorizontalAlign="Center"></FooterStyle>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
              <%--  <table>
                    <tr align="right">
                        <td>
                            <asp:Button ID="btnFirst" CssClass="Btn" runat="server" Text="First" /></td>
                        <td>
                            <asp:Button ID="btnPrevious" CssClass="Btn" runat="server" Text="Previous" /></td>
                        <td>
                            <asp:TextBox ID="txtCurrentPage" Width="30px" CssClass="Txt" runat="server"></asp:TextBox>
                            <asp:Label ID="lblTotalPage" runat="server" Text="0"></asp:Label>
                            <asp:Button ID="btnGo" CssClass="Btn" runat="server" Text="Go" />
                        </td>
                        <td>
                            <asp:Button ID="btnNext" CssClass="Btn" runat="server" Text="Next" /></td>
                        <td>
                            <asp:Button ID="btnLast" CssClass="Btn" runat="server" Text="Last" /></td>
                    </tr>
                </table>--%>

                <br />

                <table>
                    <tr align="right">

                        <td style="height: 32px">
                            <asp:Button ID="btnCheckConflicted" CssClass="Btn" runat="server" Text="Check Conflicted" /></td>
                        <td>&nbsp;&nbsp;&nbsp;</td>
                        <td style="height: 32px">
                            <asp:Button ID="btnOptimize" CssClass="Btn" Text="Optimize" runat="server" /></td>
                        <td>&nbsp;&nbsp;&nbsp;</td>                       
                        <td style="height: 32px">
                            <asp:Button ID="btnSave" CssClass="Btn" Text="Save" runat="server" /></td>

                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>

    <!-- POPUP PAGE -->

    <!-- List Popup SalesOrderCode -->
    <asp:UpdatePanel ID="updPnlSOCode" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeSOCode" runat="server" TargetControlID="btnMainFormHidden" CancelControlID="divClose" 
                PopupControlID="Panel_Main_Form" PopupDragHandleControlID="Panel_Main_Form" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnMainFormHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="Panel_Main_Form" Width="1200px"  runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Sales Order Code
                        </div>
                        <div class="TitlebarRight" id="divClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <asp:ValidationSummary ID="soCodeValSummary" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                        <asp:CustomValidator ID="soCodeCustomVal" runat="server" Display="None" />
                        <br />
                        <table width="100%">
                            <tr>
                                <td>Search Criteria</td>
                                <td class="style1">
                                    <asp:DropDownList ID="ddlSearchBy" runat="server" CssClass="comboBox" AutoPostBack="True" OnSelectedIndexChanged="ddlSearchBy_OnSelectedIndexChanged">
                                        <asp:ListItem Value="">- All -</asp:ListItem>
                                        <asp:ListItem Value="1">Sales Order Code</asp:ListItem>
                                        <asp:ListItem Value="2">Customer Name</asp:ListItem>
                                        <asp:ListItem Value="3">Item Name</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtSearchBy" runat="server" CssClass="Txt"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnSearchSOCode" runat="server" CssClass="Btn" Text="Search" />
                                </td>
                            </tr>
                            <%-- <tr>
                                <td class="style2">&nbsp;</td>
                                <td class="style1">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>--%>
                        </table>
                        <div style="overflow: auto;">
                            <asp:GridView ID="gvSOCodePPIC" runat="server" Width="100%"
                                DataKeyNames="PK_TrSalesOrderDetail,SalesOrderCode" AllowSorting="True"
                                AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                EmptyDataText="No Data Available">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <PagerStyle CssClass="GvPager" />
                                <Columns>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesOrderCode"
                                        SortExpression="SalesOrderCode" HeaderText="SO Code">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustCode"
                                        SortExpression="CustCode" HeaderText="Customer Code">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName"
                                        SortExpression="CustName" HeaderText="Customer Name">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentCode"
                                        SortExpression="ItemParentCode" HeaderText="Item Code" >
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ItemParentName"
                                        SortExpression="ItemParentName" HeaderText="Item Name" >
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="StockP1"
                                        SortExpression="StockP1" HeaderText="Stock P1"  Visible="false">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="StockP2"
                                        SortExpression="StockP2" HeaderText="Stock P2"  Visible="false">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Quantity"
                                        SortExpression="Quantity" HeaderText="Quantity"  >
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="UOMQuantity"
                                        SortExpression="UOMQuantity" HeaderText="UOMQuantity"  >
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                  <%--  <asp:BoundField ItemStyle-CssClass="GvItem" DataField="Cavity"
                                        SortExpression="Cavity" HeaderText="Cavity"  >
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>--%>
                                      <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CycleTime"
                                        SortExpression="CycleTime" HeaderText="CycleTime"  >
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DeliveryDate"
                                        SortExpression="DeliveryDate" HeaderText="Delivery Date">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:TemplateField Visible="False">
                                        <ItemTemplate>
                                           <%-- <asp:Label runat="server" ID="lblToolingName" ClientIDMode="Static" Text='<%#Bind("ToolingName") %>'></asp:Label>
                                            <asp:Label runat="server" ID="lblToolingHeaderId" ClientIDMode="Static" Text='<%#Bind("Pk_MsToolingHeader") %>'></asp:Label>--%>
                                            <asp:Label runat="server" ID="lblDeliveryDate" ClientIDMode="Static" Text='<%#Bind("DeliveryDate") %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                    <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                        SelectText="Select" ControlStyle-Width="35px">
                                        <ControlStyle Width="35px"></ControlStyle>
                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="popup_Buttons">
                        <%-- <input id="ButtonDeleleOkay" type="button" value="Okay" />
                        <input id="ButtonDeleteCancel" type="button" value="Cancel" />--%>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup Add -- End -->

    <!-- List Popup Chamber -->
    <asp:UpdatePanel ID="updChamber" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeChamber" runat="server" TargetControlID="btnChamberHidden" CancelControlID="divChamberClose" PopupControlID="pnlChamberForm" PopupDragHandleControlID="pnlChamberForm" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnChamberHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="pnlChamberForm" Width="900px" runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Select Chamber
                        </div>
                        <div class="TitlebarRight" id="divChamberClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <asp:ValidationSummary ID="ValidationSummary1" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                        <asp:CustomValidator ID="CustomValidator1" runat="server" Display="None" />
                        <br />
                        <table width="100%">
                            <tr>
                                <td>Search Criteria</td>
                                <td class="style1">
                                    <asp:DropDownList ID="ddlSearchChamberBy" runat="server" CssClass="comboBox">
                                        <asp:ListItem Value="0">- All -</asp:ListItem>
                                        <asp:ListItem Value="1">Chamber Code</asp:ListItem>
                                        <asp:ListItem Value="2">Chamber Name</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtChamberCriteria" runat="server" CssClass="Txt"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnSearchChamber" runat="server" CssClass="Btn" Text="Search" />
                                </td>
                            </tr>
                            <%--<tr>
                                <td class="style2">&nbsp;</td>
                                <td class="style1">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>--%>
                        </table>
                        <asp:HiddenField runat="server" ID="HfChamberSource" />
                        <div style="overflow: auto;">
                            <asp:GridView ID="grvChamber" runat="server" Width="100%"
                                DataKeyNames="pk_MsChamber,ChamberCode,ChamberName" AllowSorting="True"
                                AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                                EmptyDataText="No Data Available">
                                <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                <AlternatingRowStyle CssClass="GvRowAlternate" />
                                <PagerStyle CssClass="GvPager" />
                                <Columns>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberCode"
                                        SortExpression="ChamberCode" HeaderText="Chamber Code">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ChamberName"
                                        SortExpression="ChamberName" HeaderText="Chamber Name">
                                        <ItemStyle CssClass="GvItem"></ItemStyle>
                                    </asp:BoundField>
                                    <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                        SelectText="Select" ControlStyle-Width="35px">
                                        <ControlStyle Width="35px"></ControlStyle>

                                        <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                    </asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <div class="popup_Buttons">
                        <%-- <input id="ButtonDeleleOkay" type="button" value="Okay" />
                        <input id="ButtonDeleteCancel" type="button" value="Cancel" />--%>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup Chamber -- End -->

    <!-- List Popup Machine Code -->
    <asp:UpdatePanel ID="updPanelMachineCode" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeMachineCode" runat="server" TargetControlID="btnMCHidden" CancelControlID="divMCClose" PopupControlID="pnlMCForm" PopupDragHandleControlID="pnlMCForm" Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnMCHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="pnlMCForm" Width="900px" runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Select Machine
                        </div>
                        <div class="TitlebarRight" id="divMCClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <asp:ValidationSummary ID="ValidationMC" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                        <asp:CustomValidator ID="CustomValidationMC" runat="server" Display="None" />
                        <br />
                        <table width="100%">
                            <tr>
                                <td>Search Criteria</td>
                                <td class="style1">
                                    <asp:DropDownList ID="ddlSearchMCCriteria" runat="server" CssClass="comboBox">
                                        <asp:ListItem Value="0">- All -</asp:ListItem>
                                        <asp:ListItem Value="1">Machine Code</asp:ListItem>
                                        <asp:ListItem Value="2">Machine Name</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMCCriteria" runat="server" CssClass="Txt"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="btnSearchMC" runat="server" CssClass="Btn" Text="Search" />
                                </td>
                            </tr>
                            <%--<tr>
                                <td class="style2">&nbsp;</td>
                                <td class="style1">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>--%>
                        </table>
                        <asp:GridView ID="grvMachine" runat="server" Width="100%"
                            DataKeyNames="pk_MsMachine,MachineCode,MachineName" AllowSorting="True"
                            AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                            EmptyDataText="No Data Available">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                    SortExpression="MachineCode" HeaderText="Machine Code">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineName"
                                    SortExpression="MachineName" HeaderText="Machine Name">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                    SelectText="Select" ControlStyle-Width="35px">
                                    <ControlStyle Width="35px"></ControlStyle>

                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="popup_Buttons">
                        <%-- <input id="ButtonDeleleOkay" type="button" value="Okay" />
                        <input id="ButtonDeleteCancel" type="button" value="Cancel" />--%>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup Machine Code -- End -->

    <!-- List Popup Tooling Male/Female -->
    <asp:UpdatePanel ID="updTooling" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeTooling" runat="server" TargetControlID="btnToolingHidden" CancelControlID="divToolingClose" PopupControlID="pnlToolingForm" PopupDragHandleControlID="pnlToolingForm"
                Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnToolingHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="pnlToolingForm" Width="900px" runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Select
                            <asp:Literal runat="server" ID="ltrlToolingMode"></asp:Literal>
                        </div>
                        <div class="TitlebarRight" id="divToolingClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <asp:ValidationSummary ID="toolingValSummary" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
                        <asp:CustomValidator ID="CustomValidator2" runat="server" Display="None" />
                        <br />
                        <table width="100%">
                            <tr>
                                <td>Search Criteria</td>
                                <td class="style1">
                                    <asp:DropDownList ID="DropDownList1" runat="server" CssClass="comboBox">
                                        <asp:ListItem Value="0">- All -</asp:ListItem>
                                        <asp:ListItem Value="1">Tooling Code</asp:ListItem>
                                        <asp:ListItem Value="2">Tooling Name</asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:TextBox ID="TextBox1" runat="server" CssClass="Txt"></asp:TextBox>
                                </td>
                                <td>
                                    <asp:Button ID="Button2" runat="server" CssClass="Btn" Text="Search" />
                                </td>
                            </tr>
                            <%--<tr>
                                <td class="style2">&nbsp;</td>
                                <td class="style1">&nbsp;</td>
                                <td>&nbsp;</td>
                            </tr>--%>
                        </table>
                        <asp:HiddenField runat="server" ID="HfToolingMode" />
                        <asp:GridView ID="grvTooling" runat="server" Width="100%"
                            DataKeyNames="Pk_MsToolingHeader,ToolingCode,ToolingName" AllowSorting="True"
                            AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                            EmptyDataText="No Data Available">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingCode"
                                    SortExpression="ToolingCode" HeaderText="Tooling Code">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ToolingName"
                                    SortExpression="ToolingName" HeaderText="Tooling Name">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DimensionLength"
                                    SortExpression="DimensionLength" HeaderText="Dimension Length">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DimensionWidth"
                                    SortExpression="DimensionWidth" HeaderText="Dimension Width">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                 <asp:BoundField ItemStyle-CssClass="GvItem" DataField="DimensionHeight"
                                    SortExpression="DimensionHeight" HeaderText="Dimension Height">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>
                                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowSelectButton="true"
                                    SelectText="Select" ControlStyle-Width="35px">
                                    <ControlStyle Width="35px"></ControlStyle>

                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:CommandField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="popup_Buttons">
                        <%-- <input id="ButtonDeleleOkay" type="button" value="Okay" />
                        <input id="ButtonDeleteCancel" type="button" value="Cancel" />--%>
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup Tooling Male/Female -- End -->

    <!-- List Popup Conflicted -->
    <asp:UpdatePanel ID="updPnlConflicted" UpdateMode="Conditional" runat="server">
        <ContentTemplate>
            <ajaxToolkit:ModalPopupExtender ID="mpeConflicted" runat="server" TargetControlID="btnConflictedHidden" CancelControlID="divConflictedClose" PopupControlID="pnlConflictedForm" PopupDragHandleControlID="pnlConflictedForm"
                Drag="true" DropShadow="true" BackgroundCssClass="ModalPopupBG" />

            <asp:Button ID="btnConflictedHidden" CssClass="hidden" runat="server" Text="Button" Style="display: none;" />
            <asp:Panel ID="pnlConflictedForm" Width="900px" runat="server" Style="display: none;">
                <div class="popup_Container">
                    <div class="popup_Titlebar" id="PopupHeader">
                        <div class="TitlebarLeft">
                            Conflicted Process
                        </div>
                        <div class="TitlebarRight" id="divConflictedClose" runat="server">
                        </div>
                    </div>
                    <div class="popup_Body">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblMessage"></asp:Label></td>
                            </tr>
                        </table>
                        <asp:GridView ID="grvConflicted" runat="server" Width="100%"
                            DataKeyNames="Pk_TrProductionPlan" AllowSorting="True"
                            AutoGenerateColumns="False" HorizontalAlign="Center" AllowPaging="True"
                            EmptyDataText="No Data Available" PageSize="10" OnSorting="grvConflicted_OnSorting" OnPageIndexChanging="grvConflicted_OnPageIndexChanging">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="ProductionPlanProcess"
                                    SortExpression="ProductionPlanProcess" HeaderText="Production Plan Process">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>

                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="SalesOrderCode"
                                    SortExpression="SalesOrderCode" HeaderText="Sales Order Code">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>

                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="CustName"
                                    SortExpression="CustName" HeaderText="Customer Name">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>

                                <asp:BoundField ItemStyle-CssClass="GvItem" DataField="MachineCode"
                                    SortExpression="MachineCode" HeaderText="Machine Code">
                                    <ItemStyle CssClass="GvItem"></ItemStyle>
                                </asp:BoundField>

                                <asp:TemplateField HeaderText="Start Date">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStartDate" Text='<%# Bind("StartDate")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Start Time">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblStartTime" Text='<%# Bind("StartTime")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Finish Date">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblFinishDate" Text='<%# Bind("FinishDate")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Finish Time">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lblFinishTime" Text='<%# Bind("FinishTime")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                    <div class="popup_Buttons">
                        <asp:Button runat="server" ID="btnClose" Text="Close" CssClass="Btn" OnClick="btnClose_OnClick" />
                    </div>
                </div>
            </asp:Panel>
        </ContentTemplate>
    </asp:UpdatePanel>
    <!-- List Popup TConflicted -- End -->
    <!-- POPUP PAGE -->

</asp:Content>
