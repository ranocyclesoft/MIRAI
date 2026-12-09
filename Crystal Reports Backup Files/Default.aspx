<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterNonPage.Master" CodeBehind="Default.aspx.vb" Inherits="IBS._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:Panel runat="server" ID="pnlTitle" Width="500px">
    <h2 style="font-family:Arial">Login Form</h2>
        <table width="100%">
            <tr>
                <td>
                    <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation"
                        DisplayMode="List" runat="server" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
                </td>
            </tr>
        </table>
        <table width="100%">
            <tr>
                <td>
                </td>
            </tr>
        </table>
    </asp:Panel>
                        <table cellpadding="0" cellspacing="0">
                            <tr style="height:30px;vertical-align:middle; font-family:Arial;">
                                <td valign="bottom">
                                    <b>Username</b>
                                </td>
                                <td valign="bottom" style="width: 218px">
                                    &nbsp;</td>
                                <td valign="bottom" 
                                    style="width: 372px; color: #000066; background-color: #FFFFFF">
                                    &nbsp;</td>
                            </tr>
                            <tr style="height:30px;vertical-align:middle; font-family:Arial;">
                                <td valign="top">
                                    <asp:TextBox ID="txtUsername" CssClass="Txt" runat="server"></asp:TextBox>
                                </td>
                                <td valign="top" style="width: 218px">
                                    &nbsp;</td>
                                <td valign="bottom" rowspan="0" 
                                    style="border-style: none; position:fixed; text-align: right; color: #000066; width: 372px; font-family:Arial; background-color: #FFFFFF">
                                    <b>Browser&nbsp;&nbsp; </b>
                                </td>
                            </tr>
                            <tr style="height:30px;vertical-align:middle; font-family:Arial;">
                                <td valign="bottom">
                                    <b>Password</b>
                                </td>
                                <td valign="bottom" style="width: 218px">
                                    &nbsp;</td>
                                <td valign="bottom" rowspan="0" 
                                    style="border-style: none; position:fixed; text-align: right; color: #000066; width: 372px; background-color: #FFFFFF";>
                                    Best View Using Internet Explorer Version 9 or Above&nbsp;&nbsp;
                                </td>
                            </tr>
                            <tr style="height:30px;vertical-align:middle; font-family:Arial;">
                                <td valign="top">
                                    <asp:TextBox ID="txtPassword" CssClass="Txt" TextMode="Password" runat="server"></asp:TextBox>
                                </td>
                                <td valign="top" style="width: 218px">
                                    &nbsp;</td>
                                <td valign="top" rowspan="0" 
                                    style="border-style: none; position:fixed; text-align: right; color: #000066; width: 372px; background-color: #FFFFFF">
                                    Google Chrome Version 27.0 or Above and Mozila FireFox&nbsp;&nbsp;
                                </td>
                            </tr>
                            <tr style="vertical-align:middle;">
                                <td align="right" style="height: 30px">
                                    <asp:LinkButton ID="lnkForgotPassword" Visible ="false"  runat="server" CssClass="linkButton">Forgot Password</asp:LinkButton>
                                </td>
                                <td align="right" style="width: 218px; height: 30px">
                                </td>
                                <td align="right" style="width: 372px; position:fixed; font-family:Arial; height: 30px; background-color: #FFFFFF">
                                    <asp:Label ID="lblVersion" runat="server" Font-Size="X-Small" 
                                        ForeColor="#3333CC"></asp:Label>
                                </td>
                            </tr>
                            <tr style="height:30px;vertical-align:middle; font-family:Arial;">
                                <td valign="bottom">
                                    <asp:Button ID="btnOk" runat="server" Text="Login" CssClass="Btn"/>
                                </td>
                                <td valign="bottom" style="width: 218px">
                                    &nbsp;</td>
                                <td valign="bottom" style="width: 372px">
                                    &nbsp;</td>
                            </tr>
                        </table>
                    </asp:Content>

