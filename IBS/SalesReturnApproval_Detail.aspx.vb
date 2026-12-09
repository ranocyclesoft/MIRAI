Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SalesReturnApproval_Detail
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
                            If String.IsNullOrEmpty(Session("SalesReturn.Pk")) Then
                                Response.Redirect("DeliveryNote_View.aspx")
                            Else
                                Dim PkId As String = Session("SalesReturn.Pk")

                                Dim SalesReturn As New clsExpedisi
                                SalesReturn.Pk_TrSalesReturnHeader = PkId

                                If SalesReturn.RetrieveSalesReturnHeader_ByPk(strErrorMessage) Then
                                    txtSalesReturnCode.Text = SalesReturn.SalesReturnCode
                                    txtSalesReturnDate.Text = SalesReturn.SalesReturnDate.ToString("dd-MM-yyyy")
                                    txtCustomer.Text = SalesReturn.CustNameSRH
                                    txtReturnCode.Text = SalesReturn.ReturnCode
                                    txtDescription.Text = SalesReturn.DescriptionSRH

                                    lblCreatedBy.Text = SalesReturn.CreatorUserNameSRH
                                    lblLastApprovedBy.Text = SalesReturn.EditorUserNameSRH
                                    lblLastApprovalDate.Text = SalesReturn.LastEditorDateSRH
                                    lblApprovalRemarks.Text = SalesReturn.ApprovalRemarks_SalesReturn
                                    lblApprovalStatus.Text = SalesReturn.ApprovalStatus_SalesReturn

                                    Dim dtDetailSalesReturn As New DataTable
                                    If SalesReturn.RetrieveSalesReturnDetail_ByPk(dtDetailSalesReturn, strErrorMessage) Then
                                        ViewState("SalesReturn_Detail") = dtDetailSalesReturn
                                        If dtDetailSalesReturn.Rows.Count = 0 Then
                                            gvDN.DataSource = dtDetailSalesReturn
                                            gvDN.DataBind()
                                        Else
                                            gvDN.DataSource = dtDetailSalesReturn
                                            gvDN.DataBind()
                                        End If
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                                Dim cAuditTrail As New clsExpedisi
                                cAuditTrail.TypeSalesReturn = "Accessing Page"
                                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                                cAuditTrail.CreatorDateSRH = Date.Now
                                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                                cAuditTrail.Description_Audit_SRH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtSalesReturnCode.Text
                                If Not cAuditTrail.CreateAccessTrailSalesReturn(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("SalesReturnApproval_View.aspx")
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

            Dim ApproveSalesReturn As New clsExpedisi
            ApproveSalesReturn.Pk_TrSalesReturnHeader = Session("SalesReturn.Pk")
            ApproveSalesReturn.ApprovalRemarks_SalesReturn = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            ApproveSalesReturn.Fk_EditorUserSRH = Session("UserPK")
            ApproveSalesReturn.EditorPositionSRH = Session("PkPosition")

            If ApproveSalesReturn.ApproveSalesReturn(strErrorMessage) Then
                'auditrail create
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeSalesReturn = "Approval Approve"
                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                cAuditTrail.CreatorDateSRH = Date.Now
                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                cAuditTrail.Description_Audit_SRH = "Approve " & txtSalesReturnCode.Text
                If Not cAuditTrail.CreateActionTrailSalesReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("SalesReturnApproval_View.aspx")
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

            Dim PendingSalesReturn As New clsExpedisi
            PendingSalesReturn.Pk_TrSalesReturnHeader = Session("SalesReturn.Pk")
            PendingSalesReturn.ApprovalRemarks_SalesReturn = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            PendingSalesReturn.Fk_EditorUserSRH = Session("UserPK")
            PendingSalesReturn.EditorPositionSRH = Session("PkPosition")

            If PendingSalesReturn.PendingSalesReturn(strErrorMessage) Then
                'auditrail create
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeSalesReturn = "Approval Pending"
                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                cAuditTrail.CreatorDateSRH = Date.Now
                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                cAuditTrail.Description_Audit_SRH = "Pending " & txtSalesReturnCode.Text
                If Not cAuditTrail.CreateActionTrailSalesReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("SalesReturnApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btReject_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim RejectSalesReturn As New clsExpedisi
            RejectSalesReturn.Pk_TrSalesReturnHeader = Session("SalesReturn.Pk")
            RejectSalesReturn.ApprovalRemarks_SalesReturn = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            RejectSalesReturn.Fk_EditorUserSRH = Session("UserPK")
            RejectSalesReturn.EditorPositionSRH = Session("PkPosition")

            If RejectSalesReturn.RejectSalesReturn(strErrorMessage) Then
                'auditrail create
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeSalesReturn = "Approval Reject"
                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                cAuditTrail.CreatorDateSRH = Date.Now
                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                cAuditTrail.Description_Audit_SRH = "Reject " & txtSalesReturnCode.Text
                If Not cAuditTrail.CreateActionTrailSalesReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesReturnApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class