Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class Bank_New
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

                            btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "','" & txtCOAName.ClientID & "')")
                            txtCOA.Attributes.Add("readonly", "readonly")
                            txtCOAName.Attributes.Add("readonly", "readonly")

                            Dim cSystem As New ClsSecurity
                            If cSystem.RetrieveLogin(strErrorMessage) Then
                                ViewState("MinimumLength") = cSystem.MinimumPassword
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSecurity
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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
        Response.Redirect("Bank_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtBankCode.Text) Then
                strErrorMessage += "Bank Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBankName.Text) Then
                strErrorMessage += "Bank Name Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtCOA.Text) Then
                strErrorMessage += "COA Must Be Filled In.<br />"

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()

            Dim cBank As New clsFinCon
            cBank.BankCode = txtBankCode.Text
            cBank.BankName = txtBankName.Text
            cBank.FkCOABank = hfCOA.Value
            cBank.Description = txtBankDescription.Text
            cBank.PIC = Session("UserPK")
            cBank.PICDate = Date.Now
            If cBank.CheckBank(strErrorMessage) Then
                If cBank.Result = 0 Then
                    If cBank.CreateBank(strErrorMessage) Then
                        Dim cAuditTrail As New clsFinCon
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PIC = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBankCode.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Bank_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Bank Code Already Exist. Please Insert Different Bank Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class