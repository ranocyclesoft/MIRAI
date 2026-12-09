Imports System.IO
Imports ClsMaxfoss
Public Class Rack_Edit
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


                            btnBrowseWH.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            txtWarehouse.Attributes.Add("readonly", "readonly")

                            btnBrowseUomVolume.Attributes.Add("onclick", "javascript:return OpenPopupUOMMtrCm('" & hfUomVolume.ClientID & "','" & txtUomVolume.ClientID & "')")
                            txtUomVolume.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("Rack_Edit.Pk").ToString) Then
                                Response.Redirect("Rack_View.aspx")
                            End If
                            Dim PkId As String = Session("Rack_Edit.Pk")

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
                                hfUomVolume.Value = cRack.Fk_UomVolumeRack
                                txtUomVolume.Text = cRack.UomVolumeRack
                                txtDescription.Text = cRack.DescriptionRack.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByRack = Session("UserPK")
                            cAuditTrail.PICDateRack = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Rack_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try

            strErrorMessage = ""

            If String.IsNullOrEmpty(txtRackName.Text) Then
                strErrorMessage += "Rack Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVolumeLength.Text) Then
                strErrorMessage += "Volume Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVolumeWidth.Text) Then
                strErrorMessage += "Volume Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVolumeHeight.Text) Then
                strErrorMessage += "Volume Height Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUomVolume.Text) Then
                strErrorMessage += "UOM Volume Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWarehouse.Text) Then
                strErrorMessage += "Warehouse Must Be Selected.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cRack As New ClsPPIC
            cRack.PkRack = Session("Rack_Edit.Pk")
            cRack.RackName = txtRackName.Text
            cRack.Fk_MsWarehouseArea = hfWarehouse.Value
            cRack.VolumeLengthRack = txtVolumeLength.Text
            cRack.VolumeWidthRack = txtVolumeWidth.Text
            cRack.VolumeHeightRack = txtVolumeHeight.Text
            cRack.Fk_UomVolumeRack = hfUomVolume.Value
            cRack.DescriptionRack = txtDescription.Text

            cRack.PICByRack = Session("UserPK")
            cRack.PICDateRack = Date.Now

            If cRack.EditRack(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeRack = "Edit"
                cAuditTrail.PICByRack = Session("UserPK")
                cAuditTrail.PICDateRack = Date.Now
                cAuditTrail.PageRack = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.Description = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cRack.RackCode
                If Not cAuditTrail.CreateActionTrailRack(strErrorMessage) Then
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
End Class