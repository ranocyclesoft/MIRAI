'Imports ClsGKDI
Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class CustomerCategory_Delete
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
                    If String.IsNullOrEmpty(Session("CustCatDelete.Code").ToString) Then
                        Response.Redirect("CustomerCategory_View.aspx")
                    End If
                    Dim PkId As String = Session("CustCatDelete.Code")

                    Dim cCustCat As New clsMaxfoss.clsSales
                    Dim dsData1 As New DataSet
                    cCustCat.CustCatCode = PkId
                    If cCustCat.RetrieveCustCats(dsData1, strErrorMessage) Then
                        txtCustCatCode.Text = dsData1.Tables(0).Rows(0).Item("CategoryCustCode").ToString
                        txtCustCatName.Text = dsData1.Tables(0).Rows(0).Item("CategoryCustName").ToString
                        txtCustCatDescription.Text = dsData1.Tables(0).Rows(0).Item("Description").ToString

                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New clsMaxfoss.clsSales
                    cAuditTrail.PIC = Session("UserPK")
                    cAuditTrail.Type = "Accessing File"
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cCustCat As New clsMaxfoss.clsSales
            cCustCat.CustCatCode = Session("CustCatDelete.Code")
            cCustCat.PIC = Session("UserPK")
            cCustCat.PICDate = Date.Now
            If cCustCat.CheckCustCat(strErrorMessage) Then
                If cCustCat.RemoveCustCat(strErrorMessage) Then
                    Dim cAuditTrail As New clsMaxfoss.clsSales
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PIC = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCustCatCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("CustomerCategory_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class