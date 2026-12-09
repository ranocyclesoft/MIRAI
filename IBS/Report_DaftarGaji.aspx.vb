Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Imports System.Globalization

Public Class Report_Daftargaji
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'getYear()
        Try
            Dim cSalary As New clsHRD
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowsePosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfCode.ClientID & "','" & txtPosition.ClientID & "')")
                            txtPosition.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsHRD
                            cAuditTrail.PICBySalary = Session("UserPK")
                            cAuditTrail.PicDateSalary = Date.Now
                            cAuditTrail.PageSalary = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.DescriptionSalary = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalary(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1

                ViewState("SortColumn") = "EmployeeCode"
                ViewState("SortDirection") = "ASC"


                btnBrowsePosition.Attributes.Add("onclick", "javascript:return OpenPopupPosition('" & hfCode.ClientID & "','" & txtPosition.ClientID & "')")
                txtPosition.Attributes.Add("readonly", "readonly")

                'btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfName.ClientID & "','" & txtcode.ClientID & "','" & txtname.ClientID & "')")
                'txtcode.Attributes.Add("readonly", "readonly")
                'txtname.Attributes.Add("readonly", "readonly")

                cSalary.PICBySalary = Session("UserPK")
                cSalary.PicDateSalary = Date.Now
                cSalary.PageSalary = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Salary.aspx"
                cSalary.DescriptionSalary = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cSalary.CreateAccessTrailSalary(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnGenerateDaftarGaji_Click(sender As Object, e As EventArgs) Handles btnGenerateDaftarGaji.Click

        Try
            strErrorMessage = ""


            If String.IsNullOrEmpty(txtDateSalary.Text) Then
                strErrorMessage += "Date Salary Must Be Selected In.<br />"
            End If

            If String.IsNullOrEmpty(txtPosition.Text) Then
                strErrorMessage += "Position Must Be Selected In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_DaftarGajiEmployee.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_DaftarGajiEmployee.rpt"))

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

                Dim vtxtMonth As String = DateTime.ParseExact(txtDateSalary.Text.Substring(0, 3), "MMM", CultureInfo.CurrentCulture).Month

                Dim monthsalary As Integer = Int32.Parse(vtxtMonth)
                Dim yearsalary As Integer = Int32.Parse(txtDateSalary.Text.Substring(4, 4))
                'crParameterDiscreteValue.Value = txtcode.Text 'Session("BranchReport") 'hfBranch.Value

                crParameterDiscreteValue.Value = txtPosition.Text
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Position")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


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

                ReportDaftarGaji.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

End Class