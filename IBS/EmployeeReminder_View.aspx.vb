Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class EmployeeReminder_View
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

    Sub GetDataSearch()
        Try
            Dim cEmployeeReminder As New ClsUtility
            cEmployeeReminder.SearchTermEmpReminder = " AND a.isActive = 1 and a.Fk_CreatorUser = '" & Session("UserPk") & "'"
            cEmployeeReminder.CurrentPageEmpReminder = ViewState("CurrentPage")
            cEmployeeReminder.strSearch1EmpReminder = ChangeDateFormat(ViewState("Search1"))
            cEmployeeReminder.strSearch2EmpReminder = ChangeDateFormat(ViewState("Search2"))
            cEmployeeReminder.strSearch3EmpReminder = ChangeDateFormat(ViewState("Search3"))
            cEmployeeReminder.strSearch4EmpReminder = ChangeDateFormat(ViewState("Search4"))
            cEmployeeReminder.strSearch5EmpReminder = ViewState("Search5")
            cEmployeeReminder.strSearch6EmpReminder = ViewState("Search6")
            cEmployeeReminder.strSearch7EmpReminder = ViewState("Search7")
            cEmployeeReminder.strSearch8EmpReminder = ViewState("Search8")

            cEmployeeReminder.OrderTermEmpReminder = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cEmployeeReminder.RetrieveEmpReminderSearch(dsData, strErrorMessage) Then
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
    Sub GetData()
        Try
            Dim PurchaseRequest As New ClsUtility
            PurchaseRequest.SearchTermEmpReminder = " AND a.isActive = 1 and a.Fk_CreatorUser = '" & Session("UserPk") & "'"
            PurchaseRequest.CurrentPageEmpReminder = ViewState("CurrentPage")
            PurchaseRequest.OrderTermEmpReminder = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If PurchaseRequest.RetrieveEmpReminder(dsData, strErrorMessage) Then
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
            Dim cEmployeeReminder As New ClsUtility
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowsePlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtPlant.ClientID & "')")
                            txtPlant.Attributes.Add("readonly", "readonly")

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            hfEmployee.Value = 0
                            hfPlant.Value = 0
                            ' txtItemName.Enabled = False

                            cEmployeeReminder.PICByEmpReminder = Session("UserPK")
                            cEmployeeReminder.PICDateEmpReminder = Date.Now
                            cEmployeeReminder.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cEmployeeReminder.DescriptionER = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cEmployeeReminder.CreateAccessTrailEmpReminder(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(7).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(8).Visible = False




                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "EmpReminderDate"
                ViewState("SortDirection") = "desc"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        Try
            gvData.PageIndex = e.NewPageIndex
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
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
            Session("EmployeeReminderDetail.Code") = ""
            Session("EmployeeReminderDetail.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("EmployeeReminder_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("EmployeeReminderDelete.Code") = ""
            Session("EmployeeReminderDelete.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("EmployeeReminder_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("EmployeeReminderEdit.Code") = ""
            Session("EmployeeReminderEdit.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("EmployeeReminder_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowCommand(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCommandEventArgs) Handles gvData.RowCommand
        Try
            If e.CommandName.Equals("Close") Then
                gvData.SelectedIndex = e.CommandArgument
                Session("EmployeeReminderClose.Code") = ""
                Session("EmployeeReminderClose.Code") = gvData.SelectedDataKey.Item(0)

                Response.Redirect("EmployeeReminder_Close.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            strErrorMessage = ""
            If txtEmpStartDate.Text = "" And txtEmpEndDate.Text <> "" Then
                strErrorMessage += "Employee Reminder Start Date Must Be Filled In.<br />"
            End If
            If txtEmpStartDueDate.Text <> "" And txtEmpEndDueDate.Text = "" Then
                strErrorMessage += "Employee Reminder End Date Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            ViewState("Search1") = txtEmpStartDate.Text
            ViewState("Search2") = txtEmpEndDate.Text
            ViewState("Search3") = txtEmpStartDueDate.Text
            ViewState("Search4") = txtEmpEndDueDate.Text
            ViewState("Search5") = hfPlant.Value
            ViewState("Search6") = hfEmployee.Value
            ViewState("Search7") = txtEmpReminderCode.Text
            ViewState("Search8") = txtReminderBefore.Text

            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            gvData.PageIndex = 0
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnFirst_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnFirst.Click
        Try
            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing And ViewState("Search7") Is Nothing And ViewState("Search8") Is Nothing Then
                GetData()
            Else
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnNew_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnNew.Click
        Response.Redirect("EmployeeReminder_Add.aspx")
    End Sub


    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(5).Text = "True" Then
                    e.Row.Cells(7).Enabled = False
                    e.Row.Cells(8).Enabled = False
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
        cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        ViewState("Search4") = ""
        ViewState("Search5") = 0
        ViewState("Search6") = 0
        ViewState("Search7") = ""
        ViewState("Search8") = ""

        txtEmpStartDate.Text = ""
        txtEmpEndDate.Text = ""
        txtEmpStartDueDate.Text = ""
        txtEmpEndDate.Text = ""
        hfEmployee.Value = 0
        hfPlant.Value = 0
        txtEmployee.Text = ""
        txtPlant.Text = ""
        txtReminderBefore.Text = ""


        GetData()
    End Sub

End Class