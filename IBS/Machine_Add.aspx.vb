Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class Machine_New
    Inherits System.Web.UI.Page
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

                            btnBrowseUomDimension.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomDimension.ClientID & "','" & txtUomDimension.ClientID & "')")
                            txtUomDimension.Attributes.Add("readonly", "readonly")

                            'btnBrowseChamber.Attributes.Add("onclick", "javascript:return OpenPopupChamber('" & hfChamber.ClientID & "','" & txtChamber.ClientID & "')")
                            'txtChamber.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            btnBrowseMachineName.Attributes.Add("onclick", "javascript:return OpenPopupAssetMachine('" & hfMachineName.ClientID & "','" & txtMachineName.ClientID & "')")
                            txtMachineName.Attributes.Add("readonly", "readonly")

                            'hfChamber.Value = 0

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByMachine = Session("UserPK")
                            cAuditTrail.PICDateMachine = Date.Now
                            cAuditTrail.PageMachine = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

            If String.IsNullOrEmpty(txtMachineCode.Text) Then
                strErrorMessage += "Machine Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtMachineName.Text) Then
                strErrorMessage += "Machine Name Must Be Filled In.<br />"
            End If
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
            If String.IsNullOrEmpty(txtYearPurchase.Text) Then
                strErrorMessage += "Year Purchase Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfDepartment.Value) Then
                strErrorMessage += "Department Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMachine As New ClsPPIC

            cMachine.MachineCode = txtMachineCode.Text
            cMachine.Fk_TrAssetRegistrationMachine = hfMachineName.Value
            cMachine.MachineType = txtMachineType.Text
            cMachine.MachineStatus = ddlMachineStatus.SelectedValue
            cMachine.AreaMachine = ddlLocation.SelectedValue
            cMachine.Fk_MsDepartmentMachine = hfDepartment.Value
            cMachine.Fk_MsChamberMachine = 0 'hfChamber.Value
            cMachine.MachineLength = txtMachineLength.Text
            cMachine.MachineWidth = txtMachineWidth.Text
            cMachine.fk_UomMachineDimension = hfUomDimension.Value
            cMachine.MachineDescription = txtDescription.Text

            cMachine.PICByMachine = Session("UserPK")
            cMachine.PICDateMachine = Date.Now
            If cMachine.CheckMachine(strErrorMessage) Then
                If cMachine.ResultMachine = 0 Then
                    If cMachine.CreateMachine(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeMachine = "Create New"
                        cAuditTrail.PICByMachine = Session("UserPK")
                        cAuditTrail.PICDateMachine = Date.Now
                        cAuditTrail.PageMachine = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionMachine = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMachineCode.Text
                        If Not cAuditTrail.CreateActionTrailMachine(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Machine_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Machine Code Already Exist. Please Insert Different Machine Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtMachineName_TextChanged(sender As Object, e As EventArgs) Handles txtMachineName.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfMachineName.Value
        If cAsset.RetrieveAssetRegistrationMachinebypk(strErrorMessage) Then
            txtYearPurchase.Text = cAsset.AssetRegistrationYear
            hfPlant.Value = cAsset.fk_MsPlantAssetRegistration
            txtPlant.Text = cAsset.PlantNameAssetRegistration
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class