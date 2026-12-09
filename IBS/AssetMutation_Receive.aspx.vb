Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class AssetMutation_Receive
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
                            If String.IsNullOrEmpty(Session("AssetMutationReceive.Code")) Then
                                Response.Redirect("AssetMutation_View.aspx")
                            End If
                            Dim PkId As String = Session("AssetMutationReceive.Code")

                            txtReceiveDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim cAssetMutation As New ClsAsset
                            cAssetMutation.Pk_TrAssetMutation = PkId
                            If cAssetMutation.RetrieveAssetMutationbypk(strErrorMessage) Then
                                lblAssetMutationCode.Text = cAssetMutation.Code_AssetMutation
                                lblDate.Text = cAssetMutation.Date_AssetMutation.ToString("dd-MMM-yyyy")
                                hfFixedAssetCode.Value = cAssetMutation.Fk_TrAssetRegistrationMutation
                                lblFixedAssetCode.Text = cAssetMutation.Code_FixedAssetMutation
                                lblFixedAssetName.Text = cAssetMutation.Name_FixedAssetMutation
                                hfBranch.Value = cAssetMutation.fk_MsPlantAssetMutation
                                lblBranch.Text = cAssetMutation.Plant_FixedAssetMutation
                                lblUser.Text = cAssetMutation.DestinationUser_AssetMutation
                                hfDestinationBranch.Value = cAssetMutation.DestinationPlant_AssetMutation
                                lblDestinationBranch.Text = cAssetMutation.DestinationPlantName_AssetMutation
                                txtDescription.Text = cAssetMutation.Description_AssetMutation.Replace("[newline]", Environment.NewLine)

                                lblCreatedBy.Text = cAssetMutation.PICCreateByAssetMutation
                                lblLastApprovalStatus.Text = cAssetMutation.ApprovalStatus_AssetMutation
                                lblLastApprovedBy.Text = cAssetMutation.PICNameApproveAssetMutation
                                lblLastApprovalDate.Text = cAssetMutation.PICDateApproveAssetMutation
                                lblApprovalRemarks.Text = cAssetMutation.ApprovalRemarks_AssetMutation

                                If lblLastApprovalStatus.Text = "Full Approved" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If

                                lblStatus.Text = cAssetMutation.Status_AssetMutation
                                lblSendDate.Text = cAssetMutation.SendDate_AssetMutation.ToString("dd-MMM-yyyy")
                                lblSendRemarks.Text = cAssetMutation.SendRemarks_AssetMutation

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsMutationInOut
                            cAuditTrail.PICByMutationInOut = Session("UserPK")
                            cAuditTrail.PICDateMutationInOut = Date.Now
                            cAuditTrail.PageMutationInOut = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionMutationInOut = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMutationInOut(strErrorMessage) Then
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
        Response.Redirect("MutationIn_View.aspx")
    End Sub
    Protected Sub btnReceive_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnReceive.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtReceiveRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cAssetMutation As New ClsAsset
            cAssetMutation.Pk_TrAssetMutation = Session("AssetMutationReceive.Code")
            cAssetMutation.ReceiveDate_AssetMutation = txtReceiveDate.Text
            cAssetMutation.ReceiveRemarks_AssetMutation = txtReceiveRemarks.Text
            If cAssetMutation.ReceiveAssetMutation(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetMutation = "Receive"
                cAuditTrail.PICByAssetMutation = Session("UserPK")
                cAuditTrail.PICDateAssetMutation = Date.Now
                cAuditTrail.PageAssetMutation = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionAssetMutation = "Receive " & cAssetMutation.Code_AssetMutation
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

End Class