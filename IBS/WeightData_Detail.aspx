<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="WeightData_Detail.aspx.vb" Inherits="IBS.WeightData_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   <script type = "text/javascript">
        function isAlphaNumeric(keyCode)
        {
            return ((keyCode >= 48 && keyCode <= 57) || (keyCode >= 65 && keyCode <= 90) || keyCode == 8)
        }
    </script>
    <h2>QC - Weight Data - Detail</h2>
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
        <tr>
                <asp:HiddenField ID="hfPlantReject" runat="server" Visible="false"/>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Weight Data Code<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:Label ID="txtweightcode" Width="249px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Weight Data Date<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtweightdate" MaxLength="50" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxtoolkit:calendarextender ID="CalendarExtender3" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtweightdate" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;" runat="server">
                <td><b>Plant<font color="#FF0000" size="2">*</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPlantWeight" runat="server" />
                            <asp:TextBox ID="txtplantweight" Width="150px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnBrowsePlantWeight" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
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
                                <asp:TextBox ID="txtitemrejectcode" Width="150px" runat="server" CssClass="Txt" onkeydown = "return isAlphaNumeric(event.keyCode);" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="btnBrowseItemReject" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Item Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtitemrejectname" MaxLength="50" Width="150px" runat="server" onkeydown = "return isAlphaNumeric(event.keyCode);" CssClass="Txt" enabled="false"></asp:TextBox>
                </td>
            </tr>
            
                </table>
            </fieldset>
                <br />
                <fieldset>
        <legend>Detail Weight Data</legend>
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

                                <asp:TemplateField HeaderText="Time Weight" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTimeWeight" runat="server" Text='<%# Bind("TimeWeight") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="1" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData1" runat="server" Text='<%# Bind("Data1") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="2" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData2" runat="server" Text='<%# Bind("Data2") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="3" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData3" runat="server" Text='<%# Bind("Data3") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="4" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData4" runat="server" Text='<%# Bind("Data4") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="5" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData5" runat="server" Text='<%# Bind("Data5") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="6" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData6" runat="server" Text='<%# Bind("Data6") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="7" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData7" runat="server" Text='<%# Bind("Data7") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="8" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData8" runat="server" Text='<%# Bind("Data8") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="9" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData9" runat="server" Text='<%# Bind("Data9") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="10" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData10" runat="server" Text='<%# Bind("Data10") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="11" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData11" runat="server" Text='<%# Bind("Data11") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="12" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData12" runat="server" Text='<%# Bind("Data12") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="13" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData13" runat="server" Text='<%# Bind("Data13") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="14" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData14" runat="server" Text='<%# Bind("Data14") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="15" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData15" runat="server" Text='<%# Bind("Data15") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="16" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData16" runat="server" Text='<%# Bind("Data16") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="17" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData17" runat="server" Text='<%# Bind("Data17") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="18" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData18" runat="server" Text='<%# Bind("Data18") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="19" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData19" runat="server" Text='<%# Bind("Data19") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="20" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData20" runat="server" Text='<%# Bind("Data20") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="21" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData21" runat="server" Text='<%# Bind("Data21") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="22" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData22" runat="server" Text='<%# Bind("Data22") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="23" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData1" runat="server" Text='<%# Bind("Data23") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="24" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData24" runat="server" Text='<%# Bind("Data24") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="25" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData25" runat="server" Text='<%# Bind("Data25") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="26" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData26" runat="server" Text='<%# Bind("Data26") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="27" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData27" runat="server" Text='<%# Bind("Data27") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="28" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData28" runat="server" Text='<%# Bind("Data28") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="29" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData29" runat="server" Text='<%# Bind("Data29") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="30" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData30" runat="server" Text='<%# Bind("Data30") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="31" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData31" runat="server" Text='<%# Bind("Data31") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="31" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData31" runat="server" Text='<%# Bind("Data31") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="32" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData32" runat="server" Text='<%# Bind("Data32") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="33" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData33" runat="server" Text='<%# Bind("Data33") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="34" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData34" runat="server" Text='<%# Bind("Data34") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="35" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData35" runat="server" Text='<%# Bind("Data35") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="36" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData36" runat="server" Text='<%# Bind("Data36") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="37" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData37" runat="server" Text='<%# Bind("Data37") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="38" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData38" runat="server" Text='<%# Bind("Data38") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="39" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData39" runat="server" Text='<%# Bind("Data39") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="40" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblData40" runat="server" Text='<%# Bind("Data40") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total Weight Data" ItemStyle-CssClass="gvWeight" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalWeightData" runat="server" Text='<%# Bind("TotalWeightData") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvWeight" Width="100px"></ItemStyle>
                                </asp:TemplateField>
                                </Columns>
                        </asp:GridView>
                </fieldset>
    <br />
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
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

