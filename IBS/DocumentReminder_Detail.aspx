<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="DocumentReminder_Detail.aspx.vb" Inherits="IBS.DocumentReminder_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Utility - Document Reminder - Detail</h2>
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

                <td width="150px"><b>Document Code</b></td>
                <td>
                            <asp:Label ID="lblDocumentCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Document Actual Date</b></td>
                <td><asp:TextBox ID="txtActualDate" Width="200px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                      <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtActualDate" />
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Document Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtDocumentName" Width="400px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                </td>
            </tr>
              <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Type <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="rdbDocumentType" runat="server" RepeatColumns="3" autopostback ="true" Enabled="false"
                                Width="265px">
                                <asp:ListItem Value="Employee" Selected="True">Employee</asp:ListItem>
                                <asp:ListItem Value="Department">Department</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
            </tr>

         <tr style="height:30px;vertical-align:middle;" id="Employee" runat="server">
                <td><b>Reminder To</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfEmployee" runat="server" />
                            <asp:TextBox ID="txtEmployee" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
               
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

            
            <tr style="height:30px;vertical-align:middle;" id="Department" visible ="false" runat="server">
                <td><b>Department To</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" >
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDepartment" runat="server" />
                            <asp:TextBox ID="txtDepartment" Width="400px" runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                     
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Document Due Date</b></td>
                <td><asp:TextBox ID="txtDueDate" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                      <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Reminder Before</b></td>
                <td><asp:TextBox ID="txtReminder" Width="400px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" 
                                runat="server" FilterType="Numbers" TargetControlID="txtReminder" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks </b></td>
                <td><asp:TextBox ID="txtRemarks" MaxLength="100" Width="400px" Rows="5" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" Enabled="false"></asp:TextBox></td>
            </tr>

           <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>

     <fieldset>
        <legend>Detail</legend>
        <br />      
         <%--yg aslinya--%>
        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected"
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
                                                                
                
                        <asp:TemplateField HeaderText="Document Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDocumentDetailCode" runat="server" Text='<%# Bind("DocumentCode") %>'></asp:Label>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="350px" />
                        </asp:TemplateField>   


                              <asp:TemplateField HeaderText="File Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="350px">
                           
                            <ItemTemplate>
                                <asp:LinkButton ID="LnkDocument" Text='<%# Eval("FileName") %>' OnClick="LnkDocument_Click" runat="server">LinkButton</asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="20%" Wrap="False" />
                            <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" Wrap="False" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>  
                      <%--  <asp:TemplateField HeaderText="Download" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:LinkButton ID="lblDownload" runat="server" Text="Download" CommandArgument='<%# Eval("Pk_InventoryDocumentDetail") %>' OnClick="DownloadFile" ></asp:LinkButton>
                            </ItemTemplate>
                            
                            <ItemStyle CssClass="GvItem" Width="350px" />
                        </asp:TemplateField>--%>   
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

