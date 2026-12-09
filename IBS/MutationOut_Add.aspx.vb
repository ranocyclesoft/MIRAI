Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient


Partial Public Class MutationOut_Add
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

                            btnBrowseSourceWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfSourceWarehouse.ClientID & "','" & txtSourceWarehouse.ClientID & "')")
                            txtSourceWarehouse.Attributes.Add("readonly", "readonly")

                            btnBrowseDestinationWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseIn('" & hfDestinationWarehouse.ClientID & "','" & txtDestinationWarehouse.ClientID & "')")
                            txtDestinationWarehouse.Attributes.Add("readonly", "readonly")

                            btnBrowseStockCode.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseMutationOut('" & hfStockCode.ClientID & "','" & txtStockCode.ClientID & "','" & txtStockName.ClientID & "','" & lblStockQuantity.ClientID & "','" & lblUOM.ClientID & "','" & lblValue.ClientID & "','" & txtDensity.ClientID & "')")
                            txtStockCode.Attributes.Add("readonly", "readonly")
                            txtStockName.Attributes.Add("readonly", "readonly")

                            btnBrowseRack.Attributes.Add("onclick", "javascript:return OpenPopupRackWarehouse('" & hfRack.ClientID & "','" & txtRack.ClientID & "')")
                            txtRack.Attributes.Add("readonly", "readonly")

                            hfPlantName.Value = Session("PKPlant")
                            txtPlantName.Text = Session("Plant")

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            txtQuantity.Text = 0

                            Dim cAuditTrail As New ClsMutationInOut
                            cAuditTrail.PICByMutationInOut = Session("UserPK")
                            cAuditTrail.PICDateMutationInOut = Date.Now
                            cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionMutationInOut = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMutationInOut(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("Fk_TrWarehouseStock")
                            dtSource.Columns.Add("WarehouseStockCode")
                            dtSource.Columns.Add("WarehouseStockName")
                            dtSource.Columns.Add("Quantity")
                            dtSource.Columns.Add("Fk_UomQuantity")
                            dtSource.Columns.Add("UomQuantity")
                            dtSource.Columns.Add("Value")
                            dtSource.Columns.Add("Density")
                            dtSource.Columns.Add("TotalValue")
                            dtSource.Columns.Add("Remarks")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()
                            dr("Fk_TrWarehouseStock") = ""
                            dr("WarehouseStockCode") = ""
                            dr("WarehouseStockName") = ""
                            dr("Quantity") = ""
                            dr("Fk_UomQuantity") = ""
                            dr("UomQuantity") = ""
                            dr("Value") = ""
                            dr("Density") = ""
                            dr("TotalValue") = ""
                            dr("Remarks") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("MutationInOutDetail") = dtSource

                            gvItem.DataSource = dtSource
                            gvItem.DataBind()

                            gvItem.Rows(0).Cells(9).Visible = False
                            gvItem.Rows(0).Cells(10).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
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
        Response.Redirect("MutationOut_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim cCounter As New ClsCounter
        Try

            strErrorMessage = ""

            If String.IsNullOrEmpty(hfSourceWarehouse.Value) Then
                strErrorMessage += "Source Warehouse Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(hfDestinationWarehouse.Value) Then
                strErrorMessage += "Destination Warehouse Must Be Selected.<br />"
            End If

            If (gvItem.Rows.Count > 0 And CType((gvItem.Rows(0).Cells(1).Controls).Item(1), HiddenField).Value = "") Then
                strErrorMessage += "Mutation Out Detail must be fill in at least one item."
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Mutation In & Out"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Mutation In & Out"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cMutationInOut As New ClsMutationInOut
            cMutationInOut.MutationInOutCode = strCode
            cMutationInOut.MutationInOutDate = CDate(lblDate.Text)
            cMutationInOut.Fk_MsPlant = hfPlantName.Value
            cMutationInOut.Fk_MsSourceWarehouse = hfSourceWarehouse.Value
            cMutationInOut.Fk_MsDestinationWarehouse = hfDestinationWarehouse.Value
            cMutationInOut.Fk_MsRack = hfRack.Value
            cMutationInOut.MutationInOutDescription = txtDescription.Text
            cMutationInOut.dtMutationInOut = ViewState("MutationInOutDetail")
            cMutationInOut.PICByPositionMutationInOut = Session("PkPosition")
            cMutationInOut.PICByMutationInOut = Session("UserPK")
            cMutationInOut.PICDateMutationInOut = Date.Now
            If cMutationInOut.CreateMutationInOut(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text

                If Session("Plant") = "Bitung" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Mutation In & Out' and Fk_Plant = 1 "
                ElseIf Session("Plant") = "Karawang" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Mutation In & Out' and Fk_Plant = 2 "
                End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsMutationInOut
                cAuditTrail.TypeMutationInOut = "Create New"
                cAuditTrail.PICByMutationInOut = Session("UserPK")
                cAuditTrail.PICDateMutationInOut = Date.Now
                cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionMutationInOut = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cMutationInOut.MutationInOutCode
                If Not cAuditTrail.CreateActionTrailMutationInOut(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("MutationOut_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddMutationInOutDetail_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddMutationInOutDetail.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtStockCode.Text) Then
                strErrorMessage += "Stock Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantity.Text) Then
                strErrorMessage += "Quantity Must Be Selected.<br />"
            End If
            If CInt(lblStockQuantity.Text) < CInt(txtQuantity.Text) Then
                strErrorMessage += "Quantity Must Not Greater than Stock Quantity.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("MutationInOutDetail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfStockCode.Value = dtHeader.Rows(i).Item("Fk_TrWarehouseStock").ToString Then
                    Throw New Exception("Stock Code Already Selected.")
                End If
            Next

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrWarehouseStock").ToString = hfStockCode.Value Then
                    If dtHeader.Rows(i).Item("WarehouseStockCode").ToString = txtStockCode.Text Then
                        If dtHeader.Rows(i).Item("WarehouseStockName").ToString = txtStockName.Text Then
                            If dtHeader.Rows(i).Item("Quantity").ToString = txtQuantity.Text Then
                                If dtHeader.Rows(i).Item("Fk_UomQuantity").ToString = hfUom.Value Then
                                    If dtHeader.Rows(i).Item("UomQuantity").ToString = lblUOM.Text Then
                                        If dtHeader.Rows(i).Item("Value").ToString = lblValue.Text Then
                                            If dtHeader.Rows(i).Item("Density").ToString = txtDensity.Text Then
                                                If dtHeader.Rows(i).Item("TotalValue").ToString = lblTotalValue.Text Then
                                                    If dtHeader.Rows(i).Item("Remarks").ToString = txtRemarks.Text Then
                                                        Throw New Exception(strErrorMessage)
                                                    End If
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()

            dr("Fk_TrWarehouseStock") = hfStockCode.Value
            dr("WarehouseStockCode") = txtStockCode.Text
            dr("WarehouseStockName") = txtStockName.Text
            dr("Quantity") = txtQuantity.Text
            dr("Fk_UomQuantity") = hfUom.Value
            dr("UomQuantity") = lblUOM.Text
            dr("Value") = lblValue.Text
            dr("Density") = txtDensity.Text
            dr("TotalValue") = lblTotalValue.Text
            dr("Remarks") = txtRemarks.Text
            dtHeader.Rows.Add(dr)

            hfStockCode.Value = ""
            txtStockCode.Text = ""
            txtStockName.Text = ""
            lblStockQuantity.Text = 0
            lblValue.Text = 0
            txtQuantity.Text = ""
            hfUom.Value = ""
            lblUOM.Text = "[UOM]"
            txtDensity.Text = 0
            lblTotalValue.Text = 0
            txtRemarks.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("MutationInOutDetail") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("MutationInOutDetail")
            Dim Fkitem As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrWarehouseStock")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("MutationInOutDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(9).Visible = False
                gvItem.Rows(0).Cells(10).Visible = False
            Else
                ViewState("MutationInOutDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("MutationInOutDetail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfWarehouseStock")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblQuantity")
            Dim RefNo3 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblDensity")
            Dim RefNo4 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblRemarks")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrWarehouseStock") = RefNo1.Value) And (dtHeader.Rows(i).Item("Quantity") = RefNo2.Text) And (dtHeader.Rows(i).Item("Density") = RefNo3.Text) And (dtHeader.Rows(i).Item("Remarks") = RefNo4.Text) Then
                        hfStockCode.Value = dtHeader.Rows(i).Item("Fk_TrWarehouseStock")
                        txtStockCode.Text = dtHeader.Rows(i).Item("WarehouseStockCode")
                        txtStockName.Text = dtHeader.Rows(i).Item("WarehouseStockName")
                        txtQuantity.Text = dtHeader.Rows(i).Item("Quantity")
                        hfUom.Value = dtHeader.Rows(i).Item("Fk_UomQuantity")
                        lblUOM.Text = dtHeader.Rows(i).Item("UomQuantity")
                        lblValue.Text = dtHeader.Rows(i).Item("Value")
                        txtDensity.Text = dtHeader.Rows(i).Item("Density")
                        lblTotalValue.Text = dtHeader.Rows(i).Item("TotalValue")
                        txtRemarks.Text = dtHeader.Rows(i).Item("Remarks")
                        Stock()
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()
                dr("Fk_TrWarehouseStock") = ""
                dr("WarehouseStockCode") = ""
                dr("WarehouseStockName") = ""
                dr("Quantity") = ""
                dr("Fk_UomQuantity") = ""
                dr("UomQuantity") = ""
                dr("Value") = ""
                dr("Density") = ""
                dr("TotalValue") = ""
                dr("Remarks") = ""
                dtHeader.Rows.Add(dr)

                ViewState("MutationInOutDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(9).Visible = False
                gvItem.Rows(0).Cells(10).Visible = False
            Else
                ViewState("MutationInOutDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(9).Visible = False
                gvItem.Rows(0).Cells(10).Visible = False
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub txtSourceWarehouse_TextChanged(sender As Object, e As EventArgs) Handles txtSourceWarehouse.TextChanged
        Session("PKWH") = hfSourceWarehouse.Value

        'Spare Part
        If txtSourceWarehouse.Text = "Warehouse Spare Part P1" Then
            Session("WarehouseIn") = "('Warehouse Raw Material EPS P1','Warehouse Raw Material EPS P2','Warehouse Raw Material EPP P1','Warehouse Raw Material EPP P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Spare Part P2" Then
            Session("WarehouseIn") = "('Warehouse Raw Material EPS P1','Warehouse Raw Material EPS P2','Warehouse Raw Material EPP P1','Warehouse Raw Material EPP P2')"
            'EPS
        ElseIf txtSourceWarehouse.Text = "Warehouse Raw Material EPS P1" Then
            Session("WarehouseIn") = "('Warehouse WIP 1 Balok P1','Warehouse WIP 1 Balok P2','Warehouse WIP 1 Cetak P1','Warehouse WIP 1 Cetak P2','Warehouse WIP Recycle P1','Warehouse WIP Recycle P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Raw Material EPS P2" Then
            Session("WarehouseIn") = "('Warehouse WIP 1 Balok P1','Warehouse WIP 1 Balok P2','Warehouse WIP 1 Cetak P1','Warehouse WIP 1 Cetak P2','Warehouse WIP Recycle P1','Warehouse WIP Recycle P2')"
            'WIP 1 Balok
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 1 Balok P1" Then
            Session("WarehouseIn") = "('Warehouse WIP 2 Balok P1','Warehouse WIP 2 Balok P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 1 Balok P2" Then
            Session("WarehouseIn") = "('Warehouse WIP 2 Balok P1','Warehouse WIP 2 Balok P2')"
            'WIP 2 Balok
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 2 Balok P1" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Balok P1','Warehouse Finished Goods Balok P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 2 Balok P2" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Balok P1','Warehouse Finished Goods Balok P2')"
            'FG Balok
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Balok P1" Then
            Session("WarehouseIn") = "('Warehouse WIP Router P1','Warehouse WIP Router P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Balok P2" Then
            Session("WarehouseIn") = "('Warehouse WIP Router P1','Warehouse WIP Router P2')"
            'WIP Router
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP Router P1" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Craft P1','Warehouse Finished Goods Craft P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP Router P2" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Craft P1','Warehouse Finished Goods Craft P2')"
            'WIP 1 Cetak
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 1 Cetak P1" Then
            Session("WarehouseIn") = "('Warehouse WIP 2 Cetak P1','Warehouse WIP 2 Cetak P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 1 Cetak P2" Then
            Session("WarehouseIn") = "('Warehouse WIP 2 Cetak P1','Warehouse WIP 2 Cetak P2')"
            'WIP 2 Cetak
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 2 Cetak P1" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Box P1','Warehouse Finished Goods Box P2','Warehouse Finished Goods Helm P1','Warehouse Finished Goods Helm P2','Warehouse Finished Goods Support P1','Warehouse Finished Goods Support P2','Warehouse Finished Goods Butiran P1','Warehouse Finished Goods Butiran P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 2 Cetak P2" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Box P1','Warehouse Finished Goods Box P2','Warehouse Finished Goods Helm P1','Warehouse Finished Goods Helm P2','Warehouse Finished Goods Support P1','Warehouse Finished Goods Support P2','Warehouse Finished Goods Butiran P1','Warehouse Finished Goods Butiran P2')"
            'EPP
        ElseIf txtSourceWarehouse.Text = "Warehouse Raw Material EPP P1" Then
            Session("WarehouseIn") = "('Warehouse WIP 1 EPP P1','Warehouse WIP 1 EPP P2','Warehouse WIP Recycle P1','Warehouse WIP Recycle P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Raw Material EPP P2" Then
            Session("WarehouseIn") = "('Warehouse WIP 1 EPP P1','Warehouse WIP 1 EPP P2','Warehouse WIP Recycle P1','Warehouse WIP Recycle P2')"
            'WIP 1 EPP
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 1 EPP P1" Then
            Session("WarehouseIn") = "('Warehouse WIP 2 EPP P1','Warehouse WIP 2 EPP P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 1 EPP P2" Then
            Session("WarehouseIn") = "('Warehouse WIP 2 EPP P1','Warehouse WIP 2 EPP P2')"
            'WIP 2 EPP
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 2 EPP" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods EPP')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP 2 EPP" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods EPP')"
            'Recycle
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP Recycle P1" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Recycle P1','Warehouse Finished Goods Recycle P2')"
        ElseIf txtSourceWarehouse.Text = "Warehouse WIP Recycle P2" Then
            Session("WarehouseIn") = "('Warehouse Finished Goods Recycle P1','Warehouse Finished Goods Recycle P2')"
            'End
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Craft P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Craft P2" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Box P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Box P2" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Helm P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Helm P2" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Support P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Support P2" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Butiran P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Butiran P2" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods EPP P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods EPP P2" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Recycle P1" Then
            Session("WarehouseIn") = "('')"
        ElseIf txtSourceWarehouse.Text = "Warehouse Finished Goods Recycle P2" Then
            Session("WarehouseIn") = "('')"
        End If
    End Sub

    Protected Sub txtStockCode_TextChanged(sender As Object, e As EventArgs) Handles txtStockCode.TextChanged
        Stock()
    End Sub

    Sub Stock()
        Dim cMutationOut As New ClsMutationInOut
        cMutationOut.Pk_WarehouseStock = hfStockCode.Value
        If cMutationOut.RetrieveWarehouseStockByPk(strErrorMessage) Then
            txtStockName.Text = cMutationOut.WarehouseStockName
            lblStockQuantity.Text = cMutationOut.QuantityStock
            hfUom.Value = cMutationOut.Fk_MsUOM
            lblUOM.Text = cMutationOut.UomName
            txtDensity.Text = cMutationOut.Density
            lblValue.Text = cMutationOut.Value
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtDestinationWarehouse_TextChanged(sender As Object, e As EventArgs) Handles txtDestinationWarehouse.TextChanged
        Session("FkWarehouse") = hfDestinationWarehouse.Value

        If txtDestinationWarehouse.Text = "Warehouse Raw Material EPS P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Raw Material EPS P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Raw Material EPP P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Raw Material EPP P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP 1 Balok P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP 1 Balok P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP Router P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP Router P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP 1 Cetak P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP 1 Cetak P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP 1 EPP P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP 1 EPP P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP Recycle P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse WIP Recycle P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Balok P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Balok P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Craft P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Craft P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Box P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Box P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Helm P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Helm P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Support P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Support P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods EPP P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods EPP P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Recycle P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Recycle P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Butiran P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Butiran P2" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Return P1" Then
            txtDensity.Enabled = False
        ElseIf txtDestinationWarehouse.Text = "Warehouse Finished Goods Return P2" Then
            txtDensity.Enabled = False
        Else
            txtDensity.Enabled = True
        End If

        hfRack.Value = 0
        txtRack.Text = ""

        hfStockCode.Value = 0
        txtStockName.Text = ""
        lblStockQuantity.Text = "[Quantity]"
        txtQuantity.Text = 0
        hfUom.Value = 0
        lblUOM.Text = "[UOM]"
        lblValue.Text = "[Value]"
        txtDensity.Text = ""
        lblTotalValue.Text = "[Total Value]"
        txtRemarks.Text = ""

        ViewState("MutationInOutDetail") = ""

        Dim dtSource As DataTable = New DataTable()

        dtSource.Columns.Add("Fk_TrWarehouseStock")
        dtSource.Columns.Add("WarehouseStockCode")
        dtSource.Columns.Add("WarehouseStockName")
        dtSource.Columns.Add("Quantity")
        dtSource.Columns.Add("Fk_UomQuantity")
        dtSource.Columns.Add("UomQuantity")
        dtSource.Columns.Add("Value")
        dtSource.Columns.Add("Density")
        dtSource.Columns.Add("TotalValue")
        dtSource.Columns.Add("Remarks")

        Dim dr As DataRow
        dr = dtSource.NewRow()
        dr("Fk_TrWarehouseStock") = ""
        dr("WarehouseStockCode") = ""
        dr("WarehouseStockName") = ""
        dr("Quantity") = ""
        dr("Fk_UomQuantity") = ""
        dr("UomQuantity") = ""
        dr("Value") = ""
        dr("Density") = ""
        dr("TotalValue") = ""
        dr("Remarks") = ""

        dtSource.Rows.Add(dr)

        ViewState("MutationInOutDetail") = dtSource

        gvItem.DataSource = dtSource
        gvItem.DataBind()

        gvItem.Rows(0).Cells(9).Visible = False
        gvItem.Rows(0).Cells(10).Visible = False
        If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
            dtSource.Rows.RemoveAt(0)
        End If

    End Sub

    Protected Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        Try
            If lblValue.Text = "[Value]" Then
                Throw New Exception("Stock Code must be fill in.")
            End If
            lblTotalValue.Text = CDec(lblValue.Text) * CDec(txtQuantity.Text)
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class

