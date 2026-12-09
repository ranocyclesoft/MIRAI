Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class AssetRegistration_New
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
                            'btnBrowseDriverGroup.Attributes.Add("onclick", "javascript:return OpenPopupDriverGroup('" & hfDriverGroup.ClientID & "','" & txtDriverGroup.ClientID & "')")
                            'txtDriverGroup.Attributes.Add("readonly", "readonly")

                            btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            'btnBrowseWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            'txtWarehouse.Attributes.Add("readonly", "readonly")

                            txtDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            cmbItemCategory.Items.Insert(0, "- Select -")
                            cmbItemName.Items.Insert(0, "- Select -")

                            BindcmbItemCategory()
                            'BindcmbItem()
                            'getValueItem()

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByAssetRegistration = Session("UserPK")
                            cAuditTrail.PICDateAssetRegistration = Date.Now
                            cAuditTrail.PageAssetRegistration = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionAssetRegistration = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailAssetRegistration(strErrorMessage) Then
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
        Response.Redirect("AssetRegistration_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtAssetRegistrationname.Text) Then
                strErrorMessage += "Fixed Asset Name Must Be Filled In.<br />"

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            Dim strSalt As String = Guid.NewGuid.ToString()


            Dim cAssetRegistration As New ClsAsset
            If cAssetRegistration.AssetRegistration_GetLastRunningNumber(strErrorMessage) Then
                strCode = cAssetRegistration.ResultAssetRegistrationAuto
            Else
                Throw New Exception(strErrorMessage)
            End If

            If strCode = "1" Then
                strCode = "0000" & strCode
            End If

            cAssetRegistration.Fk_TrPurchaseReceive = 0
            cAssetRegistration.AssetRegistrationCode = "ASYY-" & Month(Date.Now).ToString("00") & Year(Date.Now).ToString("0000") & strCode
            cAssetRegistration.fk_MsPlant = hfBranch.Value
            cAssetRegistration.Fk_MsItemCategory = cmbItemCategory.SelectedValue
            cAssetRegistration.fk_MsItem = cmbItemName.SelectedValue
            cAssetRegistration.AssetRegistrationName = txtAssetRegistrationname.Text
            If cmbItemName.SelectedValue = "2" Then
                cAssetRegistration.BenefitPeriod_FixedAsset = FormatNumber(0, 0)
                cAssetRegistration.LeasingPeriod_FixedAsset = txtLeasing.Text
            Else
                cAssetRegistration.BenefitPeriod_FixedAsset = txtBenefit.Text
                cAssetRegistration.LeasingPeriod_FixedAsset = FormatNumber(0, 0)
            End If
            cAssetRegistration.AcquisitionPrice_FixedAsset = FormatNumber(txtacquisition.Text, 0)
            cAssetRegistration.AssetRegistrationStatus = ddlStatus.SelectedValue
            cAssetRegistration.AssetRegistrationDate = CDate(txtDate.Text)
            cAssetRegistration.AssetRegistrationUser = txtuser.Text
            cAssetRegistration.Description_FixedAsset = txtDescription.Text
            cAssetRegistration.ApprovalStatus_FixedAsset = "Open Submit"
            cAssetRegistration.CreatorPositionAssetRegistration = Session("PkPosition")
            cAssetRegistration.PICByAssetRegistration = Session("UserPK")
            cAssetRegistration.PICDateAssetRegistration = Date.Now
            'If cAssetRegistration.CheckAssetRegistration(strErrorMessage) Then
            '    If cAssetRegistration.ResultAssetRegistration = 0 Then
            If cAssetRegistration.CreateAssetRegistration(strErrorMessage) Then
                        Dim cAuditTrail As New ClsAsset
                        cAuditTrail.TypeAssetRegistration = "Create New"
                        cAuditTrail.PICByAssetRegistration = Session("UserPK")
                        cAuditTrail.PICDateAssetRegistration = Date.Now
                        cAuditTrail.PageAssetRegistration = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionAssetRegistration = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetRegistration.AssetRegistrationCode
                        If Not cAuditTrail.CreateActionTrailAssetRegistration(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("AssetRegistration_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
            '    Else
            '        Throw New Exception("Fixed Asset Code Already Exist. Please Insert Different Fixed Asset Code.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub BindcmbItemCategory()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mb.Pk_MsItemCategory, mb.ItemCategoryName FROM ms_ItemCategory AS mb WHERE mb.isActive = 1 ORDER BY mb.ItemCategoryName ASC ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        cmbItemCategory.Items.Clear()

        cmbItemCategory.DataSource = DT
        cmbItemCategory.DataTextField = "ItemCategoryName"
        cmbItemCategory.DataValueField = "Pk_MsItemCategory"
        cmbItemCategory.DataBind()
        cmbItemCategory.Items.Insert(0, New ListItem("...", 0))

    End Sub

    Sub BindcmbItem()

        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mb.Pk_MsItemParent, mb.ItemParentName FROM ms_ItemParent AS mb WHERE mb.isActive = 1 ORDER BY mb.itemParentName ASC ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        cmbItemName.Items.Clear()

        cmbItemName.DataSource = DT
        cmbItemName.DataTextField = "ItemParentName"
        cmbItemName.DataValueField = "Pk_MsItemParent"
        cmbItemName.DataBind()
        cmbItemName.Items.Insert(0, New ListItem("...", 0))

    End Sub

    Private Sub getValueItem()
        Try
            Dim dsItemValue As New DataSet
            Dim cAssetRegistration As New ClsAsset
            cAssetRegistration.Fk_MsItemCategory = cmbItemCategory.SelectedValue
            'cmbBankCash.Items.Clear()
            'cmbBankCash.SelectedValue = ""
            If cAssetRegistration.RetrieveItemAssetRegistration(dsItemValue, strErrorMessage) Then
                If dsItemValue.Tables(0).Rows.Count > 0 Then
                    cmbItemName.DataSource = dsItemValue.Tables(0)
                    cmbItemName.DataTextField = "ItemParentName"
                    cmbItemName.DataValueField = "Pk_MsItemParent"
                    cmbItemName.DataBind()
                    '                    cmbBankCash.SelectedValue = 0
                Else
                    Throw New Exception("No Registered item. Please Add New Item")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub cmbItemCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbItemCategory.SelectedIndexChanged
        If cmbItemCategory.SelectedIndex = 0 Then
            cmbItemName.Items.Clear()
            cmbItemName.Items.Insert(0, "- Select -")
        Else
            ViewState("SearchTerm") = cmbItemCategory.SelectedValue
            ViewState("Search1") = ""
            ViewState("Search2") = ""
            getValueItem()
        End If
    End Sub

    Protected Sub cmbItemName_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbItemName.SelectedIndexChanged
        If cmbItemName.SelectedValue = "2" Then
            txtLeasing.Enabled = True
            txtBenefit.Enabled = False
        Else
            txtLeasing.Enabled = False
            txtBenefit.Enabled = True
        End If
    End Sub


    'Protected Sub gvTransType_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTransType.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvTransType_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTransType.RowDeleting
    '    Try
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("FaStatus")
    '        Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("FAStatusCode")
    '        Dim RefNo1 As String = dtHeader.Rows(e.RowIndex).Item("FAStatusName")

    '        dtHeader.Rows.RemoveAt(e.RowIndex)

    '        If dtHeader.Rows.Count = 0 Then
    '            dtHeader.Rows.Add()

    '            ViewState("FaStatus") = dtHeader

    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        Else
    '            ViewState("FaStatus") = dtHeader
    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        End If

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvTransType_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTransType.RowEditing
    '    Try
    '        gvTransType.EditIndex = e.NewEditIndex
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("FaStatus")
    '        gvTransType.DataSource = dtHeader
    '        gvTransType.DataBind()
    '        Dim RefNo1 As Label = gvTransType.Rows(gvTransType.EditIndex).FindControl("lblfacode")
    '        Dim RefNo2 As Label = gvTransType.Rows(gvTransType.EditIndex).FindControl("lblfaname")
    '        If dtHeader.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtHeader.Rows.Count - 1
    '                If (dtHeader.Rows(i).Item("FAStatusCode") = RefNo1.Text) And (dtHeader.Rows(i).Item("FAStatusName") = RefNo2.Text) Then
    '                    txtfastatus.Text = dtHeader.Rows(i).Item("FAStatusCode")
    '                    TextBox1.Text = dtHeader.Rows(i).Item("FAStatusName")
    '                    dtHeader.Rows.Remove(dtHeader.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '        gvTransType.EditIndex = -1
    '        If dtHeader.Rows.Count = 0 Then
    '            Dim dr As DataRow
    '            dr = dtHeader.NewRow()

    '            dr("FAStatusCode") = ""
    '            dr("FAStatusName") = ""
    '            dtHeader.Rows.Add(dr)

    '            ViewState("FaStatus") = dtHeader

    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        Else
    '            ViewState("FaStatus") = dtHeader
    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        End If

    '    Catch ex As Exception
    '        gvTransType.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message

    '    End Try
    'End Sub

    'Protected Sub btnAddBranch_Click(sender As Object, e As EventArgs) Handles btnAddBranch.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtfaCode.Text) Then
    '            strErrorMessage += "Fixed Asset Code Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("FaStatus")

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If dtHeader.Rows(i).Item("FAStatusCode").ToString = txtfastatus.Text Then
    '                If dtHeader.Rows(i).Item("FAStatusName").ToString = TextBox1.Text Then
    '                    Throw New Exception(strErrorMessage)
    '                End If
    '            End If
    '        Next
    '        Dim dr As DataRow
    '        dr = dtHeader.NewRow()
    '        dr("FAStatusCode") = txtfastatus.Text
    '        dr("FAStatusName") = TextBox1.Text
    '        dtHeader.Rows.Add(dr)

    '        txtfastatus.Text = ""
    '        TextBox1.Text = ""

    '        If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
    '            dtHeader.Rows.RemoveAt(0)
    '        End If
    '        ViewState("FaStatus") = dtHeader
    '        gvTransType.DataSource = dtHeader
    '        gvTransType.DataBind()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub



End Class