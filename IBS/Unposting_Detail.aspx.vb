Imports System.Data
Imports System.IO
Imports ClsMaxfoss

Public Class Unposting_Detail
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
                            If String.IsNullOrEmpty(Session("UnPosting.Code")) Then
                                Response.Redirect("UnPosting_View.aspx")
                            End If
                            Dim PkId As String = Session("UnPosting.Code")

                            Dim cPosting As New clsFinCon
                            cPosting.RefNo = PkId
                            If cPosting.RetrieveJournalbypk(strErrorMessage) Then
                                txtRefCode.Text = cPosting.RefNo
                                txtModule.Text = cPosting.Modules
                                txtDocNo.Text = cPosting.TransNo
                                txtCreatedBy.Text = cPosting.CreatedByPost
                                txtCreatedDt.Text = cPosting.createdDatePost

                                Dim dsDataDetail As New DataTable
                                If cPosting.RetrieveJournalDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtPosting") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If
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

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("Unposting_View.aspx")
    End Sub
End Class