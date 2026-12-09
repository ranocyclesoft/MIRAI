Imports System.IO
Imports ClsMaxfoss
Public Class Currency_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("CurrencyDelete.Code")) Then
                                Response.Redirect("Currency_View.aspx")
                            End If

                            Dim cCurrency As New clsFinCon
                            cCurrency.CurrencyCode = Session("CurrencyDelete.Code")
                            If cCurrency.RetrieveCurrencys(dsData, strErrorMessage) Then
                                Session("CurrencyDelete.Pk") = cCurrency.PkCurrency_MsCurrency
                                txtCurrencyCode.Text = cCurrency.CurrencyCode
                                txtCurrencyName.Text = cCurrency.CurrencyName
                                txtDescription.Text = cCurrency.DescriptionCurrency.Replace("[newline]", Environment.NewLine)

                                Dim dsDetil As New DataSet
                                If cCurrency.RetrieveDetilCurrency(dsDetil, strErrorMessage) Then
                                    gvItem.DataSource = dsDetil.Tables(0)
                                    gvItem.DataBind()
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByCurrency = Session("UserPK")
                            cAuditTrail.PICDateCurrency = Date.Now
                            cAuditTrail.PageCurrency = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionCurrency = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCurrency(strErrorMessage) Then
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
            Dim cCurrency As New clsFinCon
            cCurrency.PkCurrency_MsCurrency = Session("CurrencyDelete.Pk")
            cCurrency.PICByCurrency = Session("UserPK")
            cCurrency.PICDateCurrency = Date.Now
            If cCurrency.RemoveCurrency(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeCurrency = "Delete"
                cAuditTrail.PICByCurrency = Session("UserPK")
                cAuditTrail.PICDateCurrency = Date.Now
                cAuditTrail.PageCurrency = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionCurrency = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCurrencyCode.Text
                If Not cAuditTrail.CreateActionTrailCurrency(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Currency_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If



        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Currency_View.aspx")
    End Sub
End Class