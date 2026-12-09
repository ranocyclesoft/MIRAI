Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class PurchaseRequest_Close
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("PurchaseRequestClose.Code")) Then
                                Response.Redirect("PurchaseRequest_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchaseRequestClose.Code")

                            Dim cPurchaseRequest As New clsPurchasing
                            cPurchaseRequest.Pk_MsPurchaseRequest = PkId
                            If cPurchaseRequest.RetrievePurchaseRequestbypk(strErrorMessage) Then
                                txtPRCode.Text = cPurchaseRequest.PurchaseRequestCode
                                txtPRDate.Text = cPurchaseRequest.PurchaseRequestDate.ToString("dd-MMM-yyyy")
                                hfEmployee.Value = cPurchaseRequest.FkEmployee
                                hfDepartment.Value = cPurchaseRequest.FkDepartment
                                txtDescription.Text = cPurchaseRequest.DescriptionPurchaseRequest.Replace("[newline]", Environment.NewLine)
                                txtRequestor.Text = cPurchaseRequest.EmployeeName
                                txtDepartment.Text = cPurchaseRequest.DepartmentName

                                lblCreatedBy.Text = cPurchaseRequest.CreatedByPR
                                lblLastApprovedBy.Text = cPurchaseRequest.LastApprovedByPR
                                lblLastApprovalDate.Text = cPurchaseRequest.LastEditorDate
                                lblApprovalRemarks.Text = cPurchaseRequest.ApprovalRemarksPR
                                lblApprovalStatus.Text = cPurchaseRequest.ApprovalStatusPR

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                                Dim dsDataDetail As New DataTable
                                If cPurchaseRequest.RetrievePurchaseRequestDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchaseRequest = Session("UserPK")
                            cAuditTrail.PICDatePurchaseRequest = Date.Now
                            cAuditTrail.PagePurchaseRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPurchaseRequest(strErrorMessage) Then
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

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("PurchaseRequest_View.aspx")
    End Sub

    Protected Sub btnCLose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPurchaseRequest As New clsPurchasing
            cPurchaseRequest.Pk_MsPurchaseRequest = Session("PurchaseRequestClose.Code")
            cPurchaseRequest.ClosingReasonPR = Date.Now.ToString("dd-MMM-yyyy HH:mm:ss") & " Closed By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")

            If cPurchaseRequest.ClosedPurchaseRequest(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseRequest = "Closed"
                cAuditTrail.PICByPurchaseRequest = Session("UserPK")
                cAuditTrail.PICDatePurchaseRequest = Date.Now
                cAuditTrail.PagePurchaseRequest = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionPR = "Closed " & cPurchaseRequest.PurchaseRequestCode
                If Not cAuditTrail.CreateActionTrailPurchaseRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseRequest_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class