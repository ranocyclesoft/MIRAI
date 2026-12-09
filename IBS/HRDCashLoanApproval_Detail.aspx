<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="HRDCashLoanApproval_Detail.aspx.vb" Inherits="IBS.HRDCashLoanApproval_Detail" %>

<%--<%@ Register Assembly="TimePicker" Namespace="MKB.TimePicker" TagPrefix="cc1"%>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
</script>

    <h2>HRD - Cash Loan - Approval Detail</h2>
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
        <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Cash Loan No</b>
                        </td>
                        <td>
                            <%--<asp:Label ID="txtCashBondNo" Width="400px" runat="server" CssClass="LblNoWidth" Font-Bold="true" >[Auto Generate By System]</asp:Label>--%>
                            <asp:TextBox ID="txtCashBondNo" MaxLength="20" Width="293px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true" Text="-Auto Generated-"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Cash Loan Date</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreateDate" MaxLength="20" Width="294px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                <td><b>NIK<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCode" runat="server" />
                            <asp:TextBox ID="txtCode" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnBrowseCode" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="250px">
                            <b>Employee Name</b>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCreatorName" MaxLength="100" Width="300px" runat="server" CssClass="Txt"
                                Enabled="false" Font-Bold="true"></asp:TextBox>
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
                            <asp:TextBox ID="txtCreatorDept" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="BtnDept" runat="server" Text="..." CssClass="Btn" />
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
                            <asp:TextBox ID="txtCreatorPosition" Width="297px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                            <asp:Button ID="btnPosition" runat="server" Text="..." CssClass="Btn" />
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
                            <asp:DropDownList ID="ddPurposeLoan" runat="server" Enabled="false">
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
                                Font-Bold="true" Enabled="false"></asp:TextBox>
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
                    </tr>
                    <tr style="height: 30px; vertical-align: middle;">
                        <td width="300px">
                            <b>Term Of Payment</b> &nbsp; <span style="color: red"><b>*</b></span>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMonthRequested" runat="server" MaxLength="2" Width="20px" CssClass="Txt"
                                Font-Bold="true" AutoPostBack="true" Enabled="false"></asp:TextBox>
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
                                    <asp:GridView ID="gvEmployee" runat="server" Width="100%" ShowFooter="True" AutoGenerateColumns="False"
                            HorizontalAlign="Center" EmptyDataText="No Data Seleted" Enabled="false">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <PagerStyle CssClass="GvPager" />
                            <Columns>
                                <asp:BoundField ItemStyle-CssClass="gvEmployee" ItemStyle-Width="100px" DataField="PaymentDate" SortExpression="PaymentDate" HeaderText="Payment Date" DataFormatString="{0:dd-MMM-yyyy}" />
                                <asp:BoundField ItemStyle-CssClass="gvEmployee" ItemStyle-Width="100px" DataField="PayAmount" SortExpression="PayAmount" HeaderText="Pay Amount" />
                            </Columns>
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
    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td width="200px"><b>Created By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
                <td width="200px"><b>Last Approval Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovalStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>PIC Name</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblPICName" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approved By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                <td width="200px"><b>Last Approval Remarks</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>

            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Finish Workflow</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblFinishWorflow" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td><b>Approval Remarks<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtApprovalRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" 
        TabIndex="1" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" 
        TabIndex="2" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" 
        TabIndex="3" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" 
        TabIndex="4" />
</asp:Content>
