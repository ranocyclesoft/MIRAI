<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="RejectAnalysis_Detail.aspx.vb" Inherits="IBS.RejectAnalysis_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">


    </script>
    <h2>QC - Reject Analysis - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Creator Detail</legend>
        <br />
        <table width="100%">
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtrejectcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtrejectdate" MaxLength="50" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtrejectdate" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantReject" runat="server" />
                            <asp:TextBox ID="txtplantReject" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnBrowsePlantReject" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Type<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:DropDownList ID="DropDownList1" runat="server" Enabled="false">
                        <asp:ListItem>Titik Plant</asp:ListItem>
                        <asp:ListItem>Titik Proses Produksi</asp:ListItem>
                        <asp:ListItem>Finished Good</asp:ListItem>
                        <asp:ListItem>Return Customer</asp:ListItem>
                        <asp:ListItem>Return Supplier</asp:ListItem>
                        <asp:ListItem>Silo</asp:ListItem>
                        <asp:ListItem>Expander</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Work Order Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfWo" runat="server" />
                                <asp:TextBox ID="txtWoReject" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="BtnBrowseWo" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Item Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfItemReject" runat="server" />
                                <asp:TextBox ID="txtitemrejectcode" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="btnBrowseItemReject" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Item Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtitemrejectname" MaxLength="50" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Weight<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtweight" MaxLength="50" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            </tr>
            <%--<tr style="height: 30px; vertical-align: middle;">
                <td>
                    <b>Machine<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                                <asp:HiddenField ID="hfMachineReject" runat="server" />
                                <asp:TextBox ID="txtmachinereject" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="BtnBrowseMachineReject" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                         <%--   </td>
            </tr>--%>

            <tr style="height:30px;vertical-align:middle;">
            <td>
            <b>Stock<font color="#FF0000" size="2"> *</font></b>
            </td>
            <td>
                <asp:RadioButtonList ID="RdbCustType" runat="server" Width="195px" RepeatDirection="Horizontal" AutoPostBack="true" Enabled="false"
                            Height="24px">
                            <asp:ListItem Selected="True">Good</asp:ListItem>
                            <asp:ListItem>Bad</asp:ListItem>
                        </asp:RadioButtonList>
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Reject Destination<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:DropDownList ID="DropDownList2" runat="server" Enabled="false">
                        <asp:ListItem>Recycle</asp:ListItem>
                        <asp:ListItem>Throw Away</asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Warehouse<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfWarehouse" runat="server" />
                            <asp:TextBox ID="txtwh" Width="292px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnBrowsePlantReject" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            
                </table>
            </fieldset>
    <br />
                <fieldset>
        <legend>Produksi</legend>
        <br />
        <asp:GridView ID="gvWeight" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
           >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvWeight" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvWeight" Width="30px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Time Reject" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTime" runat="server" Text='<%# Bind("TimeReject") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Raw" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRaw" runat="server" Text='<%# Bind("Raw") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Crack" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCrack" runat="server" Text='<%# Bind("Crack") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Shrink" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblShrink" runat="server" Text='<%# Bind("Shrink") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fill" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFill" runat="server" Text='<%# Bind("Fill") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Inject 2x" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInject" runat="server" Text='<%# Bind("Inject2x") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Other" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOther" runat="server" Text='<%# Bind("Other") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGram" runat="server" Text='<%# Bind("Gram") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Reject" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("TotalReject") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ok" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOk" runat="server" Text='<%# Bind("Ok") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPcsOk" runat="server" Text='<%# Bind("PcsOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramOk" runat="server" Text='<%# Bind("GramOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Not Ok" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNotOk" runat="server" Text='<%# Bind("NotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPcsNotOk" runat="server" Text='<%# Bind("PcsNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramNotOk" runat="server" Text='<%# Bind("GramNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>


                                <%--<asp:BoundField ItemStyle-CssClass="gvWeight" DataField="TimeReject" SortExpression="TimeReject" ItemStyle-HorizontalAlign="Right" HeaderText="Time" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Raw" SortExpression="Raw" ItemStyle-HorizontalAlign="Right" HeaderText="Raw" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Crack" SortExpression="Crack" ItemStyle-HorizontalAlign="Right" HeaderText="Crack" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Shrink" SortExpression="Shrink" ItemStyle-HorizontalAlign="Right" HeaderText="Shrink" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Fill" SortExpression="Fill" ItemStyle-HorizontalAlign="Right" HeaderText="Fill" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Inject2x" SortExpression="Inject2x" ItemStyle-HorizontalAlign="Right" HeaderText="Inject 2x"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Other" SortExpression="Other" ItemStyle-HorizontalAlign="Right" HeaderText="Other"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="TotalReject" SortExpression="TotalReject" ItemStyle-HorizontalAlign="Right" HeaderText="Total Reject"/>--%>
                                </Columns>
                        </asp:GridView>
                </fieldset>
    <br />
    <asp:Panel ID="PanelPacking" runat="server">
     <fieldset>
        <legend>Packing</legend>
        <br />
        <asp:Panel ID="Panel2" runat="server" ScrollBars="Horizontal" Style="width: auto">
        <asp:GridView ID="gvPacking" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
           >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvPacking" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvWeight" Width="30px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Time Reject" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTime" runat="server" Text='<%# Bind("TimeReject") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Raw" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblRaw" runat="server" Text='<%# Bind("Raw") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Crack" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCrack" runat="server" Text='<%# Bind("Crack") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Shrink" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblShrink" runat="server" Text='<%# Bind("Shrink") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Fill" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblFill" runat="server" Text='<%# Bind("Fill") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Inject 2x" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInject" runat="server" Text='<%# Bind("Inject2x") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Other" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOther" runat="server" Text='<%# Bind("Other") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGram" runat="server" Text='<%# Bind("Gram") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Reject" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("TotalReject") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Ok" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblOk" runat="server" Text='<%# Bind("Ok") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPcsOk" runat="server" Text='<%# Bind("PcsOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramOk" runat="server" Text='<%# Bind("GramOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Not Ok" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNotOk" runat="server" Text='<%# Bind("NotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Pcs" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPcsNotOk" runat="server" Text='<%# Bind("PcsNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                 <asp:TemplateField HeaderText="Gram" ItemStyle-CssClass="gvPacking" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblGramNotOk" runat="server" Text='<%# Bind("GramNotOk") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvPacking" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <%--<asp:BoundField ItemStyle-CssClass="gvWeight" DataField="TimeReject" SortExpression="TimeReject" ItemStyle-HorizontalAlign="Right" HeaderText="Time" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Raw" SortExpression="Raw" ItemStyle-HorizontalAlign="Right" HeaderText="Raw" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Crack" SortExpression="Crack" ItemStyle-HorizontalAlign="Right" HeaderText="Crack" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Shrink" SortExpression="Shrink" ItemStyle-HorizontalAlign="Right" HeaderText="Shrink" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Fill" SortExpression="Fill" ItemStyle-HorizontalAlign="Right" HeaderText="Fill" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Inject2x" SortExpression="Inject2x" ItemStyle-HorizontalAlign="Right" HeaderText="Inject 2x"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Other" SortExpression="Other" ItemStyle-HorizontalAlign="Right" HeaderText="Other"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="TotalReject" SortExpression="TotalReject" ItemStyle-HorizontalAlign="Right" HeaderText="Total Reject"/>--%>
                                </Columns>
                        </asp:GridView>
               </asp:Panel>
                </fieldset>
 </asp:Panel>
    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
    <br />
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

