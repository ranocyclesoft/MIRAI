Imports System.IO
Imports ClsMaxfoss

Public Class NCR_Detail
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
                            If String.IsNullOrEmpty(Session("IncompatibilityDetail.Pk")) Then
                                Response.Redirect("Incompatibility_View.aspx")
                            End If
                            Dim PkId As String = Session("IncompatibilityDetail.Pk")

                            Dim cNCR As New ClsIncompatibility
                            cNCR.PkIncom = PkId
                            If cNCR.RetrieveIncoms(strErrorMessage) Then
                                txtCode.Text = cNCR.CodeIncom
                                txtStarttime.Text = cNCR.DateIncom.ToString("dd-MMM-yyyy")
                                'hfDepartment.Value = cDriver.DepartmentIncom
                                txtDepartmentfrom.Text = cNCR.DepartmentIncompa
                                'hfDepartment.Value = cDriver.DepartmentToIncom
                                txtDepartmentTo.Text = cNCR.DepartmentToIncompa
                                txtDesc.Text = cNCR.DescCon
                                txtRoot.Text = cNCR.RootIncom
                                txtdateroot.Text = cNCR.DateRoot
                                txtCorective.Text = cNCR.CorectiveIncom
                                txtdateAction.Text = cNCR.DateAction
                                CheckBox1.Checked = cNCR.Status

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsIncompatibility
                            cAuditTrail.PICByIncom = Session("IncompatibilityPK")
                            cAuditTrail.PICDateIncom = Date.Now
                            cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionIncom = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailIncom(strErrorMessage) Then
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
        Response.Redirect("NCR_View.aspx")
    End Sub
End Class