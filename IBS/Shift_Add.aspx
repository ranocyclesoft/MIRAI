<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="Shift_Add.aspx.vb" Inherits="IBS.Shift_Add" %>

<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    function blockSpecialChar(e) {
        var k = e.keyCode;
        return ((k > 64 && k < 91) || (k > 96 && k < 123) || k == 8 || (k >= 48 && k <= 57));
    }
</script>

    <h2>Parameter - WorkShift - New</h2>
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
            <%--<tr style="height:30px;vertical-align:middle;">

                <td width="150px"><b>Shift Type<font color="#FF0000" size="2"> *</font></b></td>
                
            <td style="width: 241px">
                    <asp:DropDownList ID="ddltype" runat="server">
                        <asp:ListItem>Shift 1</asp:ListItem>
                        <asp:ListItem>Shift 2</asp:ListItem>
                        <asp:ListItem>Shift 3</asp:ListItem>
                    </asp:DropDownList>
                </td>
                </tr>--%>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Shift Code<font color="#FF0000" size="2"> *</font></b></td>
                    <td style="width: 241px">
                            <asp:Label ID="txtshiftcode" Width="400px" runat="server" CssClass ="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Shift Name</b></td>
                <td style="width: 241px">
                    <asp:TextBox ID="txtShiftName" Width="235px"  
                        runat="server" CssClass="Txt" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr>  

            <tr id="trStarttime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>Start time</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 241px" runat="server">
                            Time&nbsp;
                            <cc1:TimeSelector ID="tpStartTime" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" DisplaySeconds="False">
                            </cc1:TimeSelector>
                            
                        </td>
                      
                    </tr>

            <tr id="trEndTime" runat="server" style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>End time</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="width: 241px">
                            Time&nbsp;
                            <cc1:TimeSelector ID="tpEndTime" runat="server"
                        style="margin-bottom: 0px" AmPm="AM" BorderColor="Silver" Date="" Hour="0" 
                        Minute="0" Second="0" SelectedTimeFormat="TwentyFour" Height="26px" Width="150px" DisplaySeconds="False">
                            </cc1:TimeSelector>
                                
                        </td>
                       
                    </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Description</b></td>
                <td style="width: 241px">
                    <asp:TextBox ID="txtDescription" Width="235px"  
                        runat="server" CssClass="Txt" TextMode="MultiLine" onkeypress="return blockSpecialChar(event)"></asp:TextBox></td>
            </tr> 
                   <tr style="height:30px;vertical-align:middle;">
                <td colspan="2">
                        <fieldset>        
                            <table width="100%">
                                <tr style="height: 30px; vertical-align: middle;">
                                    <td class="style1" style="width: 352px">
                                        <b>Working Per Month<asp:TextBox ID="txtWorkingDays" Enabled="false" OnTextChanged="txtWorkingDays_TextChanged" ReadOnly="true" runat="server" CssClass="Txt" Width="100px"></asp:TextBox>
                                        <%--<ajaxToolkit:CalendarExtender ID="CalendarExtender6" runat="server" Format="MMM-yyyy" TargetControlID="txtWorkingDays" />--%>
                                        </b></td>
                                    <td style="width: 402px">
                                        &nbsp;</td>

                                </tr>

                                <tr style="height: 30px; vertical-align: middle;">
                                    <td colspan="4">
                                        <asp:GridView ID="gvWorkingDays" runat="server" ShowFooter="True" AllowPaging="False" AutoGenerateColumns="False" 
                                            DataKeyNames="DateWork1,DateWork2" 
                                            OnPageIndexChanging="gvWorkingDays_PageIndexChanging"
                                            OnRowCancelingEdit="gvWorkingDays_RowCancelingEdit"
                                            OnRowEditing="gvWorkingDays_RowEditing"
                                            OnRowUpdating="gvWorkingDays_RowUpdating" 
                                            OnRowDeleting="gvWorkingDays_RowDeleting" 
                                            OnRowCommand ="gvWorkingDays_RowCommand">                            
                                          <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                                              <Columns>
                                <%--<asp:BoundField DataField="WorkingMonth" HeaderText="WorkingMonth" ReadOnly="true" />--%>
                                  <asp:TemplateField HeaderText="1" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork1" runat="server" Text='<%# Bind("DateWork1")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork1" runat="server" Text='<%# Bind("DateWork1")%>' Width="30px" CssClass="align-center"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork1" runat="server" Width="30px"/>
                                    </FooterTemplate>      --%>                            
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="2" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork2" runat="server" Text='<%# Bind("DateWork2")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork2" runat="server" Text='<%# Bind("DateWork2")%>' Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork2" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                               <asp:TemplateField HeaderText="3" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork3" runat="server" Text='<%# Bind("DateWork3")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork3" runat="server" Text='<%# Bind("DateWork3")%>' Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork3" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="4" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork4" runat="server" Text='<%# Bind("DateWork4")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork4" runat="server" Text='<%# Bind("DateWork4")%>' Width="30px"/>
                                    </EditItemTemplate>
                                  <%--  <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork4" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="5" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork5" runat="server" Text='<%# Bind("DateWork5")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork5" runat="server" Text='<%# Bind("DateWork5")%>' Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork5" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="6" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork6" runat="server" Text='<%# Bind("DateWork6")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork6" runat="server" Text='<%# Bind("DateWork6")%>' Width="30px"/>
                                    </EditItemTemplate>
                                 <%--   <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork6" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="7" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork7" runat="server" Text='<%# Bind("DateWork7")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork7" runat="server" Text='<%# Bind("DateWork7")%>' Width="30px"/>
                                    </EditItemTemplate>
                                <%--    <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork7" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="8" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork8" runat="server" Text='<%# Bind("DateWork8")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork8" runat="server" Text='<%# Bind("DateWork8")%>' Width="30px"/>
                                    </EditItemTemplate>
                                <%--    <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork8" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="9" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork9" runat="server" Text='<%# Bind("DateWork9")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork9" runat="server" Text='<%# Bind("DateWork9")%>' Width="30px"/>
                                    </EditItemTemplate>
                                 <%--   <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork9" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                <asp:TemplateField HeaderText="10" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork10" runat="server" Text='<%# Bind("DateWork10")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork10" runat="server" Text='<%# Bind("DateWork10")%>' Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork10" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="11" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork11" runat="server" Text='<%# Bind("DateWork11")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork11" runat="server" Text='<%# Bind("DateWork11")%>' Width="30px"/>
                                    </EditItemTemplate>
                                <%--    <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork11" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="12" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork12" runat="server" Text='<%# Bind("DateWork12")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork12" runat="server" Text='<%# Bind("DateWork12")%>' Width="30px"/>
                                    </EditItemTemplate>
                              <%--      <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork12" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="13" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork13" runat="server" Text='<%# Bind("DateWork13")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork13" runat="server" Text='<%# Bind("DateWork13")%>' Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork13" runat="server" Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="14" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork14" runat="server" Text='<%# Bind("DateWork14")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork14" runat="server" Text='<%# Bind("DateWork14")%>' Width="30px"/>
                                    </EditItemTemplate>
                                  <%--  <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork14" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="15" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork15" runat="server" Text='<%# Bind("DateWork15")%>' Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork15" runat="server" Text='<%# Bind("DateWork15")%>' Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork15" runat="server" Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="16" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork16" runat="server" Text='<%# Bind("DateWork16")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork16" runat="server" Text='<%# Bind("DateWork16")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork16" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="17" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork17" runat="server" Text='<%# Bind("DateWork17")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork17" runat="server" Text='<%# Bind("DateWork17")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork17" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="18" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork18" runat="server" Text='<%# Bind("DateWork18")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork18" runat="server" Text='<%# Bind("DateWork18")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork18" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="19" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork19" runat="server" Text='<%# Bind("DateWork19")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork19" runat="server" Text='<%# Bind("DateWork19")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork19" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="20" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork20" runat="server" Text='<%# Bind("DateWork20")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork20" runat="server" Text='<%# Bind("DateWork20")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork20" runat="server"  Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="21" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork21" runat="server" Text='<%# Bind("DateWork21")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork21" runat="server" Text='<%# Bind("DateWork21")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork21" runat="server"  Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="22" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork22" runat="server" Text='<%# Bind("DateWork22")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork22" runat="server" Text='<%# Bind("DateWork22")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork22" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="23" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork23" runat="server" Text='<%# Bind("DateWork23")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork23" runat="server" Text='<%# Bind("DateWork23")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork23" runat="server"  Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="24" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork24" runat="server" Text='<%# Bind("DateWork24")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork24" runat="server" Text='<%# Bind("DateWork24")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork24" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="25" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork25" runat="server" Text='<%# Bind("DateWork25")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork25" runat="server" Text='<%# Bind("DateWork25")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                  <%--  <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork25" runat="server"  Width="30px" />
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="26" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork26" runat="server" Text='<%# Bind("DateWork26")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork26" runat="server" Text='<%# Bind("DateWork26")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                <%--    <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork26" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="27" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork27" runat="server" Text='<%# Bind("DateWork27")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork27" runat="server" Text='<%# Bind("DateWork27")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                  <%--  <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork27" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="28" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork28" runat="server" Text='<%# Bind("DateWork28")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork28" runat="server" Text='<%# Bind("DateWork28")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                    <%--<FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork28" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="29" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork29" runat="server" Text='<%# Bind("DateWork29")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork29" runat="server" Text='<%# Bind("DateWork29")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                 <%--   <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork29" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                 <asp:TemplateField HeaderText="30" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork30" runat="server" Text='<%# Bind("DateWork30")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork30" runat="server" Text='<%# Bind("DateWork30")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                  <%--  <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork30" runat="server"  Width="30px"/>
                                    </FooterTemplate>--%>
                                  </asp:TemplateField>
                                  <asp:TemplateField HeaderText="31" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                    <asp:Label ID="lblDateWork31" runat="server" Text='<%# Bind("DateWork31")%>'  Width="30px"/>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                    <asp:TextBox ID="txtDateWork31" runat="server" Text='<%# Bind("DateWork31")%>'  Width="30px"/>
                                    </EditItemTemplate>
                                   <%-- <FooterTemplate>
                                        <asp:TextBox ID="txtpDateWork31" runat="server"  Width="30px"/>                                       
                                    </FooterTemplate>--%>
                                    </asp:TemplateField>
                                 <asp:TemplateField HeaderText="" ControlStyle-Width="30px" ItemStyle-HorizontalAlign="Center">                                             
                                   <%-- <FooterTemplate>
                                        <asp:Button ID="btnAdd" CommandName="AddNew" CssClass="Btn" runat="server" Text="Add" />                             
                                    </FooterTemplate>--%>
                                    </asp:TemplateField>
                                      <asp:CommandField ShowEditButton="True" ShowDeleteButton="true" />      
                                 
                           </Columns>
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </table>
                        </fieldset>
                </td>
                <td></td>
            </tr> 
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
