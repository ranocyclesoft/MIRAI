Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class GoodsReceiveApproval_View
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
            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.SearchTermGoodsReceive = " AND a.isActive = 1 AND a.ApprovalStatus_GR NOT IN ('Full Approved','Rejected') AND ((a.ApproverPosition_GR = '" & Session("PkPosition") & "') OR (a.AlternatePosition_GR = '" & Session("PkPosition") & "' AND dbo.Alternate_Calculate(a.LastEditorDate) >= (ApprovalDays_GR)))"
            cGoodsReceive.CurrentPageGoodsReceive = ViewState("CurrentPage")
            cGoodsReceive.strSearch1GoodsReceive = ChangeDateFormat(ViewState("Search1"))
            cGoodsReceive.strSearch2GoodsReceive = ChangeDateFormat(ViewState("Search2"))
            cGoodsReceive.strSearch3GoodsReceive = ViewState("Search3")
            cGoodsReceive.strSearch4GoodsReceive = ViewState("Search4")
            cGoodsReceive.strSearch5GoodsReceive = ViewState("Search5")
            cGoodsReceive.strSearch6GoodsReceive = ViewState("Search6")

            cGoodsReceive.OrderTermGoodsReceive = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cGoodsReceive.RetrieveGoodsReceiveSearch(dsData, strErrorMessage) Then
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
            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.SearchTermGoodsReceive = " AND a.isActive = 1 AND a.ApprovalStatus_GR NOT IN ('Full Approved','Rejected') AND ((a.ApproverPosition_GR = '" & Session("PkPosition") & "') OR (a.AlternatePosition_GR = '" & Session("PkPosition") & "' AND dbo.Alternate_Calculate(a.LastEditorDate) >= (ApprovalDays_GR)))"
            cGoodsReceive.CurrentPageGoodsReceive = ViewState("CurrentPage")
            cGoodsReceive.OrderTermGoodsReceive = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cGoodsReceive.RetrieveGoodsReceive(dsData, strErrorMessage) Then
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

    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            strErrorMessage = ""
            If txtGRStartDate.Text = "" And txtGREndDate.Text <> "" Then
                strErrorMessage += "Goods Receive Start Date Must Be Filled In.<br />"
            End If
            If txtGRStartDate.Text <> "" And txtGREndDate.Text = "" Then
                strErrorMessage += "Goods Receive End Date Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            ViewState("Search1") = txtGRStartDate.Text
            ViewState("Search2") = txtGREndDate.Text
            ViewState("Search3") = hfItemCode.Value
            ViewState("Search4") = hfItemName.Value
            ViewState("Search5") = txtGRCode.Text
            ViewState("Search6") = hfSupplier.Value

            ViewState("CurrentPage") = 1
            txtCurrentPage.Text = ViewState("CurrentPage")
            gvData.PageIndex = 0
            GetDataSearch()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtGRStartDate.Text = ""
        txtGREndDate.Text = ""
        txtItemCode.Text = ""
        txtItemName.Text = ""
        txtGRCode.Text = ""
        hfItemCode.Value = 0
        hfItemName.Value = 0
        hfSupplier.Value = 0
        ViewState("Search1") = ""
        ViewState("Search2") = ""
        ViewState("Search3") = 0
        ViewState("Search4") = 0
        ViewState("Search5") = ""
        ViewState("Search6") = ""
        GetData()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cGoodsReceive As New clsPurchasing
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePart('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "','" & txtItemName.ClientID & "')")
                            txtItemCode.Attributes.Add("readonly", "readonly")
                            txtItemName.Attributes.Add("readonly", "readonly")

                            ' txtItemName.Enabled = False

                            cGoodsReceive.PICByGoodsReceive = Session("UserPK")
                            cGoodsReceive.PICDateGoodsReceive = Date.Now
                            cGoodsReceive.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cGoodsReceive.DescriptionGoodsReceive = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cGoodsReceive.CreateAccessTrailGoodsReceive(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            'If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(7).Visible = False
                            'If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(8).Visible = False

                            hfItemCode.Value = 0
                            hfItemName.Value = 0
                            hfSupplier.Value = 0


                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "GoodReceiveDate"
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
            Session("GoodsReceiveApproval.Code") = ""
            Session("GoodsReceiveApproval.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("GoodsReceiveApproval_Detail.aspx")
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


    Protected Sub gvData_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvData.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.DataRow Then
                If e.Row.Cells(4).Text = "Pending" Then 'Or e.Row.Cells(5).Text = "Rejected" Or e.Row.Cells(5).Text = "In Approval" Then
                    e.Row.Cells(6).Enabled = False
                    'e.Row.Cells(9).Enabled = False
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



End Class