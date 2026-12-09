Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ServiceTask_Delete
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
                            If String.IsNullOrEmpty(Session("ServiceTaskDelete.Pk").ToString) Then
                                Response.Redirect("ServiceTask_View.aspx")
                            End If
                            Dim PkId As String = Session("ServiceTaskDelete.Pk")

                            Dim cServiceTask As New clsMaintenance
                            cServiceTask.PkServiceTask = PkId
                            If cServiceTask.RetrieveServicesTask(dsData, strErrorMessage) Then
                                txtno.Text = cServiceTask.CodeServiceTask
                                txtdateservis.Text = cServiceTask.DateServiceTask
                                hfType.Value = cServiceTask.FkMachineServiceTask
                                txttipe.Text = cServiceTask.ItemTask
                                txttype.Text = cServiceTask.CodeMachineServiceTask
                                hfplanttask.Value = cServiceTask.FkPlanServiceTask
                                txtplanttask.Text = cServiceTask.PlantName
                                txtNameMesin.Text = cServiceTask.NameMachineServiceTask
                                rbtype.SelectedValue = cServiceTask.ServiceTaskType

                                Dim dsDataDetail As New DataTable
                                If cServiceTask.RetrieveDetilServiceTask(dsDataDetail, strErrorMessage) Then

                                    ViewState("ServiceTask_Delete.dtTask") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvTask.DataSource = dsDataDetail
                                        gvTask.DataBind()
                                        'gvTask.Rows(0).Cells(10).Visible = False
                                        'gvTask.Rows(0).Cells(11).Visible = False
                                    Else
                                        gvTask.DataSource = dsDataDetail
                                        gvTask.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            'comment by rano 08-03-2024
                            'Dim dsDataDetail1 As New DataTable 
                            'If cServiceTask.RetrieveDetilServiceTaskReplace(dsDataDetail1, strErrorMessage) Then

                            '    ViewState("ServiceTask_Delete.Replace") = dsDataDetail1
                            '    If dsDataDetail1.Rows.Count = 0 Then
                            '        dsDataDetail1.Rows.Add()
                            '        GridView1.DataSource = dsDataDetail1
                            '        GridView1.DataBind()
                            '        'gvTask.Rows(0).Cells(10).Visible = False
                            '        'gvTask.Rows(0).Cells(11).Visible = False
                            '    Else
                            '        GridView1.DataSource = dsDataDetail1
                            '        GridView1.DataBind()
                            '    End If
                            'End If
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
                    'End If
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

    Protected Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Try
            Dim cServiceTask As New clsMaintenance
            cServiceTask.PkServiceTask = Session("ServiceTaskDelete.Pk")
            cServiceTask.PICByServiceTask = Session("UserPK")
            cServiceTask.PICDateServiceTask = Date.Now
            cServiceTask.CodeServiceTask = txtno.Text
            'If cServiceTask.CheckServiceTask(strErrorMessage) Then
            If cServiceTask.RemoveServiceTask(strErrorMessage) Then
                Dim cAuditTrail As New clsMaintenance
                cAuditTrail.TypeServiceTask = "Delete"
                cAuditTrail.PICByServiceTask = Session("UserPK")
                cAuditTrail.PICDateServiceTask = Date.Now
                cAuditTrail.PageServiceTask = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionServiceTask = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtno.Text
                If Not cAuditTrail.CreateActionTrailServiceTask(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ServiceTask_View.aspx")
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