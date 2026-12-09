<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="PaymentVoucherApproval_Detail.aspx.vb" Inherits="IBS.PaymentVoucherApproval_Detail" %>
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

        function OpenPopupVRD(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7) {
            window.open("PopUp/PopVendorReceivedDoc.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4 + "&ctrl5=" + ctrl5 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getVRDValue(ctrl1, ctrl2, ctrl3, ctrl4, ctrl5, ctrl6, ctrl7, val1, val2, val3, val4, val5, val6, val7) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            document.getElementById(ctrl3).value = val3;
            document.getElementById(ctrl4).value = val4;
            document.getElementById(ctrl5).value = val5;
            document.getElementById(ctrl6).value = val6;
            document.getElementById(ctrl7).value = val7;
            __doPostBack(ctrl7, '');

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
    <h2>Finance - Payment Voucher - Approval Detail</h2>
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
                            <asp:Label ID="txtPVCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                
               <td style="height: 30px; width: 81px;"><b>Payment Voucher Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtPVDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Payment <font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">
                     <asp:Label ID="ddlPayment" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
               
                <td style="height: 30px; width: 81px;"><b>Payment Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                 <asp:Label ID="ddlPaymentType" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>
            </tr>
            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 85px" class="style1"><b>Plant</b></td>
                <td style="width: 217px">
                    <asp:HiddenField ID="hfPlant" runat="server" />
                           <asp:Label ID="txtPlant" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                        
                </td>
                 <td style="height: 30px; width: 81px;" runat="server" id="Supplier1"><b>Supplier</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px; margin-left: 40px;" runat="server" id="Supplier2">
                     <asp:HiddenField ID="hfSupplier" runat="server" />
                            <asp:Label ID="txtSupplier" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                   

                </td>
            
            </tr>


            <tr style="vertical-align:middle;">
                  
               
               
                 <td style="width: 85px" class="style1"><b>Description</b></td>
                <td style="width: 217px">
                    
                 <asp:Label ID="txtDescription" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        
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
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> 
                 

          
             
             </tr>
             <tr style="vertical-align:middle;" runat="server" id="ReqPettyCash">
                
               <td style="height: 30px; width: 103px;"><b>Requestor</b></td>
                <td style="height: 30px; width: 260px;">
                    <asp:HiddenField ID="hfRequest" runat="server" />
                    <asp:Label ID="txtRequest" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> 
                 
                  <td style="height: 30px; width: 97px;"><b>Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:HiddenField ID="hfBankAll" runat="server" />
                    <asp:Label ID="txtBankAll" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                    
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
                    <asp:Label ID="txtBank" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>



                  <td style="height: 30px; width: 97px;"><b>Admin Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    
                     <asp:Label ID="txtAdminBank" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                    
                </td>
                 
                                    
             </tr>
              
             

             
              <tr style="vertical-align:middle;" runat="server" id="AccNo" >
                           <td style="height: 30px; width: 103px;"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">

                    <asp:Label ID="txtAccNo" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                
               

                 <td style="height: 30px; width: 97px;"><b>Account Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                   <asp:Label ID="txtReceiptBy" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                    
                </td>
                  
             </tr>

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocDate" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;">
                   <asp:Label ID="txtTotalPayment" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                </td>
            
                      </tr>  


            
            </table>
         <br />
        
    </fieldset>

    <fieldset id="VendorPaymentCash" runat="server">
        <legend>Payment Cash / Letter Of Credit Detail </legend>
        <br />
         <table width="100%">
          <tr style="vertical-align:middle;" runat="server">
                
               <td style="height: 30px; width: 103px;"><b>Document Code</b></td>
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocCodeCash" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> 
                 

              <td style="height: 30px; width: 97px;"><b>Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                 
                    
                    <asp:Label ID="txtNameCash" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                  
                    
                </td>
             
             </tr>
          

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDateCash" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;">
                    <asp:Label ID="txtTotalCash" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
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
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocCodeCL" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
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
                    <asp:Label ID="txtCashLoan" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> 
               

                  
                 <td style="height: 30px; width: 97px;"><b>Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                   <asp:HiddenField ID="hfBankCL" runat="server" />
                    <asp:Label ID="txtBankCL" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                    
                </td>
                  
             
             </tr>

             
            
              <tr style="vertical-align:middle;" runat="server" id="Tr6" >
                           <td style="height: 30px; width: 103px;"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">

                    <asp:Label ID="txtAccNoCL" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                
               

                 <td style="height: 30px; width: 97px;"><b>Account Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:Label ID="txtAccNameCL" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                    
                </td>
                  
             </tr>

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocDateCL" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;">
                    <asp:Label ID="txtTotalCL" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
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
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocCodeSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> 
                 
             
             </tr>
           
             <tr style="vertical-align:middle;" runat="server" id="Salary">
                
               <td style="height: 30px; width: 103px;"><b>Salary Code</b></td>
                <td style="height: 30px; width: 260px;"><asp:HiddenField ID="hfSalary" runat="server" />
                    <asp:Label ID="txtSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td> 
               
                  <td style="height: 30px; width: 97px;"><b>Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:HiddenField ID="hfBankSalary" runat="server" />
                    
                    <asp:Label ID="txtBankSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                    
                </td>
             
             </tr>

             

              <tr style="vertical-align:middle;" runat="server" id="Tr12" >
                           <td style="height: 30px; width: 103px;"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">

                    <asp:Label ID="txtAccNoSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                </td>

                
               

                 <td style="height: 30px; width: 97px;"><b>Account Name</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px;">
                    <asp:Label ID="txtAccNameSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                    
                </td>
                  
             </tr>

              <tr style="vertical-align:middle;">
               <td style="height: 30px; width: 103px;"><b>Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 260px;">
                    <asp:Label ID="txtDocDateSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                    
                </td>
                   <td style="height: 30px; width: 97px;"><b>Total Payment</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 418px; margin-left: 40px;">
                    <asp:Label ID="txtTotalSalary" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                </td>
            
                      </tr>  
            </table>
         <br />
        
    </fieldset>

    
     <fieldset id="DetailSI" runat="server" >
        <legend>Vendor Received Detail </legend>
               <br />
        <asp:GridView ID="gvInvoice" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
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
                                
               <asp:TemplateField HeaderText="Vendor Receive Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfVRCode" runat="server" Value='<%# Eval("Fk_TrVendorReceivedHeader") %>'  />
                                        <asp:Label ID="lblDNCode" runat="server" Text='<%# Bind("VendorReceivedCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
             
                 <asp:TemplateField HeaderText="Invoice Code" ItemStyle-CssClass="gvItem" 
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
                                </asp:TemplateField>

                  <asp:TemplateField HeaderText="Due Date" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDueDate" runat="server" Text='<%# Bind("DueDate") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                               
                                <asp:TemplateField HeaderText="Total" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubtotal" runat="server" Text='<%# Bind("TotalAmount") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
                 

                               <%-- <asp:TemplateField FooterStyle-HorizontalAlign="Center" 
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
                                </asp:TemplateField>--%>
            </Columns>
        </asp:GridView>
    </fieldset>

    <br />
   <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
           <tr style="height:30px;vertical-align:middle;">

                <td style="width: 197px"><b>Created By</b></td>
                <td>
                            <asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
            </tr>     
                      

            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approved By</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovedBy" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                    
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Date</b></td>
                <td style="height: 30px"><asp:Label ID="lblLastApprovalDate" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Approval Remarks</b></td>
                <td style="height: 30px"><asp:Label ID="lblApprovalRemarks" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           
            <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Last Approval Status</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblApprovalStatus" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
             <tr style="vertical-align:middle;">
                <td style="height: 30px; width: 197px;"><b>Finish Workflow</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px"><asp:Label ID="lblFinish" Width="400px"  runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
           </table>
        </fieldset>
      <br/>
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b><font color="#FF0000" size="2"> *</font></td>
                <td><asp:TextBox ID="txtRemarks" runat="server" Columns="100" Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    
        <br />
    <asp:Button ID="btnApprove" runat="server" Text="Approve" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnPending" runat="server" Text="Pending" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btReject" runat="server" Text="Reject" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
