Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class TransType_Edit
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


                            If String.IsNullOrEmpty(Session("TransTypeEdit.Pk").ToString) Then
                                Response.Redirect("TransType_View.aspx")
                            End If

                            Dim PkId As String = Session("TransTypeEdit.Pk")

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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("TransType_View.aspx")
    End Sub

    Protected Sub btnEdit_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnEdit.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtTransTypeCode.Text) Then
                strErrorMessage += "Transaction Type Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTransTYpeName.Text) Then
                strErrorMessage += "Transaction Type Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txttransaksi.Text) Then
                strErrorMessage += "Transaction Must Be Filled In. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New clsFinCon
            cBranch.Pk_MsTransactionType = Session("TransTypeEdit.Pk")
            cBranch.TransactionTypeCode = txtTransTypeCode.Text
            cBranch.TransactionTypeName = txtTransTYpeName.Text
            cBranch.TransTypeGroup = DropDownList1.SelectedValue
            cBranch.Transaction = txttransaksi.Text
            'cBranch.FkCoa = hfCoa.Value
            cBranch.PICByTransType = Session("UserPK")
            cBranch.PICDateTransType = Date.Now
            cBranch.dtTransTypeDetail = ViewState("Header")
            cBranch.dtDetail = ViewState("TransType_Edit.dtAccount")
            ''If cBranch.CheckTransType(strErrorMessage) Then
            ''    If cBranch.Result = 0 Then
            If cBranch.EditTransType(strErrorMessage) Then
                Dim cAuditTrail As New clsAuditTrail
                cAuditTrail.Type = "Create New"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTransTypeCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("TransType_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Transaction Type Code Already Exist. Please Insert Different Branch Code.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class