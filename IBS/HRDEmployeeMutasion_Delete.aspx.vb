Imports System.IO
Imports ClsMaxfoss
Public Class HRDEmployeeMutasion_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("HRDEmployeeMutasion_Delete.Pk").ToString) Then
                                Response.Redirect("HRDEmployeeMutasion_View.aspx")
                            End If
                            Dim PkId As String = Session("HRDEmployeeMutasion_Delete.Pk")

                            Dim cVehicle As New clsHRD
                            cVehicle.PKApplication = PkId
                            If cVehicle.RetrieveApplications(dsData, strErrorMessage) Then
                                txtNo.Text = cVehicle.CodeApplication
                                'txtdateleave.Text = cVehicle.DateLeaveRequest.ToString("dd-MMM-yyyy")
                                txtDescription.Text = cVehicle.DescriptionApplication.Replace("[newline]", Environment.NewLine)
                                hfName.Value = cVehicle.NameApplication
                                txtname.Text = cVehicle.NameMutasion
                                txtnik.Text = cVehicle.NIKMutasion
                                hfdepartment.Value = cVehicle.Department
                                txtdepartment.Text = cVehicle.DepartmentApplication
                                hfposition.Value = cVehicle.PositionShift
                                txtplantmutasion.Text = cVehicle.PlantMutasion
                                hfPlantMutasion.Value = cVehicle.FkPlantMutasion
                                txtposition.Text = cVehicle.PositionApp
                                ddltype.SelectedValue = cVehicle.Tittle1
                                txtDateApp.Text = cVehicle.DateApplication.ToString("dd-MMM-yyyy")
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByApplication = Session("UserPk")
                            cAuditTrail.PICDateApplication = Date.Now
                            cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionApplication = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailApplication(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cVehicle As New clsHRD
            cVehicle.PKApplication = Session("HRDEmployeeMutasion_Delete.Pk")
            cVehicle.PICByApplication = Session("UserPK")
            cVehicle.PICDateApplication = Date.Now
            cVehicle.CodeApplication = txtNo.Text
            If cVehicle.CheckApplication(strErrorMessage) Then
                If cVehicle.RemoveApplication(strErrorMessage) Then
                    Dim cAuditTrail As New clsHRD
                    cAuditTrail.TypeApplication = "Delete"
                    cAuditTrail.PICByApplication = Session("UserPK")
                    cAuditTrail.PICDateApplication = Date.Now
                    cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionApplication = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                    If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("HRDEmployeeMutasion_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("HRDEmployeeMutasion_View.aspx")
    End Sub
End Class