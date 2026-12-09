Imports System.IO
Imports ClsMaxfoss
Public Class Material_Delete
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
                            If String.IsNullOrEmpty(Session("MaterialDelete.Code").ToString) Then
                                Response.Redirect("Material_View.aspx")
                            End If
                            Dim PkId As String = Session("MaterialDelete.Code")

                            Dim cMaterial As New ClsNPD
                            cMaterial.Pk_MsMaterial = PkId
                            If cMaterial.RetrieveMaterialbypk(strErrorMessage) Then
                                txtMaterialCode.Text = cMaterial.MaterialCode
                                txtMaterialName.Text = cMaterial.MaterialName
                                txtGrade.Text = cMaterial.MaterialGrade
                                txtPrice.Text = FormatNumber(cMaterial.MaterialPrice, 0)
                                txtDescription.Text = cMaterial.MaterialDescription.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByMaterial = Session("UserPK")
                            cAuditTrail.PICDateMaterial = Date.Now
                            cAuditTrail.PageMaterial = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionMaterial = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMaterial(strErrorMessage) Then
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
            Dim cMaterial As New ClsNPD
            cMaterial.Pk_MsMaterial = Session("MaterialDelete.Code")
            cMaterial.PICByMaterial = Session("UserPK")
            cMaterial.PICDateMaterial = Date.Now
            If cMaterial.RemoveMaterial(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeMaterial = "Delete"
                cAuditTrail.PICByMaterial = Session("UserPK")
                cAuditTrail.PICDateMaterial = Date.Now
                cAuditTrail.PageMaterial = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionMaterial = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMaterialCode.Text
                If Not cAuditTrail.CreateActionTrailMaterial(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Material_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Material_View.aspx")
    End Sub
End Class