Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class FixedAsset_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            'btnBrowseDriverGroup.Attributes.Add("onclick", "javascript:return OpenPopupDriverGroup('" & hfDriverGroup.ClientID & "','" & txtDriverGroup.ClientID & "')")
                            'txtDriverGroup.Attributes.Add("readonly", "readonly")

                            btnBrowseBranch.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfBranchAsset.ClientID & "','" & txtassetbranch.ClientID & "')")
                            txtassetbranch.Attributes.Add("readonly", "readonly")

                            'btnBrowseWarehouse.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & hfWarehouse.ClientID & "','" & txtWarehouse.ClientID & "')")
                            'txtWarehouse.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsMaintenance
                            cAuditTrail.PICByFA = Session("FixedAssetPK")
                            cAuditTrail.PICDateFA = Date.Now
                            cAuditTrail.PageFA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionFA = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailFA(strErrorMessage) Then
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
        Response.Redirect("FixedAsset_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtfaCode.Text) Then
                strErrorMessage += "Fixed Asset Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtfaName.Text) Then
                strErrorMessage += "Fixed Asset Name Must Be Filled In.<br />"

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()
            Dim cVehicle As New clsMaintenance
            cVehicle.DateFA = txtDate.Text
            cVehicle.FACode = txtfaCode.Text
            cVehicle.FAName = txtfaName.Text
            'cVehicle.TypeFA = ddlType.SelectedValue
            cVehicle.user = txtuser.Text
            cVehicle.FKBranch = hfBranchAsset.Value
            'cVehicle.LastStat = ddlStatus.SelectedValue
            cVehicle.AcqPrice = txtacquisition.Text
            cVehicle.BenPeriod = txtbenefit.Text
            cVehicle.DescriptionFA = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cVehicle.Despreciate = rbHeadOffice.SelectedValue
            cVehicle.PICByFA = Session("UserPK")
            cVehicle.PICDateFA = Date.Now
            If cVehicle.CheckFA(strErrorMessage) Then
                If cVehicle.ResultFA = 0 Then
                    If cVehicle.CreateFA(strErrorMessage) Then
                        Dim cAuditTrail As New clsMaintenance
                        cAuditTrail.TypeFA = "Create New"
                        cAuditTrail.PICByFA = Session("UserPK")
                        cAuditTrail.PICDateFA = Date.Now
                        cAuditTrail.PageFA = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionFA = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtfaCode.Text
                        If Not cAuditTrail.CreateActionTrailFA(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("FixedAsset_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Fixed Asset Code Already Exist. Please Insert Different Fixed Asset Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub gvTransType_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTransType.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.Footer Then

    '        End If
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvTransType_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTransType.RowDeleting
    '    Try
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("FaStatus")
    '        Dim RefNo As String = dtHeader.Rows(e.RowIndex).Item("FAStatusCode")
    '        Dim RefNo1 As String = dtHeader.Rows(e.RowIndex).Item("FAStatusName")

    '        dtHeader.Rows.RemoveAt(e.RowIndex)

    '        If dtHeader.Rows.Count = 0 Then
    '            dtHeader.Rows.Add()

    '            ViewState("FaStatus") = dtHeader

    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        Else
    '            ViewState("FaStatus") = dtHeader
    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        End If

    '    Catch ex As Exception
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub

    'Protected Sub gvTransType_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTransType.RowEditing
    '    Try
    '        gvTransType.EditIndex = e.NewEditIndex
    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("FaStatus")
    '        gvTransType.DataSource = dtHeader
    '        gvTransType.DataBind()
    '        Dim RefNo1 As Label = gvTransType.Rows(gvTransType.EditIndex).FindControl("lblfacode")
    '        Dim RefNo2 As Label = gvTransType.Rows(gvTransType.EditIndex).FindControl("lblfaname")
    '        If dtHeader.Rows.Count >= 1 Then
    '            For i As Integer = 0 To dtHeader.Rows.Count - 1
    '                If (dtHeader.Rows(i).Item("FAStatusCode") = RefNo1.Text) And (dtHeader.Rows(i).Item("FAStatusName") = RefNo2.Text) Then
    '                    txtfastatus.Text = dtHeader.Rows(i).Item("FAStatusCode")
    '                    TextBox1.Text = dtHeader.Rows(i).Item("FAStatusName")
    '                    dtHeader.Rows.Remove(dtHeader.Rows(i))
    '                    Exit For
    '                End If
    '            Next
    '        End If
    '        gvTransType.EditIndex = -1
    '        If dtHeader.Rows.Count = 0 Then
    '            Dim dr As DataRow
    '            dr = dtHeader.NewRow()

    '            dr("FAStatusCode") = ""
    '            dr("FAStatusName") = ""
    '            dtHeader.Rows.Add(dr)

    '            ViewState("FaStatus") = dtHeader

    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        Else
    '            ViewState("FaStatus") = dtHeader
    '            gvTransType.DataSource = dtHeader
    '            gvTransType.DataBind()
    '        End If

    '    Catch ex As Exception
    '        gvTransType.EditIndex = -1
    '        Me.cvErrorMessage.IsValid = False
    '        Me.cvErrorMessage.ErrorMessage = ex.Message

    '    End Try
    'End Sub

    'Protected Sub btnAddBranch_Click(sender As Object, e As EventArgs) Handles btnAddBranch.Click
    '    Try
    '        strErrorMessage = ""
    '        If String.IsNullOrEmpty(txtfaCode.Text) Then
    '            strErrorMessage += "Fixed Asset Code Must Be Filled In.<br />"
    '        End If

    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            Throw New Exception(strErrorMessage)
    '        End If

    '        Dim dtHeader As New DataTable
    '        dtHeader = ViewState("FaStatus")

    '        For i As Integer = 0 To dtHeader.Rows.Count - 1
    '            If dtHeader.Rows(i).Item("FAStatusCode").ToString = txtfastatus.Text Then
    '                If dtHeader.Rows(i).Item("FAStatusName").ToString = TextBox1.Text Then
    '                    Throw New Exception(strErrorMessage)
    '                End If
    '            End If
    '        Next
    '        Dim dr As DataRow
    '        dr = dtHeader.NewRow()
    '        dr("FAStatusCode") = txtfastatus.Text
    '        dr("FAStatusName") = TextBox1.Text
    '        dtHeader.Rows.Add(dr)

    '        txtfastatus.Text = ""
    '        TextBox1.Text = ""

    '        If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
    '            dtHeader.Rows.RemoveAt(0)
    '        End If
    '        ViewState("FaStatus") = dtHeader
    '        gvTransType.DataSource = dtHeader
    '        gvTransType.DataBind()
    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try
    'End Sub
End Class