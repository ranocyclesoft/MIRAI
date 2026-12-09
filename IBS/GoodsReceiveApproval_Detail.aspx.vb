Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class GoodsReceiveApproval_Detail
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

                            If String.IsNullOrEmpty(Session("GoodsReceiveApproval.Code")) Then
                                Response.Redirect("GoodsReceiveApproval_View.aspx")
                            End If

                            Dim PkId As String = Session("GoodsReceiveApproval.Code")

                            Dim cGoodsReceive As New clsPurchasing
                            cGoodsReceive.Pk_MsGoodsReceive = PkId
                            If cGoodsReceive.RetrieveGoodsReceivebypk(strErrorMessage) Then
                                txtCode.Text = cGoodsReceive.GoodsReceiveCode
                                txtDate.Text = cGoodsReceive.GoodsReceiveDate.ToString("dd-MMM-yyyy")

                                txtPurchaseOrder.Text = cGoodsReceive.PurchaseOrderGR

                                txtSupplierName.Text = cGoodsReceive.SupplierNameGR
                                txtNOSJFaktur.Text = cGoodsReceive.SJFakturGR
                                txtSenderGR.Text = cGoodsReceive.SenderGR
                                txtDescriptionGR.Text = cGoodsReceive.DescriptionGR.Replace("[newline]", Environment.NewLine)

                                txtWH.Text = cGoodsReceive.WarehouseGR

                                lblCreatedBy.Text = cGoodsReceive.CreatedByGR
                                lblLastApprovedBy.Text = cGoodsReceive.LastApprovedByGR
                                lblLastApprovalDate.Text = cGoodsReceive.LastEditorDateGR
                                lblApprovalRemarks.Text = cGoodsReceive.ApprovalRemarksGR
                                lblApprovalStatus.Text = cGoodsReceive.ApprovalStatusGR

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If


                                Dim dsDataDetail As New DataTable
                                If cGoodsReceive.RetrieveGoodsReceiveDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("GoodsReceive_New.dtItem") = dsDataDetail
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
                            cAuditTrail.PICByGoodsReceive = Session("UserPK")
                            cAuditTrail.PICDateGoodsReceive = Date.Now
                            cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionGoodsReceive = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailGoodsReceive(strErrorMessage) Then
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
        Response.Redirect("GoodsReceiveApproval_View.aspx")
    End Sub



    Protected Sub btnApprove_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim isAllReceived As Boolean = True
            Dim dtItem As DataTable = ViewState("GoodsReceive_New.dtItem")
            Dim TotalItemReceive As Double = 0
            For i As Integer = 0 To dtItem.Rows.Count - 1
                'If dtItem.Rows(i).Item("Remains").ToString <> dtItem.Rows(i).Item("QuantityGR").ToString Then
                If Not dtItem.Rows(i).Item("Remains").ToString = "0" Then
                    isAllReceived = False
                End If
                TotalItemReceive += Convert.ToDouble(dtItem.Rows(i).Item("QuantityGR").ToString)
            Next
            If TotalItemReceive = 0 Or String.IsNullOrEmpty(TotalItemReceive) Then
                strErrorMessage += "Qty Item Must Be Filled In. <br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.Pk_MsGoodsReceive = Session("GoodsReceiveApproval.Code")
            cGoodsReceive.ApprovalRemarksGR = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cGoodsReceive.FkPICByEditorGR = Session("UserPK")
            'cGoodsReceive.LastEditDateGoodsReceive = Date.Now
            cGoodsReceive.EditorPositionGR = Session("PkPosition")
            cGoodsReceive.isAllReceived = isAllReceived


            If cGoodsReceive.ApproveGoodsReceive(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeGoodsReceive = "Approval Approve"
                cAuditTrail.PICByGoodsReceive = Session("UserPK")
                cAuditTrail.PICDateGoodsReceive = Date.Now
                cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionGoodsReceive = "Approve " & cGoodsReceive.GoodsReceiveCode
                If Not cAuditTrail.CreateActionTrailGoodsReceive(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("GoodsReceiveApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPending_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPending.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.Pk_MsGoodsReceive = Session("GoodsReceiveApproval.Code")
            cGoodsReceive.ApprovalRemarksGR = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cGoodsReceive.FkPICByEditorGR = Session("UserPK")
            'cGoodsReceive.LastEditDateGoodsReceive = Date.Now
            cGoodsReceive.EditorPositionGR = Session("PkPosition")
            If cGoodsReceive.PendingGoodsReceive(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeGoodsReceive = "Approval Pending"
                cAuditTrail.PICByGoodsReceive = Session("UserPK")
                cAuditTrail.PICDateGoodsReceive = Date.Now
                cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionGoodsReceive = "Pending " & cGoodsReceive.GoodsReceiveCode
                If Not cAuditTrail.CreateActionTrailGoodsReceive(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("GoodsReceiveApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btReject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.Pk_MsGoodsReceive = Session("GoodsReceiveApproval.Code")
            cGoodsReceive.ApprovalRemarksGR = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cGoodsReceive.FkPICByEditorGR = Session("UserPK")
            'cGoodsReceive.LastEditDateGoodsReceive = Date.Now
            cGoodsReceive.EditorPositionGR = Session("PkPosition")
            If cGoodsReceive.RejectGoodsReceive(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeGoodsReceive = "Approval Reject"
                cAuditTrail.PICByGoodsReceive = Session("UserPK")
                cAuditTrail.PICDateGoodsReceive = Date.Now
                cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionGoodsReceive = "Reject " & cGoodsReceive.GoodsReceiveCode
                If Not cAuditTrail.CreateActionTrailGoodsReceive(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("GoodsReceiveApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class