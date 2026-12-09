<%@ Page Title=".'. Integrated Business Solution .'." Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="Chamber_Detail.aspx.vb" Inherits="IBS.Chamber_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
    //BY_DM
    </script>
    <h2>Parameter - Steam Chamber - Detail</h2>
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

                <td width="150px"><b>Steam Chamber Code<font color="#FF0000" size="2"> *</font></b></td>
                <td>
                    <asp:Label ID="lblCode" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Steam Chamber Name<font color="#FF0000" size="2"> *</font></b></td>
                <td><asp:TextBox ID="txtName" Width="400px" runat="server" CssClass="Txt" 
                        Enabled="false" ></asp:TextBox></td>
            </tr>

               <tr style="vertical-align:middle;">
                <td width="150px" style="height: 30px"><b>Dimension<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">L :<asp:TextBox ID="txtChamberLength" Width="50px"  runat="server" enabled ="false" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; W :<asp:TextBox ID="txtChamberWidth" Width="50px"  runat="server" enabled ="false" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; X&nbsp;&nbsp; H :<asp:TextBox ID="txtChamberHeight" Width="50px"  runat="server" enabled ="false" CssClass="Txt" ></asp:TextBox>
                    &nbsp;&nbsp; Milimeter
                </td>
            </tr>
         
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description </b></td>
                <td><asp:TextBox ID="txtDescription" Width="400px" Rows ="5" runat="server" 
                        CssClass="Txt" Enabled="false" TextMode="MultiLine"></asp:TextBox></td>
            </tr>

           <tr style="height:30px;vertical-align:middle;">
                <td>&nbsp;</td>
                <td>
                    &nbsp;</td>
            </tr>
           </table>
    </fieldset>
    <br />
       <br />
     <fieldset>
        <legend>Detail Machine</legend>
        <br />
        <table width="100%">
           <%-- <tr style="height: 30px; vertical-align: middle;">
                   <td style="width: 150px">
                       <asp:Button ID="btnMachine" runat="server" Text="Add Machine" CssClass="Btn"  ClientIDMode="Static"/>
                   </td>                   
                   <td colspan="3" style="width: 783px">
                   &nbsp;</td>
            </tr>--%>
         </table>
         <br />       
        <asp:GridView ID="gvMachine1" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
          <%--  OnRowEditing="gvMachine_RowEditing" OnRowDeleting="gvMachine_RowDeleting" 
            OnRowDataBound="gvMachine_RowDataBound" >--%>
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
                                <asp:TemplateField HeaderText="Machine Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblToolingDetailName" runat="server" Text='<%# Bind("MachineCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Machine Name" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("MachineName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle  Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Machine Length" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                       <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("MachineLength") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                 <asp:TemplateField HeaderText="Machine Width" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="150px">
                                    <ItemTemplate>
                                       <asp:Label ID="lblTotal" runat="server" Text='<%# Bind("MachineWidth") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="150px"></ItemStyle>
                                </asp:TemplateField>
                                 <%--<asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>--%>
                                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbDelete" runat="server" CausesValidation="True" CommandName="Delete"
                                            Text="Delete"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>

