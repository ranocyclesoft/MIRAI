<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Unposting_Detail.aspx.vb" Inherits="IBS.Unposting_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
   
    <h2>Finance & Accounting - Journal - Detail</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Header</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Ref Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                            <asp:Label ID="txtRefCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
            </tr>     
           
             

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Module<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtModule" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Doc. No<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtDocNo" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Created By<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtCreatedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Created Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px"><asp:Label ID="txtCreatedDt" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
        <br />

     <fieldset>
        <legend>Detail</legend>
        <br />
        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
            <asp:TemplateField HeaderText="No" ItemStyle-CssClass="gvItem" ItemStyle-Width="30px"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblNoACS" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" CssClass="gvItem" Width="30px"></ItemStyle>
                                </asp:TemplateField>
                                
                                <asp:TemplateField HeaderText="COA Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCOACode" runat="server" Text='<%# Bind("COACode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                
                                <asp:TemplateField HeaderText="COA Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCOAName" runat="server" Text='<%# Bind("COAName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Dr/Cr" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="100px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDrcr" runat="server" Text='<%# Bind("MutasiDr") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Value" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValue" runat="server" Text='<%# Bind("MutasiCr") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <fieldset>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 1300px;" align="right"><b>Balance</b></td>
                <td align="right">
                            <asp:Label ID="lblBalance" Width="200px" runat="server" CssClass="LblNoWidth"  Height="18px" >0.00</asp:Label>
                </td>
            </tr>     
           </table>
        </fieldset>
        <br />
   
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

