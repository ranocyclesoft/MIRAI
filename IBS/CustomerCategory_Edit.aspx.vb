'Imports ClsGKDI
Imports System.Data
Imports System.IO

Partial Public Class CustomerCategory_Edit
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
                    If String.IsNullOrEmpty(Session("CustCatEdit.Code").ToString) Then
                        Response.Redirect("CustomerCategory_View.aspx")
                    End If
                    Dim PkId As String = Session("CustCatEdit.Code")

                    Dim cCustCat As New clsMaxfoss.clsSales
                    Dim dsData1 As New DataSet
                    cCustCat.CustCatCode = PkId
                    If cCustCat.RetrieveCustCats(dsData1, strErrorMessage) Then
                        txtCustCatCode.Text = dsData1.Tables(0).Rows(0).Item("CategoryCustCode").ToString
                        txtCustCatName.Text = dsData1.Tables(0).Rows(0).Item("CategoryCustName").ToString
                        txtDescription.Text = dsData1.Tables(0).Rows(0).Item("Description").ToString
                        Session("CustomerCategorEdit.Pk") = dsData1.Tables(0).Rows(0).Item("pk_msCategoryCustomer").ToString
                    Else
                        Throw New Exception(strErrorMessage)
                    End If



                    Dim cAuditTrail As New clsMaxfoss.clsSales
                    cAuditTrail.PIC = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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
        Response.Redirect("CustomerCategory_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCustCatCode.Text) Then
                strErrorMessage += "Category Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustCatName.Text) Then
                strErrorMessage += "Category Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cCustCat As New ClsMaxfoss.clsSales
            cCustCat.PKMsCustCat = Session("CustomerCategorEdit.Pk")
            cCustCat.CustCatCode = txtCustCatCode.Text
            cCustCat.CustCatName = txtCustCatName.Text
            cCustCat.Description = txtDescription.Text

            cCustCat.PIC = Session("UserPK")
            cCustCat.PICDate = Date.Now
            If cCustCat.EditCustCat(strErrorMessage) Then
                Dim cAuditTrail As New ClsMaxfoss.clsSales
                cAuditTrail.Type = "Edit"
                cAuditTrail.PIC = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCustCatCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("CustomerCategory_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



End Class