<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="WeightDataApproval_Detail.aspx.vb" Inherits="IBS.WeightDataApproval_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">


    </script>
    <h2>QC - Weight Data - Approval Detail</h2>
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
                    <asp:TextBox ID="txtweightdate" MaxLength="50" Width="157px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                            <asp:TextBox ID="txtplantweight" Width="161px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                                <%--<asp:HiddenField ID="hfWo" runat="server" />--%>
                                <asp:TextBox ID="txtWoReject" Width="158px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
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
                                <asp:TextBox ID="txtitemrejectcode" Width="158px" runat="server" CssClass="Txt" AutoPostBack="true" Enabled="false"></asp:TextBox>
                                <%--<asp:Button ID="btnBrowseItemReject" runat="server" Text="..." 
                        CssClass="Btn" />--%>
                            </td>
            </tr>
            <tr style="height: 30px; vertical-align: middle;">
                <td width="150px">
                    <b>Item Name<font color="#FF0000" size="2"> *</font></b>
                </td>
                <td>
                    <asp:TextBox ID="txtitemrejectname" MaxLength="50" Width="157px" runat="server" CssClass="Txt" enabled="false"></asp:TextBox>
                </td>
            </tr>
            
                </table>
            </fieldset>
                <fieldset>
                    <br />
                        <asp:GridView ID="gvWeight" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="TimeWeight" SortExpression="TimeWeight" HeaderText="Time" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data1" SortExpression="Data1" HeaderText="1" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data2" SortExpression="Data2" HeaderText="2" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data3" SortExpression="Data3" HeaderText="3" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data4" SortExpression="Data4" HeaderText="4" />
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data5" SortExpression="Data5" HeaderText="5"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data6" SortExpression="Data6" HeaderText="6"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data7" SortExpression="Data7" HeaderText="7"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data8" SortExpression="Data8" HeaderText="8"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data9" SortExpression="Data9" HeaderText="9"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data10" SortExpression="Data10" HeaderText="10"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data11" SortExpression="Data11" HeaderText="11"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data12" SortExpression="Data12" HeaderText="12"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data13" SortExpression="Data13" HeaderText="13"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data14" SortExpression="Data14" HeaderText="14"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data15" SortExpression="Data15" HeaderText="15"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data16" SortExpression="Data16" HeaderText="16"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data17" SortExpression="Data17" HeaderText="17"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data18" SortExpression="Data18" HeaderText="18"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data19" SortExpression="Data19" HeaderText="19"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data20" SortExpression="Data20" HeaderText="20"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data21" SortExpression="Data21" HeaderText="21"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data22" SortExpression="Data22" HeaderText="22"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data23" SortExpression="Data23" HeaderText="23"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data24" SortExpression="Data24" HeaderText="24"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data25" SortExpression="Data25" HeaderText="25"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data26" SortExpression="Data26" HeaderText="26"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data27" SortExpression="Data27" HeaderText="27"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data28" SortExpression="Data28" HeaderText="28"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data29" SortExpression="Data29" HeaderText="29"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data30" SortExpression="Data30" HeaderText="30"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data31" SortExpression="Data31" HeaderText="31"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data32" SortExpression="Data32" HeaderText="32"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data33" SortExpression="Data33" HeaderText="33"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data34" SortExpression="Data34" HeaderText="34"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data35" SortExpression="Data35" HeaderText="35"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data36" SortExpression="Data36" HeaderText="36"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data37" SortExpression="Data37" HeaderText="37"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data38" SortExpression="Data38" HeaderText="38"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data39" SortExpression="Data39" HeaderText="39"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="Data40" SortExpression="Data40" HeaderText="40"/>
                                <asp:BoundField ItemStyle-CssClass="gvWeight" DataField="TotalWeightData" SortExpression="TotalWeightData" HeaderText="Total Weight"/>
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
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
        <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

