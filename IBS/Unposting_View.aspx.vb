Imports ClsMaxfoss
Imports System.IO
Imports System.Data.SqlClient

Public Class Unposting_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Private Function ChangeDateFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Select Case StrReturn.Split("-")(1)
                Case "Jan"
                    StrReturn = StrReturn.Split("-")(2) & "-01-" & StrReturn.Split("-")(0)
                Case "Feb"
                    StrReturn = StrReturn.Split("-")(2) & "-02-" & StrReturn.Split("-")(0)
                Case "Mar"
                    StrReturn = StrReturn.Split("-")(2) & "-03-" & StrReturn.Split("-")(0)
                Case "Apr"
                    StrReturn = StrReturn.Split("-")(2) & "-04-" & StrReturn.Split("-")(0)
                Case "May"
                    StrReturn = StrReturn.Split("-")(2) & "-05-" & StrReturn.Split("-")(0)
                Case "Jun"
                    StrReturn = StrReturn.Split("-")(2) & "-06-" & StrReturn.Split("-")(0)
                Case "Jul"
                    StrReturn = StrReturn.Split("-")(2) & "-07-" & StrReturn.Split("-")(0)
                Case "Aug"
                    StrReturn = StrReturn.Split("-")(2) & "-08-" & StrReturn.Split("-")(0)
                Case "Sep"
                    StrReturn = StrReturn.Split("-")(2) & "-09-" & StrReturn.Split("-")(0)
                Case "Oct"
                    StrReturn = StrReturn.Split("-")(2) & "-10-" & StrReturn.Split("-")(0)
                Case "Nov"
                    StrReturn = StrReturn.Split("-")(2) & "-11-" & StrReturn.Split("-")(0)
                Case "Dec"
                    StrReturn = StrReturn.Split("-")(2) & "-12-" & StrReturn.Split("-")(0)
            End Select
        End If

        Return StrReturn
    End Function

    Sub GetData()
        Try
            Dim cPosition As New clsFinCon
            cPosition.CurrentPagePostUnPost = ViewState("CurrentPage")
            cPosition.OrderTermPostUnPost = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cPosition.RetrieveJournal(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cPosition As New clsFinCon

            cPosition.SearchTerm = ""
            cPosition.strSearch1PostUnPost = "1"
            cPosition.strSearch2PostUnPost = ViewState("Search2")
            cPosition.strSearch3PostUnPost = CDate(ViewState("Search3"))
            cPosition.strSearch4PostUnPost = CDate(ViewState("search4"))
            cPosition.strSearch5PostUnPost = ViewState("search5")
            cPosition.CurrentPagePostUnPost = ViewState("CurrentPage")
            cPosition.OrderTermPostUnPost = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cPosition.RetrieveJournalSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isview_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            ViewState("CurrentPage") = 1
                            txtCurrentPage.Text = "1"
                            ViewState("SortColumn") = "CreatorDate"
                            ViewState("SortDirection") = "desc"

                            Dim cFinance As New clsFinCon
                            Dim dsMenu As New DataSet
                            cFinance.CurrentPagePostUnPost = ViewState("CurrentPage")
                            cFinance.OrderTermPostUnPost = ViewState("SortColumn") & " " & ViewState("SortDirection")
                            If cFinance.RetrieveJournal(dsMenu, strErrorMessage) Then
                                gvData.DataSource = dsMenu.Tables(0)
                                gvData.DataBind()
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim SDA As SqlDataAdapter = New SqlDataAdapter("select 'All' as modules union all select modules from ms_journalModule", ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)

                            Dim DT As New DataTable

                            SDA.Fill(DT)

                            cboModule.DataSource = DT
                            cboModule.DataTextField = "modules"
                            cboModule.DataValueField = "modules"
                            cboModule.DataBind()

                            txtStartDate.Text = Format(CDate(Now), "d-MMM-yyyy")
                            txtEndDate.Text = Format(CDate(Now), "d-MMM-yyyy")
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
            If Not Page.IsPostBack Then
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click
        Try
            strErrorMessage = ""
            Dim CheckData As Boolean = False
            Dim chkVisible As CheckBox
            For i As Integer = 0 To gvData.Rows.Count - 1
                chkVisible = gvData.Rows(i).FindControl("chkVisible")
                If chkVisible.Checked = True Then
                    CheckData = True
                    Exit For
                End If
            Next

            If CheckData = False Then
                Throw New Exception("Please Choose One Record to UnPosting! <br/>")
            End If
            Dim dtData As New DataTable
            dtData.Columns.Add("RefNo")

            Dim Kode As String = ""
            Dim chkPost As CheckBox
            Dim lblMenuID As Label
            Dim z As Integer = 0
            For i As Integer = 0 To gvData.Rows.Count - 1
                lblMenuID = gvData.Rows(i).FindControl("lblMenuID")
                chkPost = gvData.Rows(i).FindControl("chkVisible")
                If chkPost.Checked = True Then
                    dtData.Rows.Add()
                    dtData.Rows(z).Item("RefNo") = lblMenuID.Text
                    Kode = Kode + lblMenuID.Text + ", "
                    z = z + 1
                End If
            Next

            Dim cUserGroup As New clsFinCon

            cUserGroup.dtJournal = dtData
            If cUserGroup.ProsesUnPosting(strErrorMessage) Then
                Dim cAuditTrail As New clsAuditTrail
                cAuditTrail.Type = "Process UnPosting"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Process UnPosting " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & Kode
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("UnPosting_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        Try
            gvData.PageIndex = e.NewPageIndex
            If ViewState("Search1") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("UnPosting.Code") = ""
            Session("UnPosting.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("UnPosting_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("search1") = "Post"
            ViewState("Search2") = cboModule.SelectedValue
            ViewState("Search3") = txtStartDate.Text
            ViewState("search4") = txtEndDate.Text
            ViewState("search5") = txtTransNo.Text
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression

            GetDataSearch()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnClear.Click
        txtStartDate.Text = Format(CDate(Now), "d-MMM-yyyy")
        txtEndDate.Text = Format(CDate(Now), "d-MMM-yyyy")
        txtTransNo.Text = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        ViewState("Search4") = ""
        ViewState("Search5") = ""
        GetData()
    End Sub

    Protected Sub txtEndDate_TextChanged(sender As Object, e As EventArgs) Handles txtEndDate.TextChanged
        Try
            If txtEndDate.Text < txtStartDate.Text Then
                txtEndDate.Text = Format(CDate(Now), "d-MMM-yyyy")
                Throw New Exception("Please Fill Larger Date then Start Date! <br/>")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnSelectAll_Click(sender As Object, e As EventArgs) Handles btnSelectAll.Click
        Try
            For Each gvRow As GridViewRow In gvData.Rows
                Dim chkSel As CheckBox = DirectCast(gvRow.FindControl("chkVisible"), CheckBox)
                If chkSel.Visible = True Then
                    chkSel.Checked = True
                End If
            Next
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnDeselectAll_Click(sender As Object, e As EventArgs) Handles btnDeselectAll.Click
        Try
            For Each gvRow As GridViewRow In gvData.Rows
                Dim chkSel As CheckBox = DirectCast(gvRow.FindControl("chkVisible"), CheckBox)
                If chkSel.Visible = True Then
                    chkSel.Checked = False
                End If
            Next

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnPrevious_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnPrevious.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") - 1
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNext_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNext.Click
        Try
            ViewState("CurrentPage") = ViewState("CurrentPage") + 1
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnLast_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLast.Click
        Try
            ViewState("CurrentPage") = ViewState("TotalPage")
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnGo_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnGo.Click
        Try
            If Not IsNumeric(txtCurrentPage.Text) Then
                Throw New Exception("Page Number Must Be Numeric Only")
            End If

            ViewState("CurrentPage") = txtCurrentPage.Text
            If ViewState("CurrentPage") > ViewState("TotalPage") Then ViewState("CurrentPage") = ViewState("TotalPage")
            If ViewState("CurrentPage") < 1 Then ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
End Class