<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PayrollProcess_View.aspx.vb" Inherits="IBS.PayrollProcess_View" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";
        
        
        function OpenPopupPositionProcesSalary(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopPositionProcesSalary.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getPositionProcesSalaryValue(ctrl1, ctrl2,ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            //__doPostBack(ctrl2, '');
        }

    </script>

<h2>HRD - Payrol Process - New</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Process</legend>
        <table width="80%">
            <tr style="vertical-align:middle;">
                <td width="250px" valign="bottom" style="height: 30px"><b>Last Process Date</b></td>
                <td width="250px" valign="bottom" style="height: 30px"><b>Process Date</b></td>
                <td width="250px" valign="bottom" style="height:30px" id="processsalarythr" runat="server"><b>Process</b></td>
                <td width="250px" valign="bottom" style="height:30px"><b>Batch</b></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td width="250px" valign="top">
                
                     <asp:TextBox ID="txtLastProcessDate" runat="server" CssClass="Txt" MaxLength="50" 
                        Width="150px" Enabled="false"></asp:TextBox>
                    <asp:HiddenField ID="hfPK" runat="server" />
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtLastProcessDate" />
                </td>
                <td width="250px" valign="top">
                
                     <asp:TextBox ID="txtProcessDate" runat="server" CssClass="Txt" MaxLength="50" 
                        Width="150px" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender1" Format="d-MMM-yyyy" runat="server"
                                TargetControlID="txtProcessDate" />
                </td>
                
              <td width="250px" valign="top" runat="server" id="salarythr">
                    <asp:dropdownlist ID="ddlProcess" Width="132px" MaxLength="50" CssClass="Txt" runat="server" OnSelectedIndexChanged="ddlProcess_SelectedIndexChanged" AutoPostBack="true">
                        
                    <asp:ListItem Value="Salary">Salary</asp:ListItem>
                        <asp:ListItem Value="THR">THR</asp:ListItem>
                    
                    </asp:dropdownlist>

                </td>
                <td width="250px" valign="top">
                    <asp:dropdownlist ID="ddlBatch" Width="51px" MaxLength="50" CssClass="Txt" runat="server" OnSelectedIndexChanged="ddlBatch_SelectedIndexChanged" AutoPostBack="true">
                        <asp:ListItem Value="1">1</asp:ListItem>
                    <asp:ListItem Value="2">2</asp:ListItem>
                    <asp:ListItem Value="3">3</asp:ListItem>
                    
                    </asp:dropdownlist>

                </td>

                
            </tr>
            
        </table>
    </fieldset>
    
    
    <br />
    <fieldset id="ItemRequest" runat="server">
        <legend>List Of Position</legend>
        <br />
        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvItem" runat="server" Width="70%" ShowFooter="True"
                    AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
                    OnRowCommand="gvItem_RowCommand" OnRowEditing="gvItem_RowEditing"
                    OnRowDeleting="gvItem_RowDeleting" OnRowUpdating="gvItem_RowUpdating"
                    OnRowCancelingEdit="gvItem_RowCancelingEdit" 
                    OnRowDataBound="gvItem_RowDataBound" >
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Position Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblPosition" runat="server" Text='<%# Bind("PositionCode") %>'></asp:Label>
                            </ItemTemplate>                       
                            <FooterTemplate>
                                <asp:HiddenField ID="hfPosition" runat="server" />
                                <asp:TextBox ID="txtPosition" Width="70%" runat="server"></asp:TextBox>
                                <asp:Button ID="btnBrowsePosition" runat="server" Text="..." CssClass="Btn" />
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Position Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="lblPositionName" runat="server" Text='<%# Bind("PositionName") %>'></asp:Label>
                            </ItemTemplate>                         
                            <FooterTemplate>
                               <asp:TextBox ID="txtPositionName" MaxLength="100" Width="70%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:TemplateField>
                          <asp:TemplateField HeaderText="Status Approval" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblStatusApprove" runat="server" Text='<%# Bind("ApprovalStatus") %>'></asp:Label>
                            </ItemTemplate>
                           <%-- <EditItemTemplate>                              
                                <asp:Label ID="LblStatusAppEdit" Width="70%" runat="server" Text='<%# Eval("ApprovalStatus") %>'></asp:Label>                             
                            </EditItemTemplate>--%>
                            <FooterTemplate>
                                 <asp:Label ID="LblStatusApp" Width="70%" runat="server" Text=''></asp:Label>     
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                           <%-- <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server"
                                    CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>--%>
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
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <asp:Button ID="btnNew" runat="server" Text="Process" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />

</asp:Content>
