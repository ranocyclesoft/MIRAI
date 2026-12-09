Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class StockOpname_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnWH.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & HfWarehouse.ClientID & "','" & txtWH.ClientID & "')")
                            txtWH.Attributes.Add("readonly", "readonly")

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            ViewState("StockOpname_New.dtItem") = ""
                            Dim dtItem As New DataTable

                            dtItem.Columns.Add("Pk_WarehouseStock")
                            dtItem.Columns.Add("WarehouseStockCode")
                            dtItem.Columns.Add("WarehouseStockName")

                            dtItem.Columns.Add("Stock")
                            dtItem.Columns.Add("ActualStock")
                            dtItem.Columns.Add("Difference")

                            ViewState("StockOpname_New.dtItem") = dtItem
                            dtItem.Rows.Add()
                            gvItem.DataSource = dtItem
                            gvItem.DataBind()
                            gvItem.Rows(0).Cells(6).Visible = False

                            Dim cAuditTrail As New ClsStockOpname
                            cAuditTrail.PICByStockOpname = Session("UserPK")
                            cAuditTrail.PICDateStockOpname = Date.Now
                            cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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
        Dim cCounter As New ClsCounter
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtWH.Text) Then
                strErrorMessage += "Warehouse Must Be Selected In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Stock Opname"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cStockOpname As New ClsStockOpname
            cStockOpname.StockOpnameCode = strCode
            cStockOpname.StockOpnameDate = lblDate.Text
            cStockOpname.FkWarehouse = HfWarehouse.Value
            cStockOpname.dtStockOpname = ViewState("StockOpname_New.dtItem")
            cStockOpname.PICByStockOpname = Session("UserPK")
            cStockOpname.PICDateStockOpname = Date.Now
            cStockOpname.PICPositionStockOpname = Session("PkPosition")
            If cStockOpname.CreateStockOpname(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Stock Opname' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsStockOpname
                cAuditTrail.TypeStockOpname = "Create New"
                cAuditTrail.PICByStockOpname = Session("UserPK")
                cAuditTrail.PICDateStockOpname = Date.Now
                cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionStockOpname = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cStockOpname.StockOpnameCode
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

    Protected Sub txtWH_TextChanged(sender As Object, e As EventArgs) Handles txtWH.TextChanged
        Try
            Dim cStockOpname As New ClsStockOpname
            cStockOpname.FkWarehouse = HfWarehouse.Value

            Dim dsDetail As New DataSet
            If cStockOpname.RetrieveStockOpnameDetailDataSet(dsDetail, strErrorMessage) Then
                Dim dtItem As New DataTable
                dtItem = ViewState("StockOpname_New.dtItem")
                dtItem.Rows.Clear()
                For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                    dtItem.Rows.Add()
                    dtItem.Rows(i).Item("Pk_WarehouseStock") = dsDetail.Tables(0).Rows(i).Item("Pk_WarehouseStock")
                    dtItem.Rows(i).Item("WarehouseStockCode") = dsDetail.Tables(0).Rows(i).Item("WarehouseStockCode")
                    dtItem.Rows(i).Item("WarehouseStockName") = dsDetail.Tables(0).Rows(i).Item("WarehouseStockName")

                    dtItem.Rows(i).Item("Stock") = dsDetail.Tables(0).Rows(i).Item("Stock")
                    dtItem.Rows(i).Item("ActualStock") = dsDetail.Tables(0).Rows(i).Item("ActualStock")
                    dtItem.Rows(i).Item("Difference") = dsDetail.Tables(0).Rows(i).Item("Difference")

                Next
                ViewState("StockOpname_New.dtItem") = dtItem
                gvItem.DataSource = dtItem
                gvItem.DataBind()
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