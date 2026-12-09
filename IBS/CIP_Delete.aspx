<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="CIP_Delete.aspx.vb" Inherits="IBS.CIP_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <h2>Finance & Accounting - Construction in Progress - Delete</h2>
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
                <td style="width: 125px"><b>CIP Code</b></td>
                  <td>
                      <asp:Label ID="lblCIPCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>                       
                        </td>
            </tr>

             <tr style="vertical-align:middle;">

                <td style="width: 125px; height: 30px;">
                            <b>CIP Date</b>
                        </td>
                <td style="height: 30px"><asp:Label ID="lblDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>      
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 125px"><b>CIP Name</b></td>
                <td><asp:Label ID="lblCIPName" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label></td>
            </tr>
      
            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 125px"><b>Month</b></td>
                <td><asp:Label ID="lblCIPMonth" CssClass="LblNoWidth" runat="server" Width="75px"></asp:Label>&nbsp;Month</td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 125px"><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine" enabled ="false"></asp:TextBox></td>
            </tr>

                  <tr style="height:30px;vertical-align:middle;">
                <td>
                            <b> Closing </b>
                        </td>
                      <td><asp:Label ID="lblClosing" CssClass="LblNoWidth" runat="server" Width="400px"></asp:Label></td>
                    </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 125px">&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
        </table>
    </fieldset>
    <fieldset>
        <legend>Detail</legend>
        <br />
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
                                                                
                
                                  <asp:TemplateField HeaderText="CIP Detail Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                          <asp:HiddenField ID="hfCIPDetailNameGR" runat="server" Value='<%# Eval("Fk_TrGoodReceive") %>'  />
                                        <asp:Label ID="lblCIPDetailName" runat="server" Text='<%# Bind("CIPDetailName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Quantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="Uom Quantity" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomQuantity" runat="server" Value='<%# Eval("Fk_UomQuantity") %>'  />
                                        <asp:Label ID="lblUomQuantity" runat="server" Text='<%# Bind("UomQuantity") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                    <asp:TemplateField HeaderText="COA Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfCOADetail" runat="server" Value='<%# Eval("Fk_MsCOA") %>'  />
                                        <asp:Label ID="lblCOADetail" runat="server" Text='<%# Bind("COACode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="COA Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCOADetailName" runat="server" Text='<%# Bind("COAName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPrice" runat="server" Text='<%# Bind("Price") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                               
            </Columns>
        </asp:GridView>
    </fieldset>
    
       <table width="70%">
           <tr style="height:30px;vertical-align:middle; font-family:Arial">
                <td style="width: 110px" class="style2"><b>Total Price :</b></td>
                <td class="style1" style="width: 15px">&nbsp;</td>
                <td><asp:Label ID="lblTotalPrice" runat="server" CssClass="LblNoWidth" 
                        Height="16px"></asp:Label></td>
            </tr>
            
        </table>      

    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
