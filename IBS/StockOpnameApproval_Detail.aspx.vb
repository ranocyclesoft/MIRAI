Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class StockOpnameApproval_Detail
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
                            If String.IsNullOrEmpty(Session("StockOpnameDetailApproval.Pk")) Then
                                Response.Redirect("StockOpnameApproval_View.aspx")
                            End If
                            Dim PkId As String = Session("StockOpnameDetailApproval.Pk")

                            Dim cStockOpname As New ClsStockOpname
                            cStockOpname.Pk_TrStockOpnameHeader = PkId
                            If cStockOpname.RetrieveStockOpnamebypk(strErrorMessage) Then
                                lblStockOpnameCode.Text = cStockOpname.StockOpnameCode
                                lblDate.Text = cStockOpname.StockOpnameDate.ToString("dd-MMM-yyyy")
                                HfWarehouse.Value = cStockOpname.FkWarehouse
                                txtWH.Text = cStockOpname.WarehouseName


                                Dim dsDataDetail As New DataTable
                                If cStockOpname.RetrieveStockOpnameDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("StockOpname_New.dtItem") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If

                                lblCreatedBy.Text = cStockOpname.CreatorByOpname
                                lblLastApprovedBy.Text = cStockOpname.LastEditorByOpname
                                lblLastApprovalDate.Text = cStockOpname.LastEditorDate.ToString("dd-MMM-yyyy")
                                lblApprovalRemarks.Text = cStockOpname.ApprovalRemaksopname
                                lblLastApprovalStatus.Text = cStockOpname.ApprovalStatusopname

                                If lblLastApprovalStatus.Text = "Full Approved" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsStockOpname
                            cAuditTrail.PICByStockOpname = Session("UserPK")
                            cAuditTrail.PICDateStockOpname = Date.Now
                            cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionStockOpname = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailStockOpname(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("StockOpname_View.aspx")
    End Sub

    Protected Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOpname As New ClsStockOpname
            cOpname.Pk_TrStockOpnameHeader = Session("StockOpnameDetailApproval.Pk")
            cOpname.ApprovalRemaksopname = "Approved By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cOpname.FkPICByEditorOpname = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cOpname.EditorPositionOpname = Session("PkPosition")
            If cOpname.ApproveOpname(strErrorMessage) Then
                Dim cAuditTrail As New ClsStockOpname
                cAuditTrail.TypeStockOpname = "Approval Approve"
                cAuditTrail.PICByStockOpname = Session("UserPK")
                cAuditTrail.PICDateStockOpname = Date.Now
                cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionStockOpname = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & lblStockOpnameCode.Text
                If Not cAuditTrail.CreateActionTrailStockOpname(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("StockOpnameApproval_View.aspx")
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
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOpname As New ClsStockOpname
            cOpname.Pk_TrStockOpnameHeader = Session("StockOpnameApproval_Detail.Pk")
            cOpname.ApprovalRemaksopname = "Pending By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cOpname.FkPICByEditorOpname = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cOpname.EditorPositionOpname = Session("PkPosition")
            If cOpname.PendingOpname(strErrorMessage) Then
                Dim cAuditTrail As New ClsStockOpname
                cAuditTrail.TypeStockOpname = "Approval Pending"
                cAuditTrail.PICByStockOpname = Session("UserPK")
                cAuditTrail.PICDateStockOpname = Date.Now
                cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionStockOpname = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & lblStockOpnameCode.Text
                If Not cAuditTrail.CreateActionTrailStockOpname(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("StockOpnameApproval_View.aspx")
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
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cOpname As New ClsStockOpname
            cOpname.Pk_TrStockOpnameHeader = Session("StockOpnameApproval_Detail.Pk")
            cOpname.ApprovalRemaksopname = "Reject By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cOpname.FkPICByEditorOpname = Session("UserPK")
            'cEmployeeMutasion.PICDateApplication = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cOpname.EditorPositionOpname = Session("PkPosition")
            If cOpname.RejectOpname(strErrorMessage) Then
                Dim cAuditTrail As New ClsStockOpname
                cAuditTrail.TypeStockOpname = "Approval Reject"
                cAuditTrail.PICByStockOpname = Session("UserPK")
                cAuditTrail.PICDateStockOpname = Date.Now
                cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionStockOpname = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & lblStockOpnameCode.Text
                If Not cAuditTrail.CreateActionTrailStockOpname(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("StockOpnameApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class