Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class DeliveryNoteApproval_Detail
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
                            If String.IsNullOrEmpty(Session("DeliveryNoteApproval.Code")) Then
                                Response.Redirect("DeliveryNoteApproval_View.aspx")
                            Else
                                Dim PkId As String = Session("DeliveryNoteApproval.Code")

                                Dim DeliveryNoteHeader As New clsExpedisi
                                DeliveryNoteHeader.Pk_TrDeliveryNoteHeader = PkId

                                If DeliveryNoteHeader.RetrieveDeliveryNote_ByPk(strErrorMessage) Then
                                    txtDeliveryNoteCode.Text = DeliveryNoteHeader.DeliveryNoteCode_DNH
                                    txtDeliveryNoteDate.Text = DeliveryNoteHeader.DeliveryNoteDate_DNH.ToString("dd-MM-yyyy")
                                    txtCustomer.Text = DeliveryNoteHeader.Customer_DNH
                                    txtDestination.Text = DeliveryNoteHeader.Destination_DNH
                                    txtDriver.Text = DeliveryNoteHeader.Driver_DNH
                                    txtVehicle.Text = DeliveryNoteHeader.Vehicle_DNH
                                    txtDescription.Text = DeliveryNoteHeader.Description_DNH
                                    txtTripNo.Text = DeliveryNoteHeader.TripNo_DNH
                                    txtDeliveryPlanCode.Text = DeliveryNoteHeader.DeliveryPlanCode_DNH
                                    txtDeliveryType.Text = DeliveryNoteHeader.DeliveryType_DNH


                                    lblCreatedBy.Text = DeliveryNoteHeader.CreatorUser_DNH
                                    lblLastApprovedBy.Text = DeliveryNoteHeader.EditorUser_DNH
                                    lblLastApprovalDate.Text = DeliveryNoteHeader.LastEditorDate_DNH
                                    lblApprovalRemarks.Text = DeliveryNoteHeader.ApprovalRemarks_DNH
                                    lblApprovalStatus.Text = DeliveryNoteHeader.ApprovalStatus_DNH

                                    Dim dtDetailDN As New DataTable
                                    If DeliveryNoteHeader.DeliveryNoteDetail(dtDetailDN, strErrorMessage) Then
                                        ViewState("DN_Detail") = dtDetailDN
                                        If dtDetailDN.Rows.Count = 0 Then
                                            gvItem.DataSource = dtDetailDN
                                            gvItem.DataBind()

                                            If txtDeliveryType.Text = "Eksternal" Then
                                                gvItem.Columns(2).Visible = False
                                                gvItem.Columns(5).Visible = False
                                                gvItem.Columns(6).Visible = False

                                                gvItem.Columns(3).Visible = True
                                                gvItem.Columns(4).Visible = True
                                                gvItem.Columns(7).Visible = True
                                                gvItem.Columns(15).Visible = True
                                            Else
                                                gvItem.Columns(2).Visible = True
                                                gvItem.Columns(5).Visible = True
                                                gvItem.Columns(6).Visible = True

                                                gvItem.Columns(3).Visible = False
                                                gvItem.Columns(4).Visible = False
                                                gvItem.Columns(7).Visible = False
                                                gvItem.Columns(15).Visible = False
                                            End If
                                        Else
                                            gvItem.DataSource = dtDetailDN
                                            gvItem.DataBind()

                                            If txtDeliveryType.Text = "Eksternal" Then
                                                gvItem.Columns(2).Visible = False
                                                gvItem.Columns(5).Visible = False
                                                gvItem.Columns(6).Visible = False

                                                gvItem.Columns(3).Visible = True
                                                gvItem.Columns(4).Visible = True
                                                gvItem.Columns(7).Visible = True
                                                gvItem.Columns(15).Visible = True
                                            Else
                                                gvItem.Columns(2).Visible = True
                                                gvItem.Columns(5).Visible = True
                                                gvItem.Columns(6).Visible = True

                                                gvItem.Columns(3).Visible = False
                                                gvItem.Columns(4).Visible = False
                                                gvItem.Columns(7).Visible = False
                                                gvItem.Columns(15).Visible = False
                                            End If
                                        End If
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New clsExpedisi
                                cAuditTrail.TypeDeliveryDeliveryNote = "Accessing Page"
                                cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                                cAuditTrail.CreatorDate_DNH = Date.Now
                                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                                cAuditTrail.DescriptionAuditDN = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailDeliveryNote(strErrorMessage) Then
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
        Response.Redirect("DeliveryNoteApproval_View.aspx")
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

            Dim ApproveDN As New clsExpedisi
            ApproveDN.Pk_TrDeliveryNoteHeader = Session("DeliveryNoteApproval.Code")
            ApproveDN.ApprovalRemarks_DNH = "Approved By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            ApproveDN.Fk_EditorUser_DNH = Session("UserPK")
            ApproveDN.EditorPosition_DNH = Session("PkPosition")

            If ApproveDN.ApproveDeliveryNote(strErrorMessage) Then
                'auditrail create
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryDeliveryNote = "Approval Approve"
                cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                cAuditTrail.CreatorDate_DNH = Date.Now
                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                cAuditTrail.DescriptionAuditDN = "Approve " & txtDeliveryNoteCode.Text
                If Not cAuditTrail.CreateActionTrailDeliveryNote(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("DeliveryNoteApproval_View.aspx")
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

            Dim ApproveDN As New clsExpedisi
            ApproveDN.Pk_TrDeliveryNoteHeader = Session("DeliveryNoteApproval.Code")
            ApproveDN.ApprovalRemarks_DNH = "Pending By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            ApproveDN.Fk_EditorUser_DNH = Session("UserPK")
            ApproveDN.EditorPosition_DNH = Session("PkPosition")

            If ApproveDN.PendingDeliveryNote(strErrorMessage) Then
                'auditrail create
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryDeliveryNote = "Approval Pending"
                cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                cAuditTrail.CreatorDate_DNH = Date.Now
                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                cAuditTrail.DescriptionAuditDN = "Pending " & txtDeliveryNoteCode.Text
                If Not cAuditTrail.CreateActionTrailDeliveryNote(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("DeliveryNoteApproval_View.aspx")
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

            Dim ApproveDN As New clsExpedisi
            ApproveDN.Pk_TrDeliveryNoteHeader = Session("DeliveryNoteApproval.Code")
            ApproveDN.ApprovalRemarks_DNH = "Rejected By " & Session("Username") & " : " & txtRemarks.Text.Replace(Environment.NewLine, "[newline]")
            ApproveDN.Fk_EditorUser_DNH = Session("UserPK")
            ApproveDN.EditorPosition_DNH = Session("PkPosition")

            If ApproveDN.RejectDeliveryNote(strErrorMessage) Then
                'auditrail create
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryDeliveryNote = "Approval Reject"
                cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                cAuditTrail.CreatorDate_DNH = Date.Now
                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                cAuditTrail.DescriptionAuditDN = "Reject " & txtDeliveryNoteCode.Text
                If Not cAuditTrail.CreateActionTrailDeliveryNote(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("DeliveryNoteApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class