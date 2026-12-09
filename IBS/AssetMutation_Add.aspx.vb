Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class AssetMutation_Add
    Inherits System.Web.UI.Page
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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

                            btnBrowseDestinationBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfDestinationBranch.ClientID & "','" & txtDestinationBranch.ClientID & "')")
                            txtDestinationBranch.Attributes.Add("readonly", "readonly")

                            btnBrowseFixedAsset.Attributes.Add("onclick", "javascript:return OpenPopupFixedAsset('" & hfFixedAssetCode.ClientID & "','" & txtFixedAssetCode.ClientID & "','" & txtFixedAssetName.ClientID & "','" & txtBranch.ClientID & "')")
                            txtFixedAssetCode.Attributes.Add("readonly", "readonly")
                            txtFixedAssetName.Attributes.Add("readonly", "readonly")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByAssetMutation = Session("UserPK")
                            cAuditTrail.PICDateAssetMutation = Date.Now
                            cAuditTrail.PageAssetMutation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

            Dim cCounter As New ClsCounter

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

            If hfBranch.Value = hfDestinationBranch.Value Then
                strErrorMessage += "Source Plant and Destination Plant must Not Same.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Asset Mutation"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cAssetMutation As New ClsAsset
            cAssetMutation.Code_AssetMutation = strCode
            cAssetMutation.Date_AssetMutation = CDate(lblDate.Text)
            cAssetMutation.Fk_TrAssetRegistrationMutation = hfFixedAssetCode.Value
            cAssetMutation.fk_MsPlantAssetMutation = hfBranch.Value
            cAssetMutation.DestinationUser_AssetMutation = txtUser.Text
            cAssetMutation.DestinationPlant_AssetMutation = hfDestinationBranch.Value
            cAssetMutation.Description_AssetMutation = txtDescription.Text
            cAssetMutation.PICPositionAssetMutation = Session("PkPosition")
            cAssetMutation.PICByAssetMutation = Session("UserPK")
            cAssetMutation.PICDateAssetMutation = Date.Now
            If cAssetMutation.CreateAssetMutation(strErrorMessage) Then


                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Asset Mutation' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetMutation = "Create New"
                cAuditTrail.PICByAssetMutation = Session("UserPK")
                cAuditTrail.PICDateAssetMutation = Date.Now
                cAuditTrail.PageAssetMutation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionAssetMutation = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetMutation.Code_AssetMutation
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

