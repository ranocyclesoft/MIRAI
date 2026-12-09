Imports System.IO
Imports ClsMaxfoss

Public Class NCR_Delete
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
                            If Not Page.IsPostBack Then

                                RootCause.Visible = False
                                Corrective.Visible = False

                                If String.IsNullOrEmpty(Session("IncompatibilityDelete.Pk")) Then
                                    Response.Redirect("Incompatibility_View.aspx")
                                End If
                                Dim PkId As String = Session("IncompatibilityDelete.Pk")

                                Dim cNCR As New ClsIncompatibility
                                cNCR.PkIncom = PkId
                                If cNCR.RetrieveIncoms(strErrorMessage) Then
                                    txtCode.Text = cNCR.CodeIncom
                                    txtStarttime.Text = cNCR.DateIncom.ToString("dd-MMM-yyyy")
                                    hfDepartmentFrom.Value = cNCR.DepartmentIncom
                                    txtDepartmentfrom.Text = cNCR.DepartmentIncompa
                                    hfDepartmentTo.Value = cNCR.DepartmentToIncom
                                    txtDepartmentTo.Text = cNCR.DepartmentToIncompa
                                    txtDesc.Text = cNCR.DescCon
                                    'txtRoot.Text = cNCR.RootIncom
                                    'txtdateroot.Text = cNCR.DateRoot
                                    'txtCorective.Text = cNCR.CorectiveIncom
                                    'txtdateaction.Text = cNCR.DateAction
                                    'CheckBox1.Checked = cNCR.Status
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New ClsIncompatibility
                                cAuditTrail.PICByIncom = Session("UserPK")
                                cAuditTrail.PICDateIncom = Date.Now
                                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                cAuditTrail.DescriptionIncom = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailIncom(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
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
        Response.Redirect("NCR_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try

            Dim cNCR As New ClsIncompatibility
            cNCR.PkIncom = Session("IncompatibilityDelete.Pk")
            cNCR.PICByIncom = Session("UserPK")
            cNCR.PICDateIncom = Date.Now
            cNCR.CodeIncom = txtCode.Text
            cNCR.DepartmentIncom = hfDepartmentFrom.Value
            cNCR.DepartmentToIncom = hfDepartmentTo.Value
            cNCR.RootIncom = txtRoot.Text
            'If cVehicle.CheckIncom(strErrorMessage) Then
            If cNCR.RemoveIncom(strErrorMessage) Then
                Dim cAuditTrail As New ClsIncompatibility
                cAuditTrail.TypeIncom = "Delete"
                cAuditTrail.PICByIncom = Session("UserPK")
                cAuditTrail.PICDateIncom = Date.Now
                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionIncom = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailIncom(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("NCR_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class