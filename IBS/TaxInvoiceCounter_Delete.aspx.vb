Imports System.IO
Imports ClsMaxfoss
Public Class TaxInvoiceCounter_Delete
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
                            If String.IsNullOrEmpty(Session("TaxInvoiceCounterDelete.Pk").ToString) Then
                                Response.Redirect("TaxInvoiceCounter_View.aspx")
                            End If
                            Dim PkId As String = Session("TaxInvoiceCounterDelete.Pk")

                            Dim cTaxCounter As New ClsCounter
                            cTaxCounter.PkTaxCounter = PkId
                            If cTaxCounter.RetrieveTaxCounters(strErrorMessage) Then
                                txtno.Text = cTaxCounter.TaxCounterCode
                                txtCode.Text = cTaxCounter.TaxCounterStart
                                txtName.Text = cTaxCounter.TaxCounterEnd
                                txtstart.Text = cTaxCounter.StartDateCounter.ToString("dd-MMM-yyyy")
                                txtend.Text = cTaxCounter.EndDateCounter.ToString("dd-MMM-yyyy")
                                txtconter.Text = cTaxCounter.TaxCounterNo
                            End If
                        End If
                        Dim cAuditTrail As New ClsCounter
                        cAuditTrail.PICByTaxCounter = Session("BranchPK")
                        cAuditTrail.PICDateTaxCounter = Date.Now
                        cAuditTrail.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionTaxCounter = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailTaxCounter(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
            Dim cTaxCounter As New ClsCounter
            cTaxCounter.PkTaxCounter = Session("TaxInvoiceCounterDelete.Pk")
            cTaxCounter.PICByTaxCounter = Session("UserPK")
            cTaxCounter.PICDateTaxCounter = Date.Now
            cTaxCounter.TaxCounterCode = txtno.Text
            cTaxCounter.TaxCounterStart = txtCode.Text
            cTaxCounter.TaxCounterEnd = txtName.Text
            cTaxCounter.TaxCounterNo = txtconter.Text
            If cTaxCounter.CheckTaxCounter(strErrorMessage) Then
                If cTaxCounter.RemoveTaxCounter(strErrorMessage) Then
                    Dim cAuditTrail As New ClsCounter
                    cAuditTrail.TypeTaxCounter = "Delete"
                    cAuditTrail.PICByTaxCounter = Session("UserPK")
                    cAuditTrail.PICDateTaxCounter = Date.Now
                    cAuditTrail.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionTaxCounter = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                    If Not cAuditTrail.CreateActionTrailTaxCounter(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("TaxInvoiceCounter_View.aspx")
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
        Response.Redirect("TaxInvoiceCounter_View.aspx")
    End Sub
End Class