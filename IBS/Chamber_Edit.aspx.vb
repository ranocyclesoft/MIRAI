Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class Chamber_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    'BY_DM
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            ' btnBrowseUomDimension.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomDimension.ClientID & "','" & txtUomDimension.ClientID & "')")
                            'txtUomDimension.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("ChamberEdit.Pk").ToString) Then
                                Response.Redirect("Chamber_View.aspx")
                            End If


                            'detail Machine'
                            Dim dtMachine3 As DataTable = TryCast(Session("dt"), DataTable)
                            gvMachine.DataSource = dtMachine3
                            gvMachine.DataBind()

                            Dim PkId As String = Session("ChamberEdit.Pk")
                            Dim cChamber As New ClsPPIC
                            cChamber.PkChamber = PkId
                            If cChamber.RetrieveChambers(dsData, strErrorMessage) Then
                                lblCode.Text = cChamber.ChamberCode
                                txtName.Text = cChamber.ChamberName
                                txtChamberLength.Text = cChamber.ChamberLength
                                txtChamberWidth.Text = cChamber.ChamberWidth
                                txtChamberHeight.Text = cChamber.ChamberHeight
                                'hfUomDimension.Value = cChamber.Fk_UomDimensionChamber
                                'txtUomDimension.Text = cChamber.UomDimensionChamber
                                txtDescription.Text = cChamber.DescriptionChamber

                                Dim dtMachine As New DataSet
                                If cChamber.RetrieveMachineSteamChamberDetail(dtMachine, strErrorMessage) Then
                                    ViewState("MachineChamberDetail2") = ""
                                    Dim dtMachine2 As DataTable = dtMachine.Tables(0)
                                    ViewState("MachineChamberDetail2") = dtMachine2
                                    If dtMachine2.Rows.Count = 0 Then
                                        dtMachine2.Rows.Add()
                                        gvMachine.DataSource = dtMachine2
                                        gvMachine.DataBind()
                                    Else
                                        gvMachine.DataSource = dtMachine2
                                        gvMachine.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                'detail Machine'
                                Dim dtMachine4 As DataTable = TryCast(Session("dt"), DataTable)
                                ViewState("MachineChamberDetail") = dtMachine4

                                'tabelfgdetailbaru
                                Dim dtSourceFG As DataTable = New DataTable()

                                dtSourceFG.Columns.Add("MachineCode")
                                dtSourceFG.Columns.Add("MachineName")
                                dtSourceFG.Columns.Add("MachineLength")
                                dtSourceFG.Columns.Add("MachineWidth")
                                ''detail fg tooling'
                                'Dim drFG As DataRow
                                'drFG = dtSourceFG.NewRow()
                                'drFG("MachineCode") = ""
                                'drFG("MachineName") = ""
                                'drFG("MachineLength") = ""
                                'drFG("MachineWidth") = ""
                                'dtSourceFG.Rows.Add(drFG)

                                ViewState("MachineChamberDetail3") = dtSourceFG

                                Dim dtMachine5 As New DataSet
                                If cChamber.RetrieveMachineSteamChamberDetail(dtMachine5, strErrorMessage) Then
                                    ViewState("MachineChamberDetail") = ""
                                    Dim dtMachine6 As DataTable = dtMachine5.Tables(0)
                                    ViewState("MachineChamberDetail") = dtMachine6
                                    If dtMachine6.Rows.Count = 0 Then
                                        dtMachine6.Rows.Add()
                                        gvMachine.DataSource = dtMachine6
                                        gvMachine.DataBind()
                                    Else
                                        gvMachine.DataSource = dtMachine6
                                        gvMachine.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dtMachine7 As DataTable = dtMachine5.Tables(0)
                                ViewState("MachineChamberDetail2") = dtMachine7

                                If dtMachine7.Rows.Count > 0 Then
                                    Dim dtMachine8 As DataTable = TryCast(Session("dt"), DataTable)
                                    Session("dt") = ""
                                    Dim dtMachinehistory As DataTable = TryCast(Session("dtmachinehistory"), DataTable)
                                    Session("dtmachinehistory") = ""
                                    Dim dtHeader As New DataTable
                                    dtHeader = ViewState("MachineChamberDetail3")

                                    If dtMachine8 Is Nothing And dtMachinehistory Is Nothing Then
                                        ViewState("MachineChamberDetail2") = dtMachine7
                                        gvMachine.DataSource = dtMachine7
                                        gvMachine.DataBind()
                                    Else

                                        If dtMachinehistory Is Nothing Then
                                            Dim dr As DataRow
                                            dr = dtHeader.NewRow()
                                            For i As Integer = 0 To dtMachine8.Rows.Count - 1
                                                dr("MachineCode") = dtMachine8.Rows(i).Item("MachineCode")
                                                dr("MachineName") = dtMachine8.Rows(i).Item("MachineName")
                                                dr("MachineLength") = dtMachine8.Rows(i).Item("MachineLength")
                                                dr("MachineWidth") = dtMachine8.Rows(i).Item("MachineWidth")
                                                dtHeader.Rows.Add(dr)
                                            Next

                                            ViewState("MachineChamberDetail2") = dtHeader
                                            gvMachine.DataSource = dtHeader
                                            gvMachine.DataBind()
                                        Else

                                            For i As Integer = 0 To dtMachinehistory.Rows.Count - 1
                                                Dim dr1 As DataRow
                                                dr1 = dtHeader.NewRow()
                                                dr1("MachineCode") = dtMachinehistory.Rows(i).Item("MachineCode")
                                                dr1("MachineName") = dtMachinehistory.Rows(i).Item("MachineName")
                                                dr1("MachineLength") = dtMachinehistory.Rows(i).Item("MachineLength")
                                                dr1("MachineWidth") = dtMachinehistory.Rows(i).Item("MachineWidth")
                                                dtHeader.Rows.Add(dr1)
                                            Next
                                            For i As Integer = 0 To dtMachine8.Rows.Count - 1
                                                Dim dr2 As DataRow
                                                dr2 = dtHeader.NewRow()
                                                dr2("MachineCode") = dtMachine8.Rows(i).Item("MachineCode")
                                                dr2("MachineName") = dtMachine8.Rows(i).Item("MachineName")
                                                dr2("MachineLength") = dtMachine8.Rows(i).Item("MachineLength")
                                                dr2("MachineWidth") = dtMachine8.Rows(i).Item("MachineWidth")
                                                dtHeader.Rows.Add(dr2)
                                            Next
                                            ViewState("MachineChamberDetail2") = dtHeader
                                            gvMachine.DataSource = dtHeader
                                            gvMachine.DataBind()
                                        End If
                                    End If
                                End If
                                'If dtMachine4.Rows.Count > 0 Then
                                'Dim dtMachine5 As New DataSet
                                '    If cChamber.RetrieveMachineSteamChamberDetail(dtMachine5, strErrorMessage) Then
                                '        ViewState("MachineChamberDetail") = ""
                                '        Dim dtMachine2 As DataTable = dtMachine5.Tables(0)
                                '        ViewState("MachineChamberDetail") = dtMachine2
                                '        If dtMachine2.Rows.Count = 0 Then
                                '            dtMachine2.Rows.Add()
                                '            gvMachine.DataSource = dtMachine2
                                '            gvMachine.DataBind()
                                '        Else
                                '            gvMachine.DataSource = dtMachine2
                                '            gvMachine.DataBind()
                                '        End If
                                '    Else
                                '        Throw New Exception(strErrorMessage)
                                '    End If

                                '    '''''''''''''''''''''''''''
                                '    Dim dtMachine6 As DataTable = dtMachine.Tables(0)
                                '    ViewState("MachineChamberDetail") = dtMachine6

                                '    If dtMachine6.Rows.Count > 0 Then
                                '        Dim dtMachine7 As DataTable = TryCast(Session("dt"), DataTable)

                                '        Dim dtHeader As New DataTable
                                '        dtHeader = ViewState("MachineChamberDetail")
                                '        Dim dr As DataRow
                                '        dr = dtHeader.NewRow()
                                '        If dtMachine7 Is Nothing Or dtMachine7.Rows.Count < 1 Then
                                '            ViewState("MachineChamberDetail") = dtHeader
                                '            gvMachine.DataSource = dtHeader
                                '            gvMachine.DataBind()
                                '        Else
                                '            For i As Integer = 0 To dtMachine7.Rows.Count - 1
                                '                dr("MachineCode") = dtMachine7.Rows(i).Item("MachineCode")
                                '                dr("MachineName") = dtMachine7.Rows(i).Item("MachineName")
                                '                dr("MachineLength") = dtMachine7.Rows(i).Item("MachineLength")
                                '                dr("MachineWidth") = dtMachine7.Rows(i).Item("MachineWidth")
                                '                dtHeader.Rows.Add(dr)
                                '            Next

                                '            ViewState("MachineChamberDetail") = dtHeader
                                '            gvMachine.DataSource = dtHeader
                                '            gvMachine.DataBind()

                                '        End If

                                '        If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                                '            dtHeader.Rows.RemoveAt(0)
                                '        End If

                                '    End If
                                'End If

                                Dim cAuditTrail As New ClsPPIC
                                cAuditTrail.PICByChamber = Session("UserPK")
                                cAuditTrail.PICDateChamber = Date.Now
                                cAuditTrail.PageChamber = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                                cAuditTrail.DescriptionChamber = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailChamber(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Chamber Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtChamberLength.Text) Then
                strErrorMessage += "Chamber Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtChamberWidth.Text) Then
                strErrorMessage += "Chamber Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtChamberHeight.Text) Then
                strErrorMessage += "Chamber Height Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(hfUomDimension.Value) Then
            '    strErrorMessage += "Uom Dimension Height Must Be Filled In.<br />"
            'End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cChamber As New ClsPPIC
            cChamber.PkChamber = Session("ChamberEdit.Pk")
            cChamber.ChamberName = txtName.Text
            cChamber.ChamberLength = FormatNumber(txtChamberLength.Text, 2)
            cChamber.ChamberWidth = FormatNumber(txtChamberWidth.Text, 2)
            cChamber.ChamberHeight = FormatNumber(txtChamberHeight.Text, 2)
            'cChamber.Fk_UomDimensionChamber = hfUomDimension.Value
            cChamber.DescriptionChamber = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cChamber.dtMachine = ViewState("MachineChamberDetail2")
            cChamber.PICByChamber = Session("UserPK")
            cChamber.PICDateChamber = Date.Now
            If cChamber.EditChamber(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeChamber = "Edit"
                cAuditTrail.PICByChamber = Session("UserPK")
                cAuditTrail.PICDateChamber = Date.Now
                cAuditTrail.PageChamber = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionChamber = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cChamber.ChamberCode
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

    Protected Sub btnMachine_Click(sender As Object, e As EventArgs)

        'If (txtName.Text = String.Empty) Then
        '    Throw New Exception("Please input S. Chamber first")
        'End If
        Dim x As Integer = gvMachine.Rows.Count
        If gvMachine.Rows.Count > 0 Then
            Dim dtHeader1 As New DataTable
            dtHeader1.Rows.Clear()
            dtHeader1 = ViewState("MachineChamberDetail2")
            'For i As Integer = 0 To gvItemParent.Rows.Count - 1
            '    If gvItemParent.Rows(i).Cells(1).Text <> "" Then
            '        Dim drgvitemparent As DataRow
            '        drgvitemparent = dtHeader1.NewRow()
            '        drgvitemparent("ItemParentCode") = gvItemParent.Rows(i).Cells(1).Text
            '        drgvitemparent("ItemParentName") = gvItemParent.Rows(i).Cells(2).Text
            '        drgvitemparent("ItemCategoryName") = gvItemParent.Rows(i).Cells(3).Text
            '        dtHeader1.Rows.Add(drgvitemparent)
            '    End If
            'Next
            Session("dtmachinehistory") = dtHeader1

        End If
        Dim machineSearchModel As New MsMachineSearchCriteriaModel
        With machineSearchModel
            .FkChamberId = 0
            .SortOrder = "ASC"
            .SortColumn = "MachineCode"
            .SearchTerm = ""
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
        gvMachine.DataSource = dt
        gvMachine.DataBind()
        Response.Redirect("Chamber_Edit.aspx")
        Dim dtMachine3 As DataTable = TryCast(Session("dt"), DataTable)
        gvMachine.DataSource = dtMachine3
        gvMachine.DataBind()
    End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("Chamber_Edit.aspx")
    End Sub

    Protected Sub gvMachine_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvMachine.RowDeleting
        Try

            Dim dtHeader As New DataTable
            dtHeader = ViewState("MachineChamberDetail2")
            If IsDBNull(dtHeader.Rows(0).Item("MachineCode")) Then
                dtHeader.Rows.RemoveAt(0)
                ViewState("MachineChamberDetail2") = dtHeader
                gvMachine.DataSource = dtHeader
                gvMachine.DataBind()
            Else
                Dim MachineCode As String = dtHeader.Rows(e.RowIndex).Item("MachineCode")
                dtHeader.Rows.RemoveAt(e.RowIndex)
                If dtHeader.Rows.Count = 0 Then
                    dtHeader.Rows.Add()

                    ViewState("MachineChamberDetail2") = dtHeader

                    gvMachine.DataSource = dtHeader
                    gvMachine.DataBind()
                    gvMachine.Rows(0).Cells(5).Visible = False
                Else
                    ViewState("MachineChamberDetail2") = dtHeader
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