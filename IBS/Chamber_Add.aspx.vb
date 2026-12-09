Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
'BY_DM
Public Class Chamber_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Session("Name") Is Nothing Then
                txtName.Text = TryCast(Session("Name"), String)
            End If
            If Not Session("Lenght") Is Nothing Then
                txtChamberLength.Text = TryCast(Session("Lenght"), String)
            End If
            If Not Session("Width") Is Nothing Then
                txtChamberWidth.Text = TryCast(Session("Width"), String)
            End If
            If Not Session("Height") Is Nothing Then
                txtChamberHeight.Text = TryCast(Session("Height"), String)
            End If
            If Not Session("UOM") Is Nothing Then
                txtUomDimension.Text = TryCast(Session("UOM"), String)
            End If
            If Not Session("Desc") Is Nothing Then
                txtDescription.Text = TryCast(Session("Desc"), String)
            End If

            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseUomDimension.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomDimension.ClientID & "','" & txtUomDimension.ClientID & "')")
                            txtUomDimension.Attributes.Add("readonly", "readonly")

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("MachineCode")
                            dtSource.Columns.Add("MachineName")
                            dtSource.Columns.Add("MachineLength")
                            dtSource.Columns.Add("MachineWidth")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()
                            dr("MachineCode") = ""
                            dr("MachineName") = ""
                            dr("MachineLength") = ""
                            dr("MachineWidth") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("MachineDetail2") = dtSource

                            gvMachine.DataSource = dtSource
                            gvMachine.DataBind()

                            gvMachine.Rows(0).Cells(5).Visible = False
                            gvMachine.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If

                            ''detail Machine'
                            'Dim dtMachine As DataTable = TryCast(Session("dt"), DataTable)
                            'gvMachine.DataSource = dtMachine
                            'gvMachine.DataBind()


                            Dim dtMachine1 As DataTable = TryCast(Session("dt"), DataTable)
                            ViewState("MachineDetail") = dtMachine1

                            If dtMachine1 Is Nothing Then
                                'Dim dtMachine2 As DataTable = TryCast(Session("dt"), DataTable)
                                ViewState("MachineDetail2") = dtSource
                                gvMachine.DataSource = dtSource
                                gvMachine.DataBind()
                                'gvItemParent.Rows(0).Cells(4).Visible = False

                            Else
                                If dtMachine1.Rows.Count > 0 Then
                                    Dim dtMachine2 As DataTable = TryCast(Session("dt"), DataTable)
                                    Session("dt") = ""
                                    Dim dtMachineHistory2 As DataTable = TryCast(Session("dtmachinehistory"), DataTable)
                                    Session("dtmachinehistory") = ""
                                    Dim dtHeader1 As New DataTable
                                    Dim dtHeader2 As New DataTable
                                    dtHeader1 = ViewState("MachineDetail2")
                                    dtHeader2 = ViewState("MachineDetail2")

                                    If dtMachine2 Is Nothing Or dtMachine2.Rows.Count < 1 Then
                                        ViewState("MachineDetail2") = dtSource
                                        gvMachine.DataSource = dtSource
                                        gvMachine.DataBind()
                                    Else
                                        'ADD Row HISTORY'
                                        If dtMachineHistory2 Is Nothing Then
                                            ViewState("MachineDetail2") = dtMachine2
                                            gvMachine.DataSource = dtMachine2
                                            gvMachine.DataBind()
                                        Else
                                            For i As Integer = 0 To dtMachineHistory2.Rows.Count - 1
                                                Dim drMachine As DataRow
                                                drMachine = dtHeader1.NewRow()
                                                drMachine("MachineCode") = dtMachineHistory2.Rows(i).Item("MachineCode")
                                                drMachine("MachineName") = dtMachineHistory2.Rows(i).Item("MachineName")
                                                drMachine("MachineLength") = dtMachineHistory2.Rows(i).Item("MachineLength")
                                                drMachine("MachineWidth") = dtMachineHistory2.Rows(i).Item("MachineWidth")
                                                dtHeader1.Rows.Add(drMachine)
                                            Next

                                            'ADD DATA BARU'
                                            For i As Integer = 0 To dtMachine2.Rows.Count - 1
                                                Dim drMachine As DataRow
                                                drMachine = dtHeader1.NewRow()
                                                drMachine("MachineCode") = dtMachine2.Rows(i).Item("MachineCode")
                                                drMachine("MachineName") = dtMachine2.Rows(i).Item("MachineName")
                                                drMachine("MachineLength") = dtMachine2.Rows(i).Item("MachineLength")
                                                drMachine("MachineWidth") = dtMachine2.Rows(i).Item("MachineWidth")
                                                dtHeader1.Rows.Add(drMachine)
                                            Next

                                            'dtHeader2.Rows.RemoveAt(0)

                                            ViewState("MachineDetail2") = dtHeader1
                                            gvMachine.DataSource = dtHeader1
                                            gvMachine.DataBind()
                                        End If
                                    End If

                                End If
                            End If
                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByChamber = Session("UserPK")
                            cAuditTrail.PICDateChamber = Date.Now
                            cAuditTrail.PageChamber = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionChamber = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailChamber(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Chamber_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Chamber Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtChamberLength.Text) Then
                strErrorMessage += "Dimension Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtChamberWidth.Text) Then
                strErrorMessage += "Dimension Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtChamberHeight.Text) Then
                strErrorMessage += "Dimension Height Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(hfUomDimension.Value) Then
            '    strErrorMessage += "Uom Dimension Height Must Be Filled In.<br />"
            'End If



            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String

            cCounter.ModuleCounter = "Steam Chamber"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cChamber As New ClsPPIC
            cChamber.ChamberCode = strCode
            cChamber.ChamberName = txtName.Text
            cChamber.ChamberLength = FormatNumber(txtChamberLength.Text, 2)
            cChamber.ChamberWidth = FormatNumber(txtChamberWidth.Text, 2)
            cChamber.ChamberHeight = FormatNumber(txtChamberHeight.Text, 2)
            'cChamber.Fk_UomDimensionChamber = hfUomDimension.Value
            cChamber.DescriptionChamber = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cChamber.dtMachine = ViewState("MachineDetail2")
            cChamber.PICByChamber = Session("UserPK")
            cChamber.PICDateChamber = Date.Now
            If cChamber.CreateChamber(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Steam Chamber' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeChamber = "Create New"
                cAuditTrail.PICByChamber = Session("UserPK")
                cAuditTrail.PICDateChamber = Date.Now
                cAuditTrail.PageChamber = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionChamber = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cChamber.ChamberCode
                If Not cAuditTrail.CreateActionTrailChamber(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Chamber_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvMachine_RowDataBound(sender As Object, e As GridViewRowEventArgs)

    End Sub

    Protected Sub btnMachine_Click(sender As Object, e As EventArgs)

        'If (txtName.Text = String.Empty) Then
        '    Throw New Exception("Please input S. Chamber first")
        'End If

        Dim x As Integer = gvMachine.Rows.Count
        If gvMachine.Rows.Count > 0 Then
            Dim dtHeader1 As New DataTable
            dtHeader1.Rows.Clear()
            dtHeader1 = ViewState("MachineDetail2")

            Session("dtmachinehistory") = dtHeader1
            Session("dtmachinehistory") = dtHeader1
        End If

        Dim machineSearchModel As New MsMachineSearchCriteriaModel
        With machineSearchModel
            .CurrentPage = 0
            .SortOrder = "ASC"
            .SortColumn = "MachineCode"
            .SearchTerm = " AND a.isActive = 1"
        End With

        GetMachineData(machineSearchModel)

        updPanelMachineCode.Update()
        mpeMachineCode.Show()


        Session("PopMachine.SortColumn") = "MachineCode"
        Session("PopMachine.SortDirection") = "ASC"
        Session("PopMachine.CurrentPage") = 0
    End Sub

    Private Sub GetMachineData(searchCriteria As MsMachineSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim machineRepo As New MsMachineRepository
        Dim machineList As List(Of MsMachine) = machineRepo.GetMachineList(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvMachine.DataSource = machineList
            grvMachine.AllowPaging = True
            grvMachine.PageSize = 10
            grvMachine.DataBind()

            Session("PopMachine.dtData") = machineList
        Else
            Throw New Exception(errMsg)
        End If
    End Sub
    Private Sub GetMachinebySearch(searchCriteria As MsMachineSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim MachineRepo As New MsMachineRepository
        Dim MachineList As List(Of MsMachine) = MachineRepo.GetMachineListBySearch(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvMachine.DataSource = MachineList
            grvMachine.AllowPaging = True
            grvMachine.PageSize = 10
            grvMachine.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub
    Private Sub GetSelectedRecords(sender As Object, e As EventArgs)
        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(3) {New DataColumn("MachineCode"), New DataColumn("MachineName"), New DataColumn("MachineLength"), New DataColumn("MachineWidth")})
        For Each row As GridViewRow In grvMachine.Rows
            If row.RowType = DataControlRowType.DataRow Then
                Dim chkRow As CheckBox = TryCast(row.Cells(2).FindControl("chkRow"), CheckBox)
                If chkRow.Checked Then
                    Dim machinecode As String = row.Cells(0).Text
                    Dim machinename As String = row.Cells(1).Text
                    Dim machinelength As String = row.Cells(2).Text
                    Dim machinewidth As String = row.Cells(3).Text

                    dt.Rows.Add(machinecode, machinename)
                End If
            End If
        Next
        gvMachine.DataSource = dt
        gvMachine.DataBind()
    End Sub

    Protected Sub btnOk_Click(sender As Object, e As EventArgs)
        'GetSelectedRecords()
        Dim dt As New DataTable()
        dt.Columns.AddRange(New DataColumn(3) {New DataColumn("MachineCode"), New DataColumn("MachineName"), New DataColumn("MachineLength"), New DataColumn("MachineWidth")})
        For Each row As GridViewRow In grvMachine.Rows
            If row.RowType = DataControlRowType.DataRow Then
                Dim chkRow As CheckBox = TryCast(row.Cells(0).FindControl("chkRow"), CheckBox)
                If chkRow.Checked Then
                    Dim machinecode As String = row.Cells(0).Text
                    Dim machinename As String = row.Cells(1).Text
                    Dim machinelength As String = row.Cells(2).Text
                    Dim machinewidth As String = row.Cells(3).Text

                    dt.Rows.Add(machinecode, machinename, machinelength, machinewidth)

                End If
            End If
        Next
        Session("dt") = dt
        Session("Desc") = txtDescription.Text
        Session("Name") = txtName.Text
        Session("Lenght") = txtChamberLength.Text
        Session("Width") = txtChamberWidth.Text
        Session("Height") = txtChamberHeight.Text
        Session("UOM") = txtUomDimension.Text
        Dim dtMachine As DataTable = TryCast(Session("dt"), DataTable)
        gvMachine.DataSource = dtMachine
        gvMachine.DataBind()

        Response.Redirect("Chamber_Add.aspx")

    End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("Chamber_Add.aspx")
    End Sub

    Protected Sub gvMachine_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvMachine.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("MachineDetail2")
            If IsDBNull(dtHeader.Rows(0).Item("MachineCode")) Then
                dtHeader.Rows.RemoveAt(0)
                ViewState("MachineDetail2") = dtHeader
                gvMachine.DataSource = dtHeader
                gvMachine.DataBind()
            Else
                Dim MachineCode As String = dtHeader.Rows(e.RowIndex).Item("MachineCode")

                dtHeader.Rows.RemoveAt(e.RowIndex)

                If dtHeader.Rows.Count = 0 Then
                    dtHeader.Rows.Add()

                    ViewState("MachineDetail2") = dtHeader

                    gvMachine.DataSource = dtHeader
                    gvMachine.DataBind()
                    gvMachine.Rows(0).Cells(5).Visible = False
                Else
                    ViewState("MachineDetail2") = dtHeader
                    gvMachine.DataSource = dtHeader
                    gvMachine.DataBind()
                End If
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub BindMachinePopUp(currentPage As String, sortColumn As String, sortOrder As String, searchValue As String)
        Try
            Dim searchMachine As New MsMachineSearchCriteriaModel
            With searchMachine
                .CurrentPage = currentPage
                .SortOrder = sortOrder
                .SortColumn = sortColumn
                .SearchValue = searchValue
            End With

            Dim MachineRepository As New MsMachineRepository

            Dim MachineList As New List(Of MsMachine)
            MachineList = MachineRepository.GetMachineListBySearch(searchMachine, strErrorMessage)
            If MachineList.Count > 0 Then

                grvMachine.DataSource = MachineList
                grvMachine.PageSize = 10
                grvMachine.DataBind()

                Session("PopMachine.dtData") = MachineList
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("BindMachinePopUp", ex)
            Throw
        End Try
    End Sub

    Private Sub btnSearchMC_Click(sender As Object, e As EventArgs) Handles btnSearchMC.Click
        Try

            Session("PopMachine.SearchValue") = ddlSearchMCCriteria.SelectedValue & "|" & txtMCCriteria.Text.Trim()
            'Session("PopItemParent.CurrentPage") = 1

            BindMachinePopUp(Session("PopMachine.CurrentPage"), Session("PopMachine.SortColumn"),
                           Session("PopMachine.SortDirection"), Session("PopMachine.SearchValue"))

            mpeMachineCode.Show()
        Catch ex As Exception
            ApplicationLogger.Error("btnSearchMC_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlSearchMCCriteria_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            mpeMachineCode.Show()
            txtMCCriteria.Text = ""
        Catch ex As Exception
            ApplicationLogger.Error("ddlSearchMCCriteria_OnSelectedIndexChanged", ex)
        End Try
    End Sub
    Private Sub grvMachine_PageIndexChanging(ByVal sender As Object,
                                              ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) _
       Handles grvMachine.PageIndexChanging

        grvMachine.PageIndex = e.NewPageIndex
        grvMachine.DataSource = Session("PopMachine.dtData")
        grvMachine.DataBind()

        mpeMachineCode.Show()
    End Sub

    Protected Sub grvMachine_Sorting(ByVal sender As Object,
                                       ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) _
        Handles grvMachine.Sorting
        Try
            If String.Compare(Session("PopMachine.SortColumn"), e.SortExpression) = 0 Then
                If Session("PopMachine.SortDirection") = "ASC" Then _
                    Session("PopMachine.SortDirection") = "DESC" Else _
                    Session("PopMachine.SortDirection") = "ASC"
            End If
            Session("PopItemParent.SortColumn") = e.SortExpression

            BindMachinePopUp(Session("PopMachine.CurrentPage"), Session("PopMachine.SortColumn"),
                           Session("PopMachine.SortDirection"), Session("PopMachine.SearchValue"))

            mpeMachineCode.Show()
        Catch ex As Exception
            ApplicationLogger.Error("grvItemParent_Sorting", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class