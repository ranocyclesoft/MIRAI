Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class Vehicle_New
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

                            hfAsset.Value = 0

                            btnBrowseAsset.Attributes.Add("onclick", "javascript:return OpenPopupAssetCode('" & hfAsset.ClientID & "','" & txtAsset.ClientID & "','" & txtVehicleName.ClientID & "')")
                            txtAsset.Attributes.Add("readonly", "readonly")
                            txtVehicleName.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionVehicle = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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
        Response.Redirect("Vehicle_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtVehicleCode.Text) Then
                strErrorMessage += "Vehicle Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAsset.Text) Then
                strErrorMessage += "Asset Code Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim cVehicle As New clsMaintenance
            cVehicle.VehicleCode = txtVehicleCode.Text
            cVehicle.FkAsset = hfAsset.Value
            cVehicle.KMVehicle = txtKM.Text
            cVehicle.DescriptionVehicle = txtVehicleDescription.Text
            cVehicle.PICBy = Session("UserPK")
            cVehicle.PICDate = Date.Now
            If cVehicle.CheckVehicle(strErrorMessage) Then
                If cVehicle.Result = 0 Then
                    If cVehicle.CreateVehicle(strErrorMessage) Then
                        Dim cAuditTrail As New clsMaintenance
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionVehicle = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtVehicleCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Vehicle_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Vehicle Code Already Exist. Please Insert Different Vehicle Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtAsset_TextChanged(sender As Object, e As EventArgs) Handles txtAsset.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfAsset.Value
        If cAsset.RetrieveAssetRegistrationbypk(strErrorMessage) Then
            txtVehicleName.Text = cAsset.AssetRegistrationName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class