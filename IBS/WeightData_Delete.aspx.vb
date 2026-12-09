Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class WeightData_Delete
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

                            If String.IsNullOrEmpty(Session("WeightDataDelete.Pk")) Then
                                Response.Redirect("WeightData_View.aspx")
                            End If
                            Dim PkId As String = Session("WeightDataDelete.Pk")

                            Dim cWeightData As New ClsQC
                            cWeightData.Pk_TrWeightData = PkId
                            If cWeightData.RetrieveWeightDataByPk(dsData, strErrorMessage) Then
                                txtweightcode.Text = cWeightData.WeightDataCode
                                txtweightdate.Text = cWeightData.WeightDate.ToString("dd-MMM-yyyy")
                                txtWoReject.Text = cWeightData.WorkOrderWeight
                                txtitemrejectcode.Text = cWeightData.ItemCodeWeight
                                txtitemrejectname.Text = cWeightData.ItemNameWeight
                                txtplantweight.Text = cWeightData.PlantWeight

                            End If

                            Dim dsDataDetail As New DataSet
                            If cWeightData.RetrieveDetilWeightData(dsDataDetail, strErrorMessage) Then
                                Dim dtWeight As DataTable = dsDataDetail.Tables(0)
                                gvWeight.DataSource = dtWeight
                                gvWeight.DataBind()
                                ViewState("WeightData_Delete.dtWeight") = dtWeight
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsQC
                            cAuditTrail.PICByWeightData = Session("UserPK")
                            cAuditTrail.PICDateWeightData = Date.Now
                            cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionWeightData = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailWeightData(strErrorMessage) Then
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
        Response.Redirect("WeightData_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cWeightData As New ClsQC
            cWeightData.Pk_TrWeightData = Session("WeightDataDelete.Pk")
            cWeightData.PICByWeightData = Session("UserPK")
            cWeightData.PICDateWeightData = Date.Now
            cWeightData.WeightDataCode = txtweightcode.Text
            'cRejectAnalysis.DescriptionRejectAnalysis = txtDescription.Text
            If cWeightData.RemoveWeightData(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeWeightData = "Delete"
                cAuditTrail.PICByWeightData = Session("UserPK")
                cAuditTrail.PICDateWeightData = Date.Now
                cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionWeightData = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtweightcode.Text
                If Not cAuditTrail.CreateActionTrailWeightData(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("WeightData_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class