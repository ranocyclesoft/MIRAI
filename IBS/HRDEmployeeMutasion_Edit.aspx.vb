Imports System.IO
Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Public Class HRDEmployeeMutasion_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfFkEmployee.ClientID & "','" & txtEmployeeCode.ClientID & "','" & txtEmployeeName.ClientID & "','" & hfPositionOld.ClientID & "','" & hfBranch.ClientID & "')")
                            txtEmployeeCode.Attributes.Add("readonly", "readonly")
                            txtEmployeeName.Attributes.Add("readonly", "readonly")

                            MsgBox(txtEmployeeCode.Text)
                            BtnBrowsePosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfposition.ClientID & "','" & txtposition.ClientID & "')")
                            txtposition.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtdepartment.ClientID & "')")
                            txtdepartment.Attributes.Add("readonly", "readonly")

                            btnBrowsePlantMutasion.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlantMutasion.ClientID & "','" & txtplantmutasion.ClientID & "')")
                            txtplantmutasion.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("HRDEmployeeMutasion_Edit.Pk").ToString) Then
                                Response.Redirect("HRDEmployeeMutasion_View.aspx")
                            End If
                            Dim PkId As String = Session("HRDEmployeeMutasion_Edit.Pk")

                            Dim cVehicle As New clsHRD
                            cVehicle.PKApplication = PkId
                            If cVehicle.RetrieveApplications(dsData, strErrorMessage) Then
                                txtNo.Text = cVehicle.CodeApplication
                                'txtdateleave.Text = cVehicle.DateLeaveRequest.ToString("dd-MMM-yyyy")
                                txtDescription.Text = cVehicle.DescriptionApplication.Replace("[newline]", Environment.NewLine)
                                hfFkEmployee.Value = cVehicle.NameApplication
                                txtEmployeeName.Text = cVehicle.NameMutasion
                                txtEmployeeCode.Text = cVehicle.NIKMutasion
                                txtplantmutasion.Text = cVehicle.PlantMutasion
                                hfPlantMutasion.Value = cVehicle.FkPlantMutasion
                                hfDepartment.Value = cVehicle.Department
                                txtdepartment.Text = cVehicle.DepartmentApplication
                                hfposition.Value = cVehicle.PositionShift
                                txtposition.Text = cVehicle.PositionApp
                                ddltype.SelectedValue = cVehicle.Tittle1
                                txtDateApp.Text = cVehicle.DateApplication.ToString("dd-MMM-yyyy")
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByApplication = Session("UserPK")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("HRDEmployeeMutasion_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtEmployeeName.Text) Then
                strErrorMessage += "Name Employee Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtplantmutasion.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdepartment.Text) Then
                strErrorMessage += "Department Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdepartment.Text) Then
                strErrorMessage += "Department Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtposition.Text) Then
                strErrorMessage += "Position Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cVehicle As New clsHRD
            cVehicle.PKApplication = Session("HRDEmployeeMutasion_Edit.Pk")
            cVehicle.CodeApplication = txtNo.Text
            cVehicle.DescriptionApplication = txtDescription.Text.Replace("[newline]", Environment.NewLine)
            cVehicle.NameApplication = hfFkEmployee.Value
            cVehicle.NIKMutasion = txtEmployeeCode.Text
            cVehicle.FkPlantMutasion = hfPlantMutasion.Value
            cVehicle.Department = hfDepartment.Value
            cVehicle.PositionShift = hfposition.Value
            cVehicle.Tittle1 = ddltype.SelectedValue
            cVehicle.DateApplication = CDate(txtDateApp.Text)
            cVehicle.PICByApplication = Session("UserPK")
            cVehicle.PICPositionMutasion = Session("PkPosition")
            cVehicle.PICDateApplication = Date.Now
            If cVehicle.EditApplication(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeApplication = "Edit"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionApplication = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDEmployeeMutasion_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Application Code Already Exist. Please Insert Different Shift Code.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class