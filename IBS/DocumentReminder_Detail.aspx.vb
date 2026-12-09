Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Imports System.Configuration
Imports ClsMaxfoss
Public Class DocumentReminder_Detail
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

                            If String.IsNullOrEmpty(Session("DocumentReminderDetail.Pk")) Then
                                Response.Redirect("DocumentReminder_View.aspx")
                            End If
                            Dim PkId As String = Session("DocumentReminderDetail.Pk")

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

                            Dim cAuditTrail As New clsReminder
                            cAuditTrail.PICByDocumentReminder = Session("UserPK")
                            cAuditTrail.PICDateDocumentReminder = Date.Now
                            cAuditTrail.PageDocumentReminder = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionDocumentReminder = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDocumentReminder(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("DocumentReminder_View.aspx")
    End Sub

    Protected Sub LnkDocument_Click(ByVal sender As Object, ByVal e As System.EventArgs)
        Try

            Dim dtDocument As DataTable = ViewState("DetailsDocument")

            Dim row As GridViewRow = DirectCast(DirectCast(sender, Control).Parent.Parent, GridViewRow)
            Dim rowIndex As Int32 = row.DataItemIndex
            Dim myByteList As Byte() = DirectCast(dtDocument.Rows(rowIndex).Item("IsiFile"), Byte())

            Response.AddHeader("content-disposition", "attachment;filename=" &
                               dtDocument.Rows(rowIndex).Item("FileName"))
            Response.Charset = ""
            Me.EnableViewState = False
            Response.ContentType = ContentType
            Response.BinaryWrite(myByteList)
            Response.Flush()
            Response.End()


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub DownloadFile(sender As Object, e As EventArgs)
    '    Dim Pk_InventoryDocumentDetail As Integer = Integer.Parse(TryCast(sender, LinkButton).CommandArgument)
    '    Dim bytes As Byte()
    '    Dim fileName As String, contentType As String
    '    Dim constr As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
    '    Using con As New SqlConnection(constr)
    '        Using cmd As New SqlCommand()
    '            cmd.CommandText = "select DocumentCode, IsiFile, FileName from Tr_InventoryDocumentDetail where Pk_InventoryDocumentDetail=@Pk_InventoryDocumentDetail"
    '            cmd.Parameters.AddWithValue("@Pk_InventoryDocumentDetail", Pk_InventoryDocumentDetail)
    '            cmd.Connection = con
    '            con.Open()
    '            Using sdr As SqlDataReader = cmd.ExecuteReader()
    '                sdr.Read()
    '                bytes = DirectCast(sdr("IsiFile"), Byte())
    '                contentType = sdr("FileName").ToString()
    '                fileName = sdr("DocumentCode").ToString()
    '            End Using
    '            con.Close()
    '        End Using
    '    End Using
    '    Response.Clear()
    '    Response.Buffer = True
    '    Response.Charset = ""
    '    Response.Cache.SetCacheability(HttpCacheability.NoCache)
    '    Response.ContentType = contentType
    '    Response.AppendHeader("Content-Disposition", "attachment; filename=" + fileName)
    '    Response.BinaryWrite(bytes)
    '    Response.Flush()
    '    Response.End()
    'End Sub
End Class