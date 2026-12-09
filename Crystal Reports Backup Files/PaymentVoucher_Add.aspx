<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PaymentVoucher_Add.aspx.vb" Inherits="IBS.PaymentVoucher_Add" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <script type="text/javascript">
          function OpenPopupBank(ctrl1, ctrl2) {
              window.open("PopUp/PopBank.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getBankValue(ctrl1, ctrl2, val1, val2) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
          }





          function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        //__doPostBack(ctrl2, '');
        }

        function OpenPopupSupplierBank(ctrl1, ctrl2,ctrl3,ctrl4) {
            window.open("PopUp/PopBankSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierBankValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            //__doPostBack(ctrl2, '');
        }



        function OpenPopupSalaryPayment(ctrl1, ctrl2, ctrl3, ctrl4) {
            window.open("PopUp/PopSalaryPayment.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSalaryPaymentValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            //__doPostBack(ctrl2, '');
        }




        function OpenPopupSupplier(ctrl1, ctrl2) {
            window.open("PopUp/PopSupplier.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getSupplierValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');

        }

        function OpenPopupVRD(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopVendorReceivedDoc.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getVRDValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            //document.getElementById(ctrl4).value = val4;
            //document.getElementById(ctrl5).value = val5;
            //document.getElementById(ctrl6).value = val6;
            //document.getElementById(ctrl7).value = val7;
            __doPostBack(ctrl3, '');

        }

        function OpenPopupEmployeeNew(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopEmployeeNew.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getEmployeeNewValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            //document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl2, '');
        }

        function OpenPopupCOAPlant(ctrl1, ctrl2) {
            window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCOAValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }

        function OpenPopupCOAAll(ctrl1, ctrl2) {
            window.open("PopUp/PopCOAPlant.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCOAValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2, '');
        }



        function OpenPopupCashLoan(ctrl1, ctrl2, ctrl3, ctrl4) {
            window.open("PopUp/PopCashLoan.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCashLoanValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3, val4) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            __doPostBack(ctrl4, '');
        }
    </script>
    <h2>Finance - Payment Voucher - New</h2>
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

                <td style="width: 85px" class="style1"><b>Payment Voucher Code<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 217px">
                            <asp:Label ID="txtPVCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
                
               <td style="height: 30px; width: 81px;"><b>Payment Voucher Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtPVDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Payment <font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">
                    <asp:DropDownList ID="ddlPayment" runat="server" Width="215px" OnSelectedIndexChanged="ddlPayment_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Value="1">Vendor Payment</asp:ListItem>
                    <asp:ListItem Value="2">Cash Loan Payment</asp:ListItem>
                    <asp:ListItem Value="3">Salary Payment</asp:ListItem>
                    
                    </asp:DropDownList>
                </td>
               
                <td style="height: 30px; width: 81px;"><b>Payment Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;"><asp:DropDownList ID="ddlPaymentType" runat="server" Width="215px" OnSelectedIndexChanged="ddlPaymentType_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Value="1">Cash</asp:ListItem>
                    <asp:ListItem Value="2">Transfer</asp:ListItem>
                    <asp:ListItem Value="3">Cheque/Giro</asp:ListItem>
<%--                    <asp:ListItem Value="4">Letter Of Credit</asp:ListItem>--%>
                    <asp:ListItem Value="5">Petty Cash</asp:ListItem>
                    </asp:DropDownList></td>
            </tr>
            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 85px" class="style1"><b>Plant</b></td>
                <td style="width: 217px">
                    <asp:HiddenField ID="hfPlant" runat="server" />
                           <asp:TextBox ID="txtPlant" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                        
                </td>
                 <td style="height: 30px; width: 81px;" runat="server" id="Supplier1"><b>Supplier</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px; margin-left: 40px;" runat="server" id="Supplier2">
                     <asp:HiddenField ID="hfSupplier" runat="server" />
                            <asp:TextBox ID="txtSupplier" Width="200px" runat="server" CssClass="Txt" OnTextChanged="txtSupplier_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <asp:Button ID="btnSupplier" runat="server" Text="..." CssClass="Btn" />
                   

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
    <fieldset id="VendorPaymentTransfer" runat="server" visible="false">
        <legend>Payment Transfer / Giro / Petty Cash Detail</legend>
        <br />
         <table width="100%">
          <tr style="vertical-align:middle;" runat="server">
                
               <td style="height: 30px; width: 103px;"><b>Document Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDocCode" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td> 
                 

          
             
             </tr>
             <tr style="vertical-align:middle;" runat="server" id="ReqPettyCash">
                
               <td style="height: 30px; width: 103px;"><b>Requestor</b></td>
                <td style="height: 30px; width: 260px;">
                    <asp:HiddenField ID="hfRequest" runat="server" />
                    <asp:TextBox ID="txtRequest" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnRequest" runat="server" Text="..." CssClass="Btn" />
                </td> 
                 
                  <td style="height: 30px; width: 97px;"><b>Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:HiddenField ID="hfBankAll" runat="server" />
                    <asp:TextBox ID="txtBankAll" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBankAll" runat="server" Text="..." CssClass="Btn"  />
                    
                    
                </td>
             
             
             </tr>
             
            <%-- <tr style="vertical-align:middle;" runat="server" id="COA">
                
               <td style="height: 30px; width: 103px;"><b>COA Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:HiddenField ID="hfCOAAll" runat="server" />
                    <asp:TextBox ID="txtCOAAll" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                <asp:Button ID="btnCOAAll" runat="server" Text="..." CssClass="Btn"  />
                </td> 
                 
             
             </tr>--%>
              <tr style="vertical-align:middle;" runat="server" id="BankSupplier">
                           <td style="height: 30px; width: 103px;"><b>Supplier Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                    <asp:HiddenField ID="hfBank" runat="server" />
                    <asp:TextBox ID="txtBank" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBank" runat="server" Text="..." CssClass="Btn" />
                </td>



                  <td style="height: 30px; width: 97px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    
                   <asp:TextBox ID="txtDocDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDocDate" />
                    
                </td>
                 
                                    
             </tr>
              
             

             
              <tr style="vertical-align:middle;" runat="server" id="AccNo" >
                           <td style="height: 30px; width: 103px;"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">

                    <asp:TextBox ID="txtAccNo" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                
               

                 <td style="height: 30px; width: 97px;"><b>Account Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:TextBox ID="txtReceiptBy" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    
                    
                </td>
                  
             </tr>

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Admin Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                    


                      <asp:TextBox ID="txtAdminBank" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtAdminBank_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                TargetControlID="txtAdminBank" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />

                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Materai</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;">
                  <asp:TextBox ID="txtMaterai" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtMaterai_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server"
                                TargetControlID="txtMaterai" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />

                </td>
            
                      </tr>  



             <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                      <asp:TextBox ID="txtGrandTotal" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server"
                                TargetControlID="txtGrandTotal" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                                                       
                </td>
                   <td style="height: 30px; width: 97px;"><b>USD Convert</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;">
                  
                    <asp:TextBox ID="txtUSD" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtUSD_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server"
                                TargetControlID="txtUSD" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                    
                   
                </td>
             
                      </tr>  


              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                      <asp:TextBox ID="txtTotalPayment" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtTotalPayment_TextChanged" AutoPostBack="true" Enabled="false"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtTotalPayment" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                                                            
                </td>
                               
                      </tr>  
            
            </table>
         <br />
        
    </fieldset>

    <fieldset id="VendorPaymentCash" runat="server">
        <legend>Payment Cash</legend>
        <br />
         <table width="100%">
          <tr style="vertical-align:middle;" runat="server">
                
               <td style="height: 30px; width: 103px;"><b>Document Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDocCodeCash" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td> 
                 

              <td style="height: 30px; width: 97px;"><b>Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                 
                    
                    <asp:TextBox ID="txtNameCash" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                  
                    
                </td>
             
             </tr>
          

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDateCash" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender6" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDateCash" />
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;"><asp:TextBox ID="txtTotalCash" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtTotalCash_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server"
                                TargetControlID="txtTotalCash" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            
                      </tr>  
            </table>
         <br />
        
    </fieldset>

    <fieldset id="CashLoanPayment" runat="server" visible="false">
        <legend>Cash Loan Payment Detail</legend>
        <br />
         <table width="100%">
          <tr style="vertical-align:middle;" runat="server" id="Tr1">
                
               <td style="height: 30px; width: 103px;"><b>Document Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDocCLCode" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td> 
                 
             
             </tr>
            <%-- <tr style="vertical-align:middle;" runat="server" id="COA">
                
               <td style="height: 30px; width: 103px;"><b>COA Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:HiddenField ID="hfCOAAll" runat="server" />
                    <asp:TextBox ID="txtCOAAll" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                <asp:Button ID="btnCOAAll" runat="server" Text="..." CssClass="Btn"  />
                </td> 
                 
             
             </tr>--%>

              <tr style="vertical-align:middle;" runat="server" id="CashLoan">
                
               <td style="height: 30px; width: 103px;"><b>Cash Loan Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:HiddenField ID="hfCashLoan" runat="server" />
                    <asp:TextBox ID="txtCashLoan" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                 <asp:Button ID="btnCashLoan" runat="server" Text="..." CssClass="Btn"  />
                </td> 
               

                  
                 <td style="height: 30px; width: 97px;"><b>Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                   <asp:HiddenField ID="hfBankCL" runat="server" />
                    <asp:TextBox ID="txtBankCL" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBankCL" runat="server" Text="..." CssClass="Btn"  />
                    
                    
                </td>
                  
             
             </tr>

             
            
              <tr style="vertical-align:middle;" runat="server" id="Tr6" >
                           <td style="height: 30px; width: 103px;"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">

                    <asp:TextBox ID="txtAccNoCL" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                
               

                 <td style="height: 30px; width: 97px;"><b>Account Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:TextBox ID="txtAccNameCL" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    
                    
                </td>
                  
             </tr>

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDocDateCL" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender4" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDocDateCL" />
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;"><asp:TextBox ID="txtTotalCL" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtTotalCL_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txtTotalCL" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            
                      </tr>  
            </table>
         <br />
        
    </fieldset>

    <fieldset id="SalaryPayment" runat="server" visible="false">
        <legend>Salary Payment Detail</legend>
        <br />
         <table width="100%">
          <tr style="vertical-align:middle;" runat="server" id="Tr7">
                
               <td style="height: 30px; width: 103px;"><b>Document Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDocCodeSalary" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td> 
                 
             
             </tr>
           
             <tr style="vertical-align:middle;" runat="server" id="Salary">
                
               <td style="height: 30px; width: 103px;"><b>Salary Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:HiddenField ID="hfSalary" runat="server" />
                    <asp:TextBox ID="txtSalary" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                 <asp:Button ID="btnSalary" runat="server" Text="..." CssClass="Btn" />
                </td> 
               
                  <td style="height: 30px; width: 97px;"><b>Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:HiddenField ID="hfBankSalary" runat="server" />
                    <asp:TextBox ID="txtBankSalary" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBankSalary" runat="server" Text="..." CssClass="Btn"  />
                    
                    
                </td>
             
             </tr>

             

              <tr style="vertical-align:middle;" runat="server" id="Tr12" >
                           <td style="height: 30px; width: 103px;"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">

                    <asp:TextBox ID="txtAccNoSalary" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                
               

                 <td style="height: 30px; width: 97px;"><b>Account Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:TextBox ID="txtAccNameSalary" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    
                    
                </td>
                  
             </tr>

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;"><asp:TextBox ID="txtDocDateSalary" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <ajaxToolkit:CalendarExtender ID="CalendarExtender5" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDocDateSalary" />
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;"><asp:TextBox ID="txtTotalSalary" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtTotalSalary_TextChanged" AutoPostBack="true"></asp:TextBox>
                    <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID="txtTotalSalary" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>
            
                      </tr>  
            </table>
         <br />
        
    </fieldset>

    <br />
     <fieldset id="DetailSI" runat="server" >
        <legend>Vendor Received Detail </legend>
        <br />
         <table width="50%">
         
              <tr style="vertical-align:middle;">
                
               <td style="height: 30px; width: 165px;"><b>Vendor Receive Code<font color="#FF0000" size="2"> &nbsp;*</font></b></td>
                <td style="height: 30px; width: 420px;">
                   <%-- <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>--%>
                            <asp:HiddenField ID="hfVR" runat="server" />
                            <asp:TextBox ID="txtVRCode" Width="200px" runat="server" CssClass="Txt" OnTextChanged="txtVRCode_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnBrowseVR" runat="server" Text="..." CssClass="Btn" Enabled="false" />
                       <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
           

            </tr>

             
             <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 165px;"><b>Due Date<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 420px;">
                    <%--<asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>--%>
                            <asp:TextBox ID="txtDueDate" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />
                        <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                
             </tr>
             

             <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 165px;"><b>Description<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 420px;">
                    <%--<asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>--%>

                    <asp:TextBox ID="txtDescVendorInv" Width="300px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>

                            <%-- <asp:TextBox ID="txtTotalDetail" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtTotalDetail" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                         --%>
                        <%-- </ContentTemplate>
                    </asp:UpdatePanel>--%>
                </td>
                
             </tr>


                     
             
                        <tr>
                            <td style="width: 165px" >

                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Vendor Received" CssClass="Btn" />
                            </td>
                        </tr>
            </table>
         <br />
        <asp:GridView ID="gvInvoice" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvInvoice_RowEditing" OnRowDeleting="gvInvoice_RowDeleting" 
            OnRowDataBound="gvInvoice_RowDataBound" >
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
                                
               <asp:TemplateField HeaderText="Vendor Receive Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfVRCode" runat="server" Value='<%# Eval("pk_TrVendorReceived") %>'  />
                                        <asp:Label ID="lblDNCode" runat="server" Text='<%# Bind("VendorReceivedCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
             
                 <%--<asp:TemplateField HeaderText="Invoice Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfVRCodeDetail" runat="server" Value='<%# Eval("Pk_TrPaymentVoucherDetail") %>'  />
                                        <asp:Label ID="lblInvoiceCode" runat="server" Text='<%# Bind("InvoiceCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                <asp:TemplateField HeaderText="Invoice Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblInvoiceDate" runat="server" Text='<%# Bind("InvoiceDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>--%>

                  <asp:TemplateField HeaderText="Due Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDueDate" runat="server" Text='<%# Bind("DueDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                               
                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescVendorInv" runat="server" Text='<%# Bind("DescriptionVendorInv") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
                 

                             <%--   <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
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

      <fieldset>
        <legend id="ItemList" runat="server">List Of Item</legend>
        <asp:GridView ID="gvItem" runat="server" Width="100%"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available" OnRowEditing="gvItem_RowEditing"
                    OnRowUpdating="gvItem_RowUpdating" 
                    OnRowCancelingEdit="gvItem_RowCancelingEdit">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" 
                                    Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="VR GR Detail" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="False">
                            <ItemTemplate>
                                <asp:Label ID="lblVRGRDetail" runat="server" 
                                    Text='<%# Bind("VendorReceivedGRCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfVRGRDetailEdit" 
                                    Value='<%# Eval("Pk_TrVendorReceivedGR") %>' runat="server" />
                                <asp:Label ID="txtVRGRDetailEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("VendorReceivedGRCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Vendor Received Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px" Visible="True">
                            <ItemTemplate>
                                <asp:Label ID="lblVRCodeDetail" runat="server" 
                                    Text='<%# Bind("VendorReceivedCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfVRCodeDetailEdit" 
                                    Value='<%# Eval("Fk_TrVendorReceivedHeader") %>' runat="server" />
                                <asp:Label ID="txtVRCodeDetailEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("VendorReceivedCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Purchase Order Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblPO" runat="server" Text='<%# Bind("PurchaseOrderCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfPOEdit" Value='<%# Eval("Fk_PurchaseOrder") %>' 
                                    runat="server" />
                                <asp:Label ID="txtPOEdit" Width="80%" runat="server" 
                                    Text='<%# Eval("PurchaseOrderCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                         <asp:TemplateField HeaderText="Goods Receive Code" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblGR" runat="server" Text='<%# Bind("GoodReceiveCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfGREdit" Value='<%# Eval("Fk_GoodReceipt") %>' 
                                    runat="server" />
                                <asp:Label ID="txtGREdit" Width="80%" runat="server" 
                                    Text='<%# Eval("GoodReceiveCode") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>

                       

                        <asp:TemplateField HeaderText="Invoice Code" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblInvCode" runat="server" Text='<%# Bind("InvoiceGRCode") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtInvCodeEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("InvoiceGRCode")  %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtInvCode" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblPrice" runat="server" 
                                        Text='<%# Bind("TotalAmount", "{0:n2}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtPriceEdit" Width="95%" runat="server" AutopostBack ="true" 
                                    Text='<%# Eval("TotalAmount", "{0:n2}") %>' 
                                    ontextchanged="txtPriceEdit_TextChanged"></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                         <asp:TemplateField HeaderText="PPN (%)" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblPPN" runat="server" Text='<%# Bind("PPN") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtPPNEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("PPN")  %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtPPNCode" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>


                        <asp:TemplateField HeaderText="Grand Total" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblGrandTotal" runat="server" Text='<%# Bind("GrandTotalDetail") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtGrandTotalEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("GrandTotalDetail")  %>'></asp:Label>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtGrandTotalCode" MaxLength="100" Width="95%" runat="server"></asp:TextBox>
                            </FooterTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>




                        

                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" 
                            FooterStyle-HorizontalAlign="Center">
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
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>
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
                <br />
   
    </fieldset>
<br />

      <br />
     <fieldset id="PettyCash" runat="server" visible="false">
        <legend>Petty Cash Detail </legend>
        <br />
         <table width="100%">
         
              <tr style="vertical-align:middle;">
                
               <td style="height: 30px; width: 165px;"><b>NIK<font color="#FF0000" size="2"> &nbsp;*</font></b></td>
                <td style="height: 30px; width: 420px;">
                  
                            <asp:HiddenField ID="hfNIk" runat="server" />
                            <asp:TextBox ID="txtNIK" Width="200px" runat="server" CssClass="Txt" OnTextChanged="txtNIK_TextChanged" AutoPostBack="true"></asp:TextBox>
                            <asp:Button ID="btnNIK" runat="server" Text="..." CssClass="Btn" />
                      
                </td>
           <td style="height: 30px; width: 150px;"><b>Employee</b></td>
                <td style="height: 30px">
                       <asp:TextBox ID="txtEmp" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                    
                </td>

            </tr>

             <tr style="vertical-align:middle;">
                   <td style="height: 30px; width: 165px;"><b>Department<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px; width: 420px;">
                  
                      <asp:HiddenField ID="hfDept" runat="server" />
                      <asp:TextBox ID="txtDepartment" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                  
                </td>

                  <td style="height: 30px; width: 150px;"><b>COA<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px">
                    <asp:HiddenField ID="hfCOA" runat="server" OnValueChanged="hfCOA_ValueChanged"/>
                  <asp:TextBox ID="txtCOA" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                    <asp:Button ID="btnCOA" runat="server" Text="..." CssClass="Btn" />
                </td>
                
            </tr>

             <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 165px;"><b>COA Name<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px; width: 420px;">
                  <asp:TextBox ID="txtCOAName" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

                 <td style="height: 30px; width: 150px;"><b>Debet</b></td>
                <td style="height: 30px">
                  <asp:TextBox ID="txtDebet" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                </td>

             </tr>


             <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 165px;"><b>Description</b></td>
                <td style="height: 30px; width: 420px;">
                  <asp:TextBox ID="txtDescPetty" Width="299px" runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>
                </td>

                

             </tr>
             
                     
             
                        <tr>
                            <td style="width: 165px" >

                                <asp:Button ID="btnAddPetty" runat="server" Text="Add Petty Cash" CssClass="Btn" />
                            </td>
                        </tr>
            </table>
         <br />
        <asp:GridView ID="gvPetty" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowEditing="gvPetty_RowEditing" OnRowDeleting="gvPetty_RowDeleting" 
            OnRowDataBound="gvPetty_RowDataBound" >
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
                                
               <asp:TemplateField HeaderText="NIK" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfEmpDetail" runat="server" Value='<%# Eval("Fk_MsEmployee") %>'  />
                                        <asp:Label ID="lblEmp" runat="server" Text='<%# Bind("EmployeeCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Employee" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        
                                        <asp:Label ID="lblEmpName" runat="server" Text='<%# Bind("EmployeeName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
                 <asp:TemplateField HeaderText="Department" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfDeptDetail" runat="server" Value='<%# Eval("Fk_MsDepartment") %>'  />
                                        <asp:Label ID="lblDeptName" runat="server" Text='<%# Bind("DepartmentName") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

             
                 <asp:TemplateField HeaderText="COA" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfCOADetail" runat="server" Value='<%# Eval("Fk_MsCOA") %>'  />
                                        <asp:Label ID="lblCOA" runat="server" Text='<%# Bind("COACode") %>'></asp:Label>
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

                  <asp:TemplateField HeaderText="Debet" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDebet" runat="server" Text='<%# Bind("Debet") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                               
                                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("DescriptionPetty") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
                 

                                <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="True" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <FooterStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center"></ItemStyle>
                                </asp:TemplateField>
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
    <br />
   
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
