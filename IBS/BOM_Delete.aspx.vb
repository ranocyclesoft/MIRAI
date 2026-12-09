Imports System.IO
Imports ClsMaxfoss
Public Class BOM_Delete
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
                            If String.IsNullOrEmpty(Session("BOMDelete.Code").ToString) Then
                                Response.Redirect("BOM_View.aspx")
                            End If
                            Dim PkId As String = Session("BOMDelete.Code")

                            Dim cBOM As New ClsNPD
                            cBOM.Pk_TrBOMHeader = PkId
                            If cBOM.RetrieveBOMbypk(strErrorMessage) Then
                                lblBOMCode.Text = cBOM.BOMCode
                                lblBOMName.Text = cBOM.BOMName
                                hfFGCategory.Value = cBOM.Fk_MsFGCategoryBOM
                                lblFGCategory.Text = cBOM.FGCategoryNameBOM
                                txtDescription.Text = cBOM.BOMDescription

                                Dim dsMaterial As New DataSet
                                If cBOM.RetrieveBOMMaterial(dsMaterial, strErrorMessage) Then
                                    ViewState("BOMMaterial") = ""
                                    Dim dtMaterial As DataTable = dsMaterial.Tables(0)
                                    ViewState("BOMMaterial") = dtMaterial
                                    If dtMaterial.Rows.Count = 0 Then
                                        dtMaterial.Rows.Add()
                                        gvMaterial.DataSource = dtMaterial
                                        gvMaterial.DataBind()

                                    Else
                                        gvMaterial.DataSource = dtMaterial
                                        gvMaterial.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsPurchasePart As New DataSet
                                If cBOM.RetrieveBOMPurchasePart(dsPurchasePart, strErrorMessage) Then
                                    ViewState("BOMPurchasePart") = ""
                                    Dim dtPurchasePart As DataTable = dsPurchasePart.Tables(0)
                                    ViewState("BOMPurchasePart") = dtPurchasePart
                                    If dtPurchasePart.Rows.Count = 0 Then
                                        dtPurchasePart.Rows.Add()
                                        gvPurchasePart.DataSource = dtPurchasePart
                                        gvPurchasePart.DataBind()

                                    Else
                                        gvPurchasePart.DataSource = dtPurchasePart
                                        gvPurchasePart.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsProcessCost As New DataSet
                                If cBOM.RetrieveBOMProcessCost(dsProcessCost, strErrorMessage) Then
                                    ViewState("BOMProcessCost") = ""
                                    Dim dtProcessCost As DataTable = dsProcessCost.Tables(0)
                                    ViewState("BOMProcessCost") = dtProcessCost
                                    If dtProcessCost.Rows.Count = 0 Then
                                        dtProcessCost.Rows.Add()
                                        gvProcessCost.DataSource = dtProcessCost
                                        gvProcessCost.DataBind()

                                    Else
                                        gvProcessCost.DataSource = dtProcessCost
                                        gvProcessCost.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByBOM = Session("UserPK")
                            cAuditTrail.PICDateBOM = Date.Now
                            cAuditTrail.PageBOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionBOM = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBOM(strErrorMessage) Then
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
            Dim cBOM As New ClsNPD
            cBOM.Pk_TrBOMHeader = Session("BOMDelete.Code")
            cBOM.PICByBOM = Session("UserPK")
            cBOM.PICDateBOM = Date.Now
            If cBOM.RemoveBOM(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeBOM = "Delete"
                cAuditTrail.PICByBOM = Session("UserPK")
                cAuditTrail.PICDateBOM = Date.Now
                cAuditTrail.PageBOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionBOM = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cBOM.BOMCode
                If Not cAuditTrail.CreateActionTrailBOM(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BOM_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("BOM_View.aspx")
    End Sub
End Class