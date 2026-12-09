<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ScheduleService_Edit.aspx.vb" Inherits="IBS.ScheduleService_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function OpenPopupFixedAssetCodeName(ctrl1, ctrl2, ctrl3) {
        window.open("Popup/PopFixedAssetCodeName.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getFixedAssetCodeNameValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
        //__doPostBack(ctrl3, '');
    }
    </script>
    <h2>Service - Schedule Service - Edit</h2>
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

                <td width="150px"><b>Schedule Service Code<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:Label ID="txtservicecode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtservice" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Service Type<font color="#FF0000" size="2"></font></b></td>
                <td><asp:TextBox ID="txtservicetipe" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox></td>
            </tr>
            <tr style="vertical-align: middle;">
                        <td width="250px" style="height: 30px">
                            <b>Period Service<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td style="height: 30px">
                            <asp:RadioButtonList runat="server" ID ="rbtype" RepeatDirection="Horizontal" AutoPostBack="true">
                        <asp:ListItem Text="Time / Day" Selected="True" Value="Time / Day"></asp:ListItem>
                        <asp:ListItem Text="Hour / Shot" Value="Hour / Shot"></asp:ListItem>
                        <asp:ListItem Text="KM + Time" Value="KM + Time"></asp:ListItem>
                    </asp:RadioButtonList>
                   </td>
                    </tr>
        </table>
        </fieldset>
                   <asp:Panel ID="Panel1" runat="server">
                <fieldset>
                    <legend>Time / Day- Hour/Shot - KM + Time</legend>
                    <br />
                    <table width="100%">
                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Asset Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                            <asp:HiddenField ID="hfAssetCode" runat="server" />
                                <asp:TextBox ID="txtAssetCode" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                           <asp:Button ID="btnBrowseAssetCode" runat="server" Text="..." CssClass="Btn" />
                            </td>

                            <td style="width: 87px" class="style3">
                                <b>Asset Name<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                            <asp:TextBox ID="TxtNameAsset" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            
                      </tr>

                      <tr>
                                                        
                          <td style="width: 127px" class="style1">
                                <b>Description Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                            <asp:TextBox ID="txtDesc" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                          <td style="width: 87px" class="style3">
                                <b>Time</b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txttime" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                        </tr>

                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Plan Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txtdateservice" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtdateservice" />
                                    </td>
                            
                            <td style="width: 87px" class="style3">
                                <b>Time (Hour)</b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txthour" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            </tr>
                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Actual Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txtactual" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="d-MMM-yyyy" runat="server"
                                    TargetControlID="txtactual" />
                                    </td>

                            <td style="width: 127px" class="style1">
                                <b>KM</b>
                            </td>
                            <td style="width: 113px">
                                <asp:TextBox ID="txtKM" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                        </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="btnAddContSup" runat="server" CssClass="Btn" 
                                        Text="Add Detail" /> &nbsp;
                                        </td>
                            </tr>
                    </table>
                    <asp:Panel ID="PanelDay" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvDay" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowEditing="gvDay_RowEditing" OnRowCommand="gvDay_RowCommand"
                            OnRowDeleting="gvDay_RowDeleting" OnRowDataBound="gvDay_RowDataBound" OnRowCancelingEdit="gvDay_RowCancelingEdit">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GridView1" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvDay" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asset Code" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodeAsset" runat="server" Text='<%# Bind("AssetCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asset Name" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNameAsset" runat="server" Text='<%# Bind("NameAsset") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description Service" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesc" runat="server" Text='<%# Bind("DescService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTimeService" runat="server" Text='<%# Bind("TimeService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time (Day)" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTime" runat="server" Text='<%# Bind("Time") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="KM" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblKM" runat="server" Text='<%# Bind("KM") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Plan Service" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDateService" runat="server" Text='<%# Bind("PlanService", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actual Service" ItemStyle-CssClass="gvDay" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActualService" runat="server" Text='<%# Bind("ActualService", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvDay" Width="250px"></ItemStyle>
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
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
      <%--      <asp:Panel ID="Panel2" runat="server">
                <fieldset>
                    <legend>Hour / Shot</legend>
                    <br />
                    <table width="100%">
                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Asset Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                             <asp:HiddenField ID="hfAssetCode1" runat="server" />
                            <asp:TextBox ID="txtAssetCode1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                             <asp:Button ID="btnBrowserAssetCode1" runat="server" Text="..."
                                    CssClass="Btn" />
                            
                            </td>

                            <td style="width: 87px" class="style3">
                                <b>Asset Name<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                            <asp:TextBox ID="txtnameasset2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            
                        </tr>
                            <tr>

                                <td style="width: 127px" class="style1">
                                <b>Description Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                            <asp:TextBox ID="txtDesc1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>


                            <td style="width: 87px" class="style3">
                                <b>Time</b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txttime1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            
                            </tr>

                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Plan Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txtplan1" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtplan1" />
                            </td>

                            <td style="width: 87px" class="style3">
                                <b>Time (Hour)</b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txthour1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            
                            </tr>
                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Actual Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txtactual1" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender5" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtactual1" />
                            </td>

                            <td style="width: 127px" class="style1">
                                <b>KM</b>
                            </td>
                            <td style="width: 113px">
                                <asp:TextBox ID="txtkm1" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="Button1" runat="server" CssClass="Btn" 
                                        Text="Add Detail" /> &nbsp;
                                        </td>
                           
                            </tr>
                    </table>
                    <asp:Panel ID="PanelHour" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="gvHour" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="gvHour_RowCommand" OnRowEditing="gvHour_RowEditing"
                            OnRowDeleting="gvHour_RowDeleting" OnRowDataBound="gvHour_RowDataBound" OnRowCancelingEdit="gvHour_RowCancelingEdit">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GridView1" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvHour" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asset Code" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodeAsset1" runat="server" Text='<%# Bind("AssetCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asset Name" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNameAsset1" runat="server" Text='<%# Bind("NameAsset") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description Service" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesc1" runat="server" Text='<%# Bind("DescService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTimeService1" runat="server" Text='<%# Bind("TimeService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time (Hour)" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTime1" runat="server" Text='<%# Bind("Time") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="KM" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblKM1" runat="server" Text='<%# Bind("KM") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Plan Service" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDate1" runat="server" Text='<%# Bind("PlanService", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actual Service" ItemStyle-CssClass="gvHour" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActual1" runat="server" Text='<%# Bind("ActualService", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvHour" Width="250px"></ItemStyle>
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
                    </asp:Panel>
                </fieldset>
            </asp:Panel>

            <asp:Panel ID="Panel3" runat="server">
                <fieldset>
                    <legend>KM + Time</legend>
                    <br />
                    <table width="100%">
                        <tr>

                            <td style="width: 87px" class="style3">
                                <b>Asset Code<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                            <asp:HiddenField ID="hfAssetCode2" runat="server" />
                            <asp:TextBox ID="txtAssetCode2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                                <asp:Button ID="btnBrowserAssetCode2" runat="server" Text="..."  CssClass="Btn"/>
                            </td>

                            <td style="width: 87px" class="style3">
                                <b>Asset Name<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                            <asp:TextBox ID="txtNameAsset3" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            
                      </tr>
                            <tr>
                                <td style="width: 127px" class="style1">
                                <b>Description Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td style="width: 113px">
                            <asp:TextBox ID="txtDesc2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            <td style="width: 87px" class="style3">
                                <b>Time</b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txttime2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            
                            </tr>

                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Plan Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txtplan2" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtplan2" />
                            </td>
                            
                            <td style="width: 87px" class="style3">
                                <b>Time (Hour)</b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txthour2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            </tr>

                        <tr>
                            <td style="width: 87px" class="style3">
                                <b>Actual Service<font color="#FF0000" size="2">*</font></b>
                            </td>
                            <td class="style1" style="width: 101px">
                                <asp:TextBox ID="txtactual2" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="150px"></asp:TextBox>
                                    &nbsp;<ajaxToolkit:CalendarExtender ID="CalendarExtender6" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtactual2" />
                            </td>

                            <td style="width: 127px" class="style1">
                                <b>KM</b>
                            </td>
                            <td style="width: 113px">
                                <asp:TextBox ID="txtkm2" Width="150px" runat="server" CssClass="Txt" AutoPostBack="true"></asp:TextBox>
                            </td>
                            </tr>
                            <tr>
                                <td colspan="4">
                                    <asp:Button ID="Button2" runat="server" CssClass="Btn" 
                                        Text="Add Detail" /> &nbsp;
                                        </td>
                           
                            </tr>
                    </table>
                    <asp:Panel ID="PanelKM" runat="server" ScrollBars="Horizontal" Style="width: auto">
                        <asp:GridView ID="GridView1" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" OnRowCommand="GridView1_RowCommand" OnRowEditing="GridView1_RowEditing"
                            OnRowDeleting="GridView1_RowDeleting" OnRowDataBound="GridView1_RowDataBound" OnRowCancelingEdit="GridView1_RowCancelingEdit">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GridView1" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="GridView1" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asset Code" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCodeAsset2" runat="server" Text='<%# Bind("AssetCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Asset Name" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNameAsset2" runat="server" Text='<%# Bind("NameAsset") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description Service" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDesc2" runat="server" Text='<%# Bind("DescService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTimeService2" runat="server" Text='<%# Bind("TimeService") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Time (Hour)" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTime2" runat="server" Text='<%# Bind("Time") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="KM" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblKM2" runat="server" Text='<%# Bind("KM") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Plan Service" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDate2" runat="server" Text='<%# Bind("PlanService", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Actual Service" ItemStyle-CssClass="GridView1" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActual2" runat="server" Text='<%# Bind("ActualService", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="GridView1" Width="250px"></ItemStyle>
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
                    </asp:Panel>
                </fieldset>
            </asp:Panel>
      --%>      <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

