Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class PurchaseRequest_Detail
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
                            If String.IsNullOrEmpty(Session("PurchaseRequestDetail.Code")) Then
                                Response.Redirect("PurchaseRequestView.aspx")
                            End If
                            Dim PkId As String = Session("PurchaseRequestDetail.Code")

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


    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PurchaseRequest_View.aspx")
    End Sub

    Protected Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        'If lblLastApprovalStatus.Text = "Full Approved" Then
        '    Session("PurchaseOrder.Print") = Session("PurchaseOrder_Detail.Pk")
        '    Response.Write("<script>window.open('Print/PrintPurchaseOrder.aspx','_blank')</script>")
        'Else
        '    Response.Write("<script>alert('Purchase Order Must Be Completed Approval')</script>")
        'End If


        'If lblLastApprovalStatus.Text = "Full Approved" Then
        'If ddlPrint.Text = "Type 1" Then
        '    Session("QuotationDetailPrint.Code") = Session("QuotationDetail.Code")
        '    Response.Redirect("Report_PrintQuotationType1.aspx")
        'ElseIf ddlPrint.Text = "Type 2" Then
        '    Session("QuotationDetailPrint.Code") = Session("QuotationDetail.Code")
        '    Response.Redirect("Report_PrintQuotationType2.aspx")
        'ElseIf ddlPrint.Text = "Type 3" Then
        '    Session("QuotationDetailPrint.Code") = Session("QuotationDetail.Code")
        '    Response.Redirect("Report_PrintQuotationType3.aspx")
        'ElseIf ddlPrint.Text = "Type 4" Then
        Session("PurchaseRequestDetailPrint.Code") = Session("PurchaseRequestDetail.Code")
        Response.Redirect("Report_PrintPurchaseRequestForm.aspx")
        'End If


        'Else
        'Response.Write("<script>alert('Purchase Order Must Be Completed Approval')</script>")
        'End If

    End Sub
End Class