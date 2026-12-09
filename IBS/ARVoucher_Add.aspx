<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="ARVoucher_Add.aspx.vb" Inherits="IBS.ARVoucher_Add" %>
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


          function OpenPopupSalesInvoice(ctrl1, ctrl2, ctrl3, ctrl4) {
              window.open("PopUp/PopSalesInvoice.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 + "&ctrl4=" + ctrl4, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
              return false;
          }

          function getSalesInvoiceValue(ctrl1, ctrl2, ctrl3, ctrl4, val1, val2, val3,val4) {
              document.getElementById(ctrl1).value = val1;
              document.getElementById(ctrl2).value = val2;
              document.getElementById(ctrl3).value = val3;
              document.getElementById(ctrl4).value = val4;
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



        function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
            window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getCustomerValue(ctrl1, ctrl2, ctrl3, val1, val2, val3) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val3;
           // document.getElementById(ctrl3).value = val3;
            
            __doPostBack(ctrl2, '');
        }

        //function OpenPopupCustomer(ctrl1, ctrl2, ctrl3) {
        //    window.open("PopUp/PopCustomer.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&ctrl3=" + ctrl3 , "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
        //    return false;
        //}

        //function getCustomerValue(ctrl1, ctrl2, ctrl3,  val1, val2, val3) {
        //    document.getElementById(ctrl1).value = val1;
        //    document.getElementById(ctrl2).value = val3;
        //    __doPostBack(ctrl2, '');
        //}
    </script>
    <h2>Finance - Account Receivable Voucher - New</h2>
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
                            <asp:Label ID="txtARCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" >[Auto Generate By System]</asp:Label>
                        </td>
                
               <td style="height: 30px; width: 90px;"><b>AR Voucher Date<font color="#FF0000" size="2"> </font></b></td> 
                <%--<td style="height: 30px"><asp:Label ID="txtARDate1" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> --%>
                <td style="width: 266px">             
                  <asp:TextBox ID="txtARDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                 <ajaxToolkit:CalendarExtender ID="CalendarExtender3" Format="dd-MMM-yyyy" runat="server" TargetControlID="txtARDate" />
                </td>
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 98px;"><b>Receivable Type<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 266px;">
                    <asp:DropDownList ID="ddlReceivable" runat="server" Width="215px" OnSelectedIndexChanged="ddlReceivable_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Value="1">Customer</asp:ListItem>
                    <asp:ListItem Value="2">Employee</asp:ListItem>
                    <asp:ListItem Value="3">Bank</asp:ListItem>
                    <asp:ListItem Value="4">Vendor Trade</asp:ListItem>
                    
                    </asp:DropDownList>
                </td>
               
                <td style="height: 30px; width: 90px;"><b>Plant <font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px;">
                    <asp:HiddenField ID="hfPlant" runat="server" />
                           <asp:TextBox ID="txtPlant" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBrowsePlant" runat="server" Text="..." CssClass="Btn" />
                    </td>
            </tr>
            <tr style="vertical-align:middle;" id="PaymentType" runat="server">
                  
               
               
                  <td style="width: 98px" class="style1" id="PaymentType2" runat="server"><b>Payment Type</b></td>
                <td style="width: 266px" id="PaymentType3" runat="server">
                    <asp:DropDownList ID="ddlPaymentType" runat="server" Width="215px" OnSelectedIndexChanged="ddlPaymentType_SelectedIndexChanged"  AutoPostBack="true">
                    
                    </asp:DropDownList>
                        
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="PV" visible="false"><b>Payment Voucher</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" id="PV2" Visible="false" >
                     <asp:HiddenField ID="hfPV" runat="server" />
                            <asp:TextBox ID="txtPVCode" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnPaymnetVoucher" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                   

                </td>
             
            </tr>


            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><b>Receive From</b></td>
                <td style="width: 266px">

                    <asp:TextBox ID="txtDocCode" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                    
                        
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="cust"><b>Customer</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" id="Td1">
                    <asp:HiddenField ID="hfCustomer" runat="server" />
                     <asp:TextBox ID="txtCustomer" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtCustomer_TextChanged" AutoPostBack="true"></asp:TextBox>
                  <asp:Button ID="btnCustomer" runat="server" Text="..." CssClass="Btn" />
                           
                </td>
            
            </tr>

            <tr style="vertical-align:middle;">
                  
               
               
                <td style="width: 98px" class="style1" ><%--<b>E-Faktur</b>--%></td>
                <td style="width: 266px">
                           <asp:TextBox ID="textbox1" Width="200px" runat="server" CssClass="Txt" Enabled ="false" Visible ="false"  ></asp:TextBox>
                        
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="Td3"><b>Charged Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" >
                     
                         <asp:CheckBox ID="CbStamp" runat="server" Text="Materai" OnCheckedChanged="CbStamp_CheckedChanged" AutoPostBack="true"/>
                    &nbsp&nbsp&nbsp
                           <asp:CheckBox ID="CbAdmin" runat="server" Text="Admin Bank" OnCheckedChanged="CbAdmin_CheckedChanged" AutoPostBack="true"/>
                    &nbsp&nbsp&nbsp
                           <asp:CheckBox ID="CbAdjustment" runat="server" Text="Adjustment" OnCheckedChanged="CbAdjustment_CheckedChanged" AutoPostBack="true"/>
                   

                </td>
            
            </tr>

            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><b>Receive Date</b></td>
                <td style="width: 266px">
               
                           <asp:TextBox ID="txtReceiveDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                   <ajaxToolkit:CalendarExtender ID="CalendarExtender100" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtReceiveDate" />
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="Td5"><b>Due Date</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" >
                     
                           <asp:TextBox ID="txtDueDate" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                   <ajaxToolkit:CalendarExtender ID="CalendarExtender2" Format="dd-MMM-yyyy" runat="server"
                            TargetControlID="txtDueDate" />

                </td>
            
            </tr>


            <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 98px" class="style1"><b>Bank</b></td>
                <td style="width: 266px">
                <asp:HiddenField ID="hfBank" runat="server" />
                           <asp:TextBox ID="txtBank" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                    <asp:Button ID="btnBank" runat="server" Text="..." CssClass="Btn" />
                           
                </td>
                 <td style="height: 30px; width: 90px;" runat="server" id="Td4"><b>Account No</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 444px; margin-left: 40px;" runat="server" >
                     <asp:TextBox ID="txtAccountNo" Width="200px"  runat="server" CssClass="Txt"></asp:TextBox>
                          
                </td>
            
            </tr>


             <tr style="vertical-align:middle;">
                  
               
               
                 <td style="width: 98px" class="style1"><b>Description</b></td>
                <td style="width: 266px">
                      <asp:TextBox ID="txtDescription" Width="250px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>
                                    
                </td>

            </tr>
                       
           </table>

        <br />
        </fieldset>
        

    

    <fieldset id="DetailSI" runat="server">
        <legend>Detail Sales Invoice</legend>
        <br />
         <table width="33%">
         <tr style="height:30px;vertical-align:middle;">
              <td style="height: 30px; width: 132px;"><b>Sales Invoice</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 67%;">
                    
                    <asp:HiddenField ID="hfSI" runat="server" />
                            <asp:TextBox ID="txtSI" Width="200px" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnSI" runat="server" Text="..." CssClass="Btn" Enabled="false"/>
                   
                </td>

                  <%--<td style="height: 30px; width: 197px;"><b>VAT Code <font color="#FF0000" size="2"> *</font></b></td>--%>
                <%--<td style="height: 30px; width: 447px;"><asp:TextBox ID="txtVAT" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                    <asp:Button ID="btnGenerateVAT" runat="server" Text="Generate VAT" CssClass="Btn" Width="115px" />
                      
                </td>--%>
            </tr>


            <%-- <tr style="height:30px;vertical-align:middle;">
             <td style="width: 132px"><b>E-Faktur</b></td>
                <td style="width: 67%">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtEFakturSI" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
             </tr>--%>

             <tr style="height:30px;vertical-align:middle;">
             <td style="width: 132px"><b>Subtotal Invoice</b></td>
                <td style="width: 67%">
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtSubtotalInv" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
             </tr>
              <tr style="height:30px;vertical-align:middle;">
               <td style="width: 98px" class="style1"><b>E-Faktur</b></td>
                <td style="width: 266px">
                           <asp:TextBox ID="txtEFaktur" Width="200px" runat="server" CssClass="Txt"></asp:TextBox>
                        
                </td>
            </tr>
             <tr style="height:30px;vertical-align:middle;">
             <td style="width: 132px"><b>Description</b></td>
                <td style="width: 67%">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:TextBox ID="txtDescSI" Width="250px"  runat="server" CssClass="Txt" TextMode ="MultiLine" Height="72px"></asp:TextBox>
                         </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
             </tr>
             
             
                     
             
                        <tr>
                            <td colspan="2">

                                <asp:Button ID="btnAddDetail" runat="server" Text="Add Detail" CssClass="Btn" />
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

      

    <fieldset>
        
        <br />
        <table width="100%">
                                                       
           <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 92px" class="style1"><b>Subtotal</b></td>
                <td style="width: 250px">
                  <asp:TextBox ID="txtSubtotalAR" Width="200px" runat="server" CssClass="Txt" enabled="false" OnTextChanged="txtSubtotalAR_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server"
                                TargetControlID="txtSubtotalAR" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                         
                                     
                </td>
                 <td style="height: 30px; width: 86px;" runat="server" id="Td7"><b>Admin Bank</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" >
                    <asp:TextBox ID="txtAdminBank" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtAdminBank_TextChanged" AutoPostBack="true"></asp:TextBox>  
                </td>
            
            </tr>


                         <tr style="vertical-align:middle;">
                  
               
                  <td style="width: 92px" class="style1" id="stampvis" runat="server"><b>Materai</b></td>
                <td style="width: 250px" id="stampvis2" runat="server">
               
                           <asp:TextBox ID="txtStamp" Width="200px"  runat="server" CssClass="Txt" OnTextChanged="txtStamp_TextChanged" AutoPostBack="true"></asp:TextBox>
                   <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server"
                                TargetControlID="txtStamp" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                </td>

                 <td style="height: 30px; width: 86px;" runat="server" id="PPNvis"><b>PPN</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" id="PPNvis2" >
                     <asp:TextBox ID="txtPPN" Width="50px" runat="server" CssClass="Txt" enabled="false" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender100" runat="server"
                                TargetControlID="txtPPN" FilterType="Custom, Numbers" ValidChars="+-=/*(),." /> 
                    &nbsp % &nbsp &nbsp
                   <asp:TextBox ID="txtPPNValue" Width="95px" runat="server" CssClass="Txt" enabled="false" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server"
                                TargetControlID="txtPPNValue" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                           
                </td>
            
            </tr>


             <tr style="vertical-align:middle;">
                  
               
               
                  <td style="width: 92px" class="style1" id="DPvis" runat="server"><b>Down Payment</b></td>
                <td style="width: 250px" id="DPvis2" runat="server">
               
                    <asp:TextBox ID="txtDP" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>

                </td>
                 <td style="height: 30px; width: 86px;" runat="server" id="Td2"><b>Grand Total</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" >
                             <asp:TextBox ID="txtTotal" Width="200px"  runat="server" CssClass="Txt" Enabled="false"></asp:TextBox>
                </td>
            
            </tr>



            <tr style="vertical-align:middle;">
                  
               
               
                 <td style="width: 92px" class="style1" id="Adjustvis" runat="server"><b>Adjustment</b></td>
                <td style="width: 250px" id="Adjustvis2" runat="server">
             
                            <asp:TextBox ID="txtAdjust" Width="200px" runat="server" CssClass="Txt" Enabled="false" OnTextChanged="txtAdjust_TextChanged" AutoPostBack="true" ></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server"
                                TargetControlID="txtAdjust" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                   

                </td>

                <td style="height: 30px; width: 86px;" runat="server" id="Td8"><b>Total Receive</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 408px; margin-left: 40px;" runat="server" >
                         <asp:TextBox ID="txtTotalReceive" Width="200px" runat="server" CssClass="Txt" OnTextChanged="txtTotalReceive_TextChanged" AutoPostBack="true" enabled="false"></asp:TextBox>
                            <ajaxToolkit:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server"
                                TargetControlID="txtTotalReceive" FilterType="Custom, Numbers" ValidChars="+-=/*(),." />
                               
                </td>
                 
            </tr>
           </table>
        </fieldset>
    
     <br />
    
   
   
    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>