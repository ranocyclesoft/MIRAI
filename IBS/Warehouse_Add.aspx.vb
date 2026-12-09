Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class Warehouse_New
    Inherits System.Web.UI.Page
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
                            'btnBrowseDriverGroup.Attributes.Add("onclick", "javascript:return OpenPopupDriverGroup('" & hfDriverGroup.ClientID & "','" & txtDriverGroup.ClientID & "')")
                            'txtDriverGroup.Attributes.Add("readonly", "readonly")

                            btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranch.ClientID & "','" & txtBranch.ClientID & "')")
                            txtBranch.Attributes.Add("readonly", "readonly")

                            BtnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCoa.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            btnBrowseUomVolume.Attributes.Add("onclick", "javascript:return OpenPopupUOMMtrCm('" & hfUomVolume.ClientID & "','" & txtUomVolume.ClientID & "')")
                            txtUomVolume.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByGudang = Session("UserPK")
                            cAuditTrail.PICDateGudang = Date.Now
                            cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try

            Dim cCounter As New ClsCounter

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtWarehouseName.Text) Then
                strErrorMessage += "Warehouse Name Must Be Filled In.<br />"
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
            If String.IsNullOrEmpty(txtBranch.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String

            If txtBranch.Text = "P1-Bitung" Then
                cCounter.ModuleCounter = "Warehouse"
                cCounter.FkPlant = "1"
            End If
            If txtBranch.Text = "P2-Karawang" Then
                cCounter.ModuleCounter = "Warehouse"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cWarehouse As New ClsPPIC
            cWarehouse.WarehouseCode = strCode
            cWarehouse.WarehouseName = txtWarehouseName.Text
            'cWarehouse.WarehouseType = ddlType.SelectedValue
            cWarehouse.FK_BranchGudang = hfBranch.Value
            cWarehouse.FKCoaGudang = hfCoa.Value
            cWarehouse.VolumeLengthGudang = txtVolumeLength.Text
            cWarehouse.VolumeWidthGudang = txtVolumeWidth.Text
            cWarehouse.VolumeHeightGudang = txtVolumeHeight.Text
            cWarehouse.Fk_UomVolumeGudang = hfUomVolume.Value
            cWarehouse.DescriptionGudang = txtWarehouseDescription.Text
            cWarehouse.PICByGudang = Session("UserPK")
            cWarehouse.PICDateGudang = Date.Now
            'If cWarehouse.CheckWarehouse(strErrorMessage) Then
            '    If cWarehouse.ResultGudang = 0 Then
            If cWarehouse.CreateWarehouse(strErrorMessage) Then

                If txtBranch.Text = "P1-Bitung" Then
                    Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con2 As New SqlConnection(constr2)
                    Dim cmd2 As New SqlCommand
                    con2.Open()
                    cmd2.CommandType = CommandType.Text
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Warehouse' and Fk_Plant = 1 "
                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()

                    con2.Close()
                End If
                If txtBranch.Text = "P2-Karawang" Then
                    Dim constr3 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                    Dim con3 As New SqlConnection(constr3)
                    Dim cmd3 As New SqlCommand
                    con3.Open()
                    cmd3.CommandType = CommandType.Text
                    cmd3.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Warehouse' and Fk_Plant = 2 "
                    cmd3.Connection = con3
                    cmd3.ExecuteNonQuery()

                    con3.Close()
                End If

                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeGudang = "Create New"
                cAuditTrail.PICByGudang = Session("UserPK")
                cAuditTrail.PICDateGudang = Date.Now
                cAuditTrail.TypeGudang = ""
                cAuditTrail.PageGudang = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionGudang = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cWarehouse.WarehouseCode
                If Not cAuditTrail.CreateActionTrailGudang(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Warehouse_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            '        Throw New Exception("Warehouse Code Already Exist. Please Insert Different Warehouse Code.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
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

    Protected Sub txtcoa_TextChanged(sender As Object, e As EventArgs) Handles txtcoa.TextChanged
        Dim dsdata As New DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCoa.Value
        If cCOA.RetrieveCOAViewXLS(dsdata, strErrorMessage) Then
            txtcoa.Text = cCOA.COACode & " - " & cCOA.COAName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class