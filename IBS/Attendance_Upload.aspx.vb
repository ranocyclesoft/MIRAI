Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Linq
Imports System.Data.OleDb
Imports System.Data.SqlClient


Partial Public Class Attendance_Upload
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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

                            'getData()

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICByAttedance = Session("UserPK")
                            cAuditTrail.PICDateAttedance = Date.Now
                            cAuditTrail.PageAttedance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionAttedance = "Accessing Page" & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailAttedance(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

        Catch ex As Exception
            'logger.Error(ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    
    Protected Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Response.Redirect("Attendance_View.aspx")
    End Sub

    Protected Sub btnUpload_Click(sender As Object, e As EventArgs) Handles btnUpload.Click
        Try
            strErrorMessage = ""

            Dim cAttendance As New clsHRD
            If String.IsNullOrEmpty(txtAttendanceDate.Text) Then
                strErrorMessage += "Input Date Must Be Selected.<br/>"
            Else
                cAttendance.AttendanceDate = CDate(txtAttendanceDate.Text)
            End If

            If String.IsNullOrEmpty(ViewState("Attendance_Upload")) Then
                strErrorMessage += "File Must Be Uploaded and Button Preview Must Be Click.<br/>"
            Else
                cAttendance.dtDetailAttedance = ViewState("Attendance_Upload")
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            cAttendance.CreatorByAttedance = Session("Username")
            cAttendance.PICByAttedance = Session("UserPK")
            cAttendance.PICDateAttedance = Date.Now
            'If cAttendance.CheckAttendanceExist(strErrorMessage) Then
            '    If cAttendance.ResultAttedance = 0 Then
            If cAttendance.CreateAttendance(strErrorMessage) Then
                        Dim cAuditTrail As New clsHRD
                        cAuditTrail.TypeAttedance = "Create New"
                        cAuditTrail.PICByAttedance = Session("UserPK")
                        cAuditTrail.PICDateAttedance = Date.Now
                        cAuditTrail.PageAttedance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionAttedance = "Create New Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Date " & CDate(txtAttendanceDate.Text)
                        If Not cAuditTrail.CreateActionTrailAttedance(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                            'Throw New Exception("Upload Success")
                        End If
                        Response.Redirect("Attendance_View.aspx")
                        'Else
                        '    Throw New Exception(strErrorMessage)
                    End If
            'Else
            If cAttendance.UpdateAttendance(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeAttedance = "Create New"
                cAuditTrail.PICByAttedance = Session("UserPK")
                cAuditTrail.PICDateAttedance = Date.Now
                cAuditTrail.PageAttedance = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionAttedance = "Create New Page" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Date " & CDate(txtAttendanceDate.Text)
                If Not cAuditTrail.CreateActionTrailAttedance(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                    'Throw New Exception("Upload Success")
                End If
                Response.Redirect("Attendance_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'Throw New Exception("Attendance Date Already Exist.")
            'End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            'logger.Error(ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPreview_Click(sender As Object, e As EventArgs) Handles btnPreview.Click
        Try
            If FUAttendance.HasFile Then

                Dim FileName As String = Path.GetFileName(FUAttendance.PostedFile.FileName)

                Dim Extension As String = Path.GetExtension(FUAttendance.PostedFile.FileName)

                Dim FolderPath As String = ConfigurationManager.AppSettings("FilePath")

                Dim FilePath As String = Server.MapPath(FolderPath + FileName)

                FUAttendance.SaveAs(FilePath)

                Import_To_Grid(FilePath, Extension)
            End If

            ''Get path from web.config file to upload
            'Dim filename As String = String.Empty
            ''To check whether file is selected or not to uplaod
            'strErrorMessage = ""
            'Me.gvAttendance.AllowPaging = True
            'Me.gvAttendance.PageSize = 10
            'If FUAttendance.HasFile Then
            '    Try
            '        Dim allowdFile As String() = {".xls", ".xlsx"}
            '        'Here we are allowing only excel file so verifying selected file pdf or not
            '        Dim FileExt As String = System.IO.Path.GetExtension(FUAttendance.PostedFile.FileName)
            '        'Check whether selected file is valid extension or not
            '        Dim isValidFile As Boolean = allowdFile.Contains(FileExt)
            '        If Not isValidFile Then
            '            strErrorMessage += "Please upload only Excel. <br />"
            '        Else
            '            ' Get size of uploaded file, here restricting size of file
            '            'Dim FileSize As Integer = FUAttendance.PostedFile.ContentLength
            '            'If FileSize <= 2097152 Then
            '            'ViewState("Attendance_Upload") = Nothing
            '            '1048576 byte = 1MB
            '            'Get file name of selected file
            '            filename = Path.GetFileName(Server.MapPath(FUAttendance.FileName))
            '            Dim FilePath As String = Server.MapPath("~/UploadFiles/") + filename
            '            ''Save selected file into server location
            '            FUAttendance.SaveAs(Server.MapPath("~/UploadFiles/") + filename)
            '            ''Get file path
            '            Dim filePathServer As String = Server.MapPath(FilePath) + filename
            '            filePathServer = Replace(filePathServer, "\", "\\")
            '            Dim con As OleDbConnection = Nothing
            '            If FileExt = ".xls" Then
            '                con = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + filePathServer + ";Extended Properties=Excel 8.0;")
            '            ElseIf FileExt = ".xlsx" Then
            '                con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filePathServer + ";Extended Properties=Excel 12.0;")
            '            End If
            '            con.Open()
            '            'Get the list of sheet available in excel sheet
            '            Dim dt As DataTable = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)
            '            'Get first sheet name
            '            Dim getExcelSheetName As String = dt.Rows(0)("Table_Name").ToString()
            '            'Select rows from first sheet in excel sheet and fill into dataset
            '            Dim ExcelCommand As New OleDbCommand("SELECT * FROM [" + getExcelSheetName + "]", con)
            '            Dim ExcelAdapter As New OleDbDataAdapter(ExcelCommand)
            '            Dim ExcelDataSet As New DataSet()
            '            ExcelAdapter.Fill(ExcelDataSet)
            '            con.Close()
            '            'Bind the dataset into gridview to display excel contents
            '            Dim dtAttendance As DataTable = ExcelDataSet.Tables(0)

            '            ViewState("Attendance_Upload") = dtAttendance
            '            Me.gvAttendance.DataSource = dtAttendance
            '            Me.gvAttendance.DataBind()

            '            Me.btnUpload.Visible = True
            '            'Else
            '            '    strErrorMessage += "Attachment file size should not be greater then 1 MB!. <br />"
            '            'End If

            '        End If
            '        If Not String.IsNullOrEmpty(strErrorMessage) Then
            '            Throw New Exception(strErrorMessage)
            '        End If
            '    Catch ex As Exception
            '        cvErrorMessage.IsValid = False
            '        cvErrorMessage.ErrorMessage = "Error occurred while uploading a file: " + ex.Message
            '        Me.gvAttendance.DataSource = ""
            '        Me.gvAttendance.DataBind()
            '    End Try
            'Else
            '    strErrorMessage += "Please select a file to upload. <br />"
            '    If Not String.IsNullOrEmpty(strErrorMessage) Then
            '        Throw New Exception(strErrorMessage)
            '    End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Private Sub Import_To_Grid(ByVal FilePath As String, ByVal Extension As String)

        Dim con As OleDbConnection = Nothing
        Select Case Extension

            Case ".xls"

                'Excel 97-03
                con = New OleDbConnection("Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + FilePath + ";Extended Properties=Excel 8.0;")
                Exit Select

            Case ".xlsx"

                'Excel 07
                con = New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + FilePath + ";Extended Properties=Excel 12.0;")
                Exit Select

        End Select

        Dim cmdExcel As New OleDbCommand()

        Dim oda As New OleDbDataAdapter()

        Dim dt, dt1 As New DataTable()
        'Dim dr As DataRow
        cmdExcel.Connection = con

        'Get the name of First Sheet
        con.Open()

        Dim dtExcelSchema As DataTable

        dtExcelSchema = con.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, Nothing)

        Dim SheetName As String = dtExcelSchema.Rows(0)("TABLE_NAME").ToString()

        con.Close()

        'Read Data from First Sheet

        con.Open()
        'cmdExcel.CommandText = "SELECT AccNo as accNo,EmployeeName as EmployeeName,cast(format(cast(AttendanceDate as date),'dd-MM-yyyy')as varchar(10)) as AttendanceDate,TimeTable as TimeTable,ClockIn as clockIn,ClockOut as ClockOut,AbsentEmployee as AbsentEmployee,MinutesOfLate as MinuteofLate,[Exception] as [Exception]  From [" & SheetName & "]"
        cmdExcel.CommandText = "SELECT *  From [" & SheetName & "]"

        oda.SelectCommand = cmdExcel

        oda.Fill(dt)

        con.Close()

        'Bind Data to GridView

        gvAttendance.Caption = Path.GetFileName(FilePath)

        ViewState("Attendance_Upload") = dt

        gvAttendance.DataSource = dt

        gvAttendance.DataBind()

    End Sub
    Private Sub getDataDetailAttendance()
        Me.gvAttendance.AllowPaging = True
        Me.gvAttendance.PageSize = 10
        Try
            Dim cAttendanceForm As New clsHRD
            cAttendanceForm.PkAttedance = Convert.ToInt64(Session("PkTableAttendanceHeader"))
            cAttendanceForm.SearchTermAttedance = "FkTableAttendanceHeader = " & cAttendanceForm.PkAttedance
            cAttendanceForm.CurrentPageAttedance = 0
            cAttendanceForm.OrderTermAttedance = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("Attendance_Upload") = ""

            Dim dsDataDetail As New DataSet
            If cAttendanceForm.RetrieveAttendanceDetailData(dsDataDetail, strErrorMessage) Then
                Dim dtApproval As DataView = dsDataDetail.Tables(0).DefaultView

                'ViewState("Attendance_Upload") = dtApproval
                gvAttendance.DataSource = dtApproval
                gvAttendance.DataBind()
                ViewState("Attendance_Upload") = dsDataDetail
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
            Me.gvAttendance.DataSource = ""
            Me.gvAttendance.DataBind()
        End Try
    End Sub
    Protected Sub gvAttendance_PageIndexChanging(ByVal sender As Object, ByVal e As GridViewPageEventArgs) Handles gvAttendance.PageIndexChanging
        gvAttendance.PageIndex = e.NewPageIndex

        getDataDetailAttendance()
        'rev
    End Sub
    Protected Sub lbDownloadTemplate_Click(ByVal sender As Object, ByVal e As EventArgs) Handles lbDownloadTemplate.Click
        Dim filename As String = "~/UploadFiles/AttendanceUpload.xlsx"
        If filename <> "" Then
            Dim path As String = Server.MapPath(filename)
            Dim file As New System.IO.FileInfo(path)
            If file.Exists Then
                Response.Clear()
                Response.AddHeader("Content-Disposition", "attachment; filename=" + file.Name)
                Response.AddHeader("Content-Length", file.Length.ToString())
                Response.ContentType = "application/vnd.ms-excel"
                Response.WriteFile(file.FullName)
                Response.[End]()
            Else
                Response.Write("This file does not exist.")
            End If
        End If
    End Sub
    Private Sub getData()
        Try
            Dim cAttendanceForm As New clsHRD
            cAttendanceForm.PkAttedance = Session("PkAttendanceForm").ToString

            cAttendanceForm.RetrieveAttendanceForm(strErrorMessage)

            txtAttendanceDate.Text = cAttendanceForm.AttendanceDate.ToString("dd-MMM-yyyy")
            getDataDetailAttendance()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class