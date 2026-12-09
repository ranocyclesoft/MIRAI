Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class ProductReturn_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            Session("Fk_Supplier") = ""
                            Session("Fk_TrPurchaseOrderHeader") = ""
                            Session("CurrentURL") = ""

                            rbIsInsertAllItem.SelectedValue = "No"

                            btnBrowseSupplier.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfSupplier.ClientID & "','" & txtSupplier.ClientID & "')")
                            txtSupplier.Attributes.Add("readonly", "readonly")

                            btnBrowsePurchaseOrderHeader.Attributes.Add("onclick", "javascript:return OpenPopPurchaseOrder('" & hfPurchaseOrderHeader.ClientID & "','" & txtPurchaseOrderCode.ClientID & "')")
                            txtPurchaseOrderCode.Attributes.Add("readonly", "readonly")
                            txtDescriptionPO.Attributes.Add("readonly", "readonly")

                            btnBrowsePurchaseOrderDetail.Attributes.Add("onclick", "javascript:return OpenPopPurchasePart('" & hfPurchaseOrderDetail.ClientID & "','" & hfPurchasePart.ClientID & "','" & txtPurchasePartCode.ClientID & "', '" & txtPurchasePartName.ClientID & "','" & txtQuantity.ClientID & "')")
                            txtPurchasePartCode.Attributes.Add("readonly", "readonly")
                            txtPurchasePartName.Attributes.Add("readonly", "readonly")

                            rbIsInsertAllItem.Attributes.Add("onclick", "getValue()")


                            If String.IsNullOrEmpty(Session("ProductReturn.Pk")) Then
                                Response.Redirect("ProductReturn_View.aspx")
                            Else
                                Dim PkId As String = Session("ProductReturn.Pk")

                                Dim ProductReturn As New clsExpedisi
                                ProductReturn.Pk_TrProductReturnHeader = PkId

                                If ProductReturn.RetrieveProductReturnHeader_ByPk(strErrorMessage) Then
                                    lblProductReturnCode.Text = ProductReturn.ProductReturnCode
                                    txtProductReturnDate.Text = ProductReturn.ProductReturnDate.ToString("dd-MM-yyyy")
                                    hfSupplier.Value = ProductReturn.Fk_SupplierProdR
                                    txtSupplier.Text = ProductReturn.SupplierNameProdRH
                                    txtReturnCode.Text = ProductReturn.ReturnCodeProdR
                                    txtDescription.Text = ProductReturn.DescriptionProdRH

                                    Session("Fk_Supplier") = hfSupplier.Value
                                    Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath
                                    btnBrowsePurchaseOrderHeader.Enabled = True

                                    Dim dtDetailProductReturn As New DataTable
                                    If ProductReturn.RetrieveProductReturnDetail_ByPk(dtDetailProductReturn, strErrorMessage) Then
                                        ViewState("listGrid") = dtDetailProductReturn
                                        If dtDetailProductReturn.Rows.Count = 0 Then
                                            gvDetail.DataSource = dtDetailProductReturn
                                            gvDetail.DataBind()
                                        Else
                                            gvDetail.DataSource = dtDetailProductReturn
                                            gvDetail.DataBind()
                                        End If
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            End If
                        End If
                        Dim cAuditTrail As New clsExpedisi
                        cAuditTrail.TypeProductReturn = "Accessing Page"
                        cAuditTrail.Fk_CreatorUserProdRH = Session("UserPK")
                        cAuditTrail.CreatorDateProdRH = Date.Now
                        cAuditTrail.PageProductReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                        cAuditTrail.Description_Audit_ProdR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & lblProductReturnCode.Text
                        If Not cAuditTrail.CreateAccessTrailProductReturn(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                Next
            Else
                Response.Redirect("Default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtSupplier_TextChanged(sender As Object, e As EventArgs) Handles txtSupplier.TextChanged
        Session("Fk_Supplier") = hfSupplier.Value
        Session("CurrentURL") = HttpContext.Current.Request.Url.AbsolutePath
        rbIsInsertAllItem.SelectedValue = "No"

        btnBrowsePurchaseOrderHeader.Enabled = True

        hfPurchaseOrderHeader.Value = Nothing
        txtPurchaseOrderCode.Text = Nothing
        txtDescriptionPO.Text = Nothing
        hfPurchaseOrderDetail.Value = Nothing
        hfPurchasePart.Value = Nothing
        txtPurchasePartName.Text = Nothing
        txtPurchasePartCode.Text = Nothing
        txtQuantity.Text = Nothing
        txtDescriptionDetail.Text = Nothing

        Dim GridViewColumn As New DataTable
        GridViewColumn.Columns.Add("Fk_TrPurchaseOrderHeader")
        GridViewColumn.Columns.Add("PurchaseOrderCode")
        GridViewColumn.Columns.Add("DescriptionDetailPO")
        GridViewColumn.Columns.Add("Fk_TrPurchaseOrderDetail")
        GridViewColumn.Columns.Add("Fk_MsPurchasePart")
        GridViewColumn.Columns.Add("PurchasePartName")
        GridViewColumn.Columns.Add("PurchasePartCode")
        GridViewColumn.Columns.Add("Quantity")
        GridViewColumn.Columns.Add("DescriptionDetail")

        Dim GridViewRow As DataRow
        GridViewRow = GridViewColumn.NewRow()
        GridViewRow("Fk_TrPurchaseOrderHeader") = ""
        GridViewRow("PurchaseOrderCode") = ""
        GridViewRow("DescriptionDetailPO") = ""
        GridViewRow("Fk_TrPurchaseOrderDetail") = ""
        GridViewRow("Fk_MsPurchasePart") = ""
        GridViewRow("PurchasePartName") = ""
        GridViewRow("PurchasePartCode") = ""
        GridViewRow("Quantity") = ""
        GridViewRow("DescriptionDetail") = ""
        GridViewColumn.Rows.Add(GridViewRow)

        ViewState("listGrid") = GridViewColumn
        gvDetail.DataSource = GridViewColumn
        gvDetail.DataBind()

        If String.IsNullOrEmpty(GridViewColumn.Rows(0).Item(0).ToString) Then
            GridViewColumn.Rows.RemoveAt(0)
        End If
    End Sub

    Protected Sub txtPurchaseOrderCode_TextChanged(sender As Object, e As EventArgs) Handles txtPurchaseOrderCode.TextChanged
        Session("Fk_TrPurchaseOrderHeader") = hfPurchaseOrderHeader.Value

        Dim getDescPO As New clsPurchasing
        getDescPO.Pk_MsPurchaseOrder = hfPurchaseOrderHeader.Value
        If getDescPO.RetrievePurchaseOrderbypk(strErrorMessage) Then
            txtDescriptionPO.Text = getDescPO.DescriptionPurchaseOrder
        End If
        hfPurchaseOrderDetail.Value = Nothing
        hfPurchasePart.Value = Nothing
        txtPurchasePartName.Text = Nothing
        txtPurchasePartCode.Text = Nothing
        txtQuantity.Text = Nothing
        txtDescriptionDetail.Text = Nothing

        btnBrowsePurchaseOrderDetail.Enabled = True
    End Sub

    Protected Sub btnAddDetail_Click(sender As Object, e As EventArgs) Handles btnAddDetail.Click
        Try
            Dim IsInsertAll As String = rbIsInsertAllItem.SelectedValue

            If IsInsertAll = "" Or IsInsertAll = "No" Then
                strErrorMessage = ""
                If String.IsNullOrEmpty(txtPurchasePartName.Text) Then
                    strErrorMessage += "Purchase Part Name Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtPurchasePartCode.Text) Then
                    strErrorMessage += "Purchase Part Code Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtQuantity.Text) Then
                    strErrorMessage += "Quantity Must Be Filled In.<br />"
                End If
                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim GridViewColumn As DataTable
                GridViewColumn = ViewState("listGrid")

                For i As Integer = 0 To GridViewColumn.Rows.Count - 1
                    If hfPurchaseOrderDetail.Value = GridViewColumn.Rows(i).Item("Fk_TrPurchaseOrderDetail").ToString Then
                        Throw New Exception("Part Already Selected.")
                    End If
                Next

                Dim GridViewRow As DataRow
                GridViewRow = GridViewColumn.NewRow()
                GridViewRow("Fk_TrPurchaseOrderHeader") = hfPurchaseOrderHeader.Value
                GridViewRow("PurchaseOrderCode") = txtPurchaseOrderCode.Text
                GridViewRow("DescriptionDetailPO") = txtDescriptionPO.Text
                GridViewRow("Fk_TrPurchaseOrderDetail") = hfPurchaseOrderDetail.Value
                GridViewRow("Fk_MsPurchasePart") = hfPurchasePart.Value
                GridViewRow("PurchasePartName") = txtPurchasePartName.Text
                GridViewRow("PurchasePartCode") = txtPurchasePartCode.Text
                GridViewRow("Quantity") = txtQuantity.Text
                GridViewRow("DescriptionDetail") = txtDescriptionDetail.Text
                GridViewColumn.Rows.Add(GridViewRow)

                hfPurchaseOrderHeader.Value = Nothing
                txtPurchaseOrderCode.Text = Nothing
                txtDescriptionPO.Text = Nothing
                hfPurchaseOrderDetail.Value = Nothing
                hfPurchasePart.Value = Nothing
                txtPurchasePartName.Text = Nothing
                txtPurchasePartCode.Text = Nothing
                txtQuantity.Text = Nothing
                txtDescriptionDetail.Text = Nothing

                If String.IsNullOrEmpty(GridViewColumn.Rows(0).Item(0).ToString) Then
                    GridViewColumn.Rows.RemoveAt(0)
                End If

                ViewState("listGrid") = GridViewColumn
                gvDetail.DataSource = GridViewColumn
                gvDetail.DataBind()
            Else
                strErrorMessage = ""
                If String.IsNullOrEmpty(txtPurchaseOrderCode.Text) Then
                    strErrorMessage += "Purchase Code Must Be Filled In.<br />"
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim ProductReturn As New clsExpedisi
                Dim GridView As DataSet = New DataSet()
                ProductReturn.Fk_TrPurchaseOrderHeader = hfPurchaseOrderHeader.Value
                If ProductReturn.RetrievePODetailForGridProductReturn(GridView, strErrorMessage) Then
                    For Each row As DataRow In GridView.Tables(0).Rows
                        Dim GridViewColumn As DataTable
                        GridViewColumn = ViewState("listGrid")


                        Dim GridViewRow As DataRow
                        GridViewRow = GridViewColumn.NewRow()
                        GridViewRow("Fk_TrPurchaseOrderHeader") = row("Fk_TrPurchaseOrderHeader").ToString()
                        GridViewRow("PurchaseOrderCode") = row("PurchaseOrderCode").ToString()
                        GridViewRow("DescriptionDetailPO") = row("DescriptionDetailPO").ToString()
                        GridViewRow("Fk_TrPurchaseOrderDetail") = row("Fk_TrPurchaseOrderDetail").ToString()
                        GridViewRow("Fk_MsPurchasePart") = row("Fk_MsPurchasePart").ToString()
                        GridViewRow("PurchasePartName") = row("PurchasePartName").ToString()
                        GridViewRow("PurchasePartCode") = row("PurchasePartCode").ToString()
                        GridViewRow("Quantity") = 0
                        GridViewRow("DescriptionDetail") = row("DescriptionDetail").ToString()

                        For i As Integer = 0 To GridViewColumn.Rows.Count - 1
                            If GridViewRow("Fk_TrPurchaseOrderDetail") = GridViewColumn.Rows(i).Item("Fk_TrPurchaseOrderDetail").ToString Then
                                rbIsInsertAllItem.SelectedValue = "No"
                                Throw New Exception("Part Already Selected.")
                            End If
                        Next

                        GridViewColumn.Rows.Add(GridViewRow)

                        hfPurchaseOrderHeader.Value = Nothing
                        txtPurchaseOrderCode.Text = Nothing
                        txtDescriptionPO.Text = Nothing
                        hfPurchaseOrderDetail.Value = Nothing
                        hfPurchasePart.Value = Nothing
                        txtPurchasePartName.Text = Nothing
                        txtPurchasePartCode.Text = Nothing
                        txtQuantity.Text = Nothing
                        txtDescriptionDetail.Text = Nothing

                        If String.IsNullOrEmpty(GridViewColumn.Rows(0).Item(0).ToString) Then
                            GridViewColumn.Rows.RemoveAt(0)
                        End If

                        ViewState("listGrid") = GridViewColumn
                        gvDetail.DataSource = GridViewColumn
                        gvDetail.DataBind()
                    Next
                End If
            End If

            rbIsInsertAllItem.SelectedValue = "No"
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDetail_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvDetail.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("listGrid")
            gvDetail.DataSource = dtItem
            gvDetail.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDetail_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dataColumnGrid As New DataTable
            dataColumnGrid = ViewState("listGrid")
            Dim txtQuantityEdit As TextBox = gvDetail.Rows(gvDetail.EditIndex).FindControl("txtQuantityEdit")
            Dim txtDescriptionDetailEdit As TextBox = gvDetail.Rows(gvDetail.EditIndex).FindControl("txtDescriptionDetailEdit")


            dataColumnGrid.Rows(gvDetail.EditIndex).Item("Quantity") = txtQuantityEdit.Text
            dataColumnGrid.Rows(gvDetail.EditIndex).Item("DescriptionDetail") = txtDescriptionDetailEdit.Text

            gvDetail.EditIndex = -1
            gvDetail.DataSource = dataColumnGrid
            gvDetail.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvDetail_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvDetail.EditIndex = -1
            Dim dataColumnGrid As New DataTable
            gvDetail = ViewState("listGrid")
            gvDetail.DataSource = dataColumnGrid
            gvDetail.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            If String.IsNullOrEmpty(txtProductReturnDate.Text) Then
                strErrorMessage += "Product Return Date Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtReturnCode.Text) Then
                strErrorMessage += "Return Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSupplier.Text) Then
                strErrorMessage += "Supplier Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If



            Dim EditProductReturn As New clsExpedisi
            EditProductReturn.Pk_TrProductReturnHeader = Session("ProductReturn.Pk")
            EditProductReturn.ProductReturnCode = lblProductReturnCode.Text
            EditProductReturn.ProductReturnDate = txtProductReturnDate.Text
            EditProductReturn.ReturnCodeProdR = txtReturnCode.Text
            EditProductReturn.Fk_SupplierProdR = hfSupplier.Value
            EditProductReturn.DescriptionProdRH = txtDescription.Text.Replace(Environment.NewLine, "[newline]")

            EditProductReturn.Fk_EditorUserProdRH = Session("UserPK")
            EditProductReturn.LastEditorDateProdRH = Date.Now
            EditProductReturn.EditorPositionProdRH = Session("PKPosition")
            EditProductReturn.dtDetailProductReturn = ViewState("listGrid")


            If EditProductReturn.EditProductReturn(strErrorMessage) Then
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeProductReturn = "Edit"
                cAuditTrail.Fk_CreatorUserProdRH = Session("UserPK")
                cAuditTrail.CreatorDateProdRH = Date.Now
                cAuditTrail.PageProductReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.Description_Audit_ProdR = "Edit Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & lblProductReturnCode.Text
                If Not cAuditTrail.CreateActionTrailProductReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            Response.Redirect("ProductReturn_View.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("ProductReturn_View.aspx")
    End Sub
End Class