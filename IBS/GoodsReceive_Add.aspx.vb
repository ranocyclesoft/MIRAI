Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class GoodsReceive_Add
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
                            btnBrowsePurchaseOrder.Attributes.Add("onclick", "javascript:return OpenPopupPurchaseOrder('" & hfPurchaseOrder.ClientID & "','" & txtPurchaseOrder.ClientID & "','" & txtSupplier.ClientID & "')")
                            txtPurchaseOrder.Attributes.Add("readonly", "readonly")
                            txtSupplier.Attributes.Add("readonly", "readonly")

                            btnWH.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseSparePart('" & hfWH.ClientID & "','" & txtWH.ClientID & "')")
                            txtWH.Attributes.Add("readonly", "readonly")

                            btnBrowseRack.Attributes.Add("onclick", "javascript:return OpenPopupRackWarehouse('" & hfRack.ClientID & "','" & txtRack.ClientID & "')")
                            txtRack.Attributes.Add("readonly", "readonly")

                            txtDate.Text = Format(Date.Now, "dd-MMM-yyyy")

                            ViewState("GoodsReceive_New.dtItem") = ""
                            Dim dtItem As New DataTable

                            dtItem.Columns.Add("FK_TrPurchaseRequestHeader")
                            dtItem.Columns.Add("PurchaseRequestCode")

                            dtItem.Columns.Add("Fk_MsPurchasePart")
                            dtItem.Columns.Add("PurchasePartName")

                            dtItem.Columns.Add("Type")
                            dtItem.Columns.Add("BrandName")

                            dtItem.Columns.Add("Quantity")
                            dtItem.Columns.Add("isCIP")

                            dtItem.Columns.Add("Remains")
                            dtItem.Columns.Add("QuantityGR")
                            dtItem.Columns.Add("Fk_MsUoM")
                            dtItem.Columns.Add("UoMCode")


                            ViewState("GoodsReceive_New.dtItem") = dtItem
                            dtItem.Rows.Add()
                            gvItem.DataSource = dtItem
                            gvItem.DataBind()
                            gvItem.Rows(0).Cells(10).Visible = False

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByGoodsReceive = Session("UserPK")
                            cAuditTrail.PICDateGoodsReceive = Date.Now
                            cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("GoodsReceive_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPurchaseOrder.Text) Then
                strErrorMessage += "No Purchase Order Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtWH.Text) Then
                strErrorMessage += "No Warehouse Selected.<br />"
            End If

            'If String.IsNullOrEmpty(txtShipping.Text) Then
            '    strErrorMessage += "No Shipping Selected.<br />"
            'End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
            'Dim TotalItemReceive As Integer = 0
            'For i As Integer = 0 To gvItem.Rows.Count - 1
            '    TotalItemReceive += Convert.ToInt32(gvItem.Rows(i).Cells(6).Text)
            'Next

            'End If
            Dim isAllReceived As Boolean = True
            Dim dtItem As DataTable = ViewState("GoodsReceive_New.dtItem")
            Dim TotalItemReceive As Double = 0
            For i As Integer = 0 To dtItem.Rows.Count - 1
                'If dtItem.Rows(i).Item("Remains").ToString <> dtItem.Rows(i).Item("QuantityGR").ToString Then
                If Not dtItem.Rows(i).Item("Remains").ToString = "0" Then
                    isAllReceived = False
                End If
                TotalItemReceive += Convert.ToDouble(dtItem.Rows(i).Item("QuantityGR").ToString)
            Next
            If TotalItemReceive = 0 Or String.IsNullOrEmpty(TotalItemReceive) Then
                strErrorMessage += "Received Qty Item Must Be Filled In. <br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cGoodsReceive As New clsPurchasing

            Dim cCounter As New ClsCounter

            Dim strCode As String

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Goods Receive"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Goods Receive"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            cGoodsReceive.GoodsReceiveCode = strCode '"PRC" & Year(Date.Now).ToString("0000") & Month(Date.Now).ToString("00") & Day(Date.Now).ToString("00") & strCode
            cGoodsReceive.FkPurchaseOrderGR = hfPurchaseOrder.Value
            cGoodsReceive.FkSupplierGR = hfSupplier.Value
            cGoodsReceive.SJFakturGR = txtNOSJOrFaktur.Text
            cGoodsReceive.DescriptionGR = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cGoodsReceive.SenderGR = txtSender.Text
            cGoodsReceive.dtItemGR = dtItem
            cGoodsReceive.FKWarehouseGR = hfWH.Value
            cGoodsReceive.Rack = CDec(IIf(hfRack.Value = "", "0", hfRack.Value))

            cGoodsReceive.PICPositionGR = Session("PkPosition")
            cGoodsReceive.PICByGoodsReceive = Session("UserPK")
            cGoodsReceive.PICDateGoodsReceive = Date.Now

            If cGoodsReceive.CreateGoodsReceive(strErrorMessage) Then


                If Session("Plant") = "Bitung" Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Goods Receive' and Fk_Plant = 1 "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()

                    con2.Close()
                End If
                If Session("Plant") = "Karawang" Then
                    Dim constr3 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con3 As New SqlConnection(constr3)
                    Dim cmd3 As New SqlCommand
                    con3.Open()
                    cmd3.CommandType = CommandType.Text
                    cmd3.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Goods Receive' and Fk_Plant = 2 "
                    cmd3.Connection = con3
                    cmd3.ExecuteNonQuery()

                    con3.Close()
                End If


                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeGoodsReceive = "Create New"
                cAuditTrail.PICByGoodsReceive = Session("UserPK")
                cAuditTrail.PICDateGoodsReceive = Date.Now
                cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionGoodsReceive = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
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


            strErrorMessage = ""
            If String.IsNullOrEmpty(txtReceivedEdit.Text) Then
                strErrorMessage += "Received Qty Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtReceivedEdit.Text) Then
                    strErrorMessage += "Received Qty Must Be Numeric Only.<br />"
                Else
                    If Convert.ToInt32(txtReceivedEdit.Text) > Convert.ToInt32(txtQuantityEdit.Text) Then
                        strErrorMessage += "Received Qty Must Be Less Or Same With Qty Ordered.<br />"
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If Convert.ToInt32(txtRemainsEdit.Text) = Convert.ToInt32(txtQuantityEdit.Text) Then
                txtRemainsEdit.Text = Convert.ToInt32(txtQuantityEdit.Text) - Convert.ToInt32(txtReceivedEdit.Text)
            Else
                txtRemainsEdit.Text = Convert.ToInt32(txtRemainsEdit.Text) - Convert.ToInt32(txtReceivedEdit.Text)
            End If
            '- Convert.ToInt32(txtQuantityEdit.Text)

            If Convert.ToInt32(txtRemainsEdit.Text) < 0 Then
                strErrorMessage += "Quantity Received Excess. <br />"
                txtRemainsEdit.Text = Convert.ToInt32(txtQuantityEdit.Text)
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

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

    Protected Sub txtWH_TextChanged(sender As Object, e As EventArgs) Handles txtWH.TextChanged
        Session("FkWarehouse") = hfWH.Value
    End Sub
End Class

