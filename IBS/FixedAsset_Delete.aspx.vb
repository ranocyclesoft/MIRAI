Imports System.IO
Imports ClsMaxfoss
Public Class FixedAsset_Delete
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
                            If String.IsNullOrEmpty(Session("FixedAssetDelete.Pk").ToString) Then
                                Response.Redirect("FixedAsset_View.aspx")
                            End If
                            Dim PkId As String = Session("FixedAssetDelete.Pk")

                            Dim cVehicle As New clsMaintenance
                            cVehicle.Pk_MsFixedAsset = PkId
                            If cVehicle.RetrieveFAs(dsData, strErrorMessage) Then
                                txtFACode.Text = cVehicle.FACode
                                txtFAName.Text = cVehicle.FAName
                                If cVehicle.DescriptionFA.ToString <> Nothing Then
                                    txtDescription.Text = cVehicle.DescriptionFA.Replace("[newline]", Environment.NewLine)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICByFA = Session("FixedAssetname")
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        'Try
        '    Dim cVehicle As New clsMaintenance
        '    cVehicle.VehicleCode = Session("VehicleDelete.Code")
        '    cVehicle.PICBy = Session("UserPK")
        '    cVehicle.PICDate = Date.Now
        '    cVehicle.VehicleName = txtVehicleName.Text
        '    cVehicle.DescriptionVehicle = txtDescription.Text
        '    If cVehicle.CheckVehicle(strErrorMessage) Then
        '        If cVehicle.RemoveVehicle(strErrorMessage) Then
        '            Dim cAuditTrail As New clsMaintenance
        '            cAuditTrail.Type = "Delete"
        '            cAuditTrail.PICBy = Session("UserPK")
        '            cAuditTrail.PICDate = Date.Now
        '            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
        '            cAuditTrail.DescriptionVehicle = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtVehicleCode.Text
        '            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
        '                Throw New Exception(strErrorMessage)
        '            End If

        '            Response.Redirect("Vehicle_View.aspx")
        '        Else
        '            Throw New Exception(strErrorMessage)
        '        End If
        '    End If

        'Catch ex As Exception
        '    cvErrorMessage.IsValid = False
        '    cvErrorMessage.ErrorMessage = ex.Message
        'End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("FixedAsset_View.aspx")
    End Sub
End Class