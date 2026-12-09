Imports ClsMaxfoss
Public Class PopWorkOrderPPIC
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer
    Sub GetData()
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.SearchTermPlan = " AND a.isActive = 1 and a.Status = 0 and a.ProductionPlanProcess in " & Session("Process") & " and a.ProductionPlanType = '" & Session("Type") & "'" & " and a.Fk_CreatorUser = " & Session("UserPk") & ""
            cProductionPlan.CurrentPagePlan = 0
            cProductionPlan.OrderTermPlan = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopWorkOrderPPIC.dtData") = ""
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionPlanProcessGroupAll(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopWorkOrderPPIC.dtData") = dsData

                If dsData.Tables(0).Rows.Count = 0 Then
                    strErrorMessage += "Please insert Previous Transaction First.<br />"
                End If
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Sub GetDataSearch()
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.SearchTermPlan = " AND a.isActive = 1 and a.Status = 0 and a.ProductionPlanProcess in " & Session("Process") & " and a.ProductionPlanType = '" & Session("Type") & "'" & " and a.Fk_CreatorUser = " & Session("UserPk") & ""
            cProductionPlan.CurrentPagePlan = ViewState("CurrentPage")
            cProductionPlan.strSearch1Plan = ViewState("Search1")
            cProductionPlan.OrderTermPlan = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopWorkOrderPPIC.dtData") = ""
            Dim dsData As New DataSet
            If cProductionPlan.RetrieveProductionPlanProcessGroupSearch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                gvData.AllowPaging = True
                gvData.PageSize = 10
                ViewState("PopWorkOrderPPIC.dtData") = dsData

            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                'txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "WorkOrderCode"
                ViewState("SortDirection") = "ASC"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub gvData_PageIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) Handles gvData.PageIndexChanging
        gvData.PageIndex = e.NewPageIndex
        gvData.DataSource = ViewState("PopWorkOrderPPIC.dtData")
        gvData.DataBind()
    End Sub

    Private Sub gvData_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles gvData.SelectedIndexChanged
        Dim strScript As String = ""
        Dim ctrl1 As String = Request.QueryString("ctrl1")
        Dim ctrl2 As String = Request.QueryString("ctrl2")
        Dim ctrl3 As String = Request.QueryString("ctrl3")
        Dim ctrl4 As String = Request.QueryString("ctrl4")
        Dim ctrl5 As String = Request.QueryString("ctrl5")
        Dim ctrl6 As String = Request.QueryString("ctrl6")
        Dim ctrl7 As String = Request.QueryString("ctrl7")
        Dim ctrl8 As String = Request.QueryString("ctrl8")
        Dim ctrl9 As String = Request.QueryString("ctrl9")
        Dim ctrl10 As String = Request.QueryString("ctrl10")
        Dim ctrl11 As String = Request.QueryString("ctrl11")
        Dim ctrl12 As String = Request.QueryString("ctrl12")
        Dim ctrl13 As String = Request.QueryString("ctrl13")
        Dim ctrl14 As String = Request.QueryString("ctrl14")
        Dim ctrl15 As String = Request.QueryString("ctrl15")
        Dim ctrl16 As String = Request.QueryString("ctrl16")
        Dim ctrl17 As String = Request.QueryString("ctrl17")
        Dim ctrl18 As String = Request.QueryString("ctrl18")
        Dim val1 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(0).ToString
        Dim val2 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(1).ToString
        Dim val3 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(2).ToString
        Dim val4 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(3).ToString
        Dim val5 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(4).ToString
        Dim val6 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(5).ToString
        Dim val7 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(6).ToString
        Dim val8 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(7).ToString
        Dim val9 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(8).ToString
        Dim val10 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(9).ToString
        Dim val11 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(10).ToString
        Dim val12 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(11).ToString
        Dim val13 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(12).ToString
        Dim val14 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(13).ToString
        Dim val15 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(14).ToString
        Dim val16 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(15).ToString
        Dim val17 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(16).ToString
        Dim val18 As String = gvData.DataKeys(gvData.SelectedRow.RowIndex).Item(17).ToString

        strScript = "<SCRIPT type='text/javascript' language='javascript'>"
        strScript = strScript & "SetWorkOrderPPICValue('" & ctrl1 & "','" & ctrl2 & "','" & ctrl3 & "','" & ctrl4 & "','" & ctrl5 & "','" & ctrl6 & "','" & ctrl7 & "','" & ctrl8 & "','" & ctrl9 & "','" & ctrl10 & "','" & ctrl11 & "','" & ctrl12 & "','" & ctrl13 & "','" & ctrl14 & "','" & ctrl15 & "','" & ctrl16 & "','" & ctrl17 & "','" & ctrl18 & "','" & val1 & "','" & val2 & "','" & val3 & "','" & val4 & "','" & val5 & "','" & val6 & "','" & val7 & "','" & val8 & "','" & val9 & "','" & val10 & "','" & val11 & "','" & val12 & "','" & val13 & "','" & val14 & "','" & val15 & "','" & val16 & "','" & val17 & "','" & val18 & "')"
        strScript = strScript & "</SCRIPT>"

        Page.ClientScript.RegisterStartupScript(Me.GetType, "key", strScript)
    End Sub

    Protected Sub gvData_Sorting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) Handles gvData.Sorting
        Try
            If String.Compare(ViewState("SortColumn"), e.SortExpression) = 0 Then
                If ViewState("SortDirection") = "ASC" Then ViewState("SortDirection") = "DESC" Else ViewState("SortDirection") = "ASC"
            End If
            ViewState("SortColumn") = e.SortExpression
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

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            If ddlSearhBy.SelectedValue = "0" Then
                txtSearchBy.Text = ""
                ViewState("Search1") = ""
                ViewState("Search2") = ""
                GetData()
            ElseIf ddlSearhBy.SelectedValue = "1" Then
                ViewState("Search1") = txtSearchBy.Text
                ViewState("Search2") = ""
                ViewState("PopWorkOrderPPIC.dtData") = ""
                ViewState("CurrentPage") = 1

                gvData.PageIndex = 0
                GetDataSearch()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class