Imports System.IO
Imports ClsMaxfoss
Public Class Machine_Edit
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

                            btnBrowseUomDimension.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomDimension.ClientID & "','" & txtUomDimension.ClientID & "')")
                            txtUomDimension.Attributes.Add("readonly", "readonly")

                            'btnBrowseChamber.Attributes.Add("onclick", "javascript:return OpenPopupChamber('" & hfChamber.ClientID & "','" & txtChamber.ClientID & "')")
                            'txtChamber.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("MachineEdit.Code").ToString) Then
                                Response.Redirect("Machine_View.aspx")
                            End If
                            Dim PkId As String = Session("MachineEdit.Code")

                            Dim cMachine As New ClsPPIC
                            cMachine.Pk_MsMachine = PkId
                            If cMachine.RetrieveMachineBypk(strErrorMessage) Then
                                txtMachineCode.Text = cMachine.MachineCode
                                hfMachineName.Value = cMachine.Fk_TrAssetRegistrationMachine
                                lblMachineName.Text = cMachine.MachineName
                                hfPlant.Value = cMachine.Fk_MsPlantMachine
                                lblPlant.Text = cMachine.PlantMachine
                                lblYearPurchase.Text = cMachine.YearPurchase
                                txtMachineType.Text = cMachine.MachineType
                                ddlMachineStatus.Text = cMachine.MachineStatus
                                ddlLocation.SelectedValue = cMachine.AreaMachine
                                hfDepartment.Value = cMachine.Fk_MsDepartmentMachine
                                txtDepartment.Text = cMachine.DepartmentMachine
                                'hfChamber.Value = cMachine.Fk_MsChamberMachine
                                'txtChamber.Text = cMachine.ChamberNameMachine
                                txtMachineLength.Text = cMachine.MachineLength
                                txtMachineWidth.Text = cMachine.MachineWidth
                                hfUomDimension.Value = cMachine.fk_UomMachineDimension
                                txtUomDimension.Text = cMachine.UomMachineDimension

                                If cMachine.MachineDescription = Nothing Then
                                    txtDescription.Text = cMachine.MachineDescription
                                Else
                                    txtDescription.Text = cMachine.MachineDescription.Replace("[newline]", Environment.NewLine)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByMachine = Session("UserPK")
                            cAuditTrail.PICDateMachine = Date.Now
                            cAuditTrail.PageMachine = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionMachine = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMachine(strErrorMessage) Then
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
        Response.Redirect("Machine_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtMachineType.Text) Then
                strErrorMessage += "Machine Type Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMachineLength.Text) Then
                strErrorMessage += "Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMachineWidth.Text) Then
                strErrorMessage += "Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfUomDimension.Value) Then
                strErrorMessage += "Uom Dimension Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMachine As New ClsPPIC
            cMachine.Pk_MsMachine = Session("MachineEdit.Code")
            cMachine.MachineType = txtMachineType.Text
            cMachine.MachineStatus = ddlMachineStatus.SelectedValue
            cMachine.AreaMachine = ddlLocation.SelectedValue
            cMachine.Fk_MsDepartmentMachine = hfDepartment.Value
            'cMachine.Fk_MsChamberMachine = hfChamber.Value
            cMachine.MachineLength = txtMachineLength.Text
            cMachine.MachineWidth = txtMachineWidth.Text
            cMachine.fk_UomMachineDimension = hfUomDimension.Value
            cMachine.MachineDescription = txtDescription.Text

            cMachine.PICByMachine = Session("UserPK")
            cMachine.PICDateMachine = Date.Now
            'If cMachine.CheckMachine(strErrorMessage) Then
            '    If cMachine.ResultMachine = cMachine.Pk_MsMachine Or cMachine.ResultMachine = 0 Then
            If cMachine.EditMachine(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeMachine = "Edit"
                cAuditTrail.PICByMachine = Session("UserPK")
                cAuditTrail.PICDateMachine = Date.Now
                cAuditTrail.PageMachine = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionMachine = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMachineCode.Text
                If Not cAuditTrail.CreateActionTrailMachine(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Machine_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            '        Throw New Exception("Machine Code Already Exist. Please Insert Different Machine Code.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class