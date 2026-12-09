Imports ClsMaxfoss
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Imports System.Globalization

Public Class Report_EmployeeWarningPeriode
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Private Function ChangeDateFormat(ByVal DatToConvert As String) As String
        Dim StrReturn As String = DatToConvert

        If String.IsNullOrEmpty(StrReturn) Then
            Return StrReturn
        Else
            Select Case StrReturn.Split("-")(1)
                Case "Jan"
                    StrReturn = StrReturn.Split("-")(2) & "-01-" & StrReturn.Split("-")(0)
                Case "Feb"
                    StrReturn = StrReturn.Split("-")(2) & "-02-" & StrReturn.Split("-")(0)
                Case "Mar"
                    StrReturn = StrReturn.Split("-")(2) & "-03-" & StrReturn.Split("-")(0)
                Case "Apr"
                    StrReturn = StrReturn.Split("-")(2) & "-04-" & StrReturn.Split("-")(0)
                Case "May"
                    StrReturn = StrReturn.Split("-")(2) & "-05-" & StrReturn.Split("-")(0)
                Case "Jun"
                    StrReturn = StrReturn.Split("-")(2) & "-06-" & StrReturn.Split("-")(0)
                Case "Jul"
                    StrReturn = StrReturn.Split("-")(2) & "-07-" & StrReturn.Split("-")(0)
                Case "Aug"
                    StrReturn = StrReturn.Split("-")(2) & "-08-" & StrReturn.Split("-")(0)
                Case "Sep"
                    StrReturn = StrReturn.Split("-")(2) & "-09-" & StrReturn.Split("-")(0)
                Case "Oct"
                    StrReturn = StrReturn.Split("-")(2) & "-10-" & StrReturn.Split("-")(0)
                Case "Nov"
                    StrReturn = StrReturn.Split("-")(2) & "-11-" & StrReturn.Split("-")(0)
                Case "Dec"
                    StrReturn = StrReturn.Split("-")(2) & "-12-" & StrReturn.Split("-")(0)
            End Select
        End If

        Return StrReturn
    End Function

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath) & "'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        Else

                            strErrorMessage = ""

                            If String.IsNullOrEmpty(strErrorMessage) Then
                                Dim rptDoc As ReportDocument = New ReportDocument
                                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_EmployeeAndShift.rpt"))
                                Dim crtableLogoninfos As New TableLogOnInfos
                                Dim crtableLogoninfo As New TableLogOnInfo
                                Dim CrTables As Tables
                                Dim CrTable As Table
                                Dim crConnectionInfo As New ConnectionInfo

                                Dim cryRpt As New ReportDocument
                                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_EmployeeWarningForm.rpt"))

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

                                Dim vtxtMonth As String = DateTime.ParseExact(txtDateStartSearch.Text.Substring(0, 3), "MMM", CultureInfo.CurrentCulture).Month

                                Dim monthsalary As Integer = Int32.Parse(vtxtMonth)
                                Dim yearsalary As Integer = Int32.Parse(txtDateStartSearch.Text.Substring(4, 4))
                                'crParameterDiscreteValue.Value = txtcode.Text 'Session("BranchReport") 'hfBranch.Value

                                crParameterDiscreteValue.Value = monthsalary
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Month")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                crParameterDiscreteValue.Value = yearsalary
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Year")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                ReportEmployeeWarningPeriode.ReportSource = cryRpt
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

    Private Sub btnViewReport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnViewReport.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtDateStartSearch.Text) Then
                strErrorMessage += "Month Periode Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_EmployeeWarningForm.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_EmployeeWarningForm.rpt"))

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

                Dim vtxtMonth As String = DateTime.ParseExact(txtDateStartSearch.Text.Substring(0, 3), "MMM", CultureInfo.CurrentCulture).Month

                Dim monthsalary As Integer = Int32.Parse(vtxtMonth)
                Dim yearsalary As Integer = Int32.Parse(txtDateStartSearch.Text.Substring(4, 4))
                'crParameterDiscreteValue.Value = txtcode.Text 'Session("BranchReport") 'hfBranch.Value          

                crParameterDiscreteValue.Value = monthsalary
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Month")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = yearsalary
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Year")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                ReportEmployeeWarningPeriode.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Sub GetData()
        Try
            'Dim cOvertime As New clsHRD

            'cOvertime.CurrentPageOvertime = ViewState("CurrentPage")
            'cOvertime.OrderTermOvertime = ViewState("SortColumn") & " " & ViewState("SortDirection")
            'Dim dsData As New DataSet
            'If cOvertime.RetrieveWarningView(dsData, strErrorMessage) Then
            '    Dim dvData As DataView = dsData.Tables(0).DefaultView
            '    gvData.DataSource = dvData
            '    gvData.DataBind()

            '    TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
            '    ViewState("TotalPage") = TotalPage
            '    lblTotalPage.Text = " of " & TotalPage
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
End Class