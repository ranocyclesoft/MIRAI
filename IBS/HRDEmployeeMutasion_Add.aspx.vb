Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView

Partial Public Class HRDEmployeeMutasion_Add
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            'Session("fkPlant") = ""
                            btnEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfFkEmployee.ClientID & "','" & txtEmployeeCode.ClientID & "','" & txtEmployeeName.ClientID & "','" & hfPositionOld.ClientID & "','" & hfBranch.ClientID & "')")
                            txtEmployeeCode.Attributes.Add("readonly", "readonly")
                            txtEmployeeName.Attributes.Add("readonly", "readonly")

                            BtnBrowsePosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfposition.ClientID & "','" & txtposition.ClientID & "')")
                            txtposition.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtdepartment.ClientID & "')")
                            txtdepartment.Attributes.Add("readonly", "readonly")

                            btnBrowsePlantMutasion.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlantMutasion.ClientID & "','" & txtplantmutasion.ClientID & "')")
                            txtplantmutasion.Attributes.Add("readonly", "readonly")

                            'txtRequestor.Text = Session("EmpName")
                            'hfRequestor.Value = Session("FkEmp")
                            'hfDepartment.Value = Session("PkDepartment")
                            'txtDepartment.Text = Session("Department")
                            'txtDateApp.Text = DateTime.Now.ToString("dd-MMM-yyyy")
                            'txtDateApp.Attributes.Add("readonly", "readonly")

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
        'Session("fkPlant") = ""
        Response.Redirect("HRDEmployeeMutasion_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            'strErrorMessage = ""
            'If String.IsNullOrEmpty(txtcode.Text) Then
            '    strErrorMessage += "Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtEmployeeCode.Text) Then
                strErrorMessage += "NIK Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtplantmutasion.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdepartment.Text) Then
                strErrorMessage += "Department Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtposition.Text) Then
                strErrorMessage += "Position Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDateApp.Text) Then
                strErrorMessage += "Date Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Employee Mutation"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cEmployeeMutasion As New clsHRD
            cEmployeeMutasion.CodeApplication = strCode
            cEmployeeMutasion.DescriptionApplication = txtDescription.Text
            cEmployeeMutasion.NameApplication = hfFkEmployee.Value
            cEmployeeMutasion.NIKMutasion = txtEmployeeCode.Text
            cEmployeeMutasion.FkPlantMutasion = hfPlantMutasion.Value
            cEmployeeMutasion.Department = hfDepartment.Value
            cEmployeeMutasion.PositionShift = hfposition.Value
            cEmployeeMutasion.Tittle1 = ddltype.SelectedValue
            cEmployeeMutasion.DateApplication = CDate(txtDateApp.Text)
            cEmployeeMutasion.PICByApplication = Session("UserPK")
            cEmployeeMutasion.PICPositionMutasion = Session("PkPosition")
            'cVehicle.FkPlantMutasion = Session("PkDepartment")
            'If cVehicle.CheckApplication(strErrorMessage) Then
            'If cVehicle.ResultApplication = 0 Then
            If cEmployeeMutasion.CreateApplication(strErrorMessage) Then


                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Employee Mutation' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeApplication = "Create New"
                cAuditTrail.PICByApplication = Session("UserPK")
                cAuditTrail.PICDateApplication = Date.Now
                cAuditTrail.PageApplication = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionApplication = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                If Not cAuditTrail.CreateActionTrailApplication(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDEmployeeMutasion_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'Else
            'Throw New Exception("Employee Mutation Request Code Already Exist. Please Insert Different Employee Mutasion Request Code.")
            'End If
            'Else
            Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtplantmutasion_TextChanged(sender As Object, e As EventArgs) Handles txtplantmutasion.TextChanged
        Dim cPlant As New clsBranch
        cPlant.PkBranch = hfPlantMutasion.Value
        If cPlant.RetrieveBranchPK(strErrorMessage) Then
            txtplantmutasion.Text = cPlant.BranchCode & "-" & cPlant.BranchName
        End If
    End Sub

    'Protected Sub txtname_TextChanged(sender As Object, e As EventArgs) Handles txtname.TextChanged
    '    Dim cEmployeeMutasion As New clsHRD
    '    Dim dsdata As New DataSet
    '    cEmployeeMutasion.PkEmployee = hfName.Value
    '    If cEmployeeMutasion.RetrieveEmployeeByPK(strErrorMessage) Then
    '        txtname.Text = cEmployeeMutasion.Name
    '    End If
    'End Sub

End Class