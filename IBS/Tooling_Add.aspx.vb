Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class Tooling_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Sub GetData()
        Try
            Dim cItemParent As New ClsPPIC
            cItemParent.SearchTermItemParent = " AND isActive = 1"
            cItemParent.CurrentPageItemParent = 0
            cItemParent.OrderTermItemParent = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopItemParent.dtData") = ""
            Dim dsData As New DataSet
            If cItemParent.RetrieveItemParentFGAll(dsData, strErrorMessage) Then

                Dim dvData As DataView = dsData.Tables(0).DefaultView
                grvItemParent.DataSource = dvData
                grvItemParent.DataBind()

                grvItemParent.AllowPaging = True
                grvItemParent.PageSize = 10
                ViewState("PopItemParent.dtData") = dsData
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Sub GetDataSearch()
        Try
            Dim cItemParent As New ClsPPIC
            cItemParent.SearchTermItemParent = " AND ME.isActive = 1"
            cItemParent.CurrentPageItemParent = ViewState("CurrentPage")
            cItemParent.strSearchItemParent1 = ViewState("Search1")
            cItemParent.strSearchItemParent2 = ViewState("Search2")
            cItemParent.OrderTermItemParent = ViewState("SortColumn") & " " & ViewState("SortDirection")
            ViewState("PopItemParent.dtData") = ""
            Dim dsData As New DataSet
            If cItemParent.RetrieveItemParentSearchPopUp(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                grvItemParent.DataSource = dvData
                grvItemParent.DataBind()

                grvItemParent.AllowPaging = True
                grvItemParent.PageSize = 10
                ViewState("PopItemParent.dtData") = dsData
                'TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 50)
                'ViewState("TotalPage") = TotalPage
                'lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

            If Not Session("ToolingName") Is Nothing Then
                txtToolingName.Text = TryCast(Session("ToolingName"), String)
            End If
            If Not Session("Cavity") Is Nothing Then
                txtCavity.Text = Convert.ToInt32(TryCast(Session("Cavity"), String))
            End If
            If Not Session("CustomerCode") Is Nothing Then
                txtCustomerCode.Text = TryCast(Session("CustomerCode"), String)
            End If
            If Not Session("CustomerName") Is Nothing Then
                txtCustomerName.Text = TryCast(Session("CustomerName"), String)
            End If
            If Not Session("StartDate") Is Nothing Then
                txtStartDate.Text = TryCast(Session("StartDate"), String)
            End If
            If Not Session("FinishDate") Is Nothing Then
                txtFinishDate.Text = TryCast(Session("FinishDate"), String)
            End If
            If Not Session("Lenght") Is Nothing Then
                txtDimensionLength.Text = TryCast(Session("Lenght"), String)
            End If
            If Not Session("Width") Is Nothing Then
                txtDimensionWidth.Text = TryCast(Session("Width"), String)
            End If
            If Not Session("Height") Is Nothing Then
                txtDimensionHeight.Text = TryCast(Session("Height"), String)
            End If
            If Not Session("UOM") Is Nothing Then
                txtUomDimension.Text = TryCast(Session("UOM"), String)
            End If
            If Not Session("hfCustomerCode") Is Nothing Then
                hfCustomerCode.Value = TryCast(Session("hfCustomerCode"), String)
            End If
            If Not Session("hfUomDimension") Is Nothing Then
                hfUomDimension.Value = TryCast(Session("hfUomDimension"), String)
            End If

            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomerCode.ClientID & "','" & txtCustomerCode.ClientID & "','" & txtCustomerName.ClientID & "')")
                            txtCustomerCode.Attributes.Add("readonly", "readonly")
                            txtCustomerName.Attributes.Add("readonly", "readonly")

                            'btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupItemTooling('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "','" & txtItemName.ClientID & "','" & txtPartNumber.ClientID & "')")
                            'txtItemCode.Attributes.Add("readonly", "readonly")
                            'txtItemName.Attributes.Add("readonly", "readonly")
                            'txtPartNumber.Attributes.Add("readonly", "readonly")

                            'BtnBrowseMachine.Attributes.Add("onclick", "javascript:return OpenPopupMachine('" & hfMachine.ClientID & "','" & txtMachine.ClientID & "')")
                            'txtMachine.Attributes.Add("readonly", "readonly")

                            btnBrowseUomDimension.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomDimension.ClientID & "','" & txtUomDimension.ClientID & "')")
                            txtUomDimension.Attributes.Add("readonly", "readonly")

                            btnBrowseUomTotal.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomTotal.ClientID & "','" & txtUomTotal.ClientID & "')")
                            txtUomTotal.Attributes.Add("readonly", "readonly")

                            lblToolingDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            txtCavity.Text = 0

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByTooling = Session("UserPK")
                            cAuditTrail.PICDateTooling = Date.Now
                            cAuditTrail.PageTooling = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionTooling = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailTooling(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If


                            'clear tabelfgdetailbaru
                            gvItemParent.DataSource = Nothing
                            gvItemParent.DataBind()

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("ToolingDetailName")
                            dtSource.Columns.Add("Total")
                            dtSource.Columns.Add("Fk_UomTotal")
                            dtSource.Columns.Add("UomTotal")
                            dtSource.Columns.Add("Description")

                            'detail tooling'
                            Dim dr As DataRow
                            dr = dtSource.NewRow()
                            dr("ToolingDetailName") = ""
                            dr("Total") = ""
                            dr("Fk_UomTotal") = ""
                            dr("UomTotal") = ""
                            dr("Description") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("ToolingDetail") = dtSource
                            gvItem.DataSource = dtSource
                            gvItem.DataBind()

                            gvItem.Rows(0).Cells(5).Visible = False
                            gvItem.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
                            End If

                            'tabelfgdetailbaru
                            Dim dtSourceFG As DataTable = New DataTable()

                            dtSourceFG.Columns.Add("ItemParentCode")
                            dtSourceFG.Columns.Add("ItemParentName")
                            dtSourceFG.Columns.Add("ItemCategoryName")

                            ''detail fg tooling'
                            'Dim drFG As DataRow
                            'drFG = dtSourceFG.NewRow()
                            'drFG("ItemParentCode") = ""
                            'drFG("ItemParentName") = ""
                            'drFG("ItemCategoryName") = ""

                            'dtSourceFG.Rows.Add(drFG)

                            ViewState("ToolingFGDetail2") = dtSourceFG

                            Dim dtFGToolingHistory As DataTable = TryCast(Session("dtHistory"), DataTable)
                            ViewState("ToolingFGDetailHistory") = dtFGToolingHistory

                            Dim x As Integer = gvItemParent.Rows.Count()

                            Dim dtFGTooling1 As DataTable = TryCast(Session("dt"), DataTable)
                            ViewState("ToolingFGDetail") = dtFGTooling1

                            If dtFGTooling1 Is Nothing Then
                                Dim dtFGTooling2 As DataTable = TryCast(Session("dt"), DataTable)
                                ViewState("ToolingFGDetail2") = dtSourceFG
                                gvItemParent.DataSource = dtSourceFG
                                gvItemParent.DataBind()
                                'gvItemParent.Rows(0).Cells(4).Visible = False

                            Else
                                If dtFGTooling1.Rows.Count > 0 Then
                                    Dim dtFGTooling3 As DataTable = TryCast(Session("dt"), DataTable)
                                    Session("dt") = ""
                                    Dim dtFGToolingHistory2 As DataTable = TryCast(Session("dtitemhistory"), DataTable)
                                    Session("dtitemhistory") = ""
                                    Dim dtHeader1 As New DataTable
                                    Dim dtHeader2 As New DataTable
                                    dtHeader1 = ViewState("ToolingFGDetail2")
                                    dtHeader2 = ViewState("ToolingFGDetail2")

                                    If dtFGTooling3 Is Nothing Or dtFGTooling3.Rows.Count < 1 Then
                                        ViewState("ToolingFGDetail2") = dtSourceFG
                                        gvItemParent.DataSource = dtSourceFG
                                        gvItemParent.DataBind()
                                    Else
                                        'ADD Row HISTORY'
                                        If dtFGToolingHistory2 Is Nothing Then
                                            'For i As Integer = 0 To dtFGTooling3.Rows.Count - 1
                                            '    Dim dr4 As DataRow
                                            '    dr4 = dtHeader1.NewRow()
                                            '    dr4("ItemParentCode") = dtFGTooling3.Rows(i).Item("ItemParentCode")
                                            '    dr4("ItemParentName") = dtFGTooling3.Rows(i).Item("ItemParentName")
                                            '    dr4("ItemCategoryName") = dtFGTooling3.Rows(i).Item("ItemCategoryName")
                                            '    dtHeader1.Rows.Add(dr4)
                                            'Next
                                            ViewState("ToolingFGDetail2") = dtFGTooling3
                                            gvItemParent.DataSource = dtFGTooling3
                                            gvItemParent.DataBind()
                                        Else
                                            '-------------------------------------------------------------------------------------
                                            'For i As Integer = 0 To gvItemParent.Rows.Count - 1
                                            '    Dim drgvitemparent As DataRow
                                            '    drgvitemparent = dtHeader1.NewRow()
                                            '    drgvitemparent("ItemParentCode") = gvItemParent.Rows(i).Cells(1).Text
                                            '    drgvitemparent("ItemParentName") = gvItemParent.Rows(i).Cells(2).Text
                                            '    drgvitemparent("ItemCategoryName") = gvItemParent.Rows(i).Cells(3).Text
                                            '    dtHeader1.Rows.Add(drgvitemparent)
                                            'Next
                                            ''''''''''''''''''''''''''''''''''''''''''''
                                            For i As Integer = 0 To dtFGToolingHistory2.Rows.Count - 1
                                                Dim dr2 As DataRow
                                                dr2 = dtHeader1.NewRow()
                                                dr2("ItemParentCode") = dtFGToolingHistory2.Rows(i).Item("ItemParentCode")
                                                dr2("ItemParentName") = dtFGToolingHistory2.Rows(i).Item("ItemParentName")
                                                dr2("ItemCategoryName") = dtFGToolingHistory2.Rows(i).Item("ItemCategoryName")
                                                dtHeader1.Rows.Add(dr2)
                                            Next

                                            'ADD DATA BARU'
                                            For i As Integer = 0 To dtFGTooling3.Rows.Count - 1
                                                Dim dr3 As DataRow
                                                dr3 = dtHeader1.NewRow()
                                                dr3("ItemParentCode") = dtFGTooling3.Rows(i).Item("ItemParentCode")
                                                dr3("ItemParentName") = dtFGTooling3.Rows(i).Item("ItemParentName")
                                                dr3("ItemCategoryName") = dtFGTooling3.Rows(i).Item("ItemCategoryName")
                                                dtHeader1.Rows.Add(dr3)
                                            Next

                                            'dtHeader2.Rows.RemoveAt(0)

                                            ViewState("ToolingFGDetail2") = dtHeader1
                                            gvItemParent.DataSource = dtHeader1
                                            gvItemParent.DataBind()
                                        End If
                                    End If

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
        'tabelfgdetailbaru
        Dim dtSourceFG As DataTable = New DataTable()

        dtSourceFG.Columns.Add("ItemParentCode")
        dtSourceFG.Columns.Add("ItemParentName")
        dtSourceFG.Columns.Add("ItemCategoryName")

        ''detail fg tooling'
        'Dim drFG As DataRow
        'drFG = dtSourceFG.NewRow()
        'drFG("ItemParentCode") = ""
        'drFG("ItemParentName") = ""
        'drFG("ItemCategoryName") = ""

        'dtSourceFG.Rows.Add(drFG)

        ViewState("ToolingFGDetail2") = dtSourceFG
        Response.Redirect("Tooling_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtToolingName.Text) Then
                strErrorMessage += "Tooling Name Must Be Filled In.<br />"

            End If
            'If String.IsNullOrEmpty(txtToolingDate.Text) Then
            '    strErrorMessage += "Tooling Date Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtCustomerCode.Text) Then
            '    strErrorMessage += "Customer Must Be Selected.<br />"

            'End If
            If String.IsNullOrEmpty(txtStartDate.Text) Then
                strErrorMessage += "Start Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtFinishDate.Text) Then
                strErrorMessage += "Finish Date Must Be Selected.<br />"
            End If
            'If String.IsNullOrEmpty(txtItemCode.Text) Then
            '    strErrorMessage += "Item Must Be Selected.<br />"
            'End If
            'If String.IsNullOrEmpty(hfMachine.Value) Then
            '    strErrorMessage += "Machine Must Be Filled.<br />"
            'End If
            If String.IsNullOrEmpty(txtCavity.Text) Then
                strErrorMessage += "Cavity Must Be Filled In.<br />"
            End If
            If txtCavity.Text = 0 Then
                strErrorMessage += "Cavity Must Not Be 0.<br />"
            End If
            If String.IsNullOrEmpty(txtDimensionLength.Text) Then
                strErrorMessage += "Length Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDimensionWidth.Text) Then
                strErrorMessage += "Width Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDimensionHeight.Text) Then
                strErrorMessage += "Height Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfUomDimension.Value) Then
                strErrorMessage += "Uom Dimension Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String

            'If rdbCategory.SelectedValue = "TX" Then
            '    If txtItemCategory.Text = "EPS Box" Then
            '        cCounter.ModuleCounter = "Tooling EPS Box"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPS Helm" Then
            '        cCounter.ModuleCounter = "Tooling EPS Helm"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPS Support" Then
            '        cCounter.ModuleCounter = "Tooling EPS Support"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPS Part" Then
            '        cCounter.ModuleCounter = "Tooling EPS Part"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPS Block" Then
            '        cCounter.ModuleCounter = "Tooling EPS Block"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPS Craft" Then
            '        cCounter.ModuleCounter = "Tooling EPS Craft"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPS Beads" Then
            '        cCounter.ModuleCounter = "Tooling EPS Beads"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Box" Then
            '        cCounter.ModuleCounter = "Tooling EPP Box"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Helm" Then
            '        cCounter.ModuleCounter = "Tooling EPP Helm"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Support" Then
            '        cCounter.ModuleCounter = "Tooling EPP Support"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Part" Then
            '        cCounter.ModuleCounter = "Tooling EPP Part"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Block" Then
            '        cCounter.ModuleCounter = "Tooling EPP Block"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Craft" Then
            '        cCounter.ModuleCounter = "Tooling EPP Craft"
            '        cCounter.FkPlant = "0"
            '    ElseIf txtItemCategory.Text = "EPP Beads" Then
            '        cCounter.ModuleCounter = "Tooling EPP Beads"
            '        cCounter.FkPlant = "0"
            '    End If
            'End If

            If rdbCategory.SelectedValue = "TO" Then
                cCounter.ModuleCounter = "Tooling Other"
                cCounter.FkPlant = "0"
            Else
                cCounter.ModuleCounter = "Tooling Main"
                cCounter.FkPlant = "0"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cTooling As New ClsPPIC
            cTooling.ToolingCode = strCode
            cTooling.ToolingName = txtToolingName.Text
            cTooling.ToolingMaleFemale = rdbToolGender.SelectedValue
            'cTooling.ToolingMaleFemale = rdbToolingMaleFemale.SelectedValue
            cTooling.ToolingDate = lblToolingDate.Text
            cTooling.ToolingType = ddlToolingType.SelectedValue
            cTooling.Category = rdbCategory.SelectedValue
            cTooling.ToolingStartDate = CDate(txtStartDate.Text)
            cTooling.ToolingFinishDate = CDate(txtFinishDate.Text)

            'If txtItemCode.Text = "" Then
            '    cTooling.Fk_MsItemTooling = 0
            'Else
            '    cTooling.Fk_MsItemTooling = hfItemCode.Value
            'End If

            If txtCustomerCode.Text = "" Then
                cTooling.Fk_MsCustomerTooling = 0
            Else
                cTooling.Fk_MsCustomerTooling = hfCustomerCode.Value
            End If

            'cTooling.Fk_MsMachineTooling = hfMachine.Value
            cTooling.Cavity = txtCavity.Text
            cTooling.DimensionLengthTooling = FormatNumber(txtDimensionLength.Text, 2)
            cTooling.DimensionWidthTooling = FormatNumber(txtDimensionWidth.Text, 2)
            cTooling.DimensionHeightTooling = FormatNumber(txtDimensionHeight.Text, 2)
            cTooling.Fk_UomDimensionTooling = hfUomDimension.Value
            cTooling.dtTooling = ViewState("ToolingDetail")
            cTooling.dtFGTooling = ViewState("ToolingFGDetail2")
            cTooling.PICByTooling = Session("UserPK")
            cTooling.PICDateTooling = Date.Now
            'If cTooling.CheckMoulding(strErrorMessage) Then
            '    If cTooling.ResultMoulding = 0 Then
            If cTooling.CreateTooling(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text

                'clear tabelfgdetailbaru
                gvItemParent.DataSource = Nothing
                gvItemParent.DataBind()

                'If rdbCategory.SelectedValue = "TX" Then
                '    If txtItemCategory.Text = "EPS Box" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Box' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPS Helm" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Helm' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPS Support" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Support' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPS Part" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Part' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPS Block" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Block' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPS Craft" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Craft' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPS Beads" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPS Beads' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Box" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Box' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Helm" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Helm' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Support" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Support' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Part" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Part' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Block" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Block' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Craft" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Craft' and Fk_Plant = 0 "
                '    ElseIf txtItemCategory.Text = "EPP Beads" Then
                '        cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling EPP Beads' and Fk_Plant = 0 "
                '    End If
                'End If

                If rdbCategory.SelectedValue = "TO" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling Other' and Fk_Plant = 0 "
                Else
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Tooling Main' and Fk_Plant = 0 "
                End If

                    cmd2.Connection = con2
                    cmd2.ExecuteNonQuery()

                    con2.Close()

                    Dim cAuditTrail As New ClsPPIC
                    cAuditTrail.TypeTooling = "Create New"
                    cAuditTrail.PICByTooling = Session("UserPK")
                    cAuditTrail.PICDateTooling = Date.Now
                    cAuditTrail.PageTooling = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                    cAuditTrail.DescriptionTooling = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cTooling.ToolingCode
                    If Not cAuditTrail.CreateActionTrailTooling(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("Tooling_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            '    Else
            '        Throw New Exception("Tooling Code Already Exist. Please Insert Different Finished Good Code.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
       Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Public Sub startViewState()
        Dim dtSource As DataTable = New DataTable()

        dtSource.Columns.Add("ToolingDetailName")
        dtSource.Columns.Add("Total")
        dtSource.Columns.Add("Fk_UomTotal")
        dtSource.Columns.Add("UomTotal")
        dtSource.Columns.Add("Description")
        ViewState("ToolingDetail") = dtSource

        dtSource = New DataTable()

    End Sub

    Protected Sub btnAddToolingDetail_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddToolingDetail.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtToolingDetailName.Text) Then
                strErrorMessage += "Item Name Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(txtDimension.Text) Then
            '    strErrorMessage += "Dimension Must Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(hfUomDimension.Value) Then
            '    strErrorMessage += " Uom Dimension Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtTotal.Text) Then
                strErrorMessage += "Total Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfUomTotal.Value) Then
                strErrorMessage += "Uom Total Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("ToolingDetail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("ToolingDetailName").ToString = txtToolingDetailName.Text Then
                    If dtHeader.Rows(i).Item("Total").ToString = txtTotal.Text Then
                        If dtHeader.Rows(i).Item("Fk_UomTotal").ToString = hfUomTotal.Value Then
                            If dtHeader.Rows(i).Item("UomTotal").ToString = txtUomTotal.Text Then
                                If dtHeader.Rows(i).Item("Description").ToString = txtDescription.Text Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                End If

            Next



            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("ToolingDetailName") = txtToolingDetailName.Text
            dr("Total") = txtTotal.Text
            dr("Fk_UomTotal") = hfUomTotal.Value
            dr("UomTotal") = txtUomTotal.Text
            dr("Description") = txtDescription.Text
            dtHeader.Rows.Add(dr)

            txtToolingDetailName.Text = ""
            txtTotal.Text = ""
            txtUomTotal.Text = ""
            txtDescription.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("ToolingDetail") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("ToolingDetail")
            Dim FkUomTotal As String = dtHeader.Rows(e.RowIndex).Item("Fk_UomTotal")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("ToolingDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(5).Visible = False
                gvItem.Rows(0).Cells(6).Visible = False
            Else
                ViewState("ToolingDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("ToolingDetail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblToolingDetailName")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblTotal")
            Dim RefNo3 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfUomTotal")
            Dim RefNo4 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblDescription")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("ToolingDetailName") = RefNo1.Text) And (dtHeader.Rows(i).Item("Total") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_UomTotal") = RefNo3.Value) And (dtHeader.Rows(i).Item("Description") = RefNo4.Text) Then
                        txtToolingDetailName.Text = dtHeader.Rows(i).Item("ToolingDetailName")
                        txtTotal.Text = dtHeader.Rows(i).Item("Total")
                        hfUomTotal.Value = dtHeader.Rows(i).Item("Fk_UomTotal")
                        txtUomTotal.Text = dtHeader.Rows(i).Item("UomTotal")
                        txtDescription.Text = dtHeader.Rows(i).Item("Description")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("ToolingDetailName") = ""
                dr("Total") = ""
                dr("Fk_UomTotal") = 0
                dr("UomTotal") = ""
                dr("Description") = ""
                dtHeader.Rows.Add(dr)

                ViewState("ToolingDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(5).Visible = False
                gvItem.Rows(0).Cells(6).Visible = False
            Else
                ViewState("ToolingDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(5).Visible = False
                gvItem.Rows(0).Cells(6).Visible = False
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub txtCustomerCode_TextChanged(sender As Object, ByVal e As EventArgs) Handles txtCustomerCode.TextChanged
        Dim DsCustomer As New DataSet
        Dim cCustomer As New clsSales
        cCustomer.PKMsCustomer = hfCustomerCode.Value
        If cCustomer.RetrieveCustomer(DsCustomer, strErrorMessage) Then
            txtCustomerName.Text = cCustomer.CustName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    'Protected Sub txtItemCode_TextChanged(sender As Object, ByVal e As EventArgs) Handles txtItemCode.TextChanged
    '    Dim DsItem As New DataSet
    '    Dim cItem As New ClsNPD
    '    'cItem.Pk_MsItemParent = hfItemCode.Value
    '    If cItem.RetrieveItembypk(strErrorMessage) Then
    '        txtItemName.Text = cItem.ItemParentName
    '        txtPartNumber.Text = cItem.PartNumber
    '        'txtItemCategory.Text = cItem.ItemCategoryName
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub
    Protected Sub btnItemParent_Click(sender As Object, e As EventArgs)

        'If (txtName.Text = String.Empty) Then
        '    Throw New Exception("Please input S. Chamber first")
        'End If
        Dim x As Integer = gvItemParent.Rows.Count
        If gvItemParent.Rows.Count > 0 Then
            Dim dtHeader1 As New DataTable
            dtHeader1.Rows.Clear()
            dtHeader1 = ViewState("ToolingFGDetail2")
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
            Session("dtitemhistory") = dtHeader1

        End If




        Dim itemparentSearchModel As New MsItemParentSearchCriteriaModel
        With itemparentSearchModel
            .Pk_MsItemParent = 0
            .SortOrder = "ASC"
            .SortColumn = "ItemParentCode"
            .SearchTerm = ""
        End With
        GetItemParentData(itemparentSearchModel)

        updPanelItemParent.Update()
        mpeItemParent.Show()

        Session("PopItemParent.SortColumn") = "ItemParentCode"
        Session("PopItemParent.SortDirection") = "ASC"
        Session("PopItemParent.CurrentPage") = 0

        Session("dtHistoryItem") = ViewState("ToolingFGDetailHistory")

    End Sub
    Private Sub GetItemParentData(searchCriteria As MsItemParentSearchCriteriaModel)
        'tesss
        Dim errMsg As String = ""
        Dim ItemParentRepo As New ItemRepository
        Dim ItemParentList As List(Of MsItemParent) = ItemParentRepo.GetItemParentList(searchCriteria, errMsg)
        'If (errMsg = String.Empty) Then
        If ItemParentList.Count > 0 Then
            grvItemParent.DataSource = ItemParentList
            grvItemParent.AllowPaging = True
            grvItemParent.PageSize = 10
            grvItemParent.DataBind()
            Session("PopItemParent.dtData") = ItemParentList
        Else
            Throw New Exception(errMsg)
        End If
    End Sub
    Private Sub GetItemParentDatabySearch(searchCriteria As MsItemParentSearchCriteriaModel)

        Dim errMsg As String = ""
        Dim ItemParentRepo As New ItemRepository
        Dim ItemParentList As List(Of MsItemParent) = ItemParentRepo.GetItemParentListBySearch(searchCriteria, errMsg)
        If (errMsg = String.Empty) Then
            grvItemParent.DataSource = ItemParentList
            grvItemParent.AllowPaging = True
            grvItemParent.PageSize = 10
            grvItemParent.DataBind()
        Else
            Throw New Exception(errMsg)
        End If
    End Sub
    'Private Sub GetSelectedRecords(sender As Object, e As EventArgs)
    '    Dim dt As New DataTable()
    '    dt.Columns.AddRange(New DataColumn(1) {New DataColumn("ItemParentCode"), New DataColumn("ItemParentName")})
    '    For Each row As GridViewRow In grvItemParent.Rows
    '        If row.RowType = DataControlRowType.DataRow Then
    '            Dim chkRow As CheckBox = TryCast(row.Cells(2).FindControl("chkRow"), CheckBox)
    '            If chkRow.Checked Then
    '                Dim ItemParentCode As String = row.Cells(0).Text
    '                Dim ItemParentName As String = row.Cells(1).Text

    '                dt.Rows.Add(ItemParentCode, ItemParentName)
    '            End If
    '        End If
    '    Next
    '    grvItemParent.DataSource = dt
    '    grvItemParent.DataBind()
    'End Sub


    Protected Sub gvFinishGood_RowEditing(sender As Object, e As GridViewEditEventArgs)

    End Sub

    Protected Sub gvFinishGood_RowDeleting(sender As Object, e As GridViewDeleteEventArgs)

    End Sub

    Protected Sub gvFinishGood_RowDataBound(sender As Object, e As GridViewRowEventArgs)

    End Sub

    Protected Sub btnOk_Click(sender As Object, e As EventArgs)
        'GetSelectedRecords()
        Dim dt As New DataTable()
        'clear row grid
        dt.Rows.Clear()
        dt.Columns.AddRange(New DataColumn(2) {New DataColumn("ItemParentCode"), New DataColumn("ItemParentName"), New DataColumn("ItemCategoryName")})
        For Each row As GridViewRow In grvItemParent.Rows
            If row.RowType = DataControlRowType.DataRow Then
                'If TryCast(row.FindControl("chkRow"), CheckBox).Checked Then
                Dim chkRow As CheckBox = TryCast(row.Cells(2).FindControl("chkRow"), CheckBox)
                If chkRow.Checked = True Then
                    Dim ItemParentCode As String = row.Cells(0).Text
                    Dim ItemParentName As String = row.Cells(1).Text
                    Dim ItemCategoryName As String = row.Cells(2).Text
                    dt.Rows.Add(ItemParentCode, ItemParentName, ItemCategoryName)
                End If
            End If
        Next
        'simpan dt ke datatabelhistory
        Dim dtHistory As New DataTable
        dtHistory = dt

        'Dim dr As DataRow
        'dr = dtHistory.NewRow()
        'For i As Integer = 0 To dt.Rows.Count - 1
        '    dr("ItemParentCode") = dt.Rows(i).Item("ItemParentCode")
        '    dr("ItemParentName") = dt.Rows(i).Item("ItemParentName")
        '    dr("ItemCategoryName") = dt.Rows(i).Item("ItemCategoryName")
        'Next
        'dtHistory.Rows.Add(dr)

        If String.IsNullOrEmpty(dtHistory.Rows(0).Item(0).ToString) Then
            dtHistory.Rows.RemoveAt(0)
        End If

        ViewState("ToolingFGDetailHistory") = dtHistory
        gvItemParent.DataSource = dtHistory
        gvItemParent.DataBind()
        Session("dtHistory") = ViewState("ToolingFGDetailHistory")

        Session("dt") = dt
        Session("ToolingName") = txtToolingName.Text
        Session("Cavity") = txtCavity.Text
        Session("CustomerCode") = txtCustomerCode.Text
        Session("CustomerName") = txtCustomerName.Text
        Session("StartDate") = txtStartDate.Text
        Session("FinishDate") = txtFinishDate.Text
        Session("Lenght") = txtDimensionLength.Text
        Session("Width") = txtDimensionWidth.Text
        Session("Height") = txtDimensionHeight.Text
        Session("UOM") = txtUomDimension.Text
        Session("hfCustomerCode") = hfCustomerCode.Value
        Session("hfUomDimension") = hfUomDimension.Value
        Dim dtFGTooling As DataTable = TryCast(Session("dt"), DataTable)
        gvItemParent.DataSource = dtFGTooling
        gvItemParent.DataBind()

        Response.Redirect("Tooling_Add.aspx")
    End Sub

    Protected Sub btncancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("Tooling_Add.aspx")
    End Sub

    Protected Sub gvItemParent_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItemParent.RowDataBound
        Try

            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItemParent_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItemParent.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("ToolingFGDetail")
            Dim ItemParentCode As String = dtHeader.Rows(e.RowIndex).Item("ItemParentCode")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("ToolingFGDetail") = dtHeader

                gvItemParent.DataSource = dtHeader
                gvItemParent.DataBind()
                gvItemParent.Rows(0).Cells(5).Visible = False
            Else
                ViewState("ToolingFGDetail") = dtHeader
                gvItemParent.DataSource = dtHeader
                gvItemParent.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Private Sub BindItemParent(currentPage As String, sortColumn As String, sortOrder As String, searchValue As String)
        Try
            Dim searchItemParent As New MsItemParentSearchCriteriaModel
            With searchItemParent
                .CurrentPage = currentPage
                .SortOrder = sortOrder
                .SortColumn = sortColumn
                .SearchValue = searchValue
            End With

            Dim ItemPlanRepository As New ItemRepository

            Dim ItemParentList As New List(Of MsItemParent)
            ItemParentList = ItemPlanRepository.GetItemParentListBySearch(searchItemParent, strErrorMessage)
            If ItemParentList.Count > 0 Then

                grvItemParent.DataSource = ItemParentList
                grvItemParent.PageSize = 10
                grvItemParent.DataBind()

                Session("PopItemParent.dtData") = ItemParentList
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            ApplicationLogger.Error("BindItemParent", ex)
            Throw
        End Try
    End Sub

    Private Sub btnSearchIP_Click(sender As Object, e As EventArgs) Handles btnSearchIP.Click
        Try

            Session("PopItemParent.SearchValue") = ddlSearchIPCriteria.SelectedValue & "|" & txtIPCriteria.Text.Trim()
            'Session("PopItemParent.CurrentPage") = 1

            BindItemParent(Session("PopItemParent.CurrentPage"), Session("PopItemParent.SortColumn"),
                           Session("PopItemParent.SortDirection"), Session("PopItemParent.SearchValue"))

            mpeItemParent.Show()
        Catch ex As Exception
            ApplicationLogger.Error("btnSearchIP_Click", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub ddlSearchIPCriteria_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            mpeItemParent.Show()
            txtIPCriteria.Text = ""
        Catch ex As Exception
            ApplicationLogger.Error("ddlSearchIPCriteria_OnSelectedIndexChanged", ex)
        End Try
    End Sub
    Private Sub grvItemParent_PageIndexChanging(ByVal sender As Object,
                                              ByVal e As System.Web.UI.WebControls.GridViewPageEventArgs) _
       Handles grvItemParent.PageIndexChanging

        grvItemParent.PageIndex = e.NewPageIndex
        grvItemParent.DataSource = Session("PopItemParent.dtData")
        grvItemParent.DataBind()

        mpeItemParent.Show()
    End Sub

    Protected Sub grvItemParent_Sorting(ByVal sender As Object,
                                       ByVal e As System.Web.UI.WebControls.GridViewSortEventArgs) _
        Handles grvItemParent.Sorting
        Try
            If String.Compare(Session("PopItemParent.SortColumn"), e.SortExpression) = 0 Then
                If Session("PopItemParent.SortDirection") = "ASC" Then _
                    Session("PopItemParent.SortDirection") = "DESC" Else _
                    Session("PopItemParent.SortDirection") = "ASC"
            End If
            Session("PopItemParent.SortColumn") = e.SortExpression

            BindItemParent(Session("PopItemParent.CurrentPage"), Session("PopItemParent.SortColumn"),
                           Session("PopItemParent.SortDirection"), Session("PopItemParent.SearchValue"))

            mpeItemParent.Show()
        Catch ex As Exception
            ApplicationLogger.Error("grvItemParent_Sorting", ex)
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class

