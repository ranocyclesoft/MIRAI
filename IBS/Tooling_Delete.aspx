<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Tooling_Delete.aspx.vb" Inherits="IBS.Tooling_Delete" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    
    </script>
    <h2>Parameter - Tooling - Delete</h2>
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

                <td style="width: 150px"><b>Tooling Code</b></td>
                <td>
                            <asp:Label ID="lblToolingCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
            </tr>
            
             <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Tooling Name</b></td>
                <td>
       <asp:Label ID="lblToolingName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

                  <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;"><b>Tooling Date</b></td>
                <td style="height: 30px">
                      <asp:Label ID="lblToolingDate" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

           <%--   <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tooling Type</b>&nbsp;
                            </td>
                           <td colspan="1">
                            <asp:RadioButtonList ID="rdbToolingMaleFemale" runat="server" RepeatColumns="3" 
                                Width="265px" Enabled="false">
                                <asp:ListItem Value="Male">Male</asp:ListItem>
                                <asp:ListItem Value="Female">Female</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                            </tr>--%>

        

     

            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Tooling Type</b>
                            </td>
                          <td style="height: 30px">
                      <asp:Label ID="lblToolingType" Width="150px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
                            </tr>

             <tr style="height: 30px; vertical-align: middle;">
                <td style="width: 150px"><b>Cavity </b></td>
                <td> <asp:Label ID="lblCavity" Width="75px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                &nbsp;Cavity</td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                            <td style="width: 150px">
                                <b>Category</b>
                            </td>
                        <td style="height: 30px">
                      <asp:Label ID="lblCategory" Width="150px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
                            </tr>

          

          <%--   <tr style="height:30px;vertical-align:middle ">
        <td style="width: 150px">
                                <b>FG Code</b>
                            </td>
                            <td>
                                <asp:HiddenField ID="hfItemCode" runat="server" />
                                   <asp:Label ID="lblItemCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                            </td>
        </tr>

            <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;" class="style1"><b>FG Name</b></td>
                    <td style="height: 30px">
                 <asp:Label ID="lblItemName" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    </td>
            </tr>

               <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;" class="style1"><b>FG Name</b></td>
                    <td style="height: 30px">
                 <asp:Label ID="lblItemCategory" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px" class="style1"><b>Part Number</b></td>
                    <td>  
                         <asp:Label ID="lblPartNumber" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    </td>
            </tr>--%>

                <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>Customer Code</b>
                        </td>
                        <td>
                            <asp:HiddenField ID="hfCustomerCode" runat="server" />
                              <asp:Label ID="lblCustomerCode" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td></tr>

            <tr style="height: 30px; vertical-align: middle;">
                        <td style="width: 150px">
                            <b>Customer Name</b>
                        </td>
                        <td>
                             <asp:Label ID="lblCustomerName" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                    </tr>

              <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Start Date</b></td>
                <td><asp:Label ID="lblStartDate" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

            <tr style="vertical-align:middle;">
                <td style="width: 150px; height: 30px;"><b>Finish Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblFinishDate" Width="100px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>

       <%--     <tr style="height:30px;vertical-align:middle;">
                <td style="width: 150px"><b>Machine<font color="#FF0000" size="2"> *</font></b></td>
                <td> <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfMachine" runat="server" />
                            <asp:TextBox ID="txtMachine" Width="400px" runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                        </ContentTemplate>
                    </asp:UpdatePanel></td> </tr>--%>

           
           
             <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Dimension</b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtDimensionLength" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtDimensionWidth" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtDimensionHeight" Width="50px"  runat="server" CssClass="Txt" enabled ="false"></asp:TextBox>
                    &nbsp;<asp:Label ID="lblUomDimension" runat="server"></asp:Label>
                    
                </td>
                
            </tr>

            </table>
    </fieldset>
    <br />
          
      <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">              
                         </table>
         <br />
    <asp:GridView ID="gvItemParent" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Selected">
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
                                <asp:TemplateField HeaderText="Item Parent Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblToolingDetailName" runat="server" Text='<%# Bind("ItemParentCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Item Parent Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("ItemParentName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle  Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Item Category Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                       <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("ItemCategoryName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                               
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
           
                <fieldset>
                    <legend>Detail</legend>
                    <br />
                    <table width="100%">

                       

                        </table>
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
                                                                
                
                                <asp:TemplateField HeaderText="Item Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblToolingDetailName" runat="server" Text='<%# Bind("ToolingDetailName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("Total") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle HorizontalAlign="Center" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfUomTotal" runat="server" Value='<%# Eval("Fk_UomTotal") %>'  />
                                        <asp:Label ID="lblUomTotal" runat="server" Text='<%# Bind("UomTotal") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="350px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="350px"></ItemStyle>
                                </asp:TemplateField>

                               
            </Columns>
        </asp:GridView>
    </fieldset>

    <br />
    
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
