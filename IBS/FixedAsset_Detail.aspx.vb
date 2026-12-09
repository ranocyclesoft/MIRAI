Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class FixedAsset_Detail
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
                            If String.IsNullOrEmpty(Session("FixedAssetDetail.Pk")) Then
                                Response.Redirect("Vehicle_View.aspx")
                            End If
                            Dim PkId As String = Session("FixedAssetDetail.Pk")

                            Dim cVehicle As New clsMaintenance
                            cVehicle.Pk_MsFixedAsset = PkId
                            If cVehicle.RetrieveFAs(dsData, strErrorMessage) Then
                                txtFACode.Text = cVehicle.FACode
                                txtFAName.Text = cVehicle.FAName
                                txtDescription.Text = cVehicle.DescriptionFA.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICByFA = Session("UserPK")
                            cAuditTrail.PICDateFA = Date.Now
                            cAuditTrail.PageFA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFA = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailFA(strErrorMessage) Then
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
        Response.Redirect("FixedAsset_View.aspx")
    End Sub
End Class