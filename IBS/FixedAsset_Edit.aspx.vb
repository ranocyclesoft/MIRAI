Imports System.IO
Imports ClsMaxfoss
Public Class FixedAsset_Edit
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
                            If String.IsNullOrEmpty(Session("FixedAssetEdit.Pk").ToString) Then
                                Response.Redirect("Vehicle_View.aspx")
                            End If
                            Dim PkId As String = Session("FixedAssetEdit.PK")

                            Dim cVehicle As New clsMaintenance
                            cVehicle.Pk_MsFixedAsset = PkId
                            If cVehicle.RetrieveFAs(dsData, strErrorMessage) Then
                                txtfaCode.Text = cVehicle.FACode
                                txtfaName.Text = cVehicle.FAName
                                txtDescription.Text = cVehicle.DescriptionFA.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICByFA = Session("FixedAssetPK")
                            cAuditTrail.PICDateFA = Date.Now
                            cAuditTrail.PageFA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFA = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailFA(strErrorMessage) Then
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
        Response.Redirect("FixedAsset_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        'Try
        '    strErrorMessage = ""
        '    If String.IsNullOrEmpty(txtVehicleCode.Text) Then
        '        strErrorMessage += "Vehicle Code Must Be Filled In.<br />"
        '    End If
        '    If String.IsNullOrEmpty(txtVehicleName.Text) Then
        '        strErrorMessage += "Vehicle Name Must Be Filled In.<br />"
        '    End If
        '    If Not String.IsNullOrEmpty(strErrorMessage) Then
        '        Throw New Exception(strErrorMessage)
        '    End If

        '    Dim cVehicle As New clsMaintenance
        '    cVehicle.VehicleName = txtVehicleName.Text
        '    cVehicle.VehicleCode = txtVehicleCode.Text
        '    cVehicle.DescriptionVehicle = txtDescription.Text

        '    cVehicle.PICBy = Session("UserPK")
        '    cVehicle.PICDate = Date.Now
        '    If cVehicle.CheckVehicle(strErrorMessage) Then
        '        If cVehicle.Result = cVehicle.Pk_MsVehicle Or cVehicle.Result = 0 Then
        '            If cVehicle.EditVehicle(strErrorMessage) Then
        '                Dim cAuditTrail As New clsMaintenance
        '                cAuditTrail.Type = "Edit"
        '                cAuditTrail.PICBy = Session("UserPK")
        '                cAuditTrail.PICDate = Date.Now
        '                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
        '                cAuditTrail.DescriptionVehicle = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtVehicleCode.Text
        '                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
        '                    Throw New Exception(strErrorMessage)
        '                End If
        '                Response.Redirect("Vehicle_View.aspx")
        '            Else
        '                Throw New Exception(strErrorMessage)
        '            End If
        '        Else
        '            Throw New Exception("Vehicle Name Already Exist. Please Insert Different Vehicle Name.")
        '        End If
        '    Else
        '        Throw New Exception(strErrorMessage)
        '    End If
        'Catch ex As Exception
        '    cvErrorMessage.IsValid = False
        '    cvErrorMessage.ErrorMessage = ex.Message
        'End Try
    End Sub
End Class