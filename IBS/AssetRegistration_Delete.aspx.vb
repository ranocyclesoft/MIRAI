Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class AssetRegistration_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("AssetRegistrationDelete.Code").ToString) Then
                                Response.Redirect("AssetRegistration_View.aspx")
                            End If
                            Dim PkId As String = Session("AssetRegistrationDelete.Code")

                            ddlStatus.Items.Insert(0, "Good")
                            ddlStatus.Items.Item(0).Text = "Good"
                            ddlStatus.Items.Item(0).Value = "Good"
                            ddlStatus.Enabled = False

                            BindcmbItemCategory()
                            BindcmbItem()

                            Dim cAssetRegistration As New ClsAsset
                            cAssetRegistration.Pk_TrAssetRegistration = PkId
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cAssetRegistration As New ClsAsset
            cAssetRegistration.Pk_TrAssetRegistration = Session("AssetRegistrationDelete.Code")
            cAssetRegistration.PICByAssetRegistration = Session("UserPK")
            cAssetRegistration.PICDateAssetRegistration = Date.Now
            'cAssetRegistration.VehicleName = txtVehicleName.Text
            'cAssetRegistration.DescriptionVehicle = txtDescription.Text
            'If cAssetRegistration.CheckVehicle(strErrorMessage) Then
            If cAssetRegistration.RemoveAssetRegistration(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetRegistration = "Delete"
                cAuditTrail.PICByAssetRegistration = Session("UserPK")
                cAuditTrail.PICDateAssetRegistration = Date.Now
                cAuditTrail.PageAssetRegistration = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionAssetRegistration = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetRegistration.AssetRegistrationCode
                If Not cAuditTrail.CreateActionTrailAssetRegistration(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("AssetRegistration_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                End If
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("AssetRegistration_View.aspx")
    End Sub
End Class