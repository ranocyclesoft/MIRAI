Imports System.IO
Imports ClsMaxfoss

Public Class Incompatibility_Delete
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
                            If Not Page.IsPostBack Then
                                If String.IsNullOrEmpty(Session("IncompatibilityDelete.Pk")) Then
                                    Response.Redirect("Incompatibility_View.aspx")
                                End If
                                Dim PkId As String = Session("IncompatibilityDelete.Pk")

                                Dim cDriver As New ClsIncompatibility
                                cDriver.PkIncom = PkId
                                If cDriver.RetrieveIncoms(dsData, strErrorMessage) Then
                                    txtCode.Text = cDriver.CodeIncom
                                    txtStarttime.Text = cDriver.DateIncom.ToString("dd-MMM-yyyy")
                                    hfDepartment.Value = cDriver.DepartmentIncom
                                    txtDepartment.Text = cDriver.DepartmentIncompa
                                    hfDepartmentTo.Value = cDriver.DepartmentToIncom
                                    txtDepartmentTo.Text = cDriver.DepartmentToIncompa
                                    txtDesc.Text = cDriver.DescCon
                                    txtRoot.Text = cDriver.RootIncom
                                    txtCorective.Text = cDriver.CorectiveIncom
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New ClsIncompatibility
                                cAuditTrail.PICByIncom = Session("IncompatibilityPK")
                                cAuditTrail.PICDateIncom = Date.Now
                                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionIncom = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailIncom(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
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
        Response.Redirect("Incompatibility_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try

            Dim cVehicle As New ClsIncompatibility
            cVehicle.PkIncom = Session("IncompatibilityDelete.Pk")
            cVehicle.PICByIncom = Session("UserPK")
            cVehicle.PICDateIncom = Date.Now
            cVehicle.CodeIncom = txtCode.Text
            cVehicle.DepartmentIncom = hfDepartment.Value
            cVehicle.DepartmentToIncom = hfDepartmentTo.Value
            cVehicle.RootIncom = txtRoot.Text
            'If cVehicle.CheckIncom(strErrorMessage) Then
            If cVehicle.RemoveIncom(strErrorMessage) Then
                Dim cAuditTrail As New ClsIncompatibility
                cAuditTrail.TypeIncom = "Delete"
                cAuditTrail.PICByIncom = Session("UserPK")
                cAuditTrail.PICDateIncom = Date.Now
                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionIncom = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailIncom(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Incompatibility_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class