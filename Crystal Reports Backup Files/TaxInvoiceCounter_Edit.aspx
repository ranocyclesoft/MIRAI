<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="TaxInvoiceCounter_Edit.aspx.vb" Inherits="IBS.TaxInvoiceCounter_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Tax Invoice Counter - Edit</h2>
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

                <td style="width: 211px"><b>Tax Invoice No<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtno" MaxLength="50" Width="400px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                    TargetControlID ="txtno" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 211px"><b>Tax Invoice No Start<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtCode" MaxLength="50" Width="61px" runat="server" CssClass="Txt" AutoPostBack="true" OnTextChanged="txtCode_TextChanged"></asp:TextBox>
                <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                    TargetControlID ="txtCode" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />

                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 211px"><b>Tax Invoice No End<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtName" Width="61px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                    TargetControlID ="txtName" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />

                </td>
            </tr>
            
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 211px"><b>Start Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtstart" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt"></asp:TextBox>
                    &nbsp;<ajaxtoolkit:calendarextender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtstart" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 211px"><b>End Date<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtend" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt"></asp:TextBox>
                    &nbsp;<ajaxtoolkit:calendarextender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtend" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">

                <td style="width: 211px"><b>Counter</b></td>
                <td><asp:TextBox ID="txtconter" MaxLength="50" Width="61px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                    TargetControlID ="txtconter" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            </tr>
            </table>
    </fieldset>
    <br />
    
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

