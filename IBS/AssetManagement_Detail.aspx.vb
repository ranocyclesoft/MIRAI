Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class AssetManagement_Detail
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
                            If String.IsNullOrEmpty(Session("AssetManagementDetail.Code")) Then
                                Response.Redirect("AssetManagement_View.aspx")
                            End If
                            Dim PkId As String = Session("AssetManagementDetail.Code")


                            Dim cAssetRegistration As New ClsAsset
                            cAssetRegistration.Pk_TrAssetRegistration = PkId
                            If cAssetRegistration.RetrieveAssetManagementbypk(strErrorMessage) Then
                                lblAssetRegistrationCode.Text = cAssetRegistration.AssetRegistrationCode
                                lblAssetRegistrationName.Text = cAssetRegistration.AssetRegistrationName
                                lblDate.Text = cAssetRegistration.AssetRegistrationDate.ToString("dd-MMM-yyyy")
                                hfBranch.Value = cAssetRegistration.fk_MsPlantAssetRegistration
                                lblBranch.Text = cAssetRegistration.PlantNameAssetRegistration
                                lbluser.Text = cAssetRegistration.AssetRegistrationUser
                                lblStatus.Text = cAssetRegistration.AssetRegistrationStatus
                                lblModifiedStatus.Text = cAssetRegistration.AssetRegistrationModifiedStatus
                                lblPrice.Text = cAssetRegistration.AssetRegistrationPrice
                                lblDurability.Text = cAssetRegistration.AssetRegistrationDurability
                                txtDescription.Text = cAssetRegistration.AssetRegistrationDescription.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByAssetRegistration = Session("UserPK")
                            cAuditTrail.PICDateAssetRegistration = Date.Now
                            cAuditTrail.PageAssetRegistration = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("AssetManagement_View.aspx")
    End Sub
End Class