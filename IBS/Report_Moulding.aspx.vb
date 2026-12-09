Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports System.Configuration
Imports System.Configuration.ConfigurationManager
Imports System.Configuration.AppSettingsSection
Imports System.Data.SqlClient
Public Class Report_Moulding
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Sub GetDataAllExport()
        Try
            Dim cMoulding As New ClsMaxfoss.ClsPPIC
            cMoulding.SearchTermMoulding = " AND isActive = 1"
            cMoulding.CurrentPageMoulding = 0
            cMoulding.OrderTermMoulding = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cMoulding.RetrieveMouldings(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(4)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Moulding Code"
                dsData.Tables(0).Columns(1).ColumnName = "Name"
                dsData.Tables(0).Columns(2).ColumnName = "Description"

                Dim filename As String = "Moulding.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

                dgGrid.RenderControl(hw)
                Response.ContentType = "application/vnd.ms-excel"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearchAllExport()
        Try
            Dim cMoulding As New ClsMaxfoss.ClsPPIC
            cMoulding.SearchTerm = " AND isActive = 1"
            cMoulding.CurrentPage = 0
            cMoulding.strSearch1 = ViewState("Search1")
            cMoulding.strSearch2 = ViewState("Search2")
            cMoulding.OrderTerm = ViewState("SortColumn") & " " & ViewState("SortDirection")

            Dim dsData As New DataSet
            If cMoulding.RetrieveMouldingSearch(dsData, strErrorMessage) Then
                For i As Integer = 0 To dsData.Tables(0).Rows.Count - 1
                    dsData.Tables(0).Rows(i).Item("Description") = dsData.Tables(0).Rows(i).Item("Description").ToString.Replace("[newline]", " ")
                Next
                For i As Integer = 4 To dsData.Tables(0).Columns.Count - 1
                    dsData.Tables(0).Columns.RemoveAt(4)
                Next
                dsData.Tables(0).Columns.RemoveAt(0)
                dsData.Tables(0).Columns(0).ColumnName = "Moulding Code"
                dsData.Tables(0).Columns(1).ColumnName = "Name"
                dsData.Tables(0).Columns(2).ColumnName = "Description"

                Dim filename As String = "Moulding.xls"
                Dim tw As System.IO.StringWriter = New System.IO.StringWriter()
                Dim hw As System.Web.UI.HtmlTextWriter = New System.Web.UI.HtmlTextWriter(tw)
                Dim dgGrid As DataGrid = New DataGrid()
                dgGrid.DataSource = dsData.Tables(0)
                dgGrid.DataBind()
                dgGrid.HeaderStyle.Font.Bold = True
                dgGrid.HeaderStyle.HorizontalAlign = HorizontalAlign.Center

                dgGrid.RenderControl(hw)
                Response.ContentType = "application/vnd.ms-excel"
                Response.AppendHeader("Content-Disposition", "attachment; filename=" + filename + "")
                Me.EnableViewState = False
                Response.Write(tw.ToString())
                Response.End()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cMoulding As New ClsMaxfoss.ClsPPIC
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowseCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomerCode.ClientID & "','" & lblCustomerName.ClientID & "')")
                            txtCustomerCode.Attributes.Add("readonly", "readonly")

                            btnBrowseMoulding.Attributes.Add("onclick", "javascript:return OpenPopupMoulding('" & hfMoulding.ClientID & "','" & txtMouldingCode.ClientID & "','" & lblMouldingDescription.ClientID & "')")
                            txtMouldingCode.Attributes.Add("readonly", "readonly")
                            cMoulding.PICByMoulding = Session("UserPK")
                            cMoulding.PICDateMoulding = Date.Now
                            cMoulding.PageMoulding = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cMoulding.DescriptionMoulding = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cMoulding.CreateAccessTrailMoulding(strErrorMessage) Then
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

                ViewState("SortColumn") = "MouldingCode"
                ViewState("SortDirection") = "ASC"
                btnBrowseCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomerCode.ClientID & "','" & lblCustomerName.ClientID & "')")
                txtCustomerCode.Attributes.Add("readonly", "readonly")

                btnBrowseMoulding.Attributes.Add("onclick", "javascript:return OpenPopupMoulding('" & hfMoulding.ClientID & "','" & txtMouldingCode.ClientID & "','" & lblMouldingDescription.ClientID & "')")
                txtMouldingCode.Attributes.Add("readonly", "readonly")
                cMoulding.PICByMoulding = Session("UserPK")
                cMoulding.PICDateMoulding = Date.Now
                cMoulding.PageMoulding = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Moulding.aspx"
                cMoulding.DescriptionMoulding = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cMoulding.CreateAccessTrailMoulding(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                'If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                'If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(9).Visible = False
                'If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(10).Visible = False
                ' GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try

            'ViewState("Search1") = txtNameSearch.Text
            ' ViewState("Search2") = txtCodeSearch.Text
            If String.IsNullOrEmpty(strErrorMessage) Then
                Dim rptDoc As ReportDocument = New ReportDocument
                rptDoc.Load(Server.MapPath("~\ReportTemplate\RptMoulding.rpt"))
                Dim crtableLogoninfos As New TableLogOnInfos
                Dim crtableLogoninfo As New TableLogOnInfo
                Dim CrTables As Tables
                Dim CrTable As Table
                Dim crConnectionInfo As New ConnectionInfo

                Dim cryRpt As New ReportDocument
                cryRpt.Load(Server.MapPath("~\ReportTemplate\RptMoulding.rpt"))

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

                crParameterDiscreteValue.Value = txtCustomerCode.Text 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@CustCode")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                crParameterDiscreteValue.Value = txtMouldingCode.Text 'Session("BranchReport") 'hfBranch.Value
                crParameterFieldDefinitions = cryRpt.DataDefinition.ParameterFields
                crParameterFieldDefinition = crParameterFieldDefinitions.Item("@MouldingCode")
                crParameterValues = crParameterFieldDefinition.CurrentValues

                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)



                crParameterValues.Clear()
                crParameterValues.Add(crParameterDiscreteValue)
                crParameterFieldDefinition.ApplyCurrentValues(crParameterValues)

                CrystalReportViewer1.ReportSource = cryRpt
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            If ViewState("Search1") Is Nothing And ViewState("Search2") Is Nothing Then
                GetDataAllExport()
            Else
                GetDataSearchAllExport()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class