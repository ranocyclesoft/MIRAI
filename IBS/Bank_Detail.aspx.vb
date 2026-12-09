Imports System.Data
Imports System.IO
Imports ClsMaxfoss

Partial Public Class Bank_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    End If
                Next

                If Not Page.IsPostBack Then
                    If String.IsNullOrEmpty(Session("BankDetail.Code").ToString) Then
                        Response.Redirect("Bank_View.aspx")
                    End If
                    Dim PkId As String = Session("BankDetail.Code")

                    Dim cBank As New clsFinCon
                    cBank.PKMsBank = PkId
                    If cBank.RetrieveBankByPk(strErrorMessage) Then
                        txtBankCode.Text = cBank.BankCode
                        txtBankName.Text = cBank.BankName
                        txtCOA.Text = cBank.COACodeBank
                        txtCOAName.Text = cBank.COANameBank
                        txtDescription.Text = cBank.Description
                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New clsFinCon
                    cAuditTrail.PIC = Session("UserPK")
                    'cAuditTrail.Type = "Accessing File"
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                    If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Bank_View.aspx")
    End Sub

End Class