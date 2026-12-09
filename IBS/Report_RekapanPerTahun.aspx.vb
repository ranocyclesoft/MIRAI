Imports ClsMaxfoss
Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Public Class Report_RekapanPerTahun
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
        getYear()
        Try
            Dim cReject As New ClsQC
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            ' btnBrowseItemCat.Attributes.Add("onclick", "javascript:return OpenPopupItemType('" & hfItemCat.ClientID & "','" & txtitemcat.ClientID & "')")
                            'txtitemcat.Attributes.Add("readonly", "readonly")
                            'txtname.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsQC
                            cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                            cAuditTrail.PICDateRejectAnalysis = Date.Now
                            cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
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

                ViewState("SortColumn") = "ItemCategoryCode"
                ViewState("SortDirection") = "ASC"
                'btnBrowseItemCat.Attributes.Add("onclick", "javascript:return OpenPopupItemType('" & hfItemCat.ClientID & "','" & txtitemcat.ClientID & "')")
                'txtitemcat.Attributes.Add("readonly", "readonly")
                'txtname.Attributes.Add("readonly", "readonly")

                cReject.PICByRejectAnalysis = Session("UserPK")
                cReject.PICDateRejectAnalysis = Date.Now
                cReject.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_RejectCategory.aspx"
                cReject.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cReject.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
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

            If String.IsNullOrEmpty(ddlMonth.Text) Then
                strErrorMessage += "Month Must Be Selected In.<br />"
            End If

            If String.IsNullOrEmpty(DDLYears.Text) Then
                strErrorMessage += "Year Must Be Selected In.<br />"
            End If

            'If String.IsNullOrEmpty(txtitemcat.Text) Then
            '    strErrorMessage += "Item Category Name Must Be Selected In.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_SasaranMutuPerTahun.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_SasaranMutuPerTahun.rpt"))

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

                crParameterDiscreteValue.Value = (ddlMonth.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = (DDLYears.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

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

                ReportRekapanPerTahun.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Private Sub getYear()
        Dim dsRejectData As New DataSet
        Dim cRejectData As New ClsQC
        cRejectData.SearchTermRejectAnalysis = ""
        cRejectData.CurrentPageRejectAnalysis = 0
        cRejectData.OrderTermRejectAnalysis = "YearNum DESC"
        If cRejectData.RetrieveYear(dsRejectData, strErrorMessage) Then
            If dsRejectData.Tables(0).Rows.Count > 0 Then
                DDLYears.DataSource = dsRejectData.Tables(0)
                DDLYears.DataTextField = "YearNum"
                DDLYears.DataValueField = "YearNum"
                DDLYears.DataBind()
                DDLYears.SelectedIndex = 0
            Else
                Throw New Exception("Empty Year")
            End If
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class