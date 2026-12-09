Imports System.IO
Imports ClsMaxfoss
Public Class Warehouse_Delete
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
                            If String.IsNullOrEmpty(Session("WarehouseDelete.Pk").ToString) Then
                                Response.Redirect("Warehouse_View.aspx")
                            End If
                            Dim PkId As String = Session("WarehouseDelete.Pk")

                            Dim cWarehouse As New ClsPPIC
                            cWarehouse.PkGudang = PkId
                            If cWarehouse.RetrieveWarehouseByPk(dsData, strErrorMessage) Then
                                lblWarehouseCode.Text = cWarehouse.WarehouseCode
                                txtWarehouseName.Text = cWarehouse.WarehouseName
                                txtBranch.Text = cWarehouse.BranchNameGudang
                                txtcoa.Text = cWarehouse.CoaGudang
                                txtVolumeLength.Text = cWarehouse.VolumeLengthGudang
                                txtVolumeWidth.Text = cWarehouse.VolumeWidthGudang
                                txtVolumeHeight.Text = cWarehouse.VolumeHeightGudang
                                LblUomVolume.Text = cWarehouse.UomVolumeGudang
                                If cWarehouse.DescriptionGudang.ToString <> Nothing Then
                                    txtDescription.Text = cWarehouse.DescriptionGudang.Replace("[newline]", Environment.NewLine)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByGudang = Session("UserPK")
                            cAuditTrail.PICDateGudang = Date.Now
                            cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionGudang = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailGudang(strErrorMessage) Then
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
            Dim cWarehouse As New ClsPPIC
            cWarehouse.PkGudang = Session("WarehouseDelete.Pk")
            'cWarehouse.WarehouseCode = txtWarehouseCode.Text
            cWarehouse.PICByGudang = Session("UserPK")
            cWarehouse.PICDateGudang = Date.Now
            cWarehouse.WarehouseName = txtWarehouseName.Text
            cWarehouse.DescriptionGudang = txtDescription.Text
            'If cWarehouse.CheckWarehouse(strErrorMessage) Then
            If cWarehouse.RemoveWarehouse(strErrorMessage) Then
                Dim cAuditTrail As New clsppic
                cAuditTrail.TypeGudang = "Delete"
                cAuditTrail.PICByGudang = Session("UserPK")
                cAuditTrail.PICDateGudang = Date.Now
                cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionGudang = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cWarehouse.WarehouseCode
                If Not cAuditTrail.CreateActionTrailGudang(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Warehouse_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Warehouse_View.aspx")
    End Sub
End Class