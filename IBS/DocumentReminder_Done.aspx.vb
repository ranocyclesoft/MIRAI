Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class DocumentReminder_Done
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            ViewState("DetailsDocument") = ""

                            If String.IsNullOrEmpty(Session("DocumentReminder.Done")) Then
                                Response.Redirect("DocumentReminder_List.aspx")
                            End If
                            Dim PkId As String = Session("DocumentReminder.Done")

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

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsUtility
                            cAuditTrail.PICByEmpReminder = Session("UserPK")
                            cAuditTrail.PICDateEmpReminder = Date.Now
                            cAuditTrail.PageEmpReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Done.aspx"
                            cAuditTrail.DescriptionER = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailEmpReminder(strErrorMessage) Then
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
        Response.Redirect("DocumentReminder_List.aspx")
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If cbDone.Checked = False Then
                strErrorMessage += "Reminder Done Must Be Checked.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cDocumentReminder As New clsReminder
            cDocumentReminder.Pk_InventoryDocumentHeader = Session("DocumentReminder.Done")
            cDocumentReminder.ReminderDone = cbDone.Checked

            cDocumentReminder.PICByDocumentReminder = Session("UserPK")
            cDocumentReminder.PICDateDocumentReminder = Date.Now


            If cDocumentReminder.EditDocumentReminderDone(strErrorMessage) Then 'And cEmployeeReminder.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New clsReminder
                cAuditTrail.TypeDocumentReminder = "Done"
                cAuditTrail.PICByDocumentReminder = Session("UserPK")
                cAuditTrail.PICDateDocumentReminder = Date.Now
                cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Done.aspx"
                cAuditTrail.DescriptionDocumentReminder = "Done Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cDocumentReminder.DocumentCode
                If Not cAuditTrail.CreateActionTrailDocumentReminder(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("DocumentReminder_List.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub LnkDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim dtDocument As DataTable = ViewState("DetailsDocument")


            Dim row As GridViewRow = DirectCast(DirectCast(sender, Control).Parent.Parent, GridViewRow)
            Dim rowIndex As Int16 = row.DataItemIndex
            Dim myByteList As Byte() = DirectCast(dtDocument.Rows(rowIndex).Item("isiFile"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" &
                               dtDocument.Rows(rowIndex).Item("FileName"))
            Response.Charset = ""
            Me.EnableViewState = False
            Response.ContentType = ""
            Response.BinaryWrite(myByteList)
            Response.End()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class