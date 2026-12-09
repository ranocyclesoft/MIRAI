Imports System.IO
Imports ClsMaxfoss
Public Class Area_Delete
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
                            If String.IsNullOrEmpty(Session("AreaDelete.Code").ToString) Then
                                Response.Redirect("Area_View.aspx")
                            End If
                            Dim PkId As String = Session("AreaDelete.Code")

                            Dim cArea As New ClsPPIC
                            cArea.PkArea = PkId
                            If cArea.RetrieveAreas(dsData, strErrorMessage) Then
                                txtAreaCode.Text = cArea.AreaCode
                                txtAreaName.Text = cArea.AreaName
                                hfWarehouse.Value = cArea.Fk_MsWarehouseArea
                                txtWarehouse.Text = cArea.WarehouseNameArea
                                txtVolume.Text = cArea.VolumeArea
                                txtDescription.Text = cArea.DescriptionArea1.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByArea = Session("Areaname")
                            cAuditTrail.PICDateArea = Date.Now
                            cAuditTrail.PageArea = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionArea = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailArea(strErrorMessage) Then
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
            Dim cArea As New ClsPPIC
            cArea.AreaCode = Session("AreaDelete.Code")
            cArea.PICByArea = Session("UserPK")
            cArea.PICDateArea = Date.Now
            cArea.AreaName = txtAreaName.Text
            cArea.DescriptionArea1 = txtDescription.Text
            cArea.Fk_MsWarehouseArea = hfWarehouse.Value
            cArea.VolumeArea = txtVolume.Text
            If cArea.CheckArea(strErrorMessage) Then
                If cArea.RemoveArea(strErrorMessage) Then
                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeArea = "Delete"
                    cAuditTrail.PICByArea = Session("UserPK")
                    cAuditTrail.PICDateArea = Date.Now
                    cAuditTrail.PageArea = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.DescriptionArea = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtAreaCode.Text
                    If Not cAuditTrail.CreateActionTrailArea(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("Area_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Area_View.aspx")
    End Sub
End Class