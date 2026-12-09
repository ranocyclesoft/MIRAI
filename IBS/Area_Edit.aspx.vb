Imports System.IO
Imports ClsMaxfoss
Public Class Area_Edit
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

                            btnBrowseWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            txtWarehouse.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("AreaEdit.Code").ToString) Then
                                Response.Redirect("Area_View.aspx")
                            End If
                            Dim PkId As String = Session("AreaEdit.Code")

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
                            cAuditTrail.PICByArea = Session("AreaPK")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Area_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtAreaCode.Text) Then
                strErrorMessage += "Area Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAreaName.Text) Then
                strErrorMessage += "Area Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtVolume.Text) Then
                strErrorMessage += "Volume Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtWarehouse.Text) Then
                strErrorMessage += "Warehouse Must Be Selected.<br />"
            End If
            
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cArea As New ClsPPIC
            cArea.AreaCode = txtAreaCode.Text
            cArea.AreaName = txtAreaName.Text
            cArea.Fk_MsWarehouseArea = hfWarehouse.Value
            cArea.VolumeArea = txtVolume.Text
            cArea.DescriptionArea1 = txtDescription.Text
            cArea.PICByArea = Session("UserPK")
            cArea.PICDateArea = Date.Now
            If cArea.CheckArea(strErrorMessage) Then
                If cArea.ResultArea = cArea.PkArea Or cArea.ResultArea = 0 Then
                    If cArea.EditArea(strErrorMessage) Then
                        Dim cAuditTrail As New ClsPPIC
                        cAuditTrail.TypeArea = "Edit"
                        cAuditTrail.PICByArea = Session("UserPK")
                        cAuditTrail.PICDateArea = Date.Now
                        cAuditTrail.PageArea = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionArea = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtAreaCode.Text
                        If Not cAuditTrail.CreateActionTrailArea(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Response.Redirect("Area_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class