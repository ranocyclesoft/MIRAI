Imports System.IO
Imports ClsMaxfoss
Public Class ServiceType_Delete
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
                            If String.IsNullOrEmpty(Session("ServiceTypeDelete.Pk").ToString) Then
                                Response.Redirect("ServiceType_View.aspx")
                            End If
                            Dim PkId As String = Session("ServiceTypeDelete.Pk")

                            Dim cServiceType As New ClsServiceType
                            cServiceType.Pk = PkId
                            If cServiceType.RetrieveServiceTypes(dsData, strErrorMessage) Then
                                txtServiceTypeCode.Text = cServiceType.ServiceTypeCode
                                txtServiceTypeName.Text = cServiceType.ServiceTypeName
                                txtDescription.Text = cServiceType.Description.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsServiceType
                            cAuditTrail.PIC = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Type = "Edit File"
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                    'End If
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
            Dim cVehicle As New ClsServiceType
            cVehicle.Pk = Session("ServiceTypeDelete.Pk")
            cVehicle.PICBy = Session("UserPK")
            cVehicle.PICDate = Date.Now
            cVehicle.ServiceTypeCode = txtServiceTypeCode.Text
            cVehicle.Description = txtDescription.Text
            If cVehicle.CheckServiceType(strErrorMessage) Then
                If cVehicle.RemoveServiceType(strErrorMessage) Then
                    Dim cAuditTrail As New ClsServiceType
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PICBy = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtServiceTypeCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("ServiceType_View.aspx")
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
        Response.Redirect("ServiceType_View.aspx")
    End Sub
End Class