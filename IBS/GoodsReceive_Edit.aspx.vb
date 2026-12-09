Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class GoodsReceive_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowsePurchaseOrder.Attributes.Add("onclick", "javascript:return OpenPopupPurchaseOrder('" & hfPurchaseOrder.ClientID & "','" & txtPurchaseOrder.ClientID & "','" & txtSupplier.ClientID & "')")
                            txtPurchaseOrder.Attributes.Add("readonly", "readonly")
                            txtSupplier.Attributes.Add("readonly", "readonly")

                            btnBrowseRack.Attributes.Add("onclick", "javascript:return OpenPopupRackWarehouse('" & hfRack.ClientID & "','" & txtRack.ClientID & "')")

                            btnWH.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseGroup('" & hfWH.ClientID & "','" & txtWH.ClientID & "')")
                            txtWH.Attributes.Add("readonly", "readonly")


                            If String.IsNullOrEmpty(Session("GoodsReceiveEdit.Code")) Then
                                Response.Redirect("GoodsReceive_View.aspx")
                            End If

                            Dim PkId As String = Session("GoodsReceiveEdit.Code")

                            Dim cGoodsReceive As New clsPurchasing
                            cGoodsReceive.Pk_MsGoodsReceive = PkId
                            If cGoodsReceive.RetrieveGoodsReceivebypk(strErrorMessage) Then
                                txtCode.Text = cGoodsReceive.GoodsReceiveCode
                                txtDate.Text = cGoodsReceive.GoodsReceiveDate.ToString("dd-MMM-yyyy")
                                hfPurchaseOrder.Value = cGoodsReceive.FkPurchaseOrderGR
                                txtPurchaseOrder.Text = cGoodsReceive.PurchaseOrderGR
                                hfRack.Value = cGoodsReceive.Rack
                                txtRack.Text = cGoodsReceive.Rackname
                                hfSupplier.Value = cGoodsReceive.FKSupplierGR
                                txtSupplier.Text = cGoodsReceive.SupplierNameGR
                                txtNOSJOrFaktur.Text = cGoodsReceive.SJFakturGR
                                txtSender.Text = cGoodsReceive.SenderGR
                                txtDescription.Text = cGoodsReceive.DescriptionGR.Replace("[newline]", Environment.NewLine)
                                hfWH.Value = cGoodsReceive.FKWarehouseGR
                                txtWH.Text = cGoodsReceive.WarehouseGR

                                Session("FkWarehouse") = hfWH.Value

                                Dim dsDataDetail As New DataTable
                                If cGoodsReceive.RetrieveGoodsReceiveDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("GoodsReceive_New.dtItem") = dsDataDetail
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

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByGoodsReceive = Session("UserPK")
                            cAuditTrail.PICDateGoodsReceive = Date.Now
                            cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionGoodsReceive = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailGoodsReceive(strErrorMessage) Then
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




    Protected Sub txtPurchaseOrder_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPurchaseOrder.TextChanged
        Try
            Dim cPurchaseOrder As New clsPurchasing
            cPurchaseOrder.Pk_MsPurchaseOrder = hfPurchaseOrder.Value

            If cPurchaseOrder.RetrievePurchaseOrderbypk(strErrorMessage) Then
                hfSupplier.Value = cPurchaseOrder.FKSupplier
            End If

            Dim dsDetail As New DataSet
            If cPurchaseOrder.RetrievePurchaseOrderDetailDataSet(dsDetail, strErrorMessage) Then
                Dim dtItem As New DataTable
                dtItem = ViewState("GoodsReceive_New.dtItem")
                dtItem.Rows.Clear()
                For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                    dtItem.Rows.Add()
                    dtItem.Rows(i).Item("FK_TrPurchaseRequestHeader") = dsDetail.Tables(0).Rows(i).Item("FK_TrPurchaseRequestHeader")
                    dtItem.Rows(i).Item("PurchaseRequestCode") = dsDetail.Tables(0).Rows(i).Item("PurchaseRequestCode")
                    dtItem.Rows(i).Item("Fk_MsPurchasePart") = dsDetail.Tables(0).Rows(i).Item("Fk_MsPurchasePart")
                    dtItem.Rows(i).Item("PurchasePartName") = dsDetail.Tables(0).Rows(i).Item("PurchasePartName")

                    dtItem.Rows(i).Item("Type") = dsDetail.Tables(0).Rows(i).Item("Type")
                    dtItem.Rows(i).Item("BrandName") = dsDetail.Tables(0).Rows(i).Item("BrandName")

                    dtItem.Rows(i).Item("Quantity") = dsDetail.Tables(0).Rows(i).Item("QuantityPO")
                    dtItem.Rows(i).Item("Remains") = dsDetail.Tables(0).Rows(i).Item("Remains")
                    dtItem.Rows(i).Item("QuantityGR") = "0"
                    dtItem.Rows(i).Item("Fk_MsUoM") = dsDetail.Tables(0).Rows(i).Item("Fk_MsUoM")
                    dtItem.Rows(i).Item("UoMCode") = dsDetail.Tables(0).Rows(i).Item("UoMCode")
                    dtItem.Rows(i).Item("isCIP") = "NON CIP" 'dsDetail.Tables(0).Rows(i).Item("QuantityPO")

                    dtItem.Rows(i).Item("RemainsEdit") = dsDetail.Tables(0).Rows(i).Item("RemainsEdit")

                Next
                ViewState("GoodsReceive_New.dtItem") = dtItem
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
            dtItem = ViewState("GoodsReceive_New.dtItem")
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
            dtItem = ViewState("GoodsReceive_New.dtItem")

            Dim txtQuantityEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")
            Dim txtReceivedEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtReceivedEdit")
            Dim txtRemainsEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtRemainsEdit")
            Dim ddlNonCIPorCIPEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlNonCIPorCIPEdit")
            Dim txtRemainsEditEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtRemainsEditEdit")


            strErrorMessage = ""
            If String.IsNullOrEmpty(txtReceivedEdit.Text) Then
                strErrorMessage += "Received Qty Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtReceivedEdit.Text) Then
                    strErrorMessage += "Received Qty Must Be Numeric Only.<br />"
                Else
                    If Convert.ToInt32(txtReceivedEdit.Text) > Convert.ToInt32(txtRemainsEditEdit.Text) Then
                        strErrorMessage += "Received Qty Must Be Less Or Same With Remaining Qty.<br />"
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            'If Convert.ToInt32(txtRemainsEdit.Text) = Convert.ToInt32(txtQuantityEdit.Text) Then
            '    txtRemainsEdit.Text = Convert.ToInt32(txtQuantityEdit.Text) - Convert.ToInt32(txtReceivedEdit.Text)
            'Else
            '    txtRemainsEdit.Text = (Convert.ToInt32(txtRemainsEdit.Text) - Convert.ToInt32(txtRemainsEdit.Text)) + (Convert.ToInt32(txtQuantityEdit.Text) - Convert.ToInt32(txtReceivedEdit.Text))
            'End If
            ''- Convert.ToInt32(txtQuantityEdit.Text)

            'If Convert.ToInt32(txtRemainsEdit.Text) < 0 Then
            '    strErrorMessage += "Quantity Received Excess. <br />"
            '    txtRemainsEdit.Text = Convert.ToInt32(txtQuantityEdit.Text)
            'End If
            'If Not String.IsNullOrEmpty(strErrorMessage) Then
            '    Throw New Exception(strErrorMessage)
            'End If

            dtItem.Rows(gvItem.EditIndex).Item("QuantityGR") = txtReceivedEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("Remains") = txtRemainsEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("isCIP") = ddlNonCIPorCIPEdit.SelectedValue

            ViewState("GoodsReceive_New.dtItem") = dtItem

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
            dtItem = ViewState("GoodsReceive_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPurchaseOrder.Text) Then
                strErrorMessage += "Purchase Order Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWH.Text) Then
                strErrorMessage += "Warehouse Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRack.Text) Then
                strErrorMessage += "Rack Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtNOSJOrFaktur.Text) Then
                strErrorMessage += "SJ Or Faktur No. Must Be Filled In.<br />"
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("GoodsReceive_New.dtItem")
            gvItem.DataSource = dtHeader


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.Pk_MsGoodsReceive = Session("GoodsReceiveEdit.Code")

            cGoodsReceive.SJFakturGR = txtNOSJOrFaktur.Text
            cGoodsReceive.SenderGR = txtSender.Text
            cGoodsReceive.DescriptionGR = txtDescription.Text
            cGoodsReceive.dtItemGR = ViewState("GoodsReceive_New.dtItem")
            cGoodsReceive.FKWarehouseGR = hfWH.Value
            cGoodsReceive.Rack = hfRack.Value
            cGoodsReceive.PICPositionGR = Session("PkPosition")
            cGoodsReceive.PICByGoodsReceive = Session("UserPK")
            cGoodsReceive.PICDateGoodsReceive = Date.Now




            If cGoodsReceive.EditGoodsReceive(strErrorMessage) Then 'And cGoodsReceive.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeGoodsReceive = "Edit"
                cAuditTrail.PICByGoodsReceive = Session("UserPK")
                cAuditTrail.PICDateGoodsReceive = Date.Now
                cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionGoodsReceive = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailGoodsReceive(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("GoodsReceive_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("GoodsReceive_View.aspx")
    End Sub
End Class