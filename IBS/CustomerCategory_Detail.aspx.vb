Imports System.Data
Imports System.IO

Partial Public Class CustomerCategory_Detail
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
                    If String.IsNullOrEmpty(Session("CustCatDetail.Code").ToString) Then
                        Response.Redirect("CustomerCategory_View.aspx")
                    End If
                    Dim PkId As String = Session("CustCatDetail.Code")
                    Dim dsData1 As New DataSet
                    Dim cCustCat As New ClsMaxfoss.clsSales
                    cCustCat.CustCatCode = PkId
                    If cCustCat.RetrieveCustCats(dsData1, strErrorMessage) Then
                        txtCustCatCode.Text = dsData1.Tables(0).Rows(0).Item("CategoryCustCode").ToString
                        txtCustCatName.Text = dsData1.Tables(0).Rows(0).Item("CategoryCustName").ToString
                        txtCustCatDescription.Text = dsData1.Tables(0).Rows(0).Item("Description").ToString

                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New ClsMaxfoss.clsSales
                    cAuditTrail.PIC = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

End Class