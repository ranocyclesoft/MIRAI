Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ServiceTask_Replace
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
                            If String.IsNullOrEmpty(Session("ServiceTaskDetail.Pk").ToString) Then
                                Response.Redirect("ServiceTask_View.aspx")
                            End If
                            Dim PkId As String = Session("ServiceTaskDetail.Pk")

                            Dim cServiceTask As New clsMaintenance
                            cServiceTask.PkServiceTask = PkId
                            If cServiceTask.RetrieveServicesTask(dsData, strErrorMessage) Then
                                txtno.Text = cServiceTask.CodeServiceTask
                                txtdateservis.Text = cServiceTask.DateServiceTask
                                'hfType.Value = cBranch.FkMachineServiceTask
                                txttipe.Text = cServiceTask.MachineServiceTaskType
                                txttype.Text = cServiceTask.CodeMachineServiceTask
                                txtNameMesin.Text = cServiceTask.NameMachineServiceTask
                                rbtype.SelectedValue = cServiceTask.ServiceTaskType

                                Dim dsDataDetail1 As New DataSet
                                If cServiceTask.RetrieveDetilServiceTask(dsDataDetail1, strErrorMessage) Then
                                    ViewState("ServiceTask_Detail.dtTask") = ""
                                    Dim dtTask As DataTable = dsDataDetail1.Tables(0)
                                    ViewState("ServiceTask_Detail.dtTask") = dtTask
                                    If dtTask.Rows.Count = 0 Then
                                        dtTask.Rows.Add()
                                        gvReplace.DataSource = dtTask
                                        gvReplace.DataBind()
                                        gvReplace.Rows(0).Cells(10).Visible = False
                                        gvReplace.Rows(0).Cells(11).Visible = False
                                    Else
                                        gvReplace.DataSource = dtTask
                                        gvReplace.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New clsMaintenance
                                cAuditTrail.PICByServiceTask = Session("UserPK")
                                cAuditTrail.PICDateServiceTask = Date.Now
                                cAuditTrail.PageServiceTask = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionServiceTask = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailServiceTask(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("ServiceTask_View.aspx")
    End Sub
End Class