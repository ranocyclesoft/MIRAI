<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="BankReconciliation_Edit.aspx.vb" Inherits="IBS.BankReconciliation_Edit" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <script type="text/javascript">
         

          function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
        }


        function OpenPopupARVoucher(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5) {
            window.open("PopUp/PopARVoucher.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getARVoucherValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, val1, val2, val3, val4, val5) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
            __doPostBack(ctrl5, '');
        }

       
    </script>
    <h2>Finance - Bank Reconciliation - Edit</h2>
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

                <td style="width: 85px" class="style1"><b>BR Code<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 217px">
                            <asp:Label ID="txtBRCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
                
               <td style="height: 30px; width: 81px;"><b>BR Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtBRDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">
                      <asp:HiddenField ID="hfPlant" runat="server" />
                           <asp:TextBox ID="txtPlant" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                </td>
               
                <td style="height: 30px; width: 81px;"><b>AR Voucher <font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                    <asp:HiddenField ID="hfAR" runat="server" />
                            <asp:TextBox ID="txtARCode" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnARVoucher" runat="server" Text="..." CssClass="Btn"/>
                   
                    </td>
            </tr>

            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Receivable Type<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">
                    
                           <asp:TextBox ID="txtReceivableType" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    
                </td>
               
                <td style="height: 30px; width: 81px;"><b>Payment Type<font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                    
                            <asp:TextBox ID="txtPaymentType" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                          
                    </td>
            </tr>

            <tr style="vertical-align:middle;">
                  
                  <td style="width: 85px" class="style1"><b>Total Receive</b></td>
                <td style="width: 217px">
                   <asp:TextBox ID="txtTotalReceive" Width="200px" runat="server" CssClass="Txt" OnTextChanged="txtTotalReceive_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                TargetControlID="txtTotalReceive" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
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

