Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class VendorReceivedApproval_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("VendorReceivedApprovalDetail.Pk").ToString) Then
                                Response.Redirect("VendorReceivedApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("VendorReceivedApprovalDetail.Pk")

                            Dim ccvendorreceived As New clsFinCon
                            ccvendorreceived.Pk_TrVendorReceived = PkId
                            If ccvendorreceived.RetrieveVendorReceiveds(dsData, strErrorMessage) Then
                                txtvrcode.Text = ccvendorreceived.VendorReceivedCode
                                txtvrdate.Text = ccvendorreceived.VendorReceivedDate.ToString("dd-MMM-yyyy")
                                hfPlantWeight.Value = ccvendorreceived.FkPlantVendorReceived
                                txtplantweight.Text = ccvendorreceived.PlantVendorReceived
                                'hfCurrencyVR.Value = ccvendorreceived.FkCurrencyVendorReceived
                                txtCurrencyVR.Text = ccvendorreceived.CurrencyVendorReceived
                                txtcurrencyvalue.Text = FormatNumber(ccvendorreceived.ValueCurrencyVR, 2)
                                rbtype.SelectedValue = ccvendorreceived.TypeReceipt
                                hfrvsupplier.Value = ccvendorreceived.FkSupplierVendorReceived
                                txtvrsupplier.Text = ccvendorreceived.SupplierVendorReceived
                                txtduedate.Text = ccvendorreceived.DueDate.ToString("dd-MMM-yyyy")
                                txtPPN.Text = ccvendorreceived.PPNVR
                                txtPPNValue.Text = FormatNumber(ccvendorreceived.PPNValueVR, 2)
                                txtSubtotalHeader.Text = FormatNumber(ccvendorreceived.SubTotalVR, 2)
                                txtGrandTotal.Text = FormatNumber(ccvendorreceived.GrandTotalVR, 2)
                                txttotalreceive.Text = FormatNumber(ccvendorreceived.TotalAmount, 2)
                                txtDescription.Text = ccvendorreceived.DescriptionInvoiceVendor
                                chkPO.Checked = ccvendorreceived.ChkPO
                                chkInvoice.Checked = ccvendorreceived.ChkInvoice
                                chkSJ.Checked = ccvendorreceived.ChkSjOrFp
                                chkGR.Checked = ccvendorreceived.ChkGR

                                lblCreatedBy.Text = ccvendorreceived.CreatorByVendorReceived
                                lblLastApprovedBy.Text = ccvendorreceived.LastEditorByVendorReceived
                                lblLastApprovalDate.Text = ccvendorreceived.LastEditDateVendorReceived
                                lblApprovalRemarks.Text = ccvendorreceived.ApprovalRemarksVendorReceived
                                lblApprovalStatus.Text = ccvendorreceived.ApprovalStatusVendorReceived

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If
                            End If

                            Dim dsDataDetail As New DataSet
                            If ccvendorreceived.RetrieveDetilVendorReceivedInvoice(dsDataDetail, strErrorMessage) Then
                                Dim dtDay As DataTable = dsDataDetail.Tables(0)
                                gvDay.DataSource = dtDay
                                gvDay.DataBind()
                                ViewState("VendorReceived_Detail.dtDay") = dtDay
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dsDataDetail1 As New DataSet
                            If ccvendorreceived.RetrieveDetilVendorReceived(dsDataDetail1, strErrorMessage) Then
                                Dim dtDay1 As DataTable = dsDataDetail1.Tables(0)
                                gvGR.DataSource = dtDay1
                                gvGR.DataBind()
                                ViewState("VendorReceived_Detail.dtInvoice") = dtDay1
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dsDataItem As New DataTable
                            If ccvendorreceived.RetrieveVendorReceivedItem(dsDataItem, strErrorMessage) Then

                                ViewState("VendorReceived_Add.dtItem") = dsDataItem
                                If dsDataItem.Rows.Count = 0 Then
                                    dsDataItem.Rows.Add()
                                    GridView1.DataSource = dsDataItem
                                    GridView1.DataBind()

                                Else
                                    GridView1.DataSource = dsDataItem
                                    GridView1.DataBind()
                                End If
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByVendorReceived = Session("UserPK")
                            cAuditTrail.PICDateVendorReceived = Date.Now
                            cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionVendorReceived = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailReceivedVendor(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cVendorReceived As New clsFinCon
            cVendorReceived.Pk_TrVendorReceived = Session("VendorReceivedApprovalDetail.Pk")
            cVendorReceived.ApprovalRemarksVendorReceived = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cVendorReceived.FkPICPositionVendorReceived = Session("UserPK")
            'cPurchaseRequest.PICDateLeaveRequest = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cVendorReceived.EditorPositionVendorReceived = Session("PkPosition")
            If cVendorReceived.ApproveVendorReceived(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeVendorReceived = "Approval Approve"
                cAuditTrail.PICByVendorReceived = Session("UserPK")
                cAuditTrail.PICDateVendorReceived = Date.Now
                cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionVendorReceived = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtvrcode.Text
                If Not cAuditTrail.CreateActionTrailReceivedVendor(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("VendorReceivedApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPending_Click(sender As Object, e As EventArgs) Handles btnPending.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cVendorReceived As New clsFinCon
            cVendorReceived.Pk_TrVendorReceived = Session("VendorReceivedApprovalDetail.Pk")
            cVendorReceived.ApprovalRemarksVendorReceived = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cVendorReceived.FkPICPositionVendorReceived = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cVendorReceived.EditorPositionVendorReceived = Session("PkPosition")
            If cVendorReceived.PendingVendorReceived(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeVendorReceived = "Approval Pending"
                cAuditTrail.PICByVendorReceived = Session("UserPK")
                cAuditTrail.PICDateVendorReceived = Date.Now
                cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionVendorReceived = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtvrcode.Text
                If Not cAuditTrail.CreateActionTrailReceivedVendor(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("VendorReceivedApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btReject_Click(sender As Object, e As EventArgs) Handles btReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cVendorReceived As New clsFinCon
            cVendorReceived.Pk_TrVendorReceived = Session("RejectAnalysisApproval_Detail.Pk")
            cVendorReceived.ApprovalRemarksVendorReceived = "Reject By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cVendorReceived.FkPICPositionVendorReceived = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cVendorReceived.EditorPositionVendorReceived = Session("PkPosition")
            If cVendorReceived.RejectVendorReceived(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeVendorReceived = "Approval Reject"
                cAuditTrail.PICByVendorReceived = Session("UserPK")
                cAuditTrail.PICDateVendorReceived = Date.Now
                cAuditTrail.PageVendorReceived = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionVendorReceived = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtvrcode.Text
                If Not cAuditTrail.CreateActionTrailReceivedVendor(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("VendorReceivedApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("VendorReceivedApproval_View.aspx")
    End Sub
End Class