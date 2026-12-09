Imports System.IO
Imports ClsMaxfoss

Public Class DeliverySchedulePlan_Delete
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
                            'get id dari grid yang dipilih, jika tidak dapat ID maka redirect DeliverySchedulePlan_View.aspx
                            If String.IsNullOrEmpty(Session("DeliverySchedulePlan.Code")) Then
                                Response.Redirect("DeliverySchedulePlan_View.aspx")
                            End If

                            Dim Pk_DeliverySchedulePlan As String = Session("DeliverySchedulePlan.Code")

                            Dim cDeliverySchedulePlan As New clsExpedisi
                            cDeliverySchedulePlan.Pk_TrDeliverySchedulePlanHeader = Pk_DeliverySchedulePlan

                            'retrieve delivery  schedule plan header
                            If cDeliverySchedulePlan.RetrieveDeliverySchedulePlanHeader_ByPk(strErrorMessage) Then
                                txtDeliveryPlanCode.Text = cDeliverySchedulePlan.DeliveryPlanCode
                                txtDeliveryPlanDate.Text = cDeliverySchedulePlan.DeliveryPlanDate.ToString("dd-MMM-yyyy")
                                txtBranchName.Text = cDeliverySchedulePlan.BrancNameDPlan
                                txtEmployeeName.Text = cDeliverySchedulePlan.DriverNameDPlan
                                txtVehicleCode.Text = cDeliverySchedulePlan.VehicleCodeDPlan
                                txtDescription.Text = cDeliverySchedulePlan.Description

                                'retrieve delivery schedule plan detail
                                cDeliverySchedulePlan.Fk_TrDeliveryPlanHeader = Pk_DeliverySchedulePlan
                                Dim dsDataDSP As New DataTable
                                If cDeliverySchedulePlan.RetrieveTripDeliveryPlan_ByFk(dsDataDSP, strErrorMessage) Then
                                    ViewState("DetailTrip") = dsDataDSP
                                    If dsDataDSP.Rows.Count = 0 Then
                                        dsDataDSP.Rows.Add()
                                        gvTrip.DataSource = dsDataDSP
                                        gvTrip.DataBind()
                                    Else
                                        gvTrip.DataSource = dsDataDSP
                                        gvTrip.DataBind()
                                    End If

                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataItemDSP As New DataTable
                                If cDeliverySchedulePlan.RetrieveItemDeliveryPlan_ByFk(dsDataItemDSP, strErrorMessage) Then
                                    ViewState("DetailItem") = dsDataItemDSP
                                    If dsDataItemDSP.Rows.Count = 0 Then
                                        dsDataItemDSP.Rows.Add()
                                        gvItem.DataSource = dsDataItemDSP
                                        gvItem.DataBind()
                                    Else
                                        gvItem.DataSource = dsDataItemDSP
                                        gvItem.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsExpedisi
                            cAuditTrail.TypeDeliverySchedulePlan = "Accessing Page"
                            cAuditTrail.Fk_CreatorUserDSPH = Session("UserPK")
                            cAuditTrail.CreatorDateDSPH = Date.Now
                            cAuditTrail.PageDeliverySchedulePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDeliverySchedulePlan(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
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
        Response.Redirect("DeliverySchedulePlan_View.aspx")
    End Sub
    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cDeliverySchedulePlan As New clsExpedisi
            cDeliverySchedulePlan.Pk_TrDeliverySchedulePlanHeader = Session("DeliverySchedulePlan.Code")
            cDeliverySchedulePlan.Fk_EditorUserDSPH = Session("UserPK")

            If cDeliverySchedulePlan.RemoveDeliverySchedulePlan(strErrorMessage) Then
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeDeliverySchedulePlan = "Delete"
                cAuditTrail.Fk_CreatorUserDSPH = Session("UserPK")
                cAuditTrail.CreatorDateDSPH = Date.Now
                cAuditTrail.PageDeliverySchedulePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtDeliveryPlanCode.Text
                If Not cAuditTrail.CreateActionTrailDeliverySchedulePlan(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("DeliverySchedulePlan_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class