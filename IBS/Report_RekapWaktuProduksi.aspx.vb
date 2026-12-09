Imports ClsMaxfoss
Imports System.Data.SqlClient
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection


Public Class Report_RekapWaktuProduksi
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


                            btnCategory.Attributes.Add("onclick", "javascript:return OpenPopupItemTypeforItem('" & hfCategory.ClientID & "','" & txtCategory.ClientID & "')")
                            txtCategory.Attributes.Add("readonly", "readonly")

                            btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupItemCodeSearch('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "')")
                            txtItemCode.Attributes.Add("readonly", "readonly")

                            btnBrowseMachineCode.Attributes.Add("onclick", "javascript:return OpenPopupMachineCodeSearch('" & hfMachine.ClientID & "','" & txtMachineCode.ClientID & "')")
                            txtMachineCode.Attributes.Add("readonly", "readonly")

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
                                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_ProductionTimeRecap.rpt"))
                                Dim crtableLogoninfos As New TableLogOnInfos
                                Dim crtableLogoninfo As New TableLogOnInfo
                                Dim CrTables As Tables
                                Dim CrTable As Table
                                Dim crConnectionInfo As New ConnectionInfo

                                Dim cryRpt As New ReportDocument
                                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_ProductionTimeRecap.rpt"))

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





                                crParameterDiscreteValue.Value = ChangeDateFormat(txtActualStartDate.Text) 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartDate")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                crParameterDiscreteValue.Value = ChangeDateFormat(txtActualEndDate.Text) 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndDate")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                                crParameterDiscreteValue.Value = ddlProcess.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Proses")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                crParameterDiscreteValue.Value = hfMachine.Value 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Machine")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                                crParameterDiscreteValue.Value = hfItemCode.Value 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Item")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                                crParameterDiscreteValue.Value = ddlProgress.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Progress")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                                crParameterDiscreteValue.Value = hfCategory.Value 'Session("BranchReport") 'hfBranch.Value
                                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Category")
                                crParameterValues = crParameterFieldDefinition.CurrentValues

                                crParameterValues.Clear()
                                crParameterValues.Add(crParameterDiscreteValue)
                                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)




                                ReportRekapWaktuProduksi.ReportSource = cryRpt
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

            If String.IsNullOrEmpty(ChangeDateFormat(txtActualStartDate.Text)) Then
                strErrorMessage += "Start Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(ChangeDateFormat(txtActualEndDate.Text)) Then
                strErrorMessage += "End Date Must Be Filled In.<br />"
            End If
            If ChangeDateFormat(txtActualEndDate.Text) < ChangeDateFormat(txtActualStartDate.Text) Then
                strErrorMessage += "End Date Cannot be less than Start Date.<br />"
            End If

            If hfItemCode.Value = "" Then
                hfItemCode.Value = 0
            End If

            If hfMachine.Value = "" Then
                hfMachine.Value = 0
            End If

            If hfCategory.Value = "" Then
                hfCategory.Value = 0
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            Else
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\Report_ProductionTimeRecap.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\Report_ProductionTimeRecap.rpt"))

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



                crParameterDiscreteValue.Value = ChangeDateFormat(txtActualStartDate.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@StartDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = ChangeDateFormat(txtActualEndDate.Text) 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@EndDate")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                crParameterDiscreteValue.Value = ddlProcess.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Proses")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = hfMachine.Value 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Machine")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = hfItemCode.Value 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Item")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                crParameterDiscreteValue.Value = ddlProgress.SelectedValue 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Progress")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)


                crParameterDiscreteValue.Value = hfCategory.Value 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@Category")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)



                ReportRekapWaktuProduksi.ReportSource = cryRpt
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub

End Class