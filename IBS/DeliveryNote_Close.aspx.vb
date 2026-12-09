Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class DeliveryNote_Close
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
                            If String.IsNullOrEmpty(Session("DeliveryNoteClose.Code")) Then
                                Response.Redirect("DeliveryNote_View.aspx")
                            Else
                                Dim PkId As String = Session("DeliveryNoteClose.Code")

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
                                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Close.aspx"
                                cAuditTrail.DescriptionAuditDN = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtDeliveryNoteCode.Text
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
        Response.Redirect("DeliveryNote_View.aspx")
    End Sub

    Protected Sub btnClose_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClose.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCloseReason.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim CloseDN As New clsExpedisi
            CloseDN.Pk_TrDeliveryNoteHeader = Session("DeliveryNoteClose.Code")
            CloseDN.CloseReason_DN = Date.Now.ToString("dd-MMM-yyyy HH:mm:ss") & " Finished By " & Session("Username") & " : " & txtCloseReason.Text.Replace(Environment.NewLine, "[newline]")

            If CloseDN.CloseDeliveryNote(strErrorMessage) Then
                'create audtrail
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryDeliveryNote = "Finished"
                cAuditTrail.Fk_CreatorUser_DNH = Session("UserPK")
                cAuditTrail.CreatorDate_DNH = Date.Now
                cAuditTrail.PageDeliveryNote = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Close.aspx"
                cAuditTrail.DescriptionAuditDN = "Finished " & " With Reference Code " & txtDeliveryNoteCode.Text
                If Not cAuditTrail.CreateActionTrailDeliveryNote(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("DeliveryNote_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class