<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ARVoucher_Detail.aspx.vb" Inherits="IBS.ARVoucher_Detail" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
      <script type="text/javascript">

          function OpenPopupBankMaxfos(ctrl1, ctrl2, ctrl3) {
              window.open("PopUp/PopBankMaxfos.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getBankMaxfosValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
              document.getElementById(ctrl3).value = val3;
          }

          function OpenPopupBank(ctrl1, ctrl2) {
              window.open("PopUp/PopBank.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getBankValue(ctrl1, ctrl2, val1, val2) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
          }

          function OpenPopupPaymentVoucher(ctrl1, ctrl2) {
              window.open("PopUp/PopPaymentVoucher.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getPaymentVoucherValue(ctrl1, ctrl2, val1, val2) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
          }


          function OpenPopupSalesInvoice(ctrl1, ctrl2, ctrl3) {
              window.open("PopUp/PopSalesInvoice.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getSalesInvoiceValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
              document.getElementById(ctrl3).value = val3;
          }





          function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        return false;
    }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
        document.getElementById(ctrl1).value = val1;
        document.getElementById(ctrl2).value = val2;
        __doPostBack(ctrl2, '');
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



        //function OpenPopupCustomer(ctrl1, ctrl2, ctrl3,ctrl6, ctrl7) {
        //    window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl6=" + ctrl6 + "&ctrl7=" + ctrl7, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        //    return false;
        //}

        //function getCustomerValue(ctrl1, ctrl2, ctrl3, ctrl6, ctrl7, val1, val2, val3, val6, val7) {
        //    document.getElementById(ctrl1).value = val1;
        //    document.getElementById(ctrl2).value = val2;
        //    document.getElementById(ctrl3).value = val3;
        //    document.getElementById(ctrl6).value = val6;
        //    document.getElementById(ctrl7).value = val7;
        //    __doPostBack(ctrl7, '');
        //}
        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
            //document.getElementById(ctrl3).value = val3;
            __doPostBack(ctrl2, '');
        }
    </script>
    <h2>Finance - Account Receivable Voucher - Detail</h2>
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

                <td style="width: 98px" class="style1"><b>AR Voucher Code<font color="#FF0000" size="2"> </font></b></td>
                <td style="width: 266px">
                            <asp:Label ID="txtARCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                
               <td style="height: 30px; width: 90px;"><b>AR Voucher Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtARDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 98px;"><b>Receivable Type<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 266px;">
                   <asp:Label ID="ddlReceivable" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
               
                <td style="height: 30px; width: 90px;"><b>Plant <font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px;">
                    <asp:HiddenField ID="hfPlant" runat="server" />
                          <asp:Label ID="txtPlant" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                    </td>
            </tr>
            <tr style="vertical-align:middle;" id="PaymentType" runat="server">
                  
               
               
                  <td style="width: 98px" class="style1" id="PaymentType2" runat="server"><b>Payment Type</b></td>
                <td style="width: 266px" id="PaymentType3" runat="server">
                   <asp:Label ID="ddlPaymentType" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="PV" visible="false"><b>Payment Voucher</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" id="PV2" Visible="false" >
                     <asp:HiddenField ID="hfPV" runat="server" />
                            <asp:Label ID="txtPVCode" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                   

                </td>
             
            </tr>


            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><b>Receive From</b></td>
                <td style="width: 266px">

                   <asp:Label ID="txtDocCode" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                    
                        
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="cust"><b>Customer</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" id="Td1">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                    <asp:Label ID="txtCustomer" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                           
                </td>
            
            </tr>

            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><%--<b>E-Faktur</b>--%></td>
                <td style="width: 266px">
                          <asp:Label ID="txtEFaktur" CssClass="LblNoWidth" runat="server" Width="180px" Visible ="false" ></asp:Label>
                        
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="Td3"><b>Charged Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" >
                     
                         <asp:CheckBox ID="CbStamp" runat="server" Text="Stamp Duty"  AutoPostBack="true" Enabled="false"/>
                    &nbsp&nbsp&nbsp
                           <asp:CheckBox ID="CbAdmin" runat="server" Text="Admin Bank" AutoPostBack="true" Enabled="false"/>
                    &nbsp&nbsp&nbsp
                           <asp:CheckBox ID="CbAdjustment" runat="server" Text="Adjustment"  AutoPostBack="true" Enabled="false"/>
                   

                </td>
            
            </tr>

            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><b>Receive Date</b></td>
                <td style="width: 266px">
               
                           <asp:Label ID="txtReceiveDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="Td5"><b>Due Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" >
                     
                           <asp:Label ID="txtDueDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>

                </td>
            
            </tr>


            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><b>Bank</b></td>
                <td style="width: 266px">
                <asp:HiddenField ID="hfBank" runat="server" />
                           <asp:Label ID="txtBank" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                           
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="Td4"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" >
                    <asp:Label ID="txtAccountNo" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            
            </tr>


             <tr style="vertical-align:middle;">
                  
               
               
                 <td style="width: 98px" class="style1"><b>Description</b></td>
                <td style="width: 266px">
                      <asp:Label ID="txtDescription" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>            
                </td>

            </tr>
                       
           </table>

        <br />
        </fieldset>
        

    

    <fieldset id="DetailSI" runat="server">
        <legend>Detail Sales Invoice</legend>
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


                 <asp:TemplateField HeaderText="Sales Invoice Code" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hfSICode" runat="server" Value='<%# Eval("Fk_TrSalesInvoiceHeader") %>'  />
                                        <asp:Label ID="lblSICode" runat="server" Text='<%# Bind("InvoiceCode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>


                  <asp:TemplateField HeaderText="E-Faktur" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblEFaktur" runat="server" Text='<%# Bind("EFakturAR") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                                
                 <asp:TemplateField HeaderText="Subtotal Invoice" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTotalnvoiceDetailCode" runat="server" Text='<%# Bind("SubtotalInvoice") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>
                 
                <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="gvItem" 
                                    ItemStyle-Width="250px">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDescSIDetail" runat="server" Text='<%# Bind("DescriptionSI") %>'></asp:Label>
                                    </ItemTemplate>
                                    <ItemStyle CssClass="gvItem" Width="250px"></ItemStyle>
                                </asp:TemplateField>

                               
                                <%--<asp:TemplateField FooterStyle-HorizontalAlign="Center" 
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
        
        <br />
        <table width="100%">
                                                       
           <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 92px" class="style1"><b>Subtotal</b></td>
                <td style="width: 250px">
                 <asp:Label ID="txtSubtotalAR" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                         
                                     
                </td>
                 <td style="height: 30px; width: 86px;" runat="server" id="Td7"><b>Admin Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" >
                    <asp:Label ID="txtAdminBank" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            
            </tr>


                         <tr style="vertical-align:middle;">
                  
               
                  <td style="width: 92px" class="style1" id="stampvis" runat="server"><b>Stamp Duty</b></td>
                <td style="width: 250px" id="stampvis2" runat="server">
               
                           <asp:Label ID="txtStamp" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>

                 <td style="height: 30px; width: 86px;" runat="server" id="PPNvis"><b>PPN</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" id="PPNvis2" >
                     <asp:Label ID="txtPPN" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label> % 
                                       <asp:Label ID="txtPPNValue" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                           
                </td>
            
            </tr>


             <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 92px" class="style1" id="DPvis" runat="server"><b>Down Payment</b></td>
                <td style="width: 250px" id="DPvis2" runat="server">
               
                    <asp:Label ID="txtDP" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>

                </td>
                 <td style="height: 30px; width: 86px;" runat="server" id="Td2"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" >
                            <asp:Label ID="txtTotal" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td>
            
            </tr>



            <tr style="vertical-align:middle;">
                  
               
               
                 <td style="width: 92px" class="style1" id="Adjustvis" runat="server"><b>Adjustment</b></td>
                <td style="width: 250px" id="Adjustvis2" runat="server">
             
                            <asp:Label ID="txtAdjust" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                   

                </td>

                <td style="height: 30px; width: 86px;" runat="server" id="Td8"><b>Total Receive</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" >
                         <asp:Label ID="txtTotalReceive" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                               
                </td>
                 
            </tr>
           </table>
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
        <br />
      
   <asp:Button ID="btnPrint" runat="server" Text="Print" CssClass="Btn" />
     &nbsp&nbsp&nbsp
    <asp:Button ID="btnGenerated" runat="server" Text="Generated VAT" CssClass="Btn" Visible="false" />
    &nbsp&nbsp&nbsp
   <asp:Button ID="btnCleared" runat="server" Text="Clearing" CssClass="Btn" visible="false" />
    &nbsp&nbsp&nbsp
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>
