Imports System.Data
Imports System.IO
Imports ClsMaxfoss

Partial Public Class Bank_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")


                    End If
                Next
                If Not Page.IsPostBack Then

                    btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "','" & txtCOAName.ClientID & "')")
                    txtCOA.Attributes.Add("readonly", "readonly")
                    txtCOAName.Attributes.Add("readonly", "readonly")


                    If String.IsNullOrEmpty(Session("BankEdit.Code").ToString) Then
                        Response.Redirect("Bank_View.aspx")
                    End If
                    Dim PkId As String = Session("BankEdit.Code")

                    Dim cBank As New clsFinCon
                    cBank.PKMsBank = PkId
                    If cBank.RetrieveBankByPk(strErrorMessage) Then
                        txtBankCode.Text = cBank.BankCode
                        txtBankName.Text = cBank.BankName
                        hfCOA.Value = cBank.FkCOABank
                        txtCOA.Text = cBank.COACodeBank
                        txtCOAName.Text = cBank.COANameBank
                        txtDescription.Text = cBank.Description
                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New clsFinCon
                    cAuditTrail.PIC = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Type = "Edit File"
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtBankName.Text) Then
                strErrorMessage += "Bank Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBank As New clsFinCon

            cBank.PKMsBank = Session("BankEdit.Code")
            cBank.BankName = txtBankName.Text
            cBank.FkCOABank = hfCOA.Value
            cBank.Description = txtDescription.Text
            cBank.PIC = Session("UserPK")
            cBank.PICDate = Date.Now
            If cBank.EditBank(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.Type = "Edit"
                cAuditTrail.PIC = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBankCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Bank_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



End Class