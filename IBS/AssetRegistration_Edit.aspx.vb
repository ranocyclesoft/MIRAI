Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class AssetRegistration_Edit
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

                            btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            cmbItemCategory.Items.Insert(0, "- Select -")
                            cmbItemName.Items.Insert(0, "- Select -")

                            BindcmbItemCategory()
                            BindcmbItem()

                            If String.IsNullOrEmpty(Session("AssetRegistrationEdit.Code").ToString) Then
                                Response.Redirect("AssetRegistration_View.aspx")
                            End If
                            Dim PkId As String = Session("AssetRegistrationEdit.Code")

                            Dim cAssetRegistration As New ClsAsset
                            cAssetRegistration.Pk_TrAssetRegistration = PkId
                            If cAssetRegistration.RetrieveAssetRegistrationbypk(strErrorMessage) Then
                                lblAssetRegistrationCode.Text = cAssetRegistration.AssetRegistrationCode
                                hfBranch.Value = cAssetRegistration.fk_MsPlant
                                txtBranch.Text = cAssetRegistration.PlantName
                                cmbItemCategory.SelectedValue = cAssetRegistration.Fk_MsItemCategory
                                cmbItemCategory.SelectedValue = cAssetRegistration.ItemCategoryName
                                cmbItemName.SelectedValue = cAssetRegistration.fk_MsItem
                                cmbItemName.SelectedValue = cAssetRegistration.ItemParentName
                                txtAssetRegistrationName.Text = cAssetRegistration.AssetRegistrationName
                                txtBenefit.Text = cAssetRegistration.BenefitPeriod_FixedAsset
                                txtLeasing.Text = cAssetRegistration.LeasingPeriod_FixedAsset
                                txtacquisition.Text = cAssetRegistration.AcquisitionPrice_FixedAsset
                                ddlStatus.SelectedValue = cAssetRegistration.AssetRegistrationStatus
                                txtDate.Text = cAssetRegistration.AssetRegistrationDate
                                txtuser.Text = cAssetRegistration.AssetRegistrationUser
                                txtDescription.Text = cAssetRegistration.Description_FixedAsset.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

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
            If String.IsNullOrEmpty(txtAssetRegistrationName.Text) Then
                strErrorMessage += "Fixed Asset Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cAssetRegistration As New ClsAsset
            cAssetRegistration.Pk_TrAssetRegistration = Session("AssetRegistrationEdit.Code")
            cAssetRegistration.Fk_TrPurchaseReceive = 0
            cAssetRegistration.fk_MsPlant = hfBranch.Value
            cAssetRegistration.Fk_MsItemCategory = cmbItemCategory.SelectedValue
            cAssetRegistration.fk_MsItem = cmbItemName.SelectedValue
            cAssetRegistration.AssetRegistrationName = txtAssetRegistrationName.Text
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
            cAssetRegistration.ApprovalStatus_FixedAsset = "ReSubmit"
            cAssetRegistration.CreatorPositionAssetRegistration = Session("PkPosition")
            cAssetRegistration.PICByAssetRegistration = Session("UserPK")
            cAssetRegistration.PICDateAssetRegistration = Date.Now

            cAssetRegistration.PICByAssetRegistration = Session("UserPK")
            cAssetRegistration.PICDateAssetRegistration = Date.Now
            'If cAssetRegistration.CheckVehicle(strErrorMessage) Then
            '    If cAssetRegistration.Result = cAssetRegistration.Pk_MsVehicle Or cAssetRegistration.Result = 0 Then
            If cAssetRegistration.EditAssetRegistration(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetRegistration = "Edit"
                cAuditTrail.PICByAssetRegistration = Session("UserPK")
                cAuditTrail.PICDateAssetRegistration = Date.Now
                cAuditTrail.PageAssetRegistration = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionAssetRegistration = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetRegistration.AssetRegistrationCode
                If Not cAuditTrail.CreateActionTrailAssetRegistration(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("AssetRegistration_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            '        Throw New Exception("Vehicle Name Already Exist. Please Insert Different Vehicle Name.")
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
End Class