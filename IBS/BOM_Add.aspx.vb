Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class BOM_New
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

                            btnBrowseMaterialName.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePartMaterial('" & hfMaterialName.ClientID & "','" & txtMaterialName.ClientID & "')")
                            txtMaterialName.Attributes.Add("readonly", "readonly")

                            btnBrowseUomValueMaterial.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomValueMaterial.ClientID & "','" & txtUomValueMaterial.ClientID & "')")
                            txtUomValueMaterial.Attributes.Add("readonly", "readonly")

                            btnBrowseUomValuePurchasePart.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomValuePurchasePart.ClientID & "','" & txtUomValuePurchasePart.ClientID & "')")
                            txtUomValuePurchasePart.Attributes.Add("readonly", "readonly")

                            btnBrowseFGCategory.Attributes.Add("onclick", "javascript:return OpenPopupItemCategoryBOM('" & hfFGCategory.ClientID & "','" & txtFGCategory.ClientID & "')")
                            txtFGCategory.Attributes.Add("readonly", "readonly")

                            'btnBrowseUomValueProcessCost.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomValueProcessCost.ClientID & "','" & txtUomValueProcessCost.ClientID & "')")
                            'txtUomValueProcessCost.Attributes.Add("readonly", "readonly")

                            btnBrowsePP.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePart('" & hfPurchasePart.ClientID & "','" & txtPurchasePartCode.ClientID & "','" & txtPurchasePartName.ClientID & "')")
                            txtPurchasePartCode.Attributes.Add("readonly", "readonly")
                            txtPurchasePartName.Attributes.Add("readonly", "readonly")


                            btnBrowseProcessCost.Attributes.Add("onclick", "javascript:return OpenPopupProcessCostNamePrice('" & hfProcessCost.ClientID & "','" & txtProcessCost.ClientID & "','" & txtValueProcessCost.ClientID & "')")
                            txtProcessCost.Attributes.Add("readonly", "readonly")
                            txtValueProcessCost.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsNPD
                            cAuditTrail.PICByBOM = Session("UserPK")
                            cAuditTrail.PICDateBOM = Date.Now
                            cAuditTrail.PageBOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionBOM = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBOM(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If


                            'Material
                            Dim dtMaterial As DataTable = New DataTable()
                            dtMaterial.Columns.Add("Fk_MsMaterial")
                            dtMaterial.Columns.Add("MaterialName")
                            dtMaterial.Columns.Add("Density")
                            dtMaterial.Columns.Add("Fk_UomDensity")
                            dtMaterial.Columns.Add("UomDensity")
                            dtMaterial.Columns.Add("CycleTime")

                            Dim drMaterial As DataRow
                            drMaterial = dtMaterial.NewRow()
                            drMaterial("Fk_MsMaterial") = ""
                            drMaterial("MaterialName") = ""
                            drMaterial("Density") = ""
                            drMaterial("Fk_UomDensity") = ""
                            drMaterial("UomDensity") = ""
                            drMaterial("CycleTime") = ""
                            dtMaterial.Rows.Add(drMaterial)

                            ViewState("BOMMaterial") = dtMaterial

                            gvMaterial.DataSource = dtMaterial
                            gvMaterial.DataBind()

                            gvMaterial.Rows(0).Cells(5).Visible = False
                            gvMaterial.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtMaterial.Rows(0).Item(0).ToString) Then
                                dtMaterial.Rows.RemoveAt(0)
                            End If


                            'PurchasePart
                            Dim dtPurchasePart As DataTable = New DataTable()
                            dtPurchasePart.Columns.Add("Fk_MsPurchasePart")
                            dtPurchasePart.Columns.Add("PurchasePartCode")
                            dtPurchasePart.Columns.Add("PurchasePartName")
                            dtPurchasePart.Columns.Add("Value")
                            dtPurchasePart.Columns.Add("Fk_UomValue")
                            dtPurchasePart.Columns.Add("UomValue")

                            Dim drPurchasePart As DataRow
                            drPurchasePart = dtPurchasePart.NewRow()
                            drPurchasePart("Fk_MsPurchasePart") = ""
                            drPurchasePart("PurchasePartCode") = ""
                            drPurchasePart("PurchasePartName") = ""
                            drPurchasePart("Value") = ""
                            drPurchasePart("Fk_UomValue") = ""
                            drPurchasePart("UomValue") = ""
                            dtPurchasePart.Rows.Add(drPurchasePart)

                            ViewState("BOMPurchasePart") = dtPurchasePart

                            gvPurchasePart.DataSource = dtPurchasePart
                            gvPurchasePart.DataBind()

                            gvPurchasePart.Rows(0).Cells(5).Visible = False
                            gvPurchasePart.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtPurchasePart.Rows(0).Item(0).ToString) Then
                                dtPurchasePart.Rows.RemoveAt(0)
                            End If

                            'ProcessCost
                            Dim dtProcessCost As DataTable = New DataTable()
                            dtProcessCost.Columns.Add("Fk_MsProcessCost")
                            dtProcessCost.Columns.Add("ProcessCostName")
                            dtProcessCost.Columns.Add("Value")
                            'dtProcessCost.Columns.Add("Fk_UomValue")
                            'dtProcessCost.Columns.Add("UomValue")

                            Dim drProcessCost As DataRow
                            drProcessCost = dtProcessCost.NewRow()
                            drProcessCost("Fk_MsProcessCost") = ""
                            drProcessCost("ProcessCostName") = ""
                            drProcessCost("Value") = ""
                            'drProcessCost("Fk_UomValue") = ""
                            'drProcessCost("UomValue") = ""
                            dtProcessCost.Rows.Add(drProcessCost)

                            ViewState("BOMProcessCost") = dtProcessCost

                            gvProcessCost.DataSource = dtProcessCost
                            gvProcessCost.DataBind()

                            gvProcessCost.Rows(0).Cells(3).Visible = False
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
        Response.Redirect("BOM_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtBOMName.Text) Then
                strErrorMessage += "BOM Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCycleTime.Text) Then
                strErrorMessage += "Cycle Time Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Bill Of Material"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cBOM As New ClsNPD
            cBOM.BOMCode = strCode
            cBOM.BOMName = txtBOMName.Text
            cBOM.Fk_MsFGCategoryBOM = hfFGCategory.Value
            cBOM.BOMDescription = txtDescription.Text
            cBOM.dtBOMMaterial = ViewState("BOMMaterial")
            cBOM.dtBOMPurchasePart = ViewState("BOMPurchasePart")
            cBOM.dtBOMProcessCost = ViewState("BOMProcessCost")
            cBOM.PICByBOM = Session("UserPK")
            cBOM.PICDateBOM = Date.Now
            If cBOM.CreateBOM(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Bill Of Material' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeBOM = "Create New"
                cAuditTrail.PICByBOM = Session("UserPK")
                cAuditTrail.PICDateBOM = Date.Now
                cAuditTrail.PageBOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionBOM = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cBOM.BOMCode
                If Not cAuditTrail.CreateActionTrailBOM(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BOM_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddBOMMaterial_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddBOMMaterial.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtMaterialName.Text) Then
                strErrorMessage += "Material Name Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtValueMaterial.Text) Then
                strErrorMessage += "Density Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUomValueMaterial.Text) Then
                strErrorMessage += "UOM Density Name Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("BOMMaterial")

            For i As Integer = 0 To dtMaterial.Rows.Count - 1
                If dtMaterial.Rows(i).Item("Fk_MsMaterial").ToString = hfMaterialName.Value Then
                    If dtMaterial.Rows(i).Item("MaterialName").ToString = txtMaterialName.Text Then
                        If dtMaterial.Rows(i).Item("Density").ToString = txtValueMaterial.Text Then
                            If dtMaterial.Rows(i).Item("Fk_UomDensity").ToString = hfUomValueMaterial.Value Then
                                If dtMaterial.Rows(i).Item("UomDensity").ToString = txtUomValueMaterial.Text Then
                                    If dtMaterial.Rows(i).Item("CycleTime").ToString = txtCycleTime.Text Then
                                        Throw New Exception(strErrorMessage)
                                    End If
                                End If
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
            drMaterial("Fk_UomDensity") = hfUomValueMaterial.Value
            drMaterial("UomDensity") = txtUomValueMaterial.Text
            drMaterial("CycleTime") = txtCycleTime.Text
            dtMaterial.Rows.Add(drMaterial)

            txtMaterialName.Text = ""
            txtValueMaterial.Text = ""
            txtUomValueMaterial.Text = ""
            txtCycleTime.Text = 0

            If String.IsNullOrEmpty(dtMaterial.Rows(0).Item(0).ToString) Then
                dtMaterial.Rows.RemoveAt(0)
            End If

            ViewState("BOMMaterial") = dtMaterial
            gvMaterial.DataSource = dtMaterial
            gvMaterial.DataBind()

        Catch ex As Exception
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
            dtMaterial = ViewState("BOMMaterial")
            Dim FkMaterial As String = dtMaterial.Rows(e.RowIndex).Item("Fk_MsMaterial")

            dtMaterial.Rows.RemoveAt(e.RowIndex)

            If dtMaterial.Rows.Count = 0 Then
                dtMaterial.Rows.Add()

                ViewState("BOMMaterial") = dtMaterial

                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(5).Visible = False
                gvMaterial.Rows(0).Cells(6).Visible = False

            Else
                ViewState("BOMMaterial") = dtMaterial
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
            dtMaterial = ViewState("BOMMaterial")
            gvMaterial.DataSource = dtMaterial
            gvMaterial.DataBind()

            Dim RefNo1 As HiddenField = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("hfMaterial")
            Dim RefNo2 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblDensityMaterial")
            Dim RefNo3 As HiddenField = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("hfUomDensityMaterial")
            Dim RefNo4 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblCycleTimeMaterial")

            If dtMaterial.Rows.Count >= 1 Then
                For i As Integer = 0 To dtMaterial.Rows.Count - 1
                    If (dtMaterial.Rows(i).Item("Fk_MsMaterial") = RefNo1.Value) And (dtMaterial.Rows(i).Item("Density") = RefNo2.Text) And (dtMaterial.Rows(i).Item("Fk_UomDensity") = RefNo3.Value) And (dtMaterial.Rows(i).Item("CycleTime") = RefNo4.Text) Then
                        hfMaterialName.Value = dtMaterial.Rows(i).Item("Fk_MsMaterial")
                        txtMaterialName.Text = dtMaterial.Rows(i).Item("MaterialName")
                        txtValueMaterial.Text = dtMaterial.Rows(i).Item("Density")
                        hfUomValueMaterial.Value = dtMaterial.Rows(i).Item("Fk_UomDensity")
                        txtUomValueMaterial.Text = dtMaterial.Rows(i).Item("UomDensity")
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
                drMaterial("Fk_UomDensity") = ""
                drMaterial("UomDensity") = ""
                drMaterial("CycleTime") = ""
                dtMaterial.Rows.Add(drMaterial)

                ViewState("BOMMaterial") = dtMaterial

                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(5).Visible = False
                gvMaterial.Rows(0).Cells(6).Visible = False

            Else
                ViewState("BOMMaterial") = dtMaterial
                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(5).Visible = False
                gvMaterial.Rows(0).Cells(6).Visible = False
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

            If String.IsNullOrEmpty(txtPurchasePartCode.Text) Then
                strErrorMessage += "Purchase Part Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtValuePurchasePart.Text) Then
                strErrorMessage += "Purchase Part Value Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUomValuePurchasePart.Text) Then
                strErrorMessage += "UOM Value Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("BOMPurchasePart")

            For i As Integer = 0 To dtPurchasePart.Rows.Count - 1
                If dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString = hfPurchasePart.Value Then
                    If dtPurchasePart.Rows(i).Item("PurchasePartCode").ToString = txtPurchasePartCode.Text Then
                        If dtPurchasePart.Rows(i).Item("PurchasePartName").ToString = txtPurchasePartName.Text Then
                            If dtPurchasePart.Rows(i).Item("Value").ToString = txtValuePurchasePart.Text Then
                                If dtPurchasePart.Rows(i).Item("Fk_UomValue").ToString = hfUomValuePurchasePart.Value Then
                                    If dtPurchasePart.Rows(i).Item("UomValue").ToString = txtUomValuePurchasePart.Text Then
                                        Throw New Exception(strErrorMessage)
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            Next



            Dim drPurchasePart As DataRow
            drPurchasePart = dtPurchasePart.NewRow()
            drPurchasePart("Fk_MsPurchasePart") = hfPurchasePart.Value
            drPurchasePart("PurchasePartCode") = txtPurchasePartCode.Text
            drPurchasePart("PurchasePartName") = txtPurchasePartName.Text
            drPurchasePart("Value") = txtValuePurchasePart.Text
            drPurchasePart("Fk_UomValue") = hfUomValuePurchasePart.Value
            drPurchasePart("UomValue") = txtUomValuePurchasePart.Text
            dtPurchasePart.Rows.Add(drPurchasePart)

            txtPurchasePartCode.Text = ""
            txtPurchasePartName.Text = ""
            txtValuePurchasePart.Text = ""
            txtUomValuePurchasePart.Text = ""


            If String.IsNullOrEmpty(dtPurchasePart.Rows(0).Item(0).ToString) Then
                dtPurchasePart.Rows.RemoveAt(0)
            End If

            ViewState("BOMPurchasePart") = dtPurchasePart
            gvPurchasePart.DataSource = dtPurchasePart
            gvPurchasePart.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
            dtPurchasePart = ViewState("BOMPurchasePart")
            Dim FkUomValue As String = dtPurchasePart.Rows(e.RowIndex).Item("Fk_UomValue")

            dtPurchasePart.Rows.RemoveAt(e.RowIndex)

            If dtPurchasePart.Rows.Count = 0 Then
                dtPurchasePart.Rows.Add()

                ViewState("BOMPurchasePart") = dtPurchasePart

                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(5).Visible = False
                gvPurchasePart.Rows(0).Cells(6).Visible = False
            Else
                ViewState("BOMPurchasePart") = dtPurchasePart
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
            dtPurchasePart = ViewState("BOMPurchasePart")
            gvPurchasePart.DataSource = dtPurchasePart
            gvPurchasePart.DataBind()
            Dim RefNo1 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfPurchasePart")
            Dim RefNo2 As Label = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("lblValuePurchasePart")
            Dim RefNo3 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfUomValuePurchasePart")

            If dtPurchasePart.Rows.Count >= 1 Then
                For i As Integer = 0 To dtPurchasePart.Rows.Count - 1
                    If (dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart") = RefNo1.Value) And (dtPurchasePart.Rows(i).Item("Value") = RefNo2.Text) And (dtPurchasePart.Rows(i).Item("Fk_UomValue") = RefNo3.Value) Then
                        hfPurchasePart.Value = dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart")
                        txtPurchasePartCode.Text = dtPurchasePart.Rows(i).Item("PurchasePartCode")
                        txtPurchasePartName.Text = dtPurchasePart.Rows(i).Item("PurchasePartName")
                        txtValuePurchasePart.Text = dtPurchasePart.Rows(i).Item("Value")
                        hfUomValuePurchasePart.Value = dtPurchasePart.Rows(i).Item("Fk_UomValue")
                        txtUomValuePurchasePart.Text = dtPurchasePart.Rows(i).Item("UomValue")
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
                drPurchasePart("PurchasePartCode") = ""
                drPurchasePart("PurchasePartName") = ""
                drPurchasePart("Value") = ""
                drPurchasePart("Fk_UomValue") = ""
                drPurchasePart("UomValue") = ""
                dtPurchasePart.Rows.Add(drPurchasePart)

                ViewState("BOMPurchasePart") = dtPurchasePart

                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(5).Visible = False
                gvPurchasePart.Rows(0).Cells(6).Visible = False
            Else
                ViewState("BOMPurchasePart") = dtPurchasePart
                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(5).Visible = False
                gvPurchasePart.Rows(0).Cells(6).Visible = False
            End If

        Catch ex As Exception
            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddBOMProcessCost_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddBOMProcessCost.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfProcessCost.Value) Then
                strErrorMessage += "ProcessCost Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("BOMProcessCost")

            For i As Integer = 0 To dtProcessCost.Rows.Count - 1
                If dtProcessCost.Rows(i).Item("Fk_MsProcessCost").ToString = hfProcessCost.Value Then
                    If dtProcessCost.Rows(i).Item("ProcessCostName").ToString = txtProcessCost.Text Then
                        If dtProcessCost.Rows(i).Item("Value").ToString = txtValueProcessCost.Text Then
                            '    If dtProcessCost.Rows(i).Item("Fk_UomValue").ToString = hfUomValueProcessCost.Value Then
                            '        If dtProcessCost.Rows(i).Item("UomValue").ToString = txtUomValueProcessCost.Text Then
                            Throw New Exception(strErrorMessage)
                        End If
                    End If
                End If
                '    End If
                'End If
            Next



            Dim drProcessCost As DataRow
            drProcessCost = dtProcessCost.NewRow()
            drProcessCost("Fk_MsProcessCost") = hfProcessCost.Value
            drProcessCost("ProcessCostName") = txtProcessCost.Text
            drProcessCost("Value") = txtValueProcessCost.Text
            ''drProcessCost("Fk_UomValue") = hfUomValueProcessCost.Value
            ''drProcessCost("UomValue") = txtUomValueProcessCost.Text
            dtProcessCost.Rows.Add(drProcessCost)

            txtProcessCost.Text = ""
            txtValueProcessCost.Text = ""
            'txtUomValueProcessCost.Text = ""


            If String.IsNullOrEmpty(dtProcessCost.Rows(0).Item(0).ToString) Then
                dtProcessCost.Rows.RemoveAt(0)
            End If

            ViewState("BOMProcessCost") = dtProcessCost
            gvProcessCost.DataSource = dtProcessCost
            gvProcessCost.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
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
            dtProcessCost = ViewState("BOMProcessCost")
            Dim FkProcessCost As String = dtProcessCost.Rows(e.RowIndex).Item("Fk_MsProcessCost")

            dtProcessCost.Rows.RemoveAt(e.RowIndex)

            If dtProcessCost.Rows.Count = 0 Then
                dtProcessCost.Rows.Add()

                ViewState("BOMProcessCost") = dtProcessCost

                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(3).Visible = False
            Else
                ViewState("BOMProcessCost") = dtProcessCost
                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub gvProcessCost_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvProcessCost.RowEditing
    '    Try
    '        gvProcessCost.EditIndex = e.NewEditIndex
    '        Dim dtProcessCost As New DataTable
    '        dtProcessCost = ViewState("BOMProcessCost")
    '        gvProcessCost.DataSource = dtProcessCost
    '        gvProcessCost.DataBind()
    '        Dim RefNo1 As HiddenField = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("hfProcessCost")
    '        Dim RefNo2 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblValueProcessCost")
    '        Dim RefNo3 As HiddenField = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("hfUomValueProcessCost")

    '        If dtProcessCost.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtProcessCost.Rows.Count - 1
    '                If (dtProcessCost.Rows(i).Item("Fk_MsProcessCost") = RefNo1.Value) And (dtProcessCost.Rows(i).Item("Value") = RefNo2.Text) And (dtProcessCost.Rows(i).Item("Fk_UomValue") = RefNo3.Value) Then
    '                    hfProcessCost.Value = dtProcessCost.Rows(i).Item("Fk_MsProcessCost")
    '                    txtProcessCost.Text = dtProcessCost.Rows(i).Item("ProcessCostName")
    '                    txtValueProcessCost.Text = dtProcessCost.Rows(i).Item("Value")
    '                    hfUomValueProcessCost.Value = dtProcessCost.Rows(i).Item("Fk_UomValue")
    '                    txtUomValueProcessCost.Text = dtProcessCost.Rows(i).Item("UomValue")
    '                    dtProcessCost.Rows.Remove(dtProcessCost.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '        gvProcessCost.EditIndex = -1
    '        If dtProcessCost.Rows.Count = 0 Then
    '            Dim drProcessCost As DataRow
    '            drProcessCost = dtProcessCost.NewRow()

    '            drProcessCost("Fk_MsProcessCost") = ""
    '            drProcessCost("ProcessCostName") = ""
    '            drProcessCost("Value") = ""
    '            drProcessCost("Fk_UomValue") = ""
    '            drProcessCost("UomValue") = ""
    '            dtProcessCost.Rows.Add(drProcessCost)

    '            ViewState("BOMProcessCost") = dtProcessCost

    '            gvProcessCost.DataSource = dtProcessCost
    '            gvProcessCost.DataBind()
    '            gvProcessCost.Rows(0).Cells(4).Visible = False
    '            gvProcessCost.Rows(0).Cells(5).Visible = False
    '        Else
    '            ViewState("BOMProcessCost") = dtProcessCost
    '            gvProcessCost.DataSource = dtProcessCost
    '            gvProcessCost.DataBind()
    '            gvProcessCost.Rows(0).Cells(4).Visible = False
    '            gvProcessCost.Rows(0).Cells(5).Visible = False
    '        End If

    '    Catch ex As Exception
    '        gvProcessCost.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message

    '    End Try
    'End Sub
    Protected Sub txtPurchasePartCode_TextChanged(sender As Object, ByVal e As EventArgs) Handles txtPurchasePartCode.TextChanged

        Dim dsPurchasePart As New DataSet
        Dim cPurchasePart As New clsPurchasing
        cPurchasePart.Pk_MsPurchasingPart = hfPurchasePart.Value
        If cPurchasePart.RetrievePurchasePartbypk(strErrorMessage) Then
            txtPurchasePartName.Text = cPurchasePart.PurchasePartName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtProcessCost_TextChanged(sender As Object, e As EventArgs) Handles txtProcessCost.TextChanged
        Dim cProcessCost As New clsFinCon
        cProcessCost.Pk_MsProcessCost = hfProcessCost.Value
        If cProcessCost.RetrieveProcessCostBypk(strErrorMessage) Then
            txtValueProcessCost.Text = cProcessCost.ProcessCostValue
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class
