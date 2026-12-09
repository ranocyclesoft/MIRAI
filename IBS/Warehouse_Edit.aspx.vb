Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class Warehouse_Edit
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

                            'btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            'txtBranch.Attributes.Add("readonly", "readonly")

                            btnBrowseUomVolume.Attributes.Add("onclick", "javascript:return OpenPopupUOMMtrCm('" & hfUomVolume.ClientID & "','" & txtUomVolume.ClientID & "')")
                            txtUomVolume.Attributes.Add("readonly", "readonly")

                            BtnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCoa.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("WarehouseEdit.Pk").ToString) Then
                                Response.Redirect("Warehouse_View.aspx")
                            End If
                            Dim PkId As String = Session("WarehouseEdit.Pk")

                            Dim cWarehouse As New ClsPPIC
                            cWarehouse.PkGudang = PkId
                            Dim dsdata1 As New DataSet
                            If cWarehouse.RetrieveWarehouseByPk(dsdata1, strErrorMessage) Then
                                lblWarehouseCode.Text = cWarehouse.WarehouseCode
                                txtWarehouseName.Text = cWarehouse.WarehouseName
                                'ddlType.SelectedValue = cWarehouse.WarehouseType
                                hfBranch.Value = cWarehouse.FK_BranchGudang
                                txtBranch.Text = cWarehouse.BranchNameGudang
                                hfCoa.Value = cWarehouse.FKCoaGudang
                                txtcoa.Text = cWarehouse.CoaGudang
                                txtVolumeLength.Text = cWarehouse.VolumeLengthGudang
                                txtVolumeWidth.Text = cWarehouse.VolumeWidthGudang
                                txtVolumeHeight.Text = cWarehouse.VolumeHeightGudang
                                hfUomVolume.Value = cWarehouse.Fk_UomVolumeGudang
                                txtUomVolume.Text = cWarehouse.UomVolumeGudang
                                txtDescription.Text = cWarehouse.DescriptionGudang.Replace("[newline]", Environment.NewLine)

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByGudang = Session("UserPK")
                            cAuditTrail.PICDateGudang = Date.Now
                            cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Warehouse_View.aspx")
    End Sub


    Protected Sub txtBranch_TextChanged(sender As Object, e As EventArgs) Handles txtBranch.TextChanged
        Dim cBranch As New clsBranch
        cBranch.PkBranch = hfBranch.Value
        If cBranch.RetrieveBranchPK(strErrorMessage) Then
            txtBranch.Text = cBranch.BranchCode & "-" & cBranch.BranchName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtWarehouseName.Text) Then
                strErrorMessage += "Warehouse Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBranch.Text) Then
                strErrorMessage += "Branch Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtcoa.Text) Then
                strErrorMessage += "COA Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cWarehouse As New ClsPPIC
            cWarehouse.PkGudang = Session("WarehouseEdit.Pk")
            cWarehouse.WarehouseName = txtWarehouseName.Text
            'cWarehouse.WarehouseType = ddlType.SelectedValue
            cWarehouse.FK_BranchGudang = hfBranch.Value
            cWarehouse.FKCoaGudang = hfCoa.Value
            cWarehouse.VolumeLengthGudang = txtVolumeLength.Text
            cWarehouse.VolumeWidthGudang = txtVolumeWidth.Text
            cWarehouse.VolumeHeightGudang = txtVolumeHeight.Text
            cWarehouse.Fk_UomVolumeGudang = hfUomVolume.Value
            cWarehouse.DescriptionGudang = txtDescription.Text
            cWarehouse.PICByGudang = Session("UserPK")
            cWarehouse.PICDateGudang = Date.Now
            If cWarehouse.EditWarehouse(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeGudang = "Edit"
                cAuditTrail.PICByGudang = Session("UserPK")
                cAuditTrail.PICDateGudang = Date.Now
                cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionGudang = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cWarehouse.WarehouseCode
                If Not cAuditTrail.CreateActionTrailGudang(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Warehouse_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class