<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="OverHeadCost_Edit.aspx.vb" Inherits="IBS.OverHeadCost_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <script type="text/javascript">
         
          function OpenPopupDepartment(ctrl1, ctrl2) {
              window.open("PopUp/PopDepartment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getDepartmentValue(ctrl1, ctrl2, val1, val2) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
          }

          function OpenPopupCOA(ctrl1, ctrl2, ctrl3) {
              window.open("PopUp/PopCOA.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getCOAValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
              document.getElementById(ctrl3).value = val3;
          }

          //function OpenPopupCOAPlant(ctrl1, ctrl2) {
          //    window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
          //    return false;
          //}

          //function getCOAValue(ctrl1, ctrl2, val1, val2) {
          //    document.getElementById(ctrl1).value = val1;
          //    document.getElementById(ctrl2).value = val2;
          //    __doPostBack(ctrl2, '');
          //}

       
    </script>
    <h2>Finance - Overhead Cost - Edit</h2>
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

                <td style="width: 85px" class="style1"><b>Overhead Code<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 217px">
                            <asp:Label ID="txtOHCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
                
               <td style="height: 30px; width: 81px;"><b>Overhead Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtOHDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>COA<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">

                    <asp:HiddenField ID="hfCOA" runat="server" />
                           <asp:TextBox ID="txtCOA" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnCOA" runat="server" Text="..." CssClass="Btn" />
                      
                </td>
               
                <td style="height: 30px; width: 81px;"><b>Overhead Type<font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                            <asp:TextBox ID="txtOHType" Width="200px" runat="server" ReadOnly="true" CssClass="Txt" ></asp:TextBox>
                            
                    </td>
            </tr>

            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Department<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">
                      
                    <asp:HiddenField ID="hfDept" runat="server" />
                           <asp:TextBox ID="txtDepartment" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowseDept" runat="server" Text="..." CssClass="Btn" />

                           
                </td>
               

                 <td style="height: 30px; width: 81px;"><b>Amount<font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                            <asp:TextBox ID="txtAmount" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtAmount_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtAmount" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />

                            
                    </td>
               
            </tr>

            

            <tr style="vertical-align:middle;">
                  
                  <td style="width: 85px" class="style1"><b>Description</b></td>
                <td style="width: 217px">
                   <asp:TextBox ID="txtDescription" Width="300px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>
  </td>

                 
            </tr>
                       
           </table>
        </fieldset>
        

    
    
     <br />
    
   
   
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

