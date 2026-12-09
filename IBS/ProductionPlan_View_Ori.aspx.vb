Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class ProductionPlan_View_Ori
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetDataSearch()
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.SearchTermPlan = " AND a.isActive = 1 and a.Fk_CreatorUser = " & Session("UserPk")
            cProductionPlan.CurrentPagePlan = ViewState("CurrentPage")
            cProductionPlan.strSearch1Plan = ViewState("Search1")
            cProductionPlan.strSearch2Plan = ViewState("Search2")
            cProductionPlan.strSearch3Plan = ViewState("Search3")
            cProductionPlan.strSearch4Plan = ViewState("Search4")
            cProductionPlan.strSearch5Plan = ViewState("Search5")
            cProductionPlan.strSearch6Plan = ViewState("Search6")
            cProductionPlan.OrderTermPlan = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionPlanSearch(dsData, strErrorMessage) Then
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
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.SearchTermPlan = " AND a.isActive = 1 and a.Fk_CreatorUser = " & Session("UserPk")
            cProductionPlan.CurrentPagePlan = ViewState("CurrentPage")
            cProductionPlan.OrderTermPlan = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionPlan(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 50)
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
            Dim cProductionPlan As New ClsMasterProduction
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseBranchSearch.Attributes.Add("onclick", "javascript:return OpenPopupBranchName('" & hfBranchSearch.ClientID & "','" & txtBranchSearch.ClientID & "')")
                            txtBranchSearch.Attributes.Add("readonly", "readonly")

                            btnBrowseWorkOrderCode.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderCodeSearch('" & hfWorkOrderCode.ClientID & "','" & txtWorkOrderCode.ClientID & "')")
                            txtWorkOrderCode.Attributes.Add("readonly", "readonly")

                            btnBrowseItem.Attributes.Add("onclick", "javascript:return OpenPopupItemNameSearch('" & hfItem.ClientID & "','" & txtitem.ClientID & "')")
                            txtitem.Attributes.Add("readonly", "readonly")

                            cProductionPlan.PICByPlan = Session("UserPK")
                            cProductionPlan.PICDatePlan = Date.Now
                            cProductionPlan.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cProductionPlan.DescriptionPlan = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cProductionPlan.CreateAccessTrailProductionPlan(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(13).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(14).Visible = False
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "ProductionPlanDate"
                ViewState("SortDirection") = "DESC"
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            Session("ProductionPlanDetail.Pk") = ""
            Session("ProductionPlanDetail.Pk") = gvData.SelectedDataKey.Item(0)

            'Response.Redirect("ProductionPlan_Detail.aspx")
            Response.Redirect("ProductionPlan_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvData.RowDeleting
        Try
            gvData.SelectedIndex = e.RowIndex
            Session("ProductionPlanDelete.Pk") = ""
            Session("ProductionPlanDelete.Pk") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("ProductionPlan_Delete.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvData_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvData.RowEditing
        Try
            gvData.SelectedIndex = e.NewEditIndex
            Session("ProductionPlanEdit.Pk") = ""
            Session("ProductionPlanEdit.Pk") = gvData.SelectedDataKey.Item(0)

            'Response.Redirect("ProductionPlan_Edit.aspx")
            Response.Redirect("ProductionPlan_Edit.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            ViewState("Search1") = txtIDSearch.Text
            ViewState("Search2") = txtBranchSearch.Text
            ViewState("Search3") = txtStartDateSearch.Text
            ViewState("Search4") = txtEndDateSearch.Text
            ViewState("Search5") = txtWorkOrderCode.Text
            ViewState("Search6") = txtitem.Text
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing And ViewState("Search3") Is Nothing And ViewState("Search4") Is Nothing And ViewState("Search5") Is Nothing And ViewState("Search6") Is Nothing Then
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
        Response.Redirect("ProductionPlan_Add.aspx")
    End Sub
    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtIDSearch.Text = ""
        txtBranchSearch.Text = ""
        txtStartDateSearch.Text = ""
        txtEndDateSearch.Text = ""
        hfWorkOrderCode.Value = ""
        txtWorkOrderCode.Text = ""
        txtitem.Text = ""
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = ""
        ViewState("Search4") = ""
        ViewState("Search5") = ""
        ViewState("Search6") = ""
        GetData()
    End Sub
    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(12).Text = "Done" Then
                    e.Row.Cells(14).Enabled = False
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        Finally

        End Try
    End Sub

    Protected Sub btnOptimize_Click(sender As Object, e As EventArgs) Handles btnOptimize.Click
        Response.Redirect("ProductionPlan_Optimize.aspx")
    End Sub

    Protected Sub btnCheckConflicted_Click(sender As Object, e As EventArgs) Handles btnCheckConflicted.Click
        Response.Redirect("underConstraction.aspx")
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Response.Redirect("underConstraction.aspx")
    End Sub
End Class