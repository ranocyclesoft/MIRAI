Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Closing_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Page.IsPostBack Then
                        If String.IsNullOrEmpty(Session("PostingDetail.Code")) Then
                            Response.Redirect("Posting_View.aspx")
                        End If
                        Dim PkId As String = Session("PostingDetail.Code")

                        'Dim cBOM As New clsFinCon
                        'cBOM.pk_TrPosting = PkId
                        'If cBOM.RetrievePostibngbypk(strErrorMessage) Then
                        '    txtPeriod.Text = cBOM.Period
                        '    txtPlant.Text = cBOM.plant

                        '    Dim dsBOM As New DataSet
                        '    If cBOM.RetrievePostingDetail(dsBOM, strErrorMessage) Then
                        '        ViewState("PostingChild") = ""
                        '        Dim dtBOM As DataTable = dsBOM.Tables(0)
                        '        ViewState("PostingChild") = dtBOM
                        '        If dtBOM.Rows.Count = 0 Then
                        '            dtBOM.Rows.Add()
                        '            GvPosting.DataSource = dtBOM
                        '            GvPosting.DataBind()

                        '        Else
                        '            GvPosting.DataSource = dtBOM
                        '            GvPosting.DataBind()

                        '        End If
                        'Else
                        '            Throw New Exception(strErrorMessage)
                        '        End If
                        '    Else
                        '        Throw New Exception(strErrorMessage)
                        '    End If



                        Dim cAuditTrail As New ClsNPD
                        cAuditTrail.PICByBOM = Session("UserPK")
                        cAuditTrail.PICDateBOM = Date.Now
                        cAuditTrail.PageBOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionBOM = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailBOM(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
        Response.Redirect("Posting_View.aspx")
    End Sub
End Class