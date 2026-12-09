Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Warehouse_Detail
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
                            If String.IsNullOrEmpty(Session("WarehouseDetail.Pk").ToString) Then
                                Response.Redirect("Warehouse_View.aspx")
                            End If

                            Dim PkId As String = Session("WarehouseDetail.Pk")

                            Dim cWarehouse As New ClsPPIC
                            cWarehouse.PkGudang = PkId
                            If cWarehouse.RetrieveWarehouseByPk(dsData, strErrorMessage) Then
                                lblWarehouseCode.Text = cWarehouse.WarehouseCode
                                txtWarehouseName.Text = cWarehouse.WarehouseName
                                'lblType.Text = cWarehouse.WarehouseType
                                txtBranch.Text = cWarehouse.BranchNameGudang
                                txtcoa.Text = cWarehouse.CoaGudang
                                txtVolumeLength.Text = cWarehouse.VolumeLengthGudang
                                txtVolumeWidth.Text = cWarehouse.VolumeWidthGudang
                                txtVolumeHeight.Text = cWarehouse.VolumeHeightGudang
                                LblUomVolume.Text = cWarehouse.UomVolumeGudang
                                txtDescription.Text = cWarehouse.DescriptionGudang.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByGudang = Session("UserPK")
                            cAuditTrail.PICDateGudang = Date.Now
                            cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("Warehouse_View.aspx")
    End Sub
End Class