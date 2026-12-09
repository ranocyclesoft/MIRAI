Imports System.IO
Imports ClsMaxfoss

Public Class DeliveryScheduleActual_Delete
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
                            If Not Page.IsPostBack Then
                                If String.IsNullOrEmpty(Session("DeliveryScheduleActual.Code")) Then
                                    Response.Redirect("DeliveryScheduleActual_View.aspx")
                                End If
                                Dim Pk_DeliveryScheduleActual As String = Session("DeliveryScheduleActual.Code")

                                Dim cDeliveryScheduleActual As New clsExpedisi
                                cDeliveryScheduleActual.Pk_TrDeliveryScheduleActualHeader = Pk_DeliveryScheduleActual
                                If cDeliveryScheduleActual.RetrieveDeliveryScheduleActualHeader_ByPk(strErrorMessage) Then
                                    txtDeliveryActualCode.Text = cDeliveryScheduleActual.DeliveryActualCode
                                    txtDeliveryActualDate.Text = cDeliveryScheduleActual.DeliveryActualDate.ToString("dd-MMM-yyyy")
                                    hfDeliveryPlan.Value = cDeliveryScheduleActual.Fk_TrDeliveryPlanHeader_DActH
                                    txtDeliveryPlanCode.Text = cDeliveryScheduleActual.DeliveryPlanCode_DActH
                                    txtDescription.Text = cDeliveryScheduleActual.Description_DActH

                                    Dim getTrip As New DataTable
                                    If cDeliveryScheduleActual.RetrieveDeliveryActualDetailTrip_ByPk(getTrip, strErrorMessage) Then
                                        ViewState("GvTrip") = getTrip
                                        If getTrip.Rows.Count = 0 Then
                                            getTrip.Rows.Add()
                                            gvTrip.DataSource = getTrip
                                            gvTrip.DataBind()
                                        Else
                                            gvTrip.DataSource = getTrip
                                            gvTrip.DataBind()
                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If

                                    Dim getItem As New DataTable
                                    If cDeliveryScheduleActual.RetrieveDeliveryActualDetailItem_ByPk(getItem, strErrorMessage) Then
                                        ViewState("GvItem") = getTrip
                                        If getItem.Rows.Count = 0 Then
                                            getItem.Rows.Add()
                                            gvItem.DataSource = getItem
                                            gvItem.DataBind()
                                        Else
                                            gvItem.DataSource = getItem
                                            gvItem.DataBind()
                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("Default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("DeliveryScheduleActual_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cDeliveryScheduleActual As New clsExpedisi
            cDeliveryScheduleActual.Pk_TrDeliveryScheduleActualHeader = Session("DeliveryScheduleActual.Code")
            cDeliveryScheduleActual.Fk_EditorUser_DSAH = Session("UserPK")

            If cDeliveryScheduleActual.RemoveDeliveryScheduleActual(strErrorMessage) Then
                'create auditrail
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliveryScheduleActual = "Delete"
                cAuditTrail.Fk_CreatorUser_DSAH = Session("UserPK")
                cAuditTrail.CreatorDate_DSAH = Date.Now
                cAuditTrail.PageDeliveryScheduleActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.Description_Audit_DSAH = "Delete Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtDeliveryActualCode.Text
                If Not cAuditTrail.CreateActionTrailDeliveryScheduleActual(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            Response.Redirect("DeliveryScheduleActual_View.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class