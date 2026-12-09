<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/MasterPage.Master" CodeBehind="BankReconciliationApproval_Detail.aspx.vb" Inherits="IBS.BankReconciliationApproval_Detail" %>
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
    <h2>Finance - Bank Reconciliation - Approval Detail</h2>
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
                            <asp:Label ID="txtBRCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>
                        </td>
                
               <td style="height: 30px; width: 81px;"><b>BR Date<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px"><asp:Label ID="txtBRDate" CssClass="LblNoWidth" runat="server" Width="180px"></asp:Label>
                </td> 
            </tr>     
                                             
            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Plant<font color="#FF0000" size="2"> *</font></b></td>
                <td style="height: 30px; width: 217px;">
                      <asp:HiddenField ID="hfPlant" runat="server" />
                <asp:Label ID="txtPlant" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                </td>
               
                <td style="height: 30px; width: 81px;"><b>AR Voucher <font color="#FF0000" size="2"> *</font></b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                    <asp:HiddenField ID="hfAR" runat="server" />
                   <asp:Label ID="txtARCode" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                   
                    </td>
            </tr>

            <tr style="vertical-align:middle;">
                 
                <td style="height: 30px; width: 85px;"><b>Receivable Type</b></td>
                <td style="height: 30px; width: 217px;">
                    
                <asp:Label ID="txtReceivableType" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                    
                </td>
               
                <td style="height: 30px; width: 81px;"><b>Payment Type</b></td><%--<font color="#FF0000" size="2"> *</font>--%>
                <td style="height: 30px; width: 348px;">
                    
          <asp:Label ID="txtPaymentType" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                          
                    </td>
            </tr>

            <tr style="vertical-align:middle;">
                  
                 <td style="height: 30px; width: 85px;"><b>Total Receive<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px; width: 217px;">
                    
                <asp:Label ID="txtTotalReceive" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                    
                </td>

                 
            
            </tr>

            <tr style="vertical-align:middle;">
                  
                 <td style="height: 30px; width: 85px;"><b>Description<font color="#FF0000" size="2"> </font></b></td>
                <td style="height: 30px; width: 217px;">
                    
                <asp:Label ID="txtDescription" Width="200px" runat="server" CssClass="LblNoWidth" Height="18px" ></asp:Label>

                    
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
        <br/>
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Remarks</b></td>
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


