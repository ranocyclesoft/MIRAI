Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class AssetMutation_Edit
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

                            btnBrowseDestinationBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfDestinationBranch.ClientID & "','" & txtDestinationBranch.ClientID & "')")
                            txtDestinationBranch.Attributes.Add("readonly", "readonly")

                            btnBrowseFixedAsset.Attributes.Add("onclick", "javascript:return OpenPopupFixedAsset('" & hfFixedAssetCode.ClientID & "','" & txtFixedAssetCode.ClientID & "','" & txtFixedAssetName.ClientID & "','" & txtBranch.ClientID & "')")
                            txtFixedAssetCode.Attributes.Add("readonly", "readonly")
                            txtFixedAssetName.Attributes.Add("readonly", "readonly")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("AssetMutationEdit.Code").ToString) Then
                                Response.Redirect("AssetMutation_View.aspx")
                            End If
                            Dim PkId As String = Session("AssetMutationEdit.Code")

                            Dim cAssetMutation As New ClsAsset
                            cAssetMutation.Pk_TrAssetMutation = PkId
                            If cAssetMutation.RetrieveAssetMutationbypk(strErrorMessage) Then
                                lblAssetMutationCode.Text = cAssetMutation.Code_AssetMutation
                                lblDate.Text = cAssetMutation.Date_AssetMutation.ToString("dd-MMM-yyyy")
                                hfFixedAssetCode.Value = cAssetMutation.Fk_TrAssetRegistrationMutation
                                txtFixedAssetCode.Text = cAssetMutation.Code_FixedAssetMutation
                                txtFixedAssetName.Text = cAssetMutation.Name_FixedAssetMutation
                                hfBranch.Value = cAssetMutation.fk_MsPlantAssetMutation
                                txtBranch.Text = cAssetMutation.Plant_FixedAssetMutation
                                txtUser.Text = cAssetMutation.DestinationUser_AssetMutation
                                hfDestinationBranch.Value = cAssetMutation.DestinationPlant_AssetMutation
                                txtDestinationBranch.Text = cAssetMutation.DestinationPlantName_AssetMutation
                                txtDescription.Text = cAssetMutation.Description_AssetMutation.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByAssetMutation = Session("UserPK")
                            cAuditTrail.PICDateAssetMutation = Date.Now
                            cAuditTrail.PageAssetMutation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionAssetMutation = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailAssetMutation(strErrorMessage) Then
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
        Response.Redirect("AssetMutation_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtFixedAssetCode.Text) Then
                strErrorMessage += "FA Code Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtUser.Text) Then
                strErrorMessage += "User Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDestinationBranch.Text) Then
                strErrorMessage += "Destination Plant Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cAssetMutation As New ClsAsset
            cAssetMutation.Pk_TrAssetMutation = Session("AssetMutationEdit.Code")
            cAssetMutation.Fk_TrAssetRegistrationMutation = hfFixedAssetCode.Value
            cAssetMutation.fk_MsPlantAssetMutation = hfBranch.Value
            cAssetMutation.DestinationUser_AssetMutation = txtUser.Text
            cAssetMutation.DestinationPlant_AssetMutation = hfDestinationBranch.Value
            cAssetMutation.Description_AssetMutation = txtDescription.Text
            cAssetMutation.ApprovalStatus_AssetMutation = "ReSubmit"
            cAssetMutation.PICPositionAssetMutation = Session("PkPosition")
            cAssetMutation.PICByAssetMutation = Session("UserPK")
            cAssetMutation.PICDateAssetMutation = Date.Now

            If cAssetMutation.EditAssetMutation(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetMutation = "Edit"
                cAuditTrail.PICByAssetMutation = Session("UserPK")
                cAuditTrail.PICDateAssetMutation = Date.Now
                cAuditTrail.PageAssetMutation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionAssetMutation = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetMutation.Code_AssetMutation
                If Not cAuditTrail.CreateActionTrailAssetMutation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("AssetMutation_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtFixedAssetCode_TextChanged(sender As Object, e As EventArgs) Handles txtFixedAssetCode.TextChanged
        Dim cAssetMutation As New ClsAsset
        cAssetMutation.Pk_TrAssetRegistration = hfFixedAssetCode.Value
        If cAssetMutation.RetrieveAssetRegistrationbypk(strErrorMessage) Then
            txtFixedAssetName.Text = cAssetMutation.AssetRegistrationName
            hfBranch.Value = cAssetMutation.fk_MsPlantAssetRegistration
            txtBranch.Text = cAssetMutation.PlantNameAssetRegistration
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class