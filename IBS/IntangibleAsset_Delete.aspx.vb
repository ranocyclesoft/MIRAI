Imports System.IO
Imports ClsMaxfoss
Public Class IntangibleAsset_Delete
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
                            If String.IsNullOrEmpty(Session("IntangibleAssetDelete.Code").ToString) Then
                                Response.Redirect("IntangibleAsset_View.aspx")
                            End If
                            Dim PkId As String = Session("IntangibleAssetDelete.Code")

                            Dim cIntangibleAsset As New ClsAsset
                            cIntangibleAsset.Pk_TrIntangibleAsset = PkId
                            If cIntangibleAsset.RetrieveIntangibleAssetbypk(strErrorMessage) Then
                                lblIntangibleAssetCode.Text = cIntangibleAsset.IntangibleAssetCode
                                lblDate.Text = cIntangibleAsset.IntangibleAssetDate.ToString("dd-MMM-yyyy")
                                lblIntangibleAssetName.Text = cIntangibleAsset.IntangibleAssetName
                                lblIntangibleAssetMonth.Text = cIntangibleAsset.IntangibleAssetMonth
                                txtDescription.Text = cIntangibleAsset.IntangibleAssetDescription.Replace("[newline]", Environment.NewLine)
                                lblClosing.Text = cIntangibleAsset.IntangibleAssetClosingDetail

                                lblTotalPrice.Text = FormatNumber(cIntangibleAsset.IntangibleAssetValue, 0)

                                Dim dsIntangibleAsset As New DataSet
                                If cIntangibleAsset.RetrieveIntangibleAssetDetail(dsIntangibleAsset, strErrorMessage) Then
                                    ViewState("IntangibleDetail") = ""
                                    Dim dtIntangibleAsset As DataTable = dsIntangibleAsset.Tables(0)
                                    ViewState("IntangibleDetail") = dtIntangibleAsset
                                    If dtIntangibleAsset.Rows.Count = 0 Then
                                        dtIntangibleAsset.Rows.Add()
                                        gvItem.DataSource = dtIntangibleAsset
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dtIntangibleAsset
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByIntangibleAsset = Session("UserPK")
                            cAuditTrail.PICDateIntangibleAsset = Date.Now
                            cAuditTrail.PageIntangibleAsset = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionIntangibleAsset = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailIntangibleAsset(strErrorMessage) Then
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
            Dim cIntangibleAsset As New ClsAsset
            cIntangibleAsset.Pk_TrIntangibleAsset = Session("IntangibleAssetDelete.Code")
            cIntangibleAsset.PICByIntangibleAsset = Session("UserPK")
            cIntangibleAsset.PICDateIntangibleAsset = Date.Now
            If cIntangibleAsset.RemoveIntangibleAsset(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeIntangibleAsset = "Delete"
                cAuditTrail.PICByIntangibleAsset = Session("UserPK")
                cAuditTrail.PICDateIntangibleAsset = Date.Now
                cAuditTrail.PageIntangibleAsset = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionIntangibleAsset = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cIntangibleAsset.IntangibleAssetCode
                If Not cAuditTrail.CreateActionTrailIntangibleAsset(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("IntangibleAsset_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("IntangibleAsset_View.aspx")
    End Sub
End Class