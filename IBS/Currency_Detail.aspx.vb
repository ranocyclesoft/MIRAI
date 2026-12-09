Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Currency_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("CurrencyDetail.Code")) Then
                                Response.Redirect("Currency_View.aspx")
                            End If

                            Dim cCurrency As New clsFinCon
                            cCurrency.CurrencyCode = Session("CurrencyDetail.Code")
                            If cCurrency.RetrieveCurrencys(dsData, strErrorMessage) Then
                                Session("CurrencyEdit.Pk") = cCurrency.PkCurrency_MsCurrency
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
                            cAuditTrail.PageCurrency = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("Currency_View.aspx")
    End Sub
    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then


            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Detail")
            Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("StartDate")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Detail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            Else
                ViewState("Detail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class