Imports System.IO
Imports ClsMaxfoss
Public Class TransType_Delete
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
                            If String.IsNullOrEmpty(Session("TransTypeDelete.Pk").ToString) Then
                                Response.Redirect("TransType_View.aspx")
                            End If
                            Dim PkId As String = Session("TransTypeDelete.Pk")

                            Dim cTransType As New clsFinCon
                            cTransType.Pk_MsTransactionType = PkId
                            If cTransType.RetrieveTransTypeXLS(dsData, strErrorMessage) Then
                                txtTransTypeCode.Text = cTransType.TransactionTypeCode
                                txtTransTYpeName.Text = cTransType.TransactionTypeName
                                DropDownList1.SelectedValue = cTransType.TransTypeGroup
                                txttransaksi.Text = cTransType.Transaction
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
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
            Dim cTransType As New clsFinCon
            cTransType.Pk_MsTransactionType = Session("TransTypeDelete.Pk")
            cTransType.PICByTransType = Session("UserPK")
            cTransType.PICDateTransType = Date.Now
            cTransType.TransactionTypeCode = txtTransTypeCode.Text
            cTransType.TransactionTypeName = txtTransTYpeName.Text
            cTransType.dtTransTypeDetail = ViewState("Header")
            If cTransType.CheckTransType(strErrorMessage) Then
                If cTransType.RemoveTransType(strErrorMessage) Then
                    Dim cAuditTrail As New clsAuditTrail
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PICBy = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTransTypeCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("TransType_View.aspx")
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
        Response.Redirect("TransType_View.aspx")
    End Sub
End Class