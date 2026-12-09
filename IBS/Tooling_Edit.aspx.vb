Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class Tooling_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    ''tesssssssssssss
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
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

                            If String.IsNullOrEmpty(Session("ToolingEdit.Pk").ToString) Then
                                Response.Redirect("Tooling_View.aspx")
                            End If

                            Dim PkId As String = Session("ToolingEdit.Pk")

                            Dim cTooling As New ClsPPIC
                            cTooling.Pk_MsToolingHeader = PkId
                            If cTooling.RetrieveToolingByPk(strErrorMessage) Then
                                lblToolingCode.Text = cTooling.ToolingCode
                                txtToolingName.Text = cTooling.ToolingName
                                lblToolingDate.Text = cTooling.ToolingDate.ToString("dd-MMM-yyyy")
                                rdbToolGender.SelectedValue = cTooling.ToolingMaleFemale
                                ddlToolingType.SelectedValue = cTooling.ToolingType
                                txtCavity.Text = cTooling.Cavity
                                rdbCategory.SelectedValue = cTooling.Category
                                'hfItemCode.Value = cTooling.Fk_MsItemTooling
                                'txtItemCode.Text = cTooling.ItemCodeTooling
                                'txtItemName.Text = cTooling.ItemNameTooling
                                'txtItemCategory.Text = cTooling.ItemCategoryTooling
                                'txtPartNumber.Text = cTooling.PartNumberTooling
                                hfCustomerCode.Value = cTooling.Fk_MsCustomerTooling
                                txtCustomerCode.Text = cTooling.CustomerCodeTooling
                                txtCustomerName.Text = cTooling.CustomerNameTooling
                                txtStartDate.Text = cTooling.ToolingStartDate.ToString("dd-MMM-yyyy")
                                txtFinishDate.Text = cTooling.ToolingFinishDate.ToString("dd-MMM-yyyy")
                                txtDimensionLength.Text = cTooling.DimensionLengthTooling
                                txtDimensionWidth.Text = cTooling.DimensionWidthTooling
                                txtDimensionHeight.Text = cTooling.DimensionHeightTooling
                                hfUomDimension.Value = cTooling.Fk_UomDimensionTooling
                                txtUomDimension.Text = cTooling.UomDimensionTooling

                                Dim dsTooling As New DataSet
                                If cTooling.RetrieveToolingDetail(dsTooling, strErrorMessage) Then
                                    ViewState("ToolingDetail") = ""
                                    Dim dtTooling As DataTable = dsTooling.Tables(0)
                                    ViewState("ToolingDetail") = dtTooling
                                    If dtTooling.Rows.Count = 0 Then
                                        dtTooling.Rows.Add()
                                        gvItem.DataSource = dtTooling
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dtTooling
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dtFGTooling As New DataSet
                                If cTooling.RetrieveToolingFGDetail(dtFGTooling, strErrorMessage) Then
                                    ViewState("ToolingFGDetail2") = ""
                                    Dim dtFGTooling2 As DataTable = dtFGTooling.Tables(0)
                                    ViewState("ToolingFGDetail2") = dtFGTooling2
                                    If dtFGTooling2.Rows.Count = 0 Then
                                        dtFGTooling2.Rows.Add()
                                        gvItemParent.DataSource = dtFGTooling2
                                        gvItemParent.DataBind()
                                    Else
                                        gvItemParent.DataSource = dtFGTooling2
                                        gvItemParent.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                'detail Machine'
                                Dim dtFGTooling4 As DataTable = TryCast(Session("dt"), DataTable)
                                ViewState("ToolingFGDetail") = dtFGTooling4

                                'tabelfgdetailbaru
                                Dim dtSourceFG As DataTable = New DataTable()

                                dtSourceFG.Columns.Add("ItemParentCode")
                                dtSourceFG.Columns.Add("ItemParentName")
                                dtSourceFG.Columns.Add("ItemCategoryName")

                                ''detail fg tooling'
                                'Dim drFG As DataRow
                                'drFG = dtSourceFG.NewRow()
                                'drFG("MachineCode") = ""
                                'drFG("MachineName") = ""
                                'drFG("MachineLength") = ""
                                'drFG("MachineWidth") = ""
                                'dtSourceFG.Rows.Add(drFG)

                                ViewState("ToolingFGDetail3") = dtSourceFG

                                Dim dtFGTooling5 As New DataSet
                                If cTooling.RetrieveToolingFGDetail(dtFGTooling5, strErrorMessage) Then
                                    ViewState("ToolingFGDetail") = ""
                                    Dim dtFGTooling6 As DataTable = dtFGTooling5.Tables(0)
                                    ViewState("ToolingFGDetail") = dtFGTooling6
                                    If dtFGTooling6.Rows.Count = 0 Then
                                        dtFGTooling6.Rows.Add()
                                        gvItemParent.DataSource = dtFGTooling6
                                        gvItemParent.DataBind()
                                    Else
                                        gvItemParent.DataSource = dtFGTooling6
                                        gvItemParent.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dtFGTooling7 As DataTable = dtFGTooling5.Tables(0)
                                ViewState("ToolingFGDetail2") = dtFGTooling7

                                If dtFGTooling7.Rows.Count > 0 Then
                                    Dim dtFGTooling8 As DataTable = TryCast(Session("dt"), DataTable)
                                    Session("dt") = ""
                                    Dim dtFGToolinghistory As DataTable = TryCast(Session("dtitemhistory"), DataTable)
                                    Session("dtitemhistory") = ""
                                    Dim dtHeader1 As New DataTable
                                    dtHeader1 = ViewState("ToolingFGDetail3")

                                    If dtFGTooling8 Is Nothing And dtFGToolinghistory Is Nothing Then
                                        ViewState("ToolingFGDetail2") = dtFGTooling7
                                        gvItemParent.DataSource = dtFGTooling7
                                        gvItemParent.DataBind()
                                    Else

                                        If dtFGToolinghistory Is Nothing Then
                                            Dim dtHeader As New DataTable
                                            dtHeader = ViewState("ToolingFGDetail2")
                                            Dim dr As DataRow
                                            dr = dtHeader.NewRow()
                                            For i As Integer = 0 To dtFGTooling8.Rows.Count - 1
                                                dr("ItemParentCode") = dtFGTooling8.Rows(i).Item("ItemParentCode")
                                                dr("ItemParentName") = dtFGTooling8.Rows(i).Item("ItemParentName")
                                                dr("ItemCategoryName") = dtFGTooling8.Rows(i).Item("ItemCategoryName")
                                                dtHeader.Rows.Add(dr)
                                            Next
                                            ViewState("ToolingFGDetail2") = dtHeader
                                            gvItemParent.DataSource = dtHeader
                                            gvItemParent.DataBind()
                                        Else

                                            For i As Integer = 0 To dtFGToolinghistory.Rows.Count - 1

                                                Dim dr1 As DataRow
                                                dr1 = dtHeader1.NewRow()
                                                dr1("ItemParentCode") = dtFGToolinghistory.Rows(i).Item("ItemParentCode")
                                                dr1("ItemParentName") = dtFGToolinghistory.Rows(i).Item("ItemParentName")
                                                dr1("ItemCategoryName") = dtFGToolinghistory.Rows(i).Item("ItemCategoryName")
                                                dtHeader1.Rows.Add(dr1)
                                            Next
                                            For i As Integer = 0 To dtFGTooling8.Rows.Count - 1
                                                Dim dr2 As DataRow
                                                dr2 = dtHeader1.NewRow()
                                                dr2("ItemParentCode") = dtFGTooling8.Rows(i).Item("ItemParentCode")
                                                dr2("ItemParentName") = dtFGTooling8.Rows(i).Item("ItemParentName")
                                                dr2("ItemCategoryName") = dtFGTooling8.Rows(i).Item("ItemCategoryName")
                                                dtHeader1.Rows.Add(dr2)
                                            Next
                                            ViewState("ToolingFGDetail2") = dtHeader1
                                            gvItemParent.DataSource = dtHeader1
                                            gvItemParent.DataBind()
                                        End If
                                    End If
                                End If


                                ''CODING LAMA'
                                ''detail ITEM PARENT'
                                ''Dim dtFGTooling3 As DataTable = TryCast(Session("dt"), DataTable)
                                ''gvItemParent.DataSource = dtFGTooling3
                                ''gvItemParent.DataBind()
                                'Dim dtFGTooling3 As DataTable = TryCast(Session("dt"), DataTable)
                                'ViewState("ToolingFGDetail") = dtFGTooling3

                                ''tabelfgdetailbaru
                                'Dim dtSourceFG As DataTable = New DataTable()

                                'dtSourceFG.Columns.Add("ItemParentCode")
                                'dtSourceFG.Columns.Add("ItemParentName")
                                'dtSourceFG.Columns.Add("ItemCategoryName")

                                ''detail fg tooling'
                                ''Dim drFG As DataRow
                                ''drFG = dtSourceFG.NewRow()
                                ''drFG("ItemParentCode") = ""
                                ''drFG("ItemParentName") = ""
                                ''drFG("ItemCategoryName") = ""

                                ''dtSourceFG.Rows.Add(drFG)

                                'ViewState("ToolingFGDetail3") = dtSourceFG

                                'Dim dtFGTooling4 As New DataSet
                                'If cTooling.RetrieveToolingFGDetail(dtFGTooling4, strErrorMessage) Then
                                '    ViewState("ToolingFGDetail") = ""
                                '    Dim dtFGTooling2 As DataTable = dtFGTooling4.Tables(0)
                                '    ViewState("ToolingFGDetail") = dtFGTooling2
                                '    If dtFGTooling2.Rows.Count = 0 Then
                                '        dtFGTooling2.Rows.Add()
                                '        gvItemParent.DataSource = dtFGTooling2
                                '        gvItemParent.DataBind()
                                '    Else
                                '        gvItemParent.DataSource = dtFGTooling2
                                '        gvItemParent.DataBind()
                                '    End If
                                'Else
                                '    Throw New Exception(strErrorMessage)
                                'End If

                                'Dim dtFGTooling5 As DataTable = dtFGTooling4.Tables(0)
                                'ViewState("ToolingFGDetail2") = dtFGTooling5

                                'If dtFGTooling5.Rows.Count > 0 Then
                                '    Dim dtFGTooling6 As DataTable = TryCast(Session("dt"), DataTable)
                                '    Session("dt") = ""
                                '    Dim dtFGToolinghistory As DataTable = TryCast(Session("dtitemhistory"), DataTable)
                                '    Session("dtitemhistory") = ""


                                '    If dtFGTooling6 Is Nothing And dtFGToolinghistory Is Nothing Then
                                '        ViewState("ToolingFGDetail2") = dtFGTooling5
                                '        gvItemParent.DataSource = dtFGTooling5
                                '        gvItemParent.DataBind()
                                '    Else

                                '        If dtFGToolinghistory Is Nothing Then
                                '            Dim dtHeader As New DataTable
                                '            dtHeader = ViewState("ToolingFGDetail3")
                                '            Dim dr As DataRow
                                '            dr = dtHeader.NewRow()
                                '            For i As Integer = 0 To dtFGTooling6.Rows.Count - 1
                                '                dr("ItemParentCode") = dtFGTooling6.Rows(i).Item("ItemParentCode")
                                '                dr("ItemParentName") = dtFGTooling6.Rows(i).Item("ItemParentName")
                                '                dr("ItemCategoryName") = dtFGTooling6.Rows(i).Item("ItemCategoryName")
                                '                dtHeader.Rows.Add(dr)
                                '            Next

                                '            ViewState("ToolingFGDetail2") = dtHeader
                                '            gvItemParent.DataSource = dtHeader
                                '            gvItemParent.DataBind()
                                '        Else
                                '            Dim dtHeader1 As New DataTable
                                '            dtHeader1 = ViewState("ToolingFGDetail3")
                                '            Dim dr1 As DataRow
                                '            dr1 = dtHeader1.NewRow()
                                '            For i As Integer = 0 To dtFGToolinghistory.Rows.Count - 1
                                '                dr1("ItemParentCode") = dtFGToolinghistory.Rows(i).Item("ItemParentCode")
                                '                dr1("ItemParentName") = dtFGToolinghistory.Rows(i).Item("ItemParentName")
                                '                dr1("ItemCategoryName") = dtFGToolinghistory.Rows(i).Item("ItemCategoryName")
                                '                dtHeader1.Rows.Add(dr1)
                                '            Next
                                '            Dim dr2 As DataRow
                                '            dr2 = dtHeader1.NewRow()
                                '            For i As Integer = 0 To dtFGTooling6.Rows.Count - 1
                                '                dr2("ItemParentCode") = dtFGTooling6.Rows(i).Item("ItemParentCode")
                                '                dr2("ItemParentName") = dtFGTooling6.Rows(i).Item("ItemParentName")
                                '                dr2("ItemCategoryName") = dtFGTooling6.Rows(i).Item("ItemCategoryName")
                                '                dtHeader1.Rows.Add(dr2)
                                '            Next
                                '            ViewState("ToolingFGDetail2") = dtHeader1
                                '            gvItemParent.DataSource = dtHeader1
                                '            gvItemParent.DataBind()

                                '        End If
                                '    End If
                                'End If
                                Dim cAuditTrail As New ClsPPIC
                                cAuditTrail.PICByTooling = Session("UserPK")
                                cAuditTrail.PICDateTooling = Date.Now
                                cAuditTrail.PageTooling = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                                cAuditTrail.DescriptionTooling = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailTooling(strErrorMessage) Then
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
        Response.Redirect("Tooling_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtToolingName.Text) Then
                strErrorMessage += "Tooling Name Must Be Filled In.<br />"

            End If
            'If String.IsNullOrEmpty(txtToolingDate.Text) Then
            '    strErrorMessage += "Tooling Date Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(hfCustomerCode.Value) Then
                strErrorMessage += "Customer Must Be Selected.<br />"

            End If
            If String.IsNullOrEmpty(txtStartDate.Text) Then
                strErrorMessage += "Start Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtFinishDate.Text) Then
                strErrorMessage += "Finish Date Must Be Selected.<br />"
            End If
            'If String.IsNullOrEmpty(hfItemCode.Value) Then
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
                strErrorMessage += "Length Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDimensionWidth.Text) Then
                strErrorMessage += "Width Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtDimensionHeight.Text) Then
                strErrorMessage += "Height Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(hfUomDimension.Value) Then
                strErrorMessage += "Uom Dimension Must Be Filled.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTooling As New ClsPPIC
            cTooling.Pk_MsToolingHeader = Session("ToolingEdit.Pk")
            cTooling.ToolingName = txtToolingName.Text
            'cTooling.ToolingMaleFemale = rdbToolingMaleFemale.SelectedValue
            cTooling.ToolingDate = lblToolingDate.Text
            cTooling.ToolingType = ddlToolingType.SelectedValue
            cTooling.Category = rdbCategory.SelectedValue
            cTooling.ToolingStartDate = CDate(txtStartDate.Text)
            cTooling.ToolingFinishDate = CDate(txtFinishDate.Text)
            cTooling.ToolingMaleFemale = rdbToolGender.SelectedValue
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
            'cTooling.FkBank = hfBank.Value
            'cTooling.FkEmployee = hfName.Value
            'If cTooling.CheckBranch(strErrorMessage) Then
            '    If cTooling.Result = 0 Then
            If cTooling.EditTooling(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeTooling = "Edit"
                cAuditTrail.PICByTooling = Session("UserPK")
                cAuditTrail.PICDateTooling = Date.Now
                cAuditTrail.PageTooling = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionTooling = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cTooling.ToolingCode
                If Not cAuditTrail.CreateActionTrailTooling(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Tooling_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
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
    '    cItem.Pk_MsItemParent = hfItemCode.Value
    '    If cItem.RetrieveItembypk(strErrorMessage) Then
    '        txtItemName.Text = cItem.ItemParentName
    '        txtItemCategory.Text = cItem.ItemCategoryName
    '        txtPartNumber.Text = cItem.PartNumber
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
    End Sub

    Protected Sub btnOk_Click(sender As Object, e As EventArgs)
        'GetSelectedRecords()
        Dim dt As New DataTable()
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
        Session("dt") = dt
        gvItemParent.DataSource = dt
        gvItemParent.DataBind()

        Response.Redirect("Tooling_Edit.aspx")
        Dim dtFGTooling3 As DataTable = TryCast(Session("dt"), DataTable)
        gvItemParent.DataSource = dtFGTooling3
        gvItemParent.DataBind()
    End Sub
    Private Sub GetItemParentData(searchCriteria As MsItemParentSearchCriteriaModel)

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

    Protected Sub btncancel_Click(sender As Object, e As EventArgs)
        Response.Redirect("Tooling_Edit.aspx")
    End Sub

    Protected Sub gvItemParent_RowDataBound(sender As Object, e As GridViewRowEventArgs)

    End Sub

    Protected Sub gvItemParent_RowEditing(sender As Object, e As GridViewEditEventArgs)

    End Sub

    Protected Sub gvItemParent_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItemParent.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("ToolingFGDetail2")
            If IsDBNull(dtHeader.Rows(0).Item("ItemParentCode")) Then
                dtHeader.Rows.RemoveAt(0)
                ViewState("ToolingFGDetail2") = dtHeader
                gvItemParent.DataSource = dtHeader
                gvItemParent.DataBind()
            Else
                Dim ItemParentCode As String = dtHeader.Rows(e.RowIndex).Item("ItemParentCode")
                dtHeader.Rows.RemoveAt(e.RowIndex)

                If dtHeader.Rows.Count = 0 Then
                    dtHeader.Rows.Add()
                    ViewState("ToolingFGDetail2") = dtHeader
                    gvItemParent.DataSource = dtHeader
                    gvItemParent.DataBind()
                    gvItemParent.Rows(0).Cells(4).Visible = False
                Else
                    ViewState("ToolingFGDetail2") = dtHeader
                    gvItemParent.DataSource = dtHeader
                    gvItemParent.DataBind()
                End If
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