'DM
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class MutationOut_Edit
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

                            btnBrowseStockCode.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseMutationOut('" & hfStockCode.ClientID & "','" & txtStockCode.ClientID & "','" & txtStockName.ClientID & "','" & lblStockQuantity.ClientID & "','" & lblUOM.ClientID & "','" & lblValue.ClientID & "','" & txtDensity.ClientID & "')")
                            txtStockCode.Attributes.Add("readonly", "readonly")
                            txtStockName.Attributes.Add("readonly", "readonly")

                            btnBrowseRack.Attributes.Add("onclick", "javascript:return OpenPopupRackWarehouse('" & hfRack.ClientID & "','" & txtRack.ClientID & "')")
                            txtRack.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("MutationOutEdit.Code").ToString) Then
                                Response.Redirect("MutationOut_View.aspx")
                            End If

                            Dim PkId As String = Session("MutationOutEdit.Code")

                            Dim cMutationInOut As New ClsMutationInOut
                            cMutationInOut.Pk_TrMutationInOutHeader = PkId
                            If cMutationInOut.RetrieveMutationInOutByPk(dsData, strErrorMessage) Then
                                lblMutationInOutCode.Text = cMutationInOut.MutationInOutCode
                                lblDate.Text = cMutationInOut.MutationInOutDate.ToString("dd-MMM-yyyy")
                                hfPlantName.Value = cMutationInOut.Fk_MsPlant
                                txtPlantName.Text = cMutationInOut.PlantName
                                hfSourceWarehouse.Value = cMutationInOut.Fk_MsSourceWarehouse
                                lblSourceWarehouse.Text = cMutationInOut.SourceWarehouse
                                hfDestinationWarehouse.Value = cMutationInOut.Fk_MsDestinationWarehouse
                                lblDestinationWarehouse.Text = cMutationInOut.DestinationWarehouse
                                hfRack.Value = cMutationInOut.Fk_MsRack
                                txtRack.Text = cMutationInOut.RackName
                                txtDescription.Text = cMutationInOut.MutationInOutDescription

                                Session("PKWH") = hfSourceWarehouse.Value
                                Session("FkWarehouse") = hfDestinationWarehouse.Value
                                Session("PKPlant") = hfPlantName.Value
                                Session("Plant") = txtPlantName.Text

                                Dim dsMutationInOut As New DataSet
                                If cMutationInOut.RetrieveMutationInOutDetail(dsMutationInOut, strErrorMessage) Then
                                    ViewState("MutationInOutDetail") = ""
                                    Dim dtMutationInOut As DataTable = dsMutationInOut.Tables(0)
                                    ViewState("MutationInOutDetail") = dtMutationInOut
                                    If dtMutationInOut.Rows.Count = 0 Then
                                        dtMutationInOut.Rows.Add()
                                        gvItem.DataSource = dtMutationInOut
                                        gvItem.DataBind()
                                        gvItem.Rows(0).Cells(9).Visible = False
                                        gvItem.Rows(0).Cells(10).Visible = False
                                    Else
                                        gvItem.DataSource = dtMutationInOut
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New ClsMutationInOut
                                cAuditTrail.PICByMutationInOut = Session("UserPK")
                                cAuditTrail.PICDateMutationInOut = Date.Now
                                cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                                cAuditTrail.DescriptionMutationInOut = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailMutationInOut(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If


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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtRack.Text) Then
                strErrorMessage += "Rack Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMutationInOut As New ClsMutationInOut
            cMutationInOut.Pk_TrMutationInOutHeader = Session("MutationOutEdit.Code")
            cMutationInOut.Fk_MsPlant = hfPlantName.Value
            cMutationInOut.Fk_MsSourceWarehouse = hfSourceWarehouse.Value
            cMutationInOut.Fk_MsDestinationWarehouse = hfDestinationWarehouse.Value
            cMutationInOut.Fk_MsRack = hfRack.Value
            cMutationInOut.MutationInOutDescription = txtDescription.Text
            cMutationInOut.dtMutationInOut = ViewState("MutationInOutDetail")
            cMutationInOut.PICByPositionMutationInOut = Session("PkPosition")
            cMutationInOut.PICByMutationInOut = Session("UserPK")
            cMutationInOut.PICDateMutationInOut = Date.Now
            If cMutationInOut.EditMutationInOut(strErrorMessage) Then
                Dim cAuditTrail As New ClsMutationInOut
                cAuditTrail.TypeMutationInOut = "Edit"
                cAuditTrail.PICByMutationInOut = Session("UserPK")
                cAuditTrail.PICDateMutationInOut = Date.Now
                cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionMutationInOut = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cMutationInOut.MutationInOutCode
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
                                    If dtHeader.Rows(i).Item("UomName").ToString = lblUOM.Text Then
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
            dr("UomName") = lblUOM.Text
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
                        lblUOM.Text = dtHeader.Rows(i).Item("UomName")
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
                dr("UomName") = ""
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

    Protected Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        lblTotalValue.Text = CDec(lblValue.Text) * CDec(txtQuantity.Text)
    End Sub
End Class