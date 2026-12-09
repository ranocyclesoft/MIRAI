<%@ Page  Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.master" CodeBehind="DocumentReminder_Add.aspx.vb" Inherits="IBS.DocumentReminder_New" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

     <script type="text/javascript">


         function OpenPopupEmployeeName(ctrl1, ctrl2) {
        window.open("PopUp/PopEmployeeName.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getEmployeeNameValue(ctrl1, ctrl2, val1, val2) {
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


    <h2>Utility - Document Reminder - New</h2>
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
                <td><asp:TextBox ID="txtDocumentName" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                </td>
            </tr>

            <tr style="height: 30px; vertical-align: middle;">
                        <td>
                            <b>Type <font color="#FF0000" size="2">*</font></b>
                        </td>
                        <td colspan="1">
                            <asp:RadioButtonList ID="rdbDocumentType" runat="server" RepeatColumns="3" autopostback ="true"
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
                            <asp:TextBox ID="txtEmployee" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseEmployee" runat="server" Text="..." CssClass="Btn" />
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
                            <asp:TextBox ID="txtDepartment" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseDepartment" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Document Due Date</b></td>
                <td><asp:TextBox ID="txtDueDate" Width="200px"  runat="server" CssClass="Txt" ></asp:TextBox>
                      <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />
                </td>
            </tr>

             <tr style="height:30px;vertical-align:middle;">
                <td width="150px"><b>Reminder Before</b></td>
                <td><asp:TextBox ID="txtReminder" Width="400px"  runat="server" CssClass="Txt" ></asp:TextBox>
                     <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender21" 
                                runat="server" FilterType="Numbers" TargetControlID="txtReminder" />
                </td>
            </tr>

            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks </b></td>
                <td><asp:TextBox ID="txtRemarks" MaxLength="100" Width="400px" runat="server" 
                        CssClass="Txt" TextMode="MultiLine"></asp:TextBox></td>
            </tr>
            
   
            
        </table>
    </fieldset>

    <fieldset>
     <legend>Detail</legend>
                    <br />
                    <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td width="150px">
                    <b>Document Code</b>
                </td>
                <td>
                    <asp:TextBox ID="txtDocumentDetailCode" Width="90%" runat="server"></asp:TextBox>
                </td>
                <td width="150px">
                    <b>File Name</b></td>
                <td>
                     <asp:FileUpload ID="FileUpload1" runat="server" />
                     <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="Upload" />
                </td>
            </tr>  
                        </table>  
<hr />
   <asp:GridView ID="GridView1" runat="server" Width="100%" ShowFooter="True"
   AutoGenerateColumns="false" HorizontalAlign="Center" OnRowDeleting="GridView1_RowDeleting">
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
                          <%--  <EditItemTemplate>
                                <asp:TextBox ID="txtDocumentDetailCodeEdit" Width="90%" runat="server" Text='<%# Eval("DocumentCode") %>'></asp:TextBox>
                            </EditItemTemplate>--%>
                            <%--<FooterTemplate>
                                <asp:TextBox ID="txtDocumentDetailCode" Width="90%" runat="server"></asp:TextBox>
                            </FooterTemplate>--%>
                            <ItemStyle CssClass="GvItem" Width="350px" />
                        </asp:TemplateField>   
                                                    
        <asp:BoundField DataField="FileName" HeaderText="File Name" />
        <asp:TemplateField ItemStyle-HorizontalAlign = "Center" 
            ItemStyle-CssClass="gvItem" ItemStyle-Width="30px">          
             <ItemTemplate>
               <asp:LinkButton ID="LnkDocument" Text='<%# Eval("FileName") %>' runat="server"></asp:LinkButton>
            </ItemTemplate>
             <ItemTemplate>
                <asp:LinkButton ID="lnkDownload" runat="server" Text="Download" OnClick="DownloadFile"
                    CommandArgument='<%# Eval("Pk_InventoryDocumentDetail") %>'></asp:LinkButton>
            </ItemTemplate>
          <ItemTemplate>
                <asp:LinkButton ID="lnkDownload1" runat="server" Text="Remove" OnClick="RemoveFile"
                    CommandArgument='<%# Eval("Pk_InventoryDocumentDetail") %>'></asp:LinkButton>
            </ItemTemplate>
        </asp:TemplateField>
             
    </Columns>
</asp:GridView>            
         <br />
   <br />
   <br />
        <asp:GridView ID="gvItem" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvItem_RowEditing" OnRowDeleting="gvItem_RowDeleting" 
            OnRowDataBound="gvItem_RowDataBound" Visible ="False" >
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
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDocumentDetailCodeEdit" Width="90%" runat="server" Text='<%# Eval("DocumentCode") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtDocumentDetailCode" Width="90%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="350px" />
                        </asp:TemplateField>   


                              <asp:TemplateField HeaderText="File Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="350px">
                            <EditItemTemplate>
                                <asp:FileUpload ID="FUDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:FileUpload ID="FUNewDocument" runat="server" ajaxcall="none" OnClientClick="aspnetForm.encoding = 'multipart/form-data';" />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="LnkDocument" Text='<%# Eval("FileName") %>' OnClick="LnkDocument_Click" runat="server">LinkButton</asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" VerticalAlign="Top" Width="20%" Wrap="False" />
                            <FooterStyle HorizontalAlign="Center" VerticalAlign="Middle" Wrap="False" />
                            <HeaderStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:TemplateField>  

                                 <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server"
                                    CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lbAdd" runat="server"
                                    CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                            </FooterTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>
                        <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                            DeleteText="Remove" >
                        <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:CommandField>   
            </Columns>
        </asp:GridView>
    </fieldset>

    <br />
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
