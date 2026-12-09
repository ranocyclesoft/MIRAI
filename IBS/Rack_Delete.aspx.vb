Imports System.IO
Imports ClsMaxfoss
Public Class Rack_Delete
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
                            If String.IsNullOrEmpty(Session("Rack_Delete.Pk").ToString) Then
                                Response.Redirect("Rack_View.aspx")
                            End If
                            Dim PkId As String = Session("Rack_Delete.Pk")

                            Dim cRack As New ClsPPIC
                            cRack.PkRack = PkId
                            If cRack.RetrieveRackBypk(strErrorMessage) Then
                                lblRackCode.Text = cRack.RackCode
                                txtRackName.Text = cRack.RackName
                                hfWarehouse.Value = cRack.Fk_MsWarehouseArea
                                txtWarehouse.Text = cRack.WarehouseName
                                txtVolumeLength.Text = cRack.VolumeLengthRack
                                txtVolumeWidth.Text = cRack.VolumeWidthRack
                                txtVolumeHeight.Text = cRack.VolumeHeightRack
                                LblUomVolume.Text = cRack.UomVolumeRack
                                txtDescription.Text = cRack.DescriptionRack.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByRack = Session("UserPK")
                            cAuditTrail.PICDateRack = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailRack(strErrorMessage) Then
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
            Dim cRack As New ClsPPIC
            cRack.PkRack = Session("Rack_Delete.Pk")
            cRack.PICByRack = Session("UserPK")
            cRack.PICDateRack = Date.Now
            If cRack.RemoveRack(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeRack = "Delete"
                cAuditTrail.PICByRack = Session("UserPK")
                cAuditTrail.PICDateRack = Date.Now
                cAuditTrail.PageRack = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cRack.RackCode
                If Not cAuditTrail.CreateAccessTrailRack(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Rack_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Rack_View.aspx")
    End Sub
End Class