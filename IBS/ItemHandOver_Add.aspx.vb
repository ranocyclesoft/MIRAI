Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class ItemHandOver_New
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
                            BtnDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDept.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")
                            btnWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            txtWarehouse.Attributes.Add("readonly", "readonly")
                            BtnItem.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItem.ClientID & "','" & TxtItem.ClientID & "','" & txtItemName.ClientID & "')")
                            TxtItem.Attributes.Add("readonly", "readonly")
                            btnUOM.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUOM.ClientID & "','" & txtUOM.ClientID & "')")
                            txtUOM.Attributes.Add("readonly", "readonly")
                            Dim cSystem As New ClsSecurity
                            If cSystem.RetrieveLogin(strErrorMessage) Then
                                ViewState("MinimumLength") = cSystem.MinimumPassword
                            Else
                                Throw New Exception(strErrorMessage)
                            End If
                            startViewState()
                            Dim cAuditTrail As New ClsSecurity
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ItemHandOver_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtItemHandOverCode.Text) Then
                strErrorMessage += "ItemHandOver Code Must Be Filled In.<br />"
            End If
            If hfDept.Value = "" Then
                strErrorMessage += "Department Must Be Filled In.<br />"
            End If
            If hfWarehouse.Value = "" Then
                strErrorMessage += "WareHouse Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()
            Dim dsdata As New DataSet
            Dim cItemHandOver As New ClsNPD
            cItemHandOver.ItemHandOverCode = txtItemHandOverCode.Text
            cItemHandOver.fkMsDepartmentHandOver = hfDept.Value
            cItemHandOver.fkMsWarehouseHandOver = hfWarehouse.Value
            cItemHandOver.DescriptionItemHandOver = txtItemHandOverDescription.Text
            cItemHandOver.PICByItemHandOver = Session("UserPK")
            cItemHandOver.PICDateItemHandOver = Date.Now
            cItemHandOver.HandOverDate = txtHandOverDate.Text
            If cItemHandOver.CheckItemHandOver(strErrorMessage) Then
                If cItemHandOver.ResultItemHandOver = 0 Then
                    If cItemHandOver.CreateItemHandOverHeader(strErrorMessage) Then
                        If cItemHandOver.RetrieveItemHandOver(dsdata, strErrorMessage) Then
                            cItemHandOver.Pk_TrItemHandOverHeader = dsdata.Tables(0).Rows(0).Item("Pk_TrItemHandOverHeader").ToString
                            cItemHandOver.RemoveItemHandOverDetail(strErrorMessage)
                        End If
                        Dim dt As New DataTable
                        dt = ViewState("ItemHandOverDetail")
                        For i As Integer = 0 To dt.Rows.Count - 1
                            cItemHandOver.Fk_TrItemHandOverHeader = cItemHandOver.Pk_TrItemHandOverHeader
                            cItemHandOver.fkMsItemsHandOver = dt.Rows(i).Item("Fk_MsItem").ToString
                            cItemHandOver.fkMsUomHandOver = dt.Rows(i).Item("Fk_MsUOM").ToString
                            cItemHandOver.StockHandOver = dt.Rows(i).Item("Stock").ToString
                            cItemHandOver.QuantityHandOver = dt.Rows(i).Item("Quantity").ToString
                            cItemHandOver.CreateItemHandOverDetail(strErrorMessage)

                        Next




                        Dim cAuditTrail As New ClsNPD
                            cAuditTrail.TypeItemHandOver = "Create New"
                            cAuditTrail.PICByItemHandOver = Session("UserPK")
                            cAuditTrail.PICDateItemHandOver = Date.Now
                            cAuditTrail.PageItemHandOver = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionHandOver = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtItemHandOverCode.Text
                            If Not cAuditTrail.CreateActionTrailItemHandOver(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Response.Redirect("ItemHandOver_View.aspx")
                        Else
                            Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("ItemHandOver Code Already Exist. Please Insert Different ItemHandOver Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub startViewState()
        Dim dtSource As DataTable = New DataTable()

        dtSource.Columns.Add("Fk_MsItem")
        dtSource.Columns.Add("ItemName")
        dtSource.Columns.Add("Fk_MsUOM")
        dtSource.Columns.Add("UOMCode")
        dtSource.Columns.Add("Stock")
        dtSource.Columns.Add("Quantity")
        ViewState("ItemHandOverDetail") = dtSource

        dtSource = New DataTable()

    End Sub
    Protected Sub btnAddContSup_Click(sender As Object, e As EventArgs) Handles btnAddContSup.Click
        Try
            Dim ItemName, UOM As String

            strErrorMessage = ""
            If String.IsNullOrEmpty(hfItem.Value) Then
                strErrorMessage += "Item Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtStock.Text) Then
                strErrorMessage += "Stock Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfUOM.Value) Then
                strErrorMessage += "Unit Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantity.Text) Then
                strErrorMessage += "Quantity Be Filled In.<br />"
            End If
            If Not IsNumeric(txtStock.Text) Then
                strErrorMessage += "Invalid Stock.<br />"
            End If
            If Not IsNumeric(txtQuantity.Text) Then
                strErrorMessage += "Invalid Quantity.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cItem As New ClsNPD
            cItem.Pk_MsItemHeader = hfItem.Value
            If cItem.RetrieveItembypk(strErrorMessage) Then
                txtItemName.Text = cItem.ItemName
            End If
            Dim cUOM As New ClsPPIC
            Dim dsData, dsData1, dsData2 As New DataSet
            cUOM.PkUOM = hfUOM.Value

            If cUOM.RetrieveUOMByCode(dsData, strErrorMessage) Then
                txtUOM.Text = cUOM.UOMCode
            End If
            ItemName = txtItemName.Text
            UOM = txtUOM.Text
            Dim cDept As New clsFinCon
            Dim cWare As New ClsPPIC
            cWare.PkGudang = hfWarehouse.Value
            cWare.RetrieveWarehouseByPk(dsData2, strErrorMessage)
            txtWarehouse.Text = cWare.WarehouseCode
            cDept.PkDepartment = hfDept.Value
            cDept.RetrieveDepartmentViewXLS(dsData1, strErrorMessage)
            txtDepartment.Text = cDept.DepartmentCode.ToString
            Dim dtSource As DataTable = New DataTable()
            dtSource = ViewState("ItemHandOverDetail")

            Dim dr As DataRow
            dr = dtSource.NewRow
            dr("Fk_MsItem") = hfItem.Value
            dr("Fk_MsUOM") = hfUOM.Value
            dr("ItemName") = ItemName
            dr("UOMCode") = UOM
            dr("Stock") = txtStock.Text
            dr("Quantity") = txtQuantity.Text




            dtSource.Rows.Add(dr)
            ViewState("ItemHandOverDetail") = dtSource
            gvItemHandOverDetail.DataSource = dtSource
            gvItemHandOverDetail.DataBind()
            TxtItem.Text = ""
            txtItemName.Text = ""
            txtStock.Text = ""
            txtQuantity.Text = ""
            txtUOM.Text = ""

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItemHandOverDetail_RowDeleting(sender As Object, e As GridViewDeleteEventArgs) Handles gvItemHandOverDetail.RowDeleting
        Try
            gvItemHandOverDetail.SelectedIndex = e.RowIndex
            If Not ViewState("ItemHandOverDetail") Is Nothing Then
                Dim dt As DataTable = New DataTable()
                dt = ViewState("ItemHandOverDetail")
                If dt.Rows.Count >= 1 Then
                    For i As Integer = 0 To dt.Rows.Count - 1
                        If (dt.Rows(i).Item("ItemName") = gvItemHandOverDetail.Rows(e.RowIndex).Cells(0).Text And
                            dt.Rows(i).Item("UOMCode") = gvItemHandOverDetail.Rows(e.RowIndex).Cells(2).Text And
                            dt.Rows(i).Item("Stock") = gvItemHandOverDetail.Rows(e.RowIndex).Cells(1).Text And
                            dt.Rows(i).Item("Quantity") = gvItemHandOverDetail.Rows(e.RowIndex).Cells(3).Text) Then
                            dt.Rows.Remove(dt.Rows(i))
                            Exit For
                        End If

                    Next
                    'If (dt.Rows(i).Item("BrandName") = gvItemHandOverDetail.Rows(e.RowIndex).Cells(0).Text And
                    '    dt.Rows(i).Item("Density") = gvItemDetail.Rows(e.RowIndex).Cells(1).Text And
                    '    dt.Rows(i).Item("UomDensity") = gvItemDetail.Rows(e.RowIndex).Cells(2).Text And
                    '    dt.Rows(i).Item("Volume") = gvItemDetail.Rows(e.RowIndex).Cells(3).Text And
                    '    dt.Rows(i).Item("Weight") = gvItemDetail.Rows(e.RowIndex).Cells(4).Text And
                    '    dt.Rows(i).Item("Remarks") = gvItemDetail.Rows(e.RowIndex).Cells(5).Text And
                    '    dt.Rows(i).Item("Power") = gvItemDetail.Rows(e.RowIndex).Cells(6).Text And
                    '    dt.Rows(i).Item("UomPower") = gvItemDetail.Rows(e.RowIndex).Cells(7).Text And
                    '    dt.Rows(i).Item("Volt") = gvItemDetail.Rows(e.RowIndex).Cells(8).Text And
                    '    dt.Rows(i).Item("UomVolt") = gvItemDetail.Rows(e.RowIndex).Cells(9).Text And
                    '    dt.Rows(i).Item("Phase") = gvItemDetail.Rows(e.RowIndex).Cells(10).Text And
                    '    dt.Rows(i).Item("Frekuensi") = gvItemDetail.Rows(e.RowIndex).Cells(11).Text And
                    '    dt.Rows(i).Item("UomFrekuensi") = gvItemDetail.Rows(e.RowIndex).Cells(12).Text) Then



                End If
                ViewState("ItemHandOverDetail") = dt
                gvItemHandOverDetail.DataSource = dt
                gvItemHandOverDetail.DataBind()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class