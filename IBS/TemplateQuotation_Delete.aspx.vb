Imports System.IO
Imports ClsMaxfoss
Public Class TemplateQuotation_Delete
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
                            If String.IsNullOrEmpty(Session("TemplateQuotationDelete.Code").ToString) Then
                                Response.Redirect("TemplateQuotation_View.aspx")
                            End If
                            Dim PkId As String = Session("TemplateQuotationDelete.Code")

                            Dim cTemplateQuotation As New clsQuotation
                            cTemplateQuotation.Pk_MsTemplateQuotation = PkId
                            If cTemplateQuotation.RetrieveTemplateQuotationbypk(strErrorMessage) Then
                                txtTemplateQuotationCode.Text = cTemplateQuotation.TemplateQuotationCode
                                txtTemplateQuotationName.Text = cTemplateQuotation.TemplateQuotationName
                                txtDescription.Text = cTemplateQuotation.TemplateQuotationDescription
                                lblTotalAmount.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalAmount, 2)
                                lblTotalPartValue.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalPartValue, 2)
                                lblTotalProcessValue.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalProcessValue, 2)
                                lblTotalCostPiece.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalCostPiece, 2)
                                lblTotalOtherValue.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalOtherValue, 2)

                                Dim dsMaterial As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationMaterial(dsMaterial, strErrorMessage) Then
                                    ViewState("Material") = ""
                                    Dim dtMaterial As DataTable = dsMaterial.Tables(0)
                                    ViewState("Material") = dtMaterial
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
                                If cTemplateQuotation.RetrieveTemplateQuotationPurchasePart(dsPurchasePart, strErrorMessage) Then
                                    ViewState("PurchasePart") = ""
                                    Dim dtPurchasePart As DataTable = dsPurchasePart.Tables(0)
                                    ViewState("PurchasePart") = dtPurchasePart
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
                                If cTemplateQuotation.RetrieveTemplateQuotationProcessCost(dsProcessCost, strErrorMessage) Then
                                    ViewState("ProcessCost") = ""
                                    Dim dtProcessCost As DataTable = dsProcessCost.Tables(0)
                                    ViewState("ProcessCost") = dtProcessCost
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


                                Dim dsOther As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationOther(dsOther, strErrorMessage) Then
                                    ViewState("Other") = ""
                                    Dim dtOther As DataTable = dsOther.Tables(0)
                                    ViewState("Other") = dtOther
                                    If dtOther.Rows.Count = 0 Then
                                        dtOther.Rows.Add()
                                        gvOther.DataSource = dtOther
                                        gvOther.DataBind()
                                    Else
                                        gvOther.DataSource = dtOther
                                        gvOther.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsTooling As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationTooling(dsTooling, strErrorMessage) Then
                                    ViewState("Tooling") = ""
                                    Dim dtTooling As DataTable = dsTooling.Tables(0)
                                    ViewState("Tooling") = dtTooling
                                    If dtTooling.Rows.Count = 0 Then
                                        dtTooling.Rows.Add()
                                        gvTooling.DataSource = dtTooling
                                        gvTooling.DataBind()
                                    Else
                                        gvTooling.DataSource = dtTooling
                                        gvTooling.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New clsQuotation
                            cAuditTrail.PICByTemplateQuotation = Session("UserPK")
                            cAuditTrail.PICDateTemplateQuotation = Date.Now
                            cAuditTrail.PageTemplateQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionTemplateQuotation = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailTemplateQuotation(strErrorMessage) Then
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
            Dim cTemplateQuotation As New clsQuotation
            cTemplateQuotation.Pk_MsTemplateQuotation = Session("TemplateQuotationDelete.Code")
            cTemplateQuotation.PICByTemplateQuotation = Session("UserPK")
            cTemplateQuotation.PICDateTemplateQuotation = Date.Now
            If cTemplateQuotation.RemoveTemplateQuotation(strErrorMessage) Then
                Dim cAuditTrail As New clsQuotation
                cAuditTrail.TypeTemplateQuotation = "Delete"
                cAuditTrail.PICByTemplateQuotation = Session("UserPK")
                cAuditTrail.PICDateTemplateQuotation = Date.Now
                cAuditTrail.PageTemplateQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionTemplateQuotation = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTemplateQuotationCode.Text
                If Not cAuditTrail.CreateActionTrailTemplateQuotation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("TemplateQuotation_View.aspx")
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
        Response.Redirect("TemplateQuotation_View.aspx")
    End Sub
End Class