Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class Position_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            lblJudul.Text = "Detail"

                            If String.IsNullOrEmpty(Session("PositionDetail.pk")) Then
                                Response.Redirect("Position_View.aspx")
                            End If
                            Dim PkId As String = Session("PositionDetail.pk")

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

                            txtPositionCode.Enabled = False
                            txtPositionName.Enabled = False
                            txtDescription.Enabled = False



                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByPPosition = Session("UserPK")
                            cAuditTrail.PICDatePPosition = Date.Now
                            cAuditTrail.PagePPosition = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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
        Response.Redirect("Position_view.aspx")
    End Sub

End Class