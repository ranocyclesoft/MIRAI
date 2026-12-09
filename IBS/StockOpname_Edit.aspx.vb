Imports System.IO
Imports ClsMaxfoss
Public Class StockOpname_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            If String.IsNullOrEmpty(Session("StockOpnameEdit.Code").ToString) Then
                                Response.Redirect("StockOpname_View.aspx")
                            End If
                            Dim PkId As String = Session("StockOpnameEdit.Code")
                            Dim cStockOpname As New ClsStockOpname
                            cStockOpname.Pk_TrStockOpnameHeader = PkId
                            If cStockOpname.RetrieveStockOpnamebypk(strErrorMessage) Then
                                lblStockOpnameCode.Text = cStockOpname.StockOpnameCode
                                lblDate.Text = cStockOpname.StockOpnameDate.ToString("dd-MMM-yyyy")
                                HfWarehouse.Value = cStockOpname.FkWarehouse
                                txtWH.Text = cStockOpname.WarehouseName

                                Dim dsDataDetail As New DataTable
                                If cStockOpname.RetrieveStockOpnameDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("StockOpname_New.dtItem") = dsDataDetail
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

                            Dim cAuditTrail As New ClsStockOpname
                            cAuditTrail.PICByStockOpname = Session("UserPK")
                            cAuditTrail.PICDateStockOpname = Date.Now
                            cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionStockOpname = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailStockOpname(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("StockOpname_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""

            Dim cStockOpname As New ClsStockOpname
            cStockOpname.Pk_TrStockOpnameHeader = Session("StockOpnameEdit.Code")
            cStockOpname.dtStockOpname = ViewState("StockOpname_New.dtItem")
            cStockOpname.PICByStockOpname = Session("UserPK")
            cStockOpname.PICPositionStockOpname = Session("PkPosition")
            cStockOpname.PICDateStockOpname = Date.Now
            If cStockOpname.EditStockOpname(strErrorMessage) Then
                Dim cAuditTrail As New ClsStockOpname
                cAuditTrail.TypeStockOpname = "Edit"
                cAuditTrail.PICByStockOpname = Session("UserPK")
                cAuditTrail.PICDateStockOpname = Date.Now
                cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionStockOpname = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cStockOpname.StockOpnameCode
                If Not cAuditTrail.CreateActionTrailStockOpname(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("StockOpname_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("StockOpname_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("StockOpname_New.dtItem")

            Dim txtStockEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtStockEdit")
            Dim txtActualStockEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtActualStockEdit")
            Dim txtDifferenceEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtDifferenceEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtActualStockEdit.Text) Then
                strErrorMessage += "Actual Stock Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtActualStockEdit.Text) Then
                    strErrorMessage += "Actual Stock Must Be Numeric Only.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            txtDifferenceEdit.Text = Convert.ToInt32(txtActualStockEdit.Text) - Convert.ToInt32(txtStockEdit.Text)

            dtItem.Rows(gvItem.EditIndex).Item("Stock") = txtStockEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("ActualStock") = txtActualStockEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("Difference") = txtDifferenceEdit.Text

            ViewState("StockOpname_New.dtItem") = dtItem

            gvItem.EditIndex = -1
            gvItem.DataSource = dtItem
            gvItem.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("StockOpname_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

End Class