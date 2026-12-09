
Imports ClsMaxfoss
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Public Class Report_PrintDeliveryNote
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = 'DeliveryNote_View.aspx'")
                    If Not Row.Item("isPrint_GroupAccess") Then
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
                            OpenReport()
                        Else
                            OpenReport()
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
    Private Sub OpenReport()
        Try
            If Not Session("DeliveryNote.Print") Is Nothing Then
                Dim reportDocument As New ReportDocument
                reportDocument.Load(Server.MapPath("~\ReportTemplate\Rpt_DeliveryNotePrint.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo


                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Rpt_DeliveryNotePrint.rpt"))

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

                crParameterDiscreteValue.Value = Session("DeliveryNote.Print")
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Pk")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = Session("SalesInvoice.Print")
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@PkSISO")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = Session("SalesInvoice.Print")
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@PkSIPO")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = Session("SalesInvoice.Print")
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@PkSIDN")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'crParameterDiscreteValue.Value = txtEndDateSearch.Text 'Session("BranchReport") 'hfBranch.Value
                'crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                'crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndDate")
                'crParameterValues = crParameterFieldDefinition.CurrentValues

                'crParameterValues.Clear()
                'crParameterValues.Add(crParameterDiscreteValue)
                'crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                'Dim crParameterFieldDefinitions As ParameterFieldDefinitions
                'Dim crParameterFieldDefinition As ParameterFieldDefinition
                'Dim crParameterValues As New ParameterValues
                'Dim crParameterDiscreteValue As New ParameterDiscreteValue


                'Dim paramField As New ParameterField
                'Dim paramFields As New ParameterFields
                'Dim paramDiscreteValue As New ParameterDiscreteValue
                'Dim InfoServer As String
                'Dim InfoDatabase As String
                'Dim InfoUsername As String
                'Dim InfoPassword As String

                'InfoServer = System.Configuration.ConfigurationManager.AppSettings("InfoServer")
                'InfoDatabase = System.Configuration.ConfigurationManager.AppSettings("InfoDatabase")
                'InfoUsername = System.Configuration.ConfigurationManager.AppSettings("InfoUsername")
                'InfoPassword = System.Configuration.ConfigurationManager.AppSettings("InfoPassword")

                'reportDocument.Load(Server.MapPath("ReportTemplate/Report_Quotation.rpt"))
                'reportDocument.SetDatabaseLogon(InfoUsername, InfoPassword, InfoServer, InfoDatabase)
                CrystalReportViewer1.ReportSource = cryRpt

                'reportDocument.SetParameterValue("@Pk", CInt(Session("PkID")))
            Else
                Response.Redirect("DeliveryNote_Detail.aspx")
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Session("DeliveryNote.Print") = Nothing
        Response.Redirect("DeliveryNote_Detail.aspx")
    End Sub
End Class