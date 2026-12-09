<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="UOM_Conversion.aspx.vb" Inherits="IBS.UOM_Conversion" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

<script type="text/javascript">
     
function OpenPopupUOM(ctrl1, ctrl2) {
 window.open("PopUp/PopUOM.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
 return false;
            }

function getUOMValue(ctrl1, ctrl2, val1, val2) {
    document.getElementById(ctrl1).value = val1;
    document.getElementById(ctrl2).value = val2;
}

 </script>


    <h2>Parameter - Unit Of Measurement - Conversion</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
   <fieldset>
        <legend>List UOM</legend>
        <br />
        <asp:GridView ID="gvUOM" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowCommand="gvUOM_RowCommand" OnRowEditing="gvUOM_RowEditing"
            OnRowDeleting="gvUOM_RowDeleting" OnRowUpdating="gvUOM_RowUpdating"
            OnRowCancelingEdit="gvUOM_RowCancelingEdit" 
            OnRowDataBound="gvUOM_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
          
          
                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblUomStart" runat="server" Text='<%# Bind("UomStart") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfUomStartEdit" Value='<%# Eval("Fk_MsUomStart") %>' runat="server" />
                        <asp:TextBox ID="txtUomStartEdit" Width="80%" runat="server" Text='<%# Eval("UomStart") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowseUomStartEdit" runat="server" Text="..." CssClass="Btn" />
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:HiddenField ID="hfUomStart" runat="server" />
                        <asp:TextBox ID="txtUomStart" Width="80%" runat="server"></asp:TextBox>
                        <asp:Button ID="btnBrowseUomStart" runat="server" Text="..." CssClass="Btn" />
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Conversion" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                   <ItemTemplate>
                        <asp:Label ID="lblConversion" runat="server" Text='<%# Bind("Conversion") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:TextBox ID="txtConversionEdit" MaxLength="25" Width="80%" runat="server" Text='<%# Eval("Conversion") %>'></asp:TextBox>
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:TextBox ID="txtConversion" MaxLength="25" Width="80%" runat="server"></asp:TextBox>
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                </asp:TemplateField>

                <asp:TemplateField HeaderText="UOM" ItemStyle-CssClass="GvItem" ItemStyle-Width="500px">
                    <ItemTemplate>
                        <asp:Label ID="lblUomEnd" runat="server" Text='<%# Bind("UomEnd") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfUomEndEdit" Value='<%# Eval("Fk_MsUomEnd") %>' runat="server" />
                        <asp:TextBox ID="txtUomEndEdit" Width="80%" runat="server" Text='<%# Eval("UomEnd") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowseUomEndEdit" runat="server" Text="..." CssClass="Btn" />
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:HiddenField ID="hfUomEnd" runat="server" />
                        <asp:TextBox ID="txtUomEnd" Width="80%" runat="server"></asp:TextBox>
                        <asp:Button ID="btnBrowseUomEnd" runat="server" Text="..." CssClass="Btn" />
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="500px"></ItemStyle>
                </asp:TemplateField>


                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <EditItemTemplate>
                        <asp:LinkButton ID="lbUpdate" runat="server"
                            CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                        <asp:LinkButton ID="lbCancel" runat="server"
                            CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server" Width ="40px"
                            CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:LinkButton ID="lbAdd" runat="server" Width ="40px"
                            CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                    </FooterTemplate>

<FooterStyle HorizontalAlign="Center"></FooterStyle>

<ItemStyle HorizontalAlign="Center"></ItemStyle>
                </asp:TemplateField>
                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                    DeleteText="Delete" >
<ItemStyle HorizontalAlign="Center" Width="60px"></ItemStyle>
                </asp:CommandField>
         
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
