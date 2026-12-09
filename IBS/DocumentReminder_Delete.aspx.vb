Imports System.IO
Imports ClsMaxfoss
Public Class DocumentReminder_Delete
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

                            ViewState("DetailsDocument") = ""

                            If String.IsNullOrEmpty(Session("DocumentReminderDelete.Pk").ToString) Then
                                Response.Redirect("DocumentReminder_View.aspx")
                            End If
                            Dim PkId As String = Session("DocumentReminderDelete.Pk")

                            Dim cDocumentReminder As New clsReminder
                            cDocumentReminder.Pk_InventoryDocumentHeader = PkId
                            If cDocumentReminder.RetrieveDocumentReminderByPk(dsData, strErrorMessage) Then
                                lblDocumentCode.Text = cDocumentReminder.DocumentCode
                                txtActualDate.Text = cDocumentReminder.DocumentActualDate.ToString("dd-MMM-yyyy")
                                txtDocumentName.Text = cDocumentReminder.DocumentName
                                rdbDocumentType.SelectedValue = cDocumentReminder.DocumentType
                                hfEmployee.Value = cDocumentReminder.Fk_Reminder_To_Id
                                txtEmployee.Text = cDocumentReminder.DocumentReminderToName
                                hfDepartment.Value = cDocumentReminder.Fk_MsDepartment
                                txtDepartment.Text = cDocumentReminder.DepartmentName
                                txtDueDate.Text = cDocumentReminder.DocumentDueDate.ToString("dd-MMM-yyyy")
                                txtReminder.Text = cDocumentReminder.ReminderBefore
                                txtRemarks.Text = cDocumentReminder.RemarksDocument.Replace("[newline]", Environment.NewLine)

                                If rdbDocumentType.SelectedValue = "Employee" Then
                                    Employee.Visible = True
                                    Department.Visible = False
                                ElseIf rdbDocumentType.SelectedValue = "Department" Then
                                    Employee.Visible = False
                                    Department.Visible = True
                                End If


                                Dim dsDocument As New DataSet
                                If cDocumentReminder.RetrieveDocumentReminderDetail(dsDocument, strErrorMessage) Then
                                    ViewState("DetailsDocument") = ""
                                    Dim dtDocument As DataTable = dsDocument.Tables(0)
                                    ViewState("DetailsDocument") = dtDocument
                                    If dtDocument.Rows.Count = 0 Then
                                        dtDocument.Rows.Add()
                                        gvItem.DataSource = dtDocument
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dtDocument
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                'hfPosition.Value = cDriver.FkPosition
                                'txtPosition.Text = cDriver.NamePosition
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByCIP = Session("UserPK")
                            cAuditTrail.PICDateCIP = Date.Now
                            cAuditTrail.PageCIP = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionCIP = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCIP(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cDocumentReminder As New clsReminder
            cDocumentReminder.Pk_InventoryDocumentHeader = Session("DocumentReminderDelete.Pk")
            cDocumentReminder.PICByDocumentReminder = Session("UserPK")
            cDocumentReminder.PICDateDocumentReminder = Date.Now
            'If cDocumentReminder.CheckApplication(strErrorMessage) Then
            If cDocumentReminder.RemoveDocumentReminder(strErrorMessage) Then
                Dim cAuditTrail As New clsReminder
                cAuditTrail.TypeDocumentReminder = "Delete"
                cAuditTrail.PICByDocumentReminder = Session("UserPK")
                cAuditTrail.PICDateDocumentReminder = Date.Now
                cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionDocumentReminder = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cDocumentReminder.DocumentCode
                If Not cAuditTrail.CreateActionTrailDocumentReminder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("DocumentReminder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("DocumentReminder_View.aspx")
    End Sub
End Class