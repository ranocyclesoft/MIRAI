Imports ClsMaxfoss
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection

Public Class ReportStockCard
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

                            btnBrowseItem.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseStockCard('" & hfItem.ClientID & "','" & txtitem.ClientID & "', '" & txtitem.ClientID & "')")
                            txtitem.Attributes.Add("readonly", "readonly")

                            btnBrowseWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            txtWarehouse.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        Else
                            'OpenReport()
                            'strErrorMessage = ""

                            'If String.IsNullOrEmpty(strErrorMessage) Then
                            '    Dim rptDoc As ReportDocument = New ReportDocument
                            '    rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_StockCard.rpt"))
                            '    Dim crtableLogoninfos As New TableLogOnInfos
                            '    Dim crtableLogoninfo As New TableLogOnInfo
                            '    Dim CrTables As Tables
                            '    Dim CrTable As Table
                            '    Dim crConnectionInfo As New ConnectionInfo

                            '    Dim cryRpt As New ReportDocument
                            '    cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_StockCard.rpt"))

                            '    Dim connectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                            '    Dim SConn As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(connectionString)

                            '    With crConnectionInfo

                            '        .ServerName = SConn.DataSource
                            '        .DatabaseName = SConn.InitialCatalog
                            '        .UserID = SConn.UserID
                            '        .Password = SConn.Password
                            '    End With

                            '    CrTables = cryRpt.Database.Tables
                            '    For Each CrTable In CrTables
                            '        crtableLogoninfo = CrTable.LogOnInfo
                            '        crtableLogoninfo.ConnectionInfo = crConnectionInfo
                            '        CrTable.ApplyLogOnInfo(crtableLogoninfo)
                            '    Next

                            '    Dim crParameterFieldDefinitions As ParameterFieldDefinitions
                            '    Dim crParameterFieldDefinition As ParameterFieldDefinition
                            '    Dim crParameterValues As New ParameterValues
                            '    Dim crParameterDiscreteValue As New ParameterDiscreteValue

                            '    crParameterDiscreteValue.Value = txtWarehouse.Text
                            '    crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                            '    crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Warehouse")
                            '    crParameterValues = crParameterFieldDefinition.CurrentValues

                            '    crParameterValues.Clear()
                            '    crParameterValues.Add(crParameterDiscreteValue)
                            '    crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                            '    crParameterDiscreteValue.Value = txtitem.Text
                            '    crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                            '    crParameterFieldDefinition = crParameterFieldDefinitions.Item("@ItemName")
                            '    crParameterValues = crParameterFieldDefinition.CurrentValues

                            '    crParameterValues.Clear()
                            '    crParameterValues.Add(crParameterDiscreteValue)
                            '    crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                            '    CrystalReportViewer1.ReportSource = cryRpt
                            'End If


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
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtWarehouse.Text) Then
                strErrorMessage += "Warehouse Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtitem.Text) Then
                strErrorMessage += "Item Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_StockCard.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_StockCard.rpt"))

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

                crParameterDiscreteValue.Value = txtWarehouse.Text
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Warehouse")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                crParameterDiscreteValue.Value = txtitem.Text
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Name")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                ReportStockCard.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Private Sub btnViewReport_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnViewReport.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtWarehouse.Text) Then
                strErrorMessage += "Warehouse Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtitem.Text) Then
                strErrorMessage += "Item Must Be Filled In.<br />"
            End If
            Session("PKWH") = hfWarehouse.Value
            Session("ItemName") = hfItem.Value

            OpenReport()
            '    If Not String.IsNullOrEmpty(strErrorMessage) Then
            '        Throw New Exception(strErrorMessage)
            '    Else
            '        Dim rptDoc As ReportDocument = New ReportDocument
            '        rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_StockCard.rpt"))
            '        Dim crtableLogoninfos As New TableLogOnInfos
            '        Dim crtableLogoninfo As New TableLogOnInfo
            '        Dim CrTables As Tables
            '        Dim CrTable As Table
            '        Dim crConnectionInfo As New ConnectionInfo

            '        Dim cryRpt As New ReportDocument
            '        cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_StockCard.rpt"))

            '        Dim connectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
            '        Dim SConn As SqlConnectionStringBuilder = New SqlConnectionStringBuilder(connectionString)

            '        With crConnectionInfo

            '            .ServerName = SConn.DataSource
            '            .DatabaseName = SConn.InitialCatalog
            '            .UserID = SConn.UserID
            '            .Password = SConn.Password
            '        End With

            '        CrTables = cryRpt.Database.Tables
            '        For Each CrTable In CrTables
            '            crtableLogoninfo = CrTable.LogOnInfo
            '            crtableLogoninfo.ConnectionInfo = crConnectionInfo
            '            CrTable.ApplyLogOnInfo(crtableLogoninfo)
            '        Next

            '        Dim crParameterFieldDefinitions As ParameterFieldDefinitions
            '        Dim crParameterFieldDefinition As ParameterFieldDefinition
            '        Dim crParameterValues As New ParameterValues
            '        Dim crParameterDiscreteValue As New ParameterDiscreteValue

            '        crParameterDiscreteValue.Value = txtWarehouse.Text
            '        crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
            '        crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Warehouse")
            '        crParameterValues = crParameterFieldDefinition.CurrentValues

            '        crParameterValues.Clear()
            '        crParameterValues.Add(crParameterDiscreteValue)
            '        crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


            '        crParameterDiscreteValue.Value = txtitem.Text
            '        crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
            '        crParameterFieldDefinition = crParameterFieldDefinitions.Item("@ItemName")
            '        crParameterValues = crParameterFieldDefinition.CurrentValues

            '        crParameterValues.Clear()
            '        crParameterValues.Add(crParameterDiscreteValue)
            '        crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

            '        CrystalReportViewer1.ReportSource = cryRpt
            '    End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

    Protected Sub txtWarehouse_TextChanged(sender As Object, e As EventArgs) Handles txtWarehouse.TextChanged
        Session("PKWH") = hfWarehouse.Value
    End Sub
End Class