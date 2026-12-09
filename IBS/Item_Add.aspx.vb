Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class Item_New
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

                            btnBrowseItemType.Attributes.Add("onclick", "javascript:return OpenPopupItemTypeforItem('" & hfItemType.ClientID & "','" & txtItemType.ClientID & "')")
                            txtItemType.Attributes.Add("readonly", "readonly")

                            btnBrowseUOMItemParent.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUOMItemParent.ClientID & "','" & txtUOMItemParent.ClientID & "')")
                            txtUOMItemParent.Attributes.Add("readonly", "readonly")

                            BtnBrowseUomWeight.Attributes.Add("onclick", "javascript:return OpenPopupUOMWeight('" & hfUomWeight.ClientID & "','" & txtUomWeight.ClientID & "')")
                            txtUomWeight.Attributes.Add("readonly", "readonly")

                            btnBrowseUomSize.Attributes.Add("onclick", "javascript:return OpenPopupUOMSize('" & hfUomSize.ClientID & "','" & txtUomSize.ClientID & "')")
                            txtUomSize.Attributes.Add("readonly", "readonly")

                            btnBrowseColor.Attributes.Add("onclick", "javascript:return OpenPopupColor('" & hfColor.ClientID & "','" & txtColor.ClientID & "')")
                            txtColor.Attributes.Add("readonly", "readonly")

                            btnBrowseUomVolume.Attributes.Add("onclick", "javascript:return OpenPopupUOMVolume('" & hfUomVolume.ClientID & "','" & txtUomVolume.ClientID & "')")
                            txtUomVolume.Attributes.Add("readonly", "readonly")

                            btnBrowsePackaging.Attributes.Add("onclick", "javascript:return OpenPopupPackagingName('" & hfPackaging.ClientID & "','" & txtPackaging.ClientID & "')")
                            txtPackaging.Attributes.Add("readonly", "readonly")

                            btnBrowseMaterialName.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePartMaterial('" & hfMaterialName.ClientID & "','" & hfMaterialCode.ClientID & "','" & txtMaterialName.ClientID & "')")
                            txtMaterialName.Attributes.Add("readonly", "readonly")

                            btnBrowsePurchasePartName.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePartName('" & hfPurchasePart.ClientID & "','" & txtPurchasePartName.ClientID & "')")
                            txtPurchasePartName.Attributes.Add("readonly", "readonly")

                            btnBrowseUomQuantityPurchasePart.Attributes.Add("onclick", "javascript:return OpenPopupUOMPurchasePart('" & hfUomQuantityPurchasePart.ClientID & "','" & txtUomQuantityPurchasePart.ClientID & "')")
                            txtUomQuantityPurchasePart.Attributes.Add("readonly", "readonly")

                            btnBrowseProcessCost.Attributes.Add("onclick", "javascript:return OpenPopupProcessCost('" & hfProcessCost.ClientID & "','" & txtProcessCost.ClientID & "')")
                            txtProcessCost.Attributes.Add("readonly", "readonly")

                            btnBrowseFGChildCode.Attributes.Add("onclick", "javascript:return OpenPopupItemChild('" & hfFGChildCode.ClientID & "','" & txtFGChildCode.ClientID & "')")
                            txtFGChildCode.Attributes.Add("readonly", "readonly")

                            If rdbType.SelectedValue = "Child" Then
                                PartNumber.Visible = False
                                Size.Visible = False
                                Color.Visible = False
                                Packaging.Visible = False
                                FGChildPart.Visible = False
                            ElseIf rdbType.SelectedValue = "Parent" Then
                                PartNumber.Visible = True
                                Size.Visible = True
                                Color.Visible = True
                                Packaging.Visible = True
                                FGChildPart.Visible = True
                            End If

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByItem = Session("UserPK")
                            cAuditTrail.PICDateItem = Date.Now
                            cAuditTrail.PageItem = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionItem = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailItem(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("Fk_MsFGChild")
                            dtSource.Columns.Add("ItemChildCode")
                            dtSource.Columns.Add("ItemChildName")
                            dtSource.Columns.Add("FGChildWeight")
                            dtSource.Columns.Add("UOMFGChildWeight")
                            dtSource.Columns.Add("FGChildDensity")
                            dtSource.Columns.Add("FGChildQuantity")


                            Dim dr As DataRow
                            dr = dtSource.NewRow()
                            dr("Fk_MsFGChild") = ""
                            dr("ItemChildCode") = ""
                            dr("ItemChildName") = ""
                            dr("FGChildWeight") = ""
                            dr("UOMFGChildWeight") = ""
                            dr("FGChildDensity") = ""
                            dr("FGChildQuantity") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("ItemChild") = dtSource

                            gvItem.DataSource = dtSource
                            gvItem.DataBind()

                            gvItem.Rows(0).Cells(7).Visible = False
                            gvItem.Rows(0).Cells(8).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If


                            Dim dtMaterial As DataTable = New DataTable()
                            dtMaterial.Columns.Add("Fk_MsMaterial")
                            dtMaterial.Columns.Add("MaterialName")
                            dtMaterial.Columns.Add("Density")
                            dtMaterial.Columns.Add("CycleTime")

                            Dim drMaterial As DataRow
                            drMaterial = dtMaterial.NewRow()
                            drMaterial("Fk_MsMaterial") = ""
                            drMaterial("MaterialName") = ""
                            drMaterial("Density") = ""
                            drMaterial("CycleTime") = ""
                            dtMaterial.Rows.Add(drMaterial)

                            ViewState("ItemMaterial") = dtMaterial

                            gvMaterial.DataSource = dtMaterial
                            gvMaterial.DataBind()

                            gvMaterial.Rows(0).Cells(4).Visible = False
                            gvMaterial.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtMaterial.Rows(0).Item(0).ToString) Then
                                dtMaterial.Rows.RemoveAt(0)
                            End If


                            'PurchasePart
                            Dim dtPurchasePart As DataTable = New DataTable()
                            dtPurchasePart.Columns.Add("Fk_MsPurchasePart")
                            dtPurchasePart.Columns.Add("PurchasePartName")
                            dtPurchasePart.Columns.Add("Value")
                            dtPurchasePart.Columns.Add("Fk_UomValue")
                            dtPurchasePart.Columns.Add("UomValue")

                            Dim drPurchasePart As DataRow
                            drPurchasePart = dtPurchasePart.NewRow()
                            drPurchasePart("Fk_MsPurchasePart") = ""
                            drPurchasePart("PurchasePartName") = ""
                            drPurchasePart("Value") = ""
                            drPurchasePart("Fk_UomValue") = ""
                            drPurchasePart("UomValue") = ""
                            dtPurchasePart.Rows.Add(drPurchasePart)

                            ViewState("ItemPurchasePart") = dtPurchasePart

                            gvPurchasePart.DataSource = dtPurchasePart
                            gvPurchasePart.DataBind()

                            gvPurchasePart.Rows(0).Cells(4).Visible = False
                            gvPurchasePart.Rows(0).Cells(5).Visible = False
                            If String.IsNullOrEmpty(dtPurchasePart.Rows(0).Item(0).ToString) Then
                                dtPurchasePart.Rows.RemoveAt(0)
                            End If

                            'ProcessCost
                            Dim dtProcessCost As DataTable = New DataTable()
                            dtProcessCost.Columns.Add("Fk_MsProcessCost")
                            dtProcessCost.Columns.Add("ProcessCostName")
                            dtProcessCost.Columns.Add("CycleTime")

                            Dim drProcessCost As DataRow
                            drProcessCost = dtProcessCost.NewRow()
                            drProcessCost("Fk_MsProcessCost") = ""
                            drProcessCost("ProcessCostName") = ""
                            drProcessCost("CycleTime") = ""
                            dtProcessCost.Rows.Add(drProcessCost)

                            ViewState("ItemProcessCost") = dtProcessCost

                            gvProcessCost.DataSource = dtProcessCost
                            gvProcessCost.DataBind()

                            gvProcessCost.Rows(0).Cells(3).Visible = False
                            gvProcessCost.Rows(0).Cells(4).Visible = False
                            If String.IsNullOrEmpty(dtProcessCost.Rows(0).Item(0).ToString) Then
                                dtProcessCost.Rows.RemoveAt(0)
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
        Response.Redirect("Item_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter

            strErrorMessage = ""

            If String.IsNullOrEmpty(txtItemParentName.Text) Then
                strErrorMessage += "Item Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUOMItemParent.Text) Then
                strErrorMessage += "UOM Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfItemType.Value) Then
                strErrorMessage += "Item Category Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWeight.Text) Then
                strErrorMessage += "Weight Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUomWeight.Text) Then
                strErrorMessage += "UOM Weight Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtDensity.Text) Then
                strErrorMessage += "Density Must Be Filled In.<br />"
            End If

            If rdbType.SelectedValue = "Parent" Then
                If String.IsNullOrEmpty(txtSizeLength.Text) Then
                    strErrorMessage += "Size Length Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtSizeWidth.Text) Then
                    strErrorMessage += "Size Width Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtSizeHeight.Text) Then
                    strErrorMessage += "Size Height Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtUomSize.Text) Then
                    strErrorMessage += "UOM Size Must Be Selected .<br />"
                End If
                If String.IsNullOrEmpty(txtColor.Text) Then
                    strErrorMessage += "Color Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(TxtVolume.Text) Then
                    strErrorMessage += "Volume Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtUomVolume.Text) Then
                    strErrorMessage += "UOM Volume Must Be Selected .<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim strCode As String

            If txtItemType.Text = "EPS Box" Then
                cCounter.ModuleCounter = "Item EPS Box"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPS Helm" Then
                cCounter.ModuleCounter = "Item EPS Helm"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPS Support" Then
                cCounter.ModuleCounter = "Item EPS Support"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPS Part" Then
                cCounter.ModuleCounter = "Item EPS Part"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPS Block" Then
                cCounter.ModuleCounter = "Item EPS Block"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPS Craft" Then
                cCounter.ModuleCounter = "Item EPS Craft"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPS Beads" Then
                cCounter.ModuleCounter = "Item EPS Beads"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Box" Then
                cCounter.ModuleCounter = "Item EPP Box"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Helm" Then
                cCounter.ModuleCounter = "Item EPP Helm"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Support" Then
                cCounter.ModuleCounter = "Item EPP Support"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Part" Then
                cCounter.ModuleCounter = "Item EPP Part"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Block" Then
                cCounter.ModuleCounter = "Item EPP Block"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Craft" Then
                cCounter.ModuleCounter = "Item EPP Craft"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "EPP Beads" Then
                cCounter.ModuleCounter = "Item EPP Beads"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "Item Recycle" Then
                cCounter.ModuleCounter = "Item Recycle"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "Item Waste" Then
                cCounter.ModuleCounter = "Item Waste"
                cCounter.FkPlant = "0"
            End If
            If txtItemType.Text = "Raw Material" Then
                cCounter.ModuleCounter = "Raw Material"
                cCounter.FkPlant = "0"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cItem As New ClsNPD
            cItem.ItemType = rdbType.SelectedValue
            cItem.ItemParentCode = strCode
            cItem.ItemParentName = txtItemParentName.Text
            cItem.Fk_UomItemParent = hfUOMItemParent.Value
            cItem.Fk_MsItemCategory = hfItemType.Value

            If rdbType.SelectedValue = "Child" Then
                cItem.PartNumber = ""
                cItem.Weight = FormatNumber(txtWeight.Text, 2)
                cItem.Fk_UomWeight = hfUomWeight.Value
                cItem.SizeLength = 0
                cItem.SizeWidth = 0
                cItem.SizeHeight = 0
                cItem.Fk_UomSize = 0
                cItem.Density = txtDensity.Text
                cItem.Fk_MsColorItem = 0
                cItem.Volume = FormatNumber(TxtVolume.Text, 2)
                cItem.Fk_UomVolume = hfUomVolume.Value
                cItem.Fk_MsPackagingItem = 0
                cItem.StatusProject = ddlStatusProject.SelectedValue
                cItem.FGChildPart = "No Child Part"
            ElseIf rdbType.SelectedValue = "Parent" Then
                If txtPartNumber.Text <> "" Then
                    cItem.PartNumber = txtPartNumber.Text
                Else
                    cItem.PartNumber = ""
                End If
                cItem.Weight = FormatNumber(txtWeight.Text, 2)
                cItem.Fk_UomWeight = hfUomWeight.Value
                cItem.SizeLength = FormatNumber(txtSizeLength.Text, 2)
                cItem.SizeWidth = FormatNumber(txtSizeWidth.Text, 2)
                cItem.SizeHeight = FormatNumber(txtSizeHeight.Text, 2)
                cItem.Fk_UomSize = hfUomSize.Value
                cItem.Density = txtDensity.Text
                cItem.Fk_MsColorItem = hfColor.Value
                cItem.Volume = FormatNumber(TxtVolume.Text, 2)
                cItem.Fk_UomVolume = hfUomVolume.Value
                If txtPackaging.Text = "" Then
                    cItem.Fk_MsPackagingItem = 0
                Else
                    cItem.Fk_MsPackagingItem = hfPackaging.Value
                End If
                cItem.StatusProject = ddlStatusProject.SelectedValue
                cItem.FGChildPart = rdbFGChildPart.SelectedValue
            End If

            cItem.dtItemChild = ViewState("ItemChild")
            cItem.dtItemMaterial = ViewState("ItemMaterial")
            cItem.dtItemPurchasePart = ViewState("ItemPurchasePart")
            cItem.dtItemProcessCost = ViewState("ItemProcessCost")
            cItem.PICByItem = Session("UserPK")
            cItem.PICDateItem = Date.Now
            If cItem.CreateItem(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text

                If txtItemType.Text = "EPS Box" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Box' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPS Helm" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Helm' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPS Support" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Support' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPS Part" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Part' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPS Block" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Block' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPS Craft" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Craft' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPS Beads" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPS Beads' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Box" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Box' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Helm" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Helm' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Support" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Support' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Part" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Part' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Block" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Block' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Craft" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Craft' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "EPP Beads" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item EPP Beads' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "Item Recycle" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item Recycle' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "Item Waste" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Item Waste' and Fk_Plant = 0 "
                ElseIf txtItemType.Text = "Raw Material" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Raw Material' and Fk_Plant = 0 "
                End If

                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeItem = "Create New"
                cAuditTrail.PICByItem = Session("UserPK")
                cAuditTrail.PICDateItem = Date.Now
                cAuditTrail.PageItem = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionItem = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cItem.ItemParentCode
                If Not cAuditTrail.CreateActionTrailItem(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Item_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnAddItemDetail_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddItemDetail.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtFGChildCode.Text) Then
                strErrorMessage += "FG Child Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFGChildQuantity.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("ItemChild")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_MsFGChild").ToString = hfFGChildCode.Value Then
                    If dtHeader.Rows(i).Item("ItemChildCode").ToString = txtFGChildCode.Text Then
                        If dtHeader.Rows(i).Item("ItemChildName").ToString = lblFGChildName.Text Then
                            If dtHeader.Rows(i).Item("FGChildWeight").ToString = lblFGChildWeight.Text Then
                                If dtHeader.Rows(i).Item("UOMFGChildWeight").ToString = lblUOMFGChildWeight.Text Then
                                    If dtHeader.Rows(i).Item("FGChildDensity").ToString = lblFGChildDensity.Text Then
                                        If dtHeader.Rows(i).Item("FGChildQuantity").ToString = txtFGChildQuantity.Text Then
                                            Throw New Exception(strErrorMessage)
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
            dr("Fk_MsFGChild") = hfFGChildCode.Value
            dr("ItemChildCode") = txtFGChildCode.Text
            dr("ItemChildName") = lblFGChildName.Text
            dr("FGChildWeight") = lblFGChildWeight.Text
            dr("UOMFGChildWeight") = lblUOMFGChildWeight.Text
            dr("FGChildDensity") = lblFGChildDensity.Text
            dr("FGChildQuantity") = txtFGChildQuantity.Text
            dtHeader.Rows.Add(dr)

            hfFGChildCode.Value = ""
            txtFGChildCode.Text = ""
            lblFGChildName.Text = "[FG Child Name]"
            lblFGChildWeight.Text = 0
            lblUOMFGChildWeight.Text = 0
            lblUOMFGChildWeight.Text = "[UOM Weight]"
            lblFGChildDensity.Text = 0
            txtFGChildQuantity.Text = 0

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("ItemChild") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            MaintainScrollPositionOnPostBack = True

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            MaintainScrollPositionOnPostBack = False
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
            dtHeader = ViewState("ItemChild")
            Dim FkFGChild As String = dtHeader.Rows(e.RowIndex).Item("Fk_MsFGChild")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("ItemChild") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            Else
                ViewState("ItemChild") = dtHeader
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
            dtHeader = ViewState("ItemChild")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfItemChild")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("ItemChildName")
            Dim RefNo3 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("FGChildWeight")
            Dim RefNo4 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("UOMFGChildWeight")
            Dim RefNo5 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("FGChildDensity")
            Dim RefNo6 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("FGChildQuantity")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsFGChild") = RefNo1.Value) And (dtHeader.Rows(i).Item("ItemChildName") = RefNo2.Text) And (dtHeader.Rows(i).Item("FGChildWeight") = RefNo3.Text) And (dtHeader.Rows(i).Item("UOMFGChildWeight") = RefNo4.Text) And (dtHeader.Rows(i).Item("FGChildDensity") = RefNo5.Text) And (dtHeader.Rows(i).Item("FGChildQuantity") = RefNo6.Text) Then
                        hfFGChildCode.Value = dtHeader.Rows(i).Item("Fk_MsFGChild")
                        txtFGChildCode.Text = dtHeader.Rows(i).Item("ItemChildCode")
                        lblFGChildName.Text = dtHeader.Rows(i).Item("ItemChildName")
                        lblFGChildWeight.Text = dtHeader.Rows(i).Item("FGChildWeight")
                        lblUOMFGChildWeight.Text = dtHeader.Rows(i).Item("UOMFGChildWeight")
                        lblFGChildDensity.Text = dtHeader.Rows(i).Item("FGChildDensity")
                        txtFGChildQuantity.Text = dtHeader.Rows(i).Item("FGChildQuantity")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_MsFGChild") = ""
                dr("ItemChildCode") = ""
                dr("ItemChildName") = ""
                dr("FGChildWeight") = ""
                dr("UOMFGChildWeight") = ""
                dr("FGChildDensity") = ""
                dr("FGChildQuantity") = ""

                dtHeader.Rows.Add(dr)

                ViewState("ItemChild") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            Else
                ViewState("ItemChild") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub rdbFGChildPart_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbFGChildPart.SelectedIndexChanged
        If rdbFGChildPart.SelectedValue = "Child Part" Then
            pnlDetail.Visible = True
        ElseIf rdbFGChildPart.SelectedValue = "No Child Part" Then
            pnlDetail.Visible = False
        End If
    End Sub
    Protected Sub btnAddBOMMaterial_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddBOMMaterial.Click
        Try

            MaintainScrollPositionOnPostBack = True

            strErrorMessage = ""

            If String.IsNullOrEmpty(txtMaterialName.Text) Then
                strErrorMessage += "Material Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtValueMaterial.Text) Then
                strErrorMessage += "Density Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            Else
                MaintainScrollPositionOnPostBack = True
            End If

            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("ItemMaterial")

            For i As Integer = 0 To dtMaterial.Rows.Count - 1
                If dtMaterial.Rows(i).Item("Fk_MsMaterial").ToString = hfMaterialName.Value Then
                    If dtMaterial.Rows(i).Item("MaterialName").ToString = txtMaterialName.Text Then
                        If dtMaterial.Rows(i).Item("Density").ToString = txtValueMaterial.Text Then
                            If dtMaterial.Rows(i).Item("CycleTime").ToString = txtCycleTime.Text Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                End If
            Next

            Dim drMaterial As DataRow
            drMaterial = dtMaterial.NewRow()
            drMaterial("Fk_MsMaterial") = hfMaterialName.Value
            drMaterial("MaterialName") = txtMaterialName.Text
            drMaterial("Density") = txtValueMaterial.Text
            drMaterial("CycleTime") = txtCycleTime.Text
            dtMaterial.Rows.Add(drMaterial)

            txtMaterialName.Text = ""
            txtValueMaterial.Text = ""
            txtCycleTime.Text = 0

            If String.IsNullOrEmpty(dtMaterial.Rows(0).Item(0).ToString) Then
                dtMaterial.Rows.RemoveAt(0)
            End If

            ViewState("ItemMaterial") = dtMaterial
            gvMaterial.DataSource = dtMaterial
            gvMaterial.DataBind()

        Catch ex As Exception
            MaintainScrollPositionOnPostBack = False

            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvMaterial_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMaterial.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvMaterial_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvMaterial.RowDeleting
        Try
            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("ItemMaterial")
            Dim FkMaterial As String = dtMaterial.Rows(e.RowIndex).Item("Fk_MsMaterial")

            dtMaterial.Rows.RemoveAt(e.RowIndex)

            If dtMaterial.Rows.Count = 0 Then
                dtMaterial.Rows.Add()

                ViewState("ItemMaterial") = dtMaterial

                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(4).Visible = False
                gvMaterial.Rows(0).Cells(5).Visible = False

            Else
                ViewState("ItemMaterial") = dtMaterial
                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvMaterial_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvMaterial.RowEditing
        Try
            gvMaterial.EditIndex = e.NewEditIndex
            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("ItemMaterial")
            gvMaterial.DataSource = dtMaterial
            gvMaterial.DataBind()

            Dim RefNo1 As HiddenField = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("hfMaterial")
            Dim RefNo2 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblDensityMaterial")
            Dim RefNo3 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblCycleTimeMaterial")

            If dtMaterial.Rows.Count >= 1 Then
                For i As Integer = 0 To dtMaterial.Rows.Count - 1
                    If (dtMaterial.Rows(i).Item("Fk_MsMaterial") = RefNo1.Value) And (dtMaterial.Rows(i).Item("Density") = RefNo2.Text) And (dtMaterial.Rows(i).Item("CycleTime") = RefNo3.Text) Then
                        hfMaterialName.Value = dtMaterial.Rows(i).Item("Fk_MsMaterial")
                        txtMaterialName.Text = dtMaterial.Rows(i).Item("MaterialName")
                        txtValueMaterial.Text = dtMaterial.Rows(i).Item("Density")
                        txtCycleTime.Text = dtMaterial.Rows(i).Item("CycleTime")
                        dtMaterial.Rows.Remove(dtMaterial.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvMaterial.EditIndex = -1
            If dtMaterial.Rows.Count = 0 Then
                Dim drMaterial As DataRow
                drMaterial = dtMaterial.NewRow()

                drMaterial("Fk_MsMaterial") = ""
                drMaterial("MaterialName") = ""
                drMaterial("Density") = ""
                drMaterial("CycleTime") = ""
                dtMaterial.Rows.Add(drMaterial)

                ViewState("ItemMaterial") = dtMaterial

                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(4).Visible = False
                gvMaterial.Rows(0).Cells(5).Visible = False

            Else
                ViewState("ItemMaterial") = dtMaterial
                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(4).Visible = False
                gvMaterial.Rows(0).Cells(5).Visible = False
            End If

        Catch ex As Exception
            gvMaterial.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub btnAddBOMPurchasePart_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddBOMPurchasePart.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtPurchasePartName.Text) Then
                strErrorMessage += "Purchase Part Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantityPurchasePart.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUomQuantityPurchasePart.Text) Then
                strErrorMessage += "UOM Quantity Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            End If

            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("ItemPurchasePart")

            For i As Integer = 0 To dtPurchasePart.Rows.Count - 1
                If dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString = hfPurchasePart.Value Then
                    If dtPurchasePart.Rows(i).Item("PurchasePartName").ToString = txtPurchasePartName.Text Then
                        If dtPurchasePart.Rows(i).Item("Value").ToString = txtQuantityPurchasePart.Text Then
                            If dtPurchasePart.Rows(i).Item("Fk_UomValue").ToString = hfUomQuantityPurchasePart.Value Then
                                If dtPurchasePart.Rows(i).Item("UomValue").ToString = txtUomQuantityPurchasePart.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If
            Next

            Dim drPurchasePart As DataRow
            drPurchasePart = dtPurchasePart.NewRow()
            drPurchasePart("Fk_MsPurchasePart") = hfPurchasePart.Value
            drPurchasePart("PurchasePartName") = txtPurchasePartName.Text
            drPurchasePart("Value") = txtQuantityPurchasePart.Text
            drPurchasePart("Fk_UomValue") = hfUomQuantityPurchasePart.Value
            drPurchasePart("UomValue") = txtUomQuantityPurchasePart.Text
            dtPurchasePart.Rows.Add(drPurchasePart)

            hfPurchasePart.Value = ""
            txtPurchasePartName.Text = ""
            txtQuantityPurchasePart.Text = ""
            hfUomQuantityPurchasePart.Value = ""
            txtUomQuantityPurchasePart.Text = ""


            If String.IsNullOrEmpty(dtPurchasePart.Rows(0).Item(0).ToString) Then
                dtPurchasePart.Rows.RemoveAt(0)
            End If

            ViewState("ItemPurchasePart") = dtPurchasePart
            gvPurchasePart.DataSource = dtPurchasePart
            gvPurchasePart.DataBind()
            MaintainScrollPositionOnPostBack = True

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            MaintainScrollPositionOnPostBack = False
        End Try
    End Sub
    Protected Sub gvPurchasePart_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPurchasePart.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPurchasePart_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPurchasePart.RowDeleting
        Try
            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("ItemPurchasePart")
            Dim FkUomPurchasePart As String = dtPurchasePart.Rows(e.RowIndex).Item("Fk_MsPurchasePart")
            Dim FkUomValue As String = dtPurchasePart.Rows(e.RowIndex).Item("Fk_UomValue")

            dtPurchasePart.Rows.RemoveAt(e.RowIndex)

            If dtPurchasePart.Rows.Count = 0 Then
                dtPurchasePart.Rows.Add()

                ViewState("ItemPurchasePart") = dtPurchasePart

                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(4).Visible = False
                gvPurchasePart.Rows(0).Cells(5).Visible = False
            Else
                ViewState("ItemPurchasePart") = dtPurchasePart
                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchasePart_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPurchasePart.RowEditing
        Try
            gvPurchasePart.EditIndex = e.NewEditIndex
            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("ItemPurchasePart")
            gvPurchasePart.DataSource = dtPurchasePart
            gvPurchasePart.DataBind()
            Dim RefNo1 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfPurchasePart")
            Dim RefNo2 As Label = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("lblValuePurchasePart")
            Dim RefNo3 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfUomValuePurchasePart")

            If dtPurchasePart.Rows.Count >= 1 Then
                For i As Integer = 0 To dtPurchasePart.Rows.Count - 1
                    If (dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart") = RefNo1.Value) And (dtPurchasePart.Rows(i).Item("Value") = RefNo2.Text) And (dtPurchasePart.Rows(i).Item("Fk_UomValue") = RefNo3.Value) Then
                        hfPurchasePart.Value = dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart")
                        txtPurchasePartName.Text = dtPurchasePart.Rows(i).Item("PurchasePartName")
                        txtQuantityPurchasePart.Text = dtPurchasePart.Rows(i).Item("Value")
                        hfUomQuantityPurchasePart.Value = dtPurchasePart.Rows(i).Item("Fk_UomValue")
                        txtUomQuantityPurchasePart.Text = dtPurchasePart.Rows(i).Item("UomValue")
                        dtPurchasePart.Rows.Remove(dtPurchasePart.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvPurchasePart.EditIndex = -1
            If dtPurchasePart.Rows.Count = 0 Then
                Dim drPurchasePart As DataRow
                drPurchasePart = dtPurchasePart.NewRow()

                drPurchasePart("Fk_MsPurchasePart") = ""
                drPurchasePart("PurchasePartName") = ""
                drPurchasePart("Value") = ""
                drPurchasePart("Fk_UomValue") = ""
                drPurchasePart("UomValue") = ""
                dtPurchasePart.Rows.Add(drPurchasePart)

                ViewState("ItemPurchasePart") = dtPurchasePart

                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(4).Visible = False
                gvPurchasePart.Rows(0).Cells(5).Visible = False
            Else
                ViewState("ItemPurchasePart") = dtPurchasePart
                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(4).Visible = False
                gvPurchasePart.Rows(0).Cells(5).Visible = False
            End If

        Catch ex As Exception
            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddProcessCost_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddProcessCost.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfProcessCost.Value) Then
                strErrorMessage += "Process Cost Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCycleTimeProcess.Text) Then
                strErrorMessage += "Cycle Time Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
                MaintainScrollPositionOnPostBack = False
            End If

            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("ItemProcessCost")

            For i As Integer = 0 To dtProcessCost.Rows.Count - 1
                If dtProcessCost.Rows(i).Item("Fk_MsProcessCost").ToString = hfProcessCost.Value Then
                    If dtProcessCost.Rows(i).Item("ProcessCostName").ToString = txtProcessCost.Text Then
                        If dtProcessCost.Rows(i).Item("CycleTime").ToString = txtCycleTimeProcess.Text Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                End If
            Next

            Dim drProcessCost As DataRow
            drProcessCost = dtProcessCost.NewRow()
            drProcessCost("Fk_MsProcessCost") = hfProcessCost.Value
            drProcessCost("ProcessCostName") = txtProcessCost.Text
            drProcessCost("CycleTime") = txtCycleTimeProcess.Text
            dtProcessCost.Rows.Add(drProcessCost)

            hfProcessCost.Value = 0
            txtProcessCost.Text = ""
            txtCycleTimeProcess.Text = ""

            If String.IsNullOrEmpty(dtProcessCost.Rows(0).Item(0).ToString) Then
                dtProcessCost.Rows.RemoveAt(0)
            End If

            ViewState("ItemProcessCost") = dtProcessCost
            gvProcessCost.DataSource = dtProcessCost
            gvProcessCost.DataBind()
            MaintainScrollPositionOnPostBack = True

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            MaintainScrollPositionOnPostBack = False
        End Try
    End Sub
    Protected Sub gvProcessCost_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvProcessCost.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvProcessCost_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvProcessCost.RowDeleting
        Try
            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("ItemProcessCost")
            Dim FkProcessCost As String = dtProcessCost.Rows(e.RowIndex).Item("Fk_MsProcessCost")

            dtProcessCost.Rows.RemoveAt(e.RowIndex)

            If dtProcessCost.Rows.Count = 0 Then
                dtProcessCost.Rows.Add()

                ViewState("ItemProcessCost") = dtProcessCost

                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(3).Visible = False
                gvProcessCost.Rows(0).Cells(4).Visible = False
            Else
                ViewState("ItemProcessCost") = dtProcessCost
                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvProcessCost_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvProcessCost.RowEditing
        Try
            gvProcessCost.EditIndex = e.NewEditIndex
            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("ItemProcessCost")
            gvProcessCost.DataSource = dtProcessCost
            gvProcessCost.DataBind()
            Dim RefNo1 As HiddenField = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("hfProcessCost")
            Dim RefNo2 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblCycleTimeProcess")

            If dtProcessCost.Rows.Count >= 1 Then
                For i As Integer = 0 To dtProcessCost.Rows.Count - 1
                    If (dtProcessCost.Rows(i).Item("Fk_MsProcessCost") = RefNo1.Value) And (dtProcessCost.Rows(i).Item("CycleTime") = RefNo2.Text) Then
                        hfProcessCost.Value = dtProcessCost.Rows(i).Item("Fk_MsProcessCost")
                        txtProcessCost.Text = dtProcessCost.Rows(i).Item("ProcessCostName")
                        txtCycleTimeProcess.Text = dtProcessCost.Rows(i).Item("CycleTime")
                        dtProcessCost.Rows.Remove(dtProcessCost.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvProcessCost.EditIndex = -1
            If dtProcessCost.Rows.Count = 0 Then
                Dim drProcessCost As DataRow
                drProcessCost = dtProcessCost.NewRow()

                drProcessCost("Fk_MsProcessCost") = ""
                drProcessCost("ProcessCostName") = ""
                drProcessCost("CycleTime") = ""
                dtProcessCost.Rows.Add(drProcessCost)

                ViewState("ItemProcessCost") = dtProcessCost

                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(3).Visible = False
                gvProcessCost.Rows(0).Cells(4).Visible = False
            Else
                ViewState("ItemProcessCost") = dtProcessCost
                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(3).Visible = False
                gvProcessCost.Rows(0).Cells(4).Visible = False
            End If

        Catch ex As Exception
            gvProcessCost.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub txtItemType_TextChanged(sender As Object, e As EventArgs) Handles txtItemType.TextChanged
        Session("FGCategory") = hfItemType.Value
    End Sub

    Protected Sub rdbType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbType.SelectedIndexChanged
        If rdbType.SelectedValue = "Child" Then
            PartNumber.Visible = False
            Size.Visible = False
            Color.Visible = False
            Packaging.Visible = False
            FGChildPart.Visible = False

            pnlDetail.Visible = False

            ViewState("ItemChild") = ""

            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_MsFGChild")
            dtSource.Columns.Add("ItemChildCode")
            dtSource.Columns.Add("ItemChildName")
            dtSource.Columns.Add("FGChildWeight")
            dtSource.Columns.Add("UOMFGChildWeight")
            dtSource.Columns.Add("FGChildDensity")
            dtSource.Columns.Add("FGChildQuantity")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("Fk_MsFGChild") = ""
            dr("ItemChildCode") = ""
            dr("ItemChildName") = ""
            dr("FGChildWeight") = ""
            dr("UOMFGChildWeight") = ""
            dr("FGChildDensity") = ""
            dr("FGChildQuantity") = ""

            dtSource.Rows.Add(dr)

            ViewState("ItemChild") = dtSource

            gvItem.DataSource = dtSource
            gvItem.DataBind()

            gvItem.Rows(0).Cells(7).Visible = False
            gvItem.Rows(0).Cells(8).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        ElseIf rdbType.SelectedValue = "Parent" Then
            PartNumber.Visible = True
            Size.Visible = True
            Color.Visible = True
            Packaging.Visible = True
            FGChildPart.Visible = True
            rdbFGChildPart.SelectedValue = "No Child Part"

            pnlDetail.Visible = False

            ViewState("ItemChild") = ""

            Dim dtSource As DataTable = New DataTable()

            dtSource.Columns.Add("Fk_MsFGChild")
            dtSource.Columns.Add("ItemChildCode")
            dtSource.Columns.Add("ItemChildName")
            dtSource.Columns.Add("FGChildWeight")
            dtSource.Columns.Add("UOMFGChildWeight")
            dtSource.Columns.Add("FGChildDensity")
            dtSource.Columns.Add("FGChildQuantity")

            Dim dr As DataRow
            dr = dtSource.NewRow()
            dr("Fk_MsFGChild") = ""
            dr("ItemChildCode") = ""
            dr("ItemChildName") = ""
            dr("FGChildWeight") = ""
            dr("UOMFGChildWeight") = ""
            dr("FGChildDensity") = ""
            dr("FGChildQuantity") = ""

            dtSource.Rows.Add(dr)

            ViewState("ItemChild") = dtSource

            gvItem.DataSource = dtSource
            gvItem.DataBind()

            gvItem.Rows(0).Cells(7).Visible = False
            gvItem.Rows(0).Cells(8).Visible = False
            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                dtSource.Rows.RemoveAt(0)
            End If

        End If
    End Sub
    Protected Sub txtFGChildCode_TextChanged(sender As Object, e As EventArgs) Handles txtFGChildCode.TextChanged
        Dim cItemChild As New ClsNPD
        cItemChild.Pk_MsitemChild = hfFGChildCode.Value
        If cItemChild.RetrieveItemChildbypk(strErrorMessage) Then
            lblFGChildName.Text = cItemChild.ItemChildName
            lblFGChildWeight.Text = cItemChild.FGChildWeight
            lblUOMFGChildWeight.Text = cItemChild.UOMFGChildWeight
            lblFGChildDensity.Text = cItemChild.FGChildDensity
        Else
            Throw New Exception(strErrorMessage)

        End If
    End Sub
End Class
