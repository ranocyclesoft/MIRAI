Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class Position_Edit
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
                            lblJudul.Text = "Edit"
                            btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            txtDepartment.Attributes.Add("readonly", "readonly")

                            btnBrowsePositionHead.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfPositionHead.ClientID & "','" & txtPositionHead.ClientID & "')")
                            txtPositionHead.Attributes.Add("readonly", "readonly")

                            btnBrowsePositionSub.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfSubordinate.ClientID & "','" & txtSubordinat.ClientID & "')")
                            txtSubordinat.Attributes.Add("readonly", "readonly")


                            If String.IsNullOrEmpty(Session("PositionEdit.pk").ToString) Then
                                Response.Redirect("Position_View.aspx")
                            End If
                            Dim PkId As String = Session("PositionEdit.pk")


                            Dim cPosition As New clsHRD
                            cPosition.PkPPosition = PkId
                            If cPosition.RetrievePPositionPK(strErrorMessage) Then
                                txtPositionCode.Text = cPosition.PPositionCode
                                txtPositionName.Text = cPosition.PPositionName
                                txtDescription.Text = cPosition.PPositionDescription.Replace("[newline]", Environment.NewLine)
                                CheckBox1.Checked = cPosition.VehiclePPosition
                                hfDepartment.Value = cPosition.FkDepartmentPosition
                                hfPositionHead.Value = cPosition.FkPositionHead
                                hfSubordinate.Value = cPosition.FkSubordinate
                                txtPositionHead.Text = cPosition.PositionHead
                                txtSubordinat.Text = cPosition.PositionSub
                                txtDepartment.Text = cPosition.DepartmentPosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPPosition = Session("UserPK")
                            cAuditTrail.PICDatePPosition = Date.Now
                            cAuditTrail.PagePPosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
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

    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnCancel.Click
        Response.Redirect("Position_View.aspx")
    End Sub




    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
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

            Dim cPosition As New clsHRD
            cPosition.PkPPosition = Session("PositionEdit.pk")
            cPosition.PPositionCode = txtPositionCode.Text
            cPosition.PPositionName = txtPositionName.Text
            cPosition.VehiclePPosition = CheckBox1.Checked
            cPosition.PPositionDescription = txtDescription.Text
            cPosition.VehiclePPosition = CheckBox1.Checked

            cPosition.FkDepartmentPosition = hfDepartment.Value
            cPosition.FkPositionHead = hfPositionHead.Value
            cPosition.FkSubordinate = hfSubordinate.Value

            cPosition.PICByPPosition = Session("UserPK")

            If cPosition.CheckPositionUpdate(strErrorMessage) Then
                If cPosition.ResultPPosition = 0 Then
                    If cPosition.EditPosition(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypePPosition = "Edit"
                        cAuditTrail.PICByPPosition = Session("UserPK")
                        cAuditTrail.PICDatePPosition = Date.Now
                        cAuditTrail.PagePPosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx"
                        cAuditTrail.DescriptionPPosition = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPositionCode.Text
                        If Not cAuditTrail.CreateActionTrailPosition(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Position_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Position Code Already Exist. Please Insert Different Position Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


End Class