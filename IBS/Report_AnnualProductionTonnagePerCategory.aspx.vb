Imports ClsMaxfoss
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Public Class ReportAnnualProductionTonnagePerCategory
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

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

                            getStartYear()
                            getEndYear()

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
                                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_AnnualProductionTonnagePerCategory.rpt"))
                                Dim crtableLogoninfos As New TableLogOnInfos
                                Dim crtableLogoninfo As New TableLogOnInfo
                                Dim CrTables As Tables
                                Dim CrTable As Table
                                Dim crConnectionInfo As New ConnectionInfo

                                Dim cryRpt As New ReportDocument
                                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_AnnualProductionTonnagePerCategory.rpt"))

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



                                crParameterDiscreteValue.Value = DDLStartYears.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartYear")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                crParameterDiscreteValue.Value = DDLEndYears.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndYear")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                ReportAnnualProductionTonnagePerCategory.ReportSource = cryRpt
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


            If String.IsNullOrEmpty(DDLStartYears.SelectedValue) Then
                strErrorMessage += "Start Year Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(DDLEndYears.SelectedValue) Then
                strErrorMessage += "End Year Must Be Filled In.<br />"
            End If
            If CInt(DDLEndYears.SelectedValue) < CInt(DDLStartYears.SelectedValue) Then
                strErrorMessage += "End Year Cannot be less than Start Year.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_AnnualProductionTonnagePerCategory.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_AnnualProductionTonnagePerCategory.rpt"))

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



                crParameterDiscreteValue.Value = DDLStartYears.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartYear")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = DDLEndYears.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndYear")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                ReportAnnualProductionTonnagePerCategory.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Sub getStartYear()
        Dim dsMasterProduction As New DataSet
        Dim cMasterProduction As New ClsMasterProduction
        cMasterProduction.SearchTermPlan = ""
        cMasterProduction.CurrentPagePlan = 0
        cMasterProduction.OrderTermPlan = "YearNum DESC"
        If cMasterProduction.RetrieveYear(dsMasterProduction, strErrorMessage) Then
            If dsMasterProduction.Tables(0).Rows.Count > 0 Then
                DDLStartYears.DataSource = dsMasterProduction.Tables(0)
                DDLStartYears.DataTextField = "YearNum"
                DDLStartYears.DataValueField = "YearNum"
                DDLStartYears.DataBind()
                DDLStartYears.SelectedIndex = 0
            Else
                Throw New Exception("Empty Year")
            End If
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Sub getEndYear()
        Dim dsMasterProduction As New DataSet
        Dim cMasterProduction As New ClsMasterProduction
        cMasterProduction.SearchTermPlan = ""
        cMasterProduction.CurrentPagePlan = 0
        cMasterProduction.OrderTermPlan = "YearNum DESC"
        If cMasterProduction.RetrieveYear(dsMasterProduction, strErrorMessage) Then
            If dsMasterProduction.Tables(0).Rows.Count > 0 Then
                DDLEndYears.DataSource = dsMasterProduction.Tables(0)
                DDLEndYears.DataTextField = "YearNum"
                DDLEndYears.DataValueField = "YearNum"
                DDLEndYears.DataBind()
                DDLEndYears.SelectedIndex = 0
            Else
                Throw New Exception("Empty Year")
            End If
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class