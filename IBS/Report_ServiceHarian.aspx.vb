Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Public Class Report_ServiceHariann
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'getYear()
        Try
            Dim cServiceTask As New clsMaintenance
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            'btnBrowseItemCat.Attributes.Add("onclick", "javascript:return OpenPopupItemType('" & hfItemCat.ClientID & "','" & txtitemcat.ClientID & "')")
                            'txtitemcat.Attributes.Add("readonly", "readonly")
                            'txtname.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsMaintenance

                            cAuditTrail.PICByServiceTask = Session("UserPK")
                            cAuditTrail.PICDateServiceTask = Date.Now
                            cAuditTrail.PageServiceTask = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.DescriptionServiceTask = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailServiceTask(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            OpenReport()
                        Else
                            OpenReport()
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1

                ViewState("SortColumn") = "DateServiceTask"
                ViewState("SortDirection") = "ASC"
                ' btnBrowseItemCat.Attributes.Add("onclick", "javascript:return OpenPopupItemType('" & hfItemCat.ClientID & "','" & txtitemcat.ClientID & "')")
                ' txtitemcat.Attributes.Add("readonly", "readonly")
                'txtname.Attributes.Add("readonly", "readonly")

                cServiceTask.PICByServiceTask = Session("UserPK")
                cServiceTask.PICDateServiceTask = Date.Now
                cServiceTask.PageServiceTask = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_ServiceHarian.aspx"
                cServiceTask.DescriptionServiceTask = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cServiceTask.CreateAccessTrailServiceTask(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnGenerate_Click(sender As Object, e As EventArgs) Handles btnGenerate.Click

        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtStartdate.Text) Then
                strErrorMessage += "Start Date Must Be Selected In.<br />"
            End If

            If String.IsNullOrEmpty(txtEnddate.Text) Then
                strErrorMessage += "End Date Must Be Selected In.<br />"
            End If

            'If String.IsNullOrEmpty(txtitemcat.Text) Then
            '    strErrorMessage += "Item Category Name Must Be Selected In.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_ServiceHarian.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_ServiceHarian.rpt"))

                Dim connectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim SConn As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(connectionString)

                With crConnectionInfo

                    .ServerName = SConn.DataSource
                    .DatabaseName = SConn.InitialCatalog
                    .UserID = SConn.UserID
                    .Password = SConn.Password
                End With

                CrTables = cryRpt.Database.Tables
                For Each CrTable In CrTables
                    crtableLogoninfo = CrTable.LogOnInfo
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo
                    CrTable.ApplyLogOnInfo(crtableLogoninfo)
                Next

                Dim crParameterFieldDefinitions As ParameterFieldDefinitions
                Dim crParameterFieldDefinition As ParameterFieldDefinition
                Dim crParameterValues As New ParameterValues
                Dim crParameterDiscreteValue As New ParameterDiscreteValue

                crParameterDiscreteValue.Value = CDate(txtStartdate.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = CDate(txtEnddate.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = txtitemcat.Text 'Session("BranchReport") 'hfBranch.Value
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Category")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = txtnamecontact.Text 'Session("BranchReport") 'hfBranch.Value
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@PeriodMonth")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = txtnamecontact.Text
                ''crParameterDiscreteValue.Value = txtEndDateSearch.Text 'Session("BranchReport") 'hfBranch.Value
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@PeriodYear")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                ReportServiceHarian.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Private Sub OpenReport()
        Try

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_ServiceHarian.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_ServiceHarian.rpt"))

                Dim connectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim SConn As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(connectionString)

                With crConnectionInfo

                    .ServerName = SConn.DataSource
                    .DatabaseName = SConn.InitialCatalog
                    .UserID = SConn.UserID
                    .Password = SConn.Password
                End With

                CrTables = cryRpt.Database.Tables
                For Each CrTable In CrTables
                    crtableLogoninfo = CrTable.LogOnInfo
                    crtableLogoninfo.ConnectionInfo = crConnectionInfo
                    CrTable.ApplyLogOnInfo(crtableLogoninfo)
                Next

                Dim crParameterFieldDefinitions As ParameterFieldDefinitions
                Dim crParameterFieldDefinition As ParameterFieldDefinition
                Dim crParameterValues As New ParameterValues
                Dim crParameterDiscreteValue As New ParameterDiscreteValue

                crParameterDiscreteValue.Value = CDate(txtStartdate.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = CDate(txtEnddate.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                ReportServiceHarian.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Private Sub getYear()
    '    Dim dsMsPayrollSalary As New DataSet
    '    Dim cMsPayrollSalary As New clsHRD
    '    cMsPayrollSalary.SearchTermSalary = ""
    '    cMsPayrollSalary.CurrentPageSalary = 0
    '    cMsPayrollSalary.OrderTermSalary = "YearNum DESC"
    '    If cMsPayrollSalary.RetrieveYear(dsMsPayrollSalary, strErrorMessage) Then
    '        If dsMsPayrollSalary.Tables(0).Rows.Count > 0 Then
    '            DDLYears.DataSource = dsMsPayrollSalary.Tables(0)
    '            DDLYears.DataTextField = "YearNum"
    '            DDLYears.DataValueField = "YearNum"
    '            DDLYears.DataBind()
    '            DDLYears.SelectedIndex = 0
    '        Else
    '            Throw New Exception("Empty Year")
    '        End If
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub
End Class