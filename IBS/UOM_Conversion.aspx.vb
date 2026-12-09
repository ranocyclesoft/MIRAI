Imports System.IO
Imports ClsMaxfoss

Public Class UOM_Conversion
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


                            Dim cUOM As New ClsPPIC
                            Dim dsDataDetail As New DataSet
                            If cUOM.RetrieveUOMConversion(dsDataDetail, strErrorMessage) Then
                                ViewState("UomConversion_New.dtUOM") = ""
                                Dim dtUOM As DataTable = dsDataDetail.Tables(0)
                                ViewState("UomConversion_New.dtUOM") = dtUOM
                                If dtUOM.Rows.Count = 0 Then
                                    dtUOM.Rows.Add()
                                    gvUOM.DataSource = dtUOM
                                    gvUOM.DataBind()
                                    gvUOM.Rows(0).Cells(3).Visible = False
                                    gvUOM.Rows(0).Cells(4).Visible = False
                                Else
                                    gvUOM.DataSource = dtUOM
                                    gvUOM.DataBind()
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByUOM = Session("UserPK")
                            cAuditTrail.PICDateUOM = Date.Now
                            cAuditTrail.PageUOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionUOM = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailUOM(strErrorMessage) Then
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
        Response.Redirect("UOM_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cUOM As New ClsPPIC
            cUOM.dtUOM = ViewState("UomConversion_New.dtUOM")
            If cUOM.CreateUOMConversion(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeUOM = "Update"
                cAuditTrail.PICByUOM = Session("UserPK")
                cAuditTrail.PICDateUOM = Date.Now
                cAuditTrail.PageUOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Conversion.aspx"
                cAuditTrail.DescriptionUOM = "Update " & Path.GetFileName(Request.PhysicalPath).Split("_")(0)
                If Not cAuditTrail.CreateActionTrailUOM(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("UOM_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvUOM_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvUOM.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim hfUomStart As HiddenField = e.Row.FindControl("hfUomStart")
                Dim txtUomStart As TextBox = e.Row.FindControl("txtUomStart")
                Dim btnBrowseUomStart As Button = e.Row.FindControl("btnBrowseUomStart")
                Dim txtConversion As TextBox = e.Row.FindControl("txtConversion")
                Dim hfUomEnd As HiddenField = e.Row.FindControl("hfUomEnd")
                Dim txtUomEnd As TextBox = e.Row.FindControl("txtUomEnd")
                Dim btnBrowseUomEnd As Button = e.Row.FindControl("btnBrowseUomEnd")

                btnBrowseUomStart.Attributes.Add("onclick", "javascript:OpenPopupUOM('" & hfUomStart.ClientID & "','" & txtUomStart.ClientID & "')")
                txtUomStart.Attributes.Add("readonly", "readonly")
                btnBrowseUomEnd.Attributes.Add("onclick", "javascript:OpenPopupUOM('" & hfUomEnd.ClientID & "','" & txtUomEnd.ClientID & "')")
                txtUomEnd.Attributes.Add("readonly", "readonly")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvUOM_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim hfUomStart As HiddenField = gvUOM.FooterRow.FindControl("hfUomStart")
                Dim txtUomStart As TextBox = gvUOM.FooterRow.FindControl("txtUomStart")
                Dim txtConversion As TextBox = gvUOM.FooterRow.FindControl("txtConversion")
                Dim hfUomEnd As HiddenField = gvUOM.FooterRow.FindControl("hfUomEnd")
                Dim txtUomEnd As TextBox = gvUOM.FooterRow.FindControl("txtUomEnd")

                strErrorMessage = ""
                If String.IsNullOrEmpty(txtUomStart.Text) Then
                    strErrorMessage += "Uom Must Be Selected."
                End If
                If String.IsNullOrEmpty(txtConversion.Text) Then
                    strErrorMessage += "Conversion Must Be Filled In."
                End If
                If String.IsNullOrEmpty(txtUomEnd.Text) Then
                    strErrorMessage += "Uom Must Be Selected."
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim dtUOM As New DataTable
                dtUOM = ViewState("UomConversion_New.dtUOM")

                If Not String.IsNullOrEmpty(dtUOM.Rows(0).Item(0).ToString) Then
                    dtUOM.Rows.Add()
                Else
                    gvUOM.Rows(0).Cells(3).Visible = True
                    gvUOM.Rows(0).Cells(4).Visible = True
                End If

                dtUOM.Rows(dtUOM.Rows.Count - 1).Item("Fk_MsUomStart") = hfUomStart.Value
                dtUOM.Rows(dtUOM.Rows.Count - 1).Item("UomStart") = txtUomStart.Text
                dtUOM.Rows(dtUOM.Rows.Count - 1).Item("Conversion") = txtConversion.Text
                dtUOM.Rows(dtUOM.Rows.Count - 1).Item("Fk_MsUomEnd") = hfUomEnd.Value
                dtUOM.Rows(dtUOM.Rows.Count - 1).Item("UomEnd") = txtUomEnd.Text


                ViewState("UomConversion_New.dtUOM") = dtUOM

                gvUOM.DataSource = dtUOM
                gvUOM.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvUOM_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvUOM.RowDeleting
        Try
            Dim dtUOM As New DataTable
            dtUOM = ViewState("UomConversion_New.dtUOM")

            dtUOM.Rows.RemoveAt(e.RowIndex)

            If dtUOM.Rows.Count = 0 Then
                dtUOM.Rows.Add()

                ViewState("UomConversion_New.dtUOM") = dtUOM

                gvUOM.DataSource = dtUOM
                gvUOM.DataBind()

                gvUOM.Rows(0).Cells(3).Visible = False
                gvUOM.Rows(0).Cells(4).Visible = False
            Else

                ViewState("UomConversion_New.dtUOM") = dtUOM

                gvUOM.DataSource = dtUOM
                gvUOM.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvUOM_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvUOM.RowEditing
        Try
            gvUOM.EditIndex = e.NewEditIndex
            Dim dtUOM As New DataTable
            dtUOM = ViewState("UomConversion_New.dtUOM")
            gvUOM.DataSource = dtUOM
            gvUOM.DataBind()

            Dim hfUomStartEdit As HiddenField = gvUOM.Rows(gvUOM.EditIndex).FindControl("hfUomStartEdit")
            Dim txtUomStartEdit As TextBox = gvUOM.Rows(gvUOM.EditIndex).FindControl("txtUomStartEdit")
            Dim btnBrowseUomStartEdit As Button = gvUOM.Rows(gvUOM.EditIndex).FindControl("btnBrowseUomStartEdit")
            Dim txtConversionEdit As TextBox = gvUOM.Rows(gvUOM.EditIndex).FindControl("txtConversionEdit")
            Dim hfUomEndEdit As HiddenField = gvUOM.Rows(gvUOM.EditIndex).FindControl("hfUomEndEdit")
            Dim txtUomEndEdit As TextBox = gvUOM.Rows(gvUOM.EditIndex).FindControl("txtUomEndEdit")
            Dim btnBrowseUomEndEdit As Button = gvUOM.Rows(gvUOM.EditIndex).FindControl("btnBrowseUomEndEdit")

            btnBrowseUomStartEdit.Attributes.Add("onclick", "javascript:OpenPopupUOM('" & hfUomStartEdit.ClientID & "','" & txtUomStartEdit.ClientID & "')")
            txtUomStartEdit.Attributes.Add("readonly", "readonly")
            btnBrowseUomEndEdit.Attributes.Add("onclick", "javascript:OpenPopupUOM('" & hfUomEndEdit.ClientID & "','" & txtUomEndEdit.ClientID & "')")
            txtUomEndEdit.Attributes.Add("readonly", "readonly")

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvUOM_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtUOM As New DataTable
            dtUOM = ViewState("UomConversion_New.dtUOM")

            Dim hfUomStartEdit As HiddenField = gvUOM.Rows(gvUOM.EditIndex).FindControl("hfUomStartEdit")
            Dim txtUomStartEdit As TextBox = gvUOM.Rows(gvUOM.EditIndex).FindControl("txtUomStartEdit")
            Dim txtConversionEdit As TextBox = gvUOM.Rows(gvUOM.EditIndex).FindControl("txtConversionEdit")
            Dim hfUomEndEdit As HiddenField = gvUOM.Rows(gvUOM.EditIndex).FindControl("hfUomEndEdit")
            Dim txtUomEndEdit As TextBox = gvUOM.Rows(gvUOM.EditIndex).FindControl("txtUomEndEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtUomStartEdit.Text) Then
                strErrorMessage += "Uom Must Be Selected."
            End If
            If String.IsNullOrEmpty(txtConversionEdit.Text) Then
                strErrorMessage += "Conversion Must Be Filled In."
            End If
            If String.IsNullOrEmpty(txtUomEndEdit.Text) Then
                strErrorMessage += "Uom Must Be Selected."
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtUOM.Rows(gvUOM.EditIndex).Item("Fk_MsUomStart") = hfUomStartEdit.Value
            dtUOM.Rows(gvUOM.EditIndex).Item("UomStart") = txtUomStartEdit.Text
            dtUOM.Rows(gvUOM.EditIndex).Item("Conversion") = txtConversionEdit.Text
            dtUOM.Rows(gvUOM.EditIndex).Item("Fk_MsUomEnd") = hfUomEndEdit.Value
            dtUOM.Rows(gvUOM.EditIndex).Item("UomEnd") = txtUomEndEdit.Text

            ViewState("UomConversion_New.dtUOM") = dtUOM

            gvUOM.EditIndex = -1
            gvUOM.DataSource = dtUOM
            gvUOM.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvUOM_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvUOM.EditIndex = -1
            Dim dtUOM As New DataTable
            dtUOM = ViewState("UomConversion_New.dtUOM")
            gvUOM.DataSource = dtUOM
            gvUOM.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class