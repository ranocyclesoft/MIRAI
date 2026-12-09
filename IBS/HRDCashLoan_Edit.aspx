<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="HRDCashLoan_Edit.aspx.vb" Inherits="IBS.HRDCashLoan_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
    function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
        window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        document.getElementById(ctrl3).value = val3;
    }
    function OpenPopupPosition(ctrl1, ctrl2) {
        window.open("PopUp/PopPosition.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getPositionValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    function OpenPopupDepartment(ctrl1, ctrl2) {
        window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

    function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
    }
    </script>
    <h2>
        HRD - Cash Loan - Edit</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
                <legend>Requestor Detail</legend>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Cash Loan Code</b>
                        </td>
                        <td>
                            <asp:Label ID="txtNo" runat="server" CssClass="LblNoWidth" Height="18px" Width="400px">[Auto Generate By System]</asp:Label>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Cash Loan Date</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreateDate" MaxLength="20" Width="290px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                <td><b>NIK<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCode" runat="server" />
                            <asp:TextBox ID="txtCode" Width="290px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="btnBrowseCode" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Employee Name</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreatorName" MaxLength="100" Width="290px" runat="server" CssClass="Txt"
                                Enabled="false"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Department<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDept" runat="server" />
                            <asp:TextBox ID="txtCreatorDept" Width="290px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="BtnDept" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Position<font color="#FF0000" size="2"> *</font></b>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfPosition" runat="server" />
                            <asp:TextBox ID="txtCreatorPosition" Width="290px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <%--<asp:Button ID="btnPosition" runat="server" Text="..." CssClass="Btn" />--%>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </fieldset>
    <br />
    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
        <ContentTemplate>
            <fieldset>
                <legend>Cash Loan Detail</legend>
                <br />
                <table width="100%">
                    <tr style="vertical-align: middle;">
                        <td width="300px" style="height: 30px">
                            <b>Loan Purposes</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td style="height: 30px">
                            <asp:DropDownList ID="ddPurposeLoan" runat="server">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="300px">
                            <b>Previous Loan</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPrevLoan" MaxLength="10" Width="100px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true"></asp:TextBox>
                                
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="300px">
                            <b>Loan Needed</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            <asp:TextBox ID="txtLoanNeeded" MaxLength="10" Width="100px" runat="server" CssClass="Txt"
                                Font-Bold="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="ftbBasicSalary" runat="server" TargetControlID="txtLoanNeeded" 
                           FilterType="Custom, Numbers" ValidChars=",." />
                            <%--<asp:RequiredFieldValidator ID="rfvLoanNeeded" ControlToValidate="txtLoanNeeded" runat="server" ErrorMessage="Loan Needed must be filled" Display="Dynamic"></asp:RequiredFieldValidator>&nbsp;
                    <asp:RegularExpressionValidator ID="revLoanNeeded" ControlToValidate="txtLoanNeeded" runat="server" ErrorMessage="Loan Needed must be number" ValidationExpression="\d+" Display="Dynamic"></asp:RegularExpressionValidator>&nbsp;--%>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="300px">
                            <b>Deduct From Salary</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            <asp:CheckBox ID="cbDeductSalary" runat="server" Text="Yes" Enabled="true"  Checked="true" OnClick="return false;"/>
                            
                        </td>
                          <td>
                             <b><asp:Label ID="labelFullPaid" Text="Full Paid"  runat="server"/></b> 
                          <%--   <b>Full Paid </b>--%>
                        &nbsp;</td>
                        <td style="width: 582px">
                             <asp:CheckBox ID="cbFullPaid" runat="server" Text="Yes" />
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="300px">
                            <b>Term Of Payment</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMonthRequested" runat="server" MaxLength="2" Width="20px" CssClass="Txt"
                                Font-Bold="true" AutoPostBack="true"></asp:TextBox>
                                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtMonthRequested" FilterType="Numbers" />
                            Month(s)
                            <%--<asp:RequiredFieldValidator ID="rfvMonthRequested" ControlToValidate="txtMonthRequested" runat="server" ErrorMessage="Requested Month(s) must be filled" Display="Dynamic"></asp:RequiredFieldValidator>&nbsp;
                    <asp:RegularExpressionValidator ID="revMonthRequested" ControlToValidate="txtMonthRequested" runat="server" ErrorMessage="Requested Month(s) must be number" ValidationExpression="\d+" Display="Dynamic"></asp:RegularExpressionValidator>&nbsp;
                    <asp:RangeValidator ID="rvMonthRequested" runat="server" ControlToValidate="txtMonthRequested" Type="Integer" MinimumValue="1" MaximumValue="10" ErrorMessage="Must be between 1 - 10 months" Display="Dynamic"></asp:RangeValidator>--%>
                        </td>
                    </tr>
                    <%--<tr style="height:30px;vertical-align:middle;">
                <td width="300px"><b>Loan Approved *</b></td>
                <td>
                    <asp:TextBox ID="txtLoanApproved" MaxLength="100" Width="300px" runat="server" CssClass="Txt" Font-Bold="true"></asp:TextBox>
                    <asp:RequiredFieldValidator ID="rfvLoanApproved" ControlToValidate="txtLoanApproved" runat="server" ErrorMessage="Loan Approved must be filled" Display="Dynamic"></asp:RequiredFieldValidator>&nbsp;
                    <asp:RegularExpressionValidator ID="revLoanApproved" ControlToValidate="txtLoanApproved" runat="server" ErrorMessage="Loan Approved must be number" ValidationExpression="\d+" Display="Dynamic"></asp:RegularExpressionValidator>&nbsp;
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="300px"><b>Month(s) of Installment Approved *</b></td>
                <td>
                    <asp:TextBox ID="txtMonthApproved" runat="server" MaxLength="2" Width="20px" CssClass="Txt"></asp:TextBox> Month(s)
                    <asp:RequiredFieldValidator ID="rfvMonthApproved" ControlToValidate="txtMonthApproved" runat="server" ErrorMessage="Approved Month(s) must be filled" Display="Dynamic"></asp:RequiredFieldValidator>&nbsp;
                    <asp:RegularExpressionValidator ID="revMonthApproved" ControlToValidate="txtMonthApproved" runat="server" ErrorMessage="Approved Month(s) must be number" ValidationExpression="\d+" Display="Dynamic"></asp:RegularExpressionValidator>&nbsp;
                    <asp:RangeValidator ID="rvMonthApproved" runat="server" ControlToValidate="txtMonthApproved" Type="Integer" MinimumValue="1" MaximumValue="10" ErrorMessage="Must be between 1 - 10 months." Display="Dynamic"></asp:RangeValidator>
                </td>
            </tr>--%>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="300px">
                            <b>Installment per Month</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <ContentTemplate>
                                    <asp:GridView ID="GvCashBond" runat="server" Width="30%" AutoGenerateColumns="False"
                                        HorizontalAlign="Center" EmptyDataText="(No Data Available)" 
                                        Font-Bold="False">
                                        <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                                        <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                                        <AlternatingRowStyle CssClass="GvRowAlternate" />
                                        <PagerStyle CssClass="GvPager" />
                                        <Columns>
                                             <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>
                                            <asp:BoundField DataField="FkEmpLoan" HeaderText="Fk Emp Loan" NullDisplayText="[N/A]"
                                                Visible="false">
                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="10%" Wrap="False" />
                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Wrap="False" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PaymentDate" HeaderText="Payment Date" NullDisplayText="[N/A]"
                                                DataFormatString="{0:dd-MMM-yyyy}">
                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="10%" Wrap="False" />
                                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" Wrap="False" />
                                            </asp:BoundField>
                                            <asp:BoundField DataField="PayAmount" HeaderText="Amount" NullDisplayText="[N/A]"
                                                DataFormatString="{0:N}">
                                                <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" Width="10%" Wrap="False" />
                                                <ItemStyle HorizontalAlign="Right" VerticalAlign="Middle" Wrap="False" />
                                            </asp:BoundField>
                                                
                                        </Columns>
                                        <EmptyDataRowStyle ForeColor="Black" HorizontalAlign="Left" VerticalAlign="Middle" />
                                    </asp:GridView>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
            </fieldset>
            <br />
        </ContentTemplate>
    </asp:UpdatePanel>
    <%--<asp:UpdatePanel ID="UpdatePanelApprovalDetail" runat="server" Visible="false">
        <ContentTemplate>
            <fieldset>
                <legend>Approval Status Detail</legend>
                <asp:GridView ID="gvApproval" runat="server" Width="100%" AutoGenerateColumns="False"
                    HorizontalAlign="Center" PageSize="50" EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="RowNumber"
                            SortExpression="RowNumber" HeaderText="No">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="ApprovalLevel"
                            SortExpression="ApprovalLevel" HeaderText="Level">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="EmployeeCode"
                            SortExpression="EmployeeCode" HeaderText="Employee No">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="EmployeeName"
                            SortExpression="EmployeeName" HeaderText="Employee Name">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="ActionDate"
                            SortExpression="ActionDate" HeaderText="Action Date" DataFormatString="{0:dd-MMM-yyyy}">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="ApprovalStatus"
                            SortExpression="ApprovalStatus" HeaderText="Approval Status">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="50px" DataField="Remarks"
                            SortExpression="Remarks" HeaderText="Remarks">
                            <ItemStyle CssClass="GvItem" Width="50px" HorizontalAlign="Center" VerticalAlign="Middle">
                            </ItemStyle>
                        </asp:BoundField>
                    </Columns>
                </asp:GridView>
            </fieldset>
             <br />
        </ContentTemplate>
    </asp:UpdatePanel>--%>
    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
        <ContentTemplate>
            <fieldset>
                <br />
                <table width="100%">
                    <tr style="height: 30px; vertical-align:middle;">
                        <td width="250px" align="left">
                            <asp:Button ID="btnEdit" runat="server" Text="Edit" CssClass="Btn" style="height: 30px" />&nbsp
                            <asp:Button ID="btnCancel" runat="server" Text="Back" CssClass="Btn" CausesValidation="false" />
                        </td>
                    </tr>
                </table>
            </fieldset>
        </ContentTemplate>
    </asp:UpdatePanel>
</asp:Content>