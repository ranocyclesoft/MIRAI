Imports System.IO
Imports ClsMaxfoss
Public Class Vehicle_Delete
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
                            If String.IsNullOrEmpty(Session("VehicleDelete.Code").ToString) Then
                                Response.Redirect("Vehicle_View.aspx")
                            End If
                            Dim PkId As String = Session("VehicleDelete.Code")

                            Dim cVehicle As New clsMaintenance
                            cVehicle.Pk_MsVehicle = PkId
                            If cVehicle.RetrieveVehicleByPk(dsData, strErrorMessage) Then
                                txtVehicleCode.Text = cVehicle.VehicleCode
                                hfAsset.Value = cVehicle.FkAsset
                                txtAsset.Text = cVehicle.AssetCode
                                txtVehicleName.Text = cVehicle.AssetName
                                txtKM.Text = cVehicle.KMVehicle
                                txtVehicleDescription.Text = cVehicle.DescriptionVehicle
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cVehicle As New clsMaintenance
            cVehicle.VehicleCode = Session("VehicleDelete.Code")
            cVehicle.PICBy = Session("UserPK")
            If cVehicle.RemoveVehicle(strErrorMessage) Then
                    Dim cAuditTrail As New clsMaintenance
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PICBy = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.DescriptionVehicle = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtVehicleCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Vehicle_View.aspx")
                Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Vehicle_View.aspx")
    End Sub
End Class