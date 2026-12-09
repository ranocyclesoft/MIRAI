Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Position_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'Position_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "New"

                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            btnBrowsePositionHead.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfPositionHead.ClientID & "','" & txtPositionHead.ClientID & "')")
                            txtPositionHead.Attributes.Add("readonly", "readonly")

                            btnBrowsePositionSub.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfSubordinate.ClientID & "','" & txtSubordinat.ClientID & "')")
                            txtSubordinat.Attributes.Add("readonly", "readonly")

                            hfSubordinate.Value = 0

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPPosition = Session("UserPK")
                            cAuditTrail.PICDatePPosition = Date.Now
                            cAuditTrail.PagePPosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionPPosition = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPosition(strErrorMessage) Then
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPositionCode.Text) Then
                strErrorMessage += "Position Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPositionName.Text) Then
                strErrorMessage += "Position Name Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtDepartment.Text) Then
                strErrorMessage += "Department Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtPositionHead.Text) Then
                strErrorMessage += "Position Head Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPayrollPosition As New clsHRD
            cPayrollPosition.PPositionCode = txtPositionCode.Text
            cPayrollPosition.PPositionDescription = txtDescription.Text
            cPayrollPosition.PPositionName = txtPositionName.Text
            cPayrollPosition.VehiclePPosition = CheckBox1.Checked

            cPayrollPosition.FKDepartmentPosition = hfDepartment.Value
            cPayrollPosition.FkPositionHead = hfPositionHead.Value
            cPayrollPosition.FkSubordinate = hfSubordinate.Value


            cPayrollPosition.PICByPPosition = Session("UserPk")
            If cPayrollPosition.CheckPositionInsert(strErrorMessage) Then
                If cPayrollPosition.ResultPPosition = 0 Then
                    If cPayrollPosition.CreatePosition(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypePPosition = "Create New"
                        cAuditTrail.PICByPPosition = Session("UserPK")
                        cAuditTrail.PICDatePPosition = Date.Now
                        cAuditTrail.PagePPosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionPPosition = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPositionCode.Text
                        If Not cAuditTrail.CreateActionTrailPosition(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Position_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                Else
                    Throw New Exception("Position Already Exist.Please Insert Different Plant Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancel.Click
        Response.Redirect("Position_View.aspx")
    End Sub
End Class