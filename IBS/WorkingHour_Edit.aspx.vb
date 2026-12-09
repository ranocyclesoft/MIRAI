Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class WorkingHour_Edit
    Inherits System.Web.UI.Page

    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("WorkingEdit.Pk").ToString) Then
                                Response.Redirect("Working_View.aspx")
                            End If

                            Dim PkId As String = Session("WorkingEdit.Pk")

                            btnBrowsedepartworking.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfdepartworking.ClientID & "','" & txtdepartworking.ClientID & "')")
                            txtdepartworking.Attributes.Add("readonly", "readonly")

                            Dim cWorkingHour As New clsHRD
                            cWorkingHour.PkWorking = PkId
                            If cWorkingHour.RetrieveWorkings(strErrorMessage) Then
                                txtdateworking.Text = cWorkingHour.WorkingDate
                                hfdepartworking.Value = cWorkingHour.FkDepartmentWorking
                                txtdepartworking.Text = cWorkingHour.DepartmentWorking
                                rbHeadOffice.SelectedValue = cWorkingHour.PeriodWorking
                                txtDescription.Text = cWorkingHour.DescriptionWorking

                                Dim dsDataDetail As New DataSet
                                If cWorkingHour.RetrieveWorking1_15(dsDataDetail, strErrorMessage) Then
                                    ViewState("WorkingHour_Edit.dtWorking") = ""
                                    Dim dtWorking As DataTable = dsDataDetail.Tables(0)
                                    ViewState("WorkingHour_Edit.dtWorking") = dtWorking
                                    If dtWorking.Rows.Count = 0 Then
                                        dtWorking.Rows.Add()
                                        gvAccNo.DataSource = dtWorking
                                        gvAccNo.DataBind()
                                        'gvDay.Rows(0).Cells(9).Visible = False
                                        'gvDay.Rows(0).Cells(10).Visible = False
                                    Else
                                        gvAccNo.DataSource = dtWorking
                                        gvAccNo.DataBind()

                                    End If

                                    Dim dsData1 As New DataSet
                                    If cWorkingHour.RetrieveWorking16_31(dsData1, strErrorMessage) Then
                                        ViewState("WorkingHour_Edit.dtWorking1") = ""
                                        Dim dtWorking1 As DataTable = dsData1.Tables(0)
                                        ViewState("WorkingHour_Edit.dtWorking1") = dtWorking1
                                        If dtWorking1.Rows.Count = 0 Then
                                            dtWorking1.Rows.Add()
                                            gvWorking.DataSource = dtWorking1
                                            gvWorking.DataBind()
                                            'gvDay.Rows(0).Cells(9).Visible = False
                                            'gvDay.Rows(0).Cells(10).Visible = False
                                        Else
                                            gvWorking.DataSource = dtWorking1
                                            gvWorking.DataBind()

                                        End If
                                        TypeWorkingHour()
                                    End If

                                    Dim cAuditTrail As New clsHRD
                                    cAuditTrail.PICByWorking = Session("UserPK")
                                    cAuditTrail.PICDateWorking = Date.Now
                                    cAuditTrail.PageWorking = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                    cAuditTrail.DescriptionWorking = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                    If Not cAuditTrail.CreateAccessTrailWorking(strErrorMessage) Then
                                        Throw New Exception(strErrorMessage)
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
        Response.Redirect("WorkingHour_View.aspx")
    End Sub
    Protected Sub gvAccNo_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtDateWork1 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork1")
                Dim txtDateWork2 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork2")
                Dim txtDateWork3 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork3")
                Dim txtDateWork4 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork4")
                Dim txtDateWork5 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork5")
                Dim txtDateWork6 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork6")
                Dim txtDateWork7 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork7")
                Dim txtDateWork8 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork8")
                Dim txtDateWork9 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork9")
                Dim txtDateWork10 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork10")
                Dim txtDateWork11 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork11")
                Dim txtDateWork12 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork12")
                Dim txtDateWork13 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork13")
                Dim txtDateWork14 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork14")
                Dim txtDateWork15 As TextBox = gvAccNo.FooterRow.FindControl("txtDateWork15")
                'Dim txtTotal As Label = gvAccNo.FooterRow.FindControl("txtTotal")

                'strErrorMessage = ""
                'If String.IsNullOrEmpty(txtBranchs.Text) Then
                '    strErrorMessage += "No Branch Selected."
                'End If
                'If String.IsNullOrEmpty(txtPosition.Text) Then
                '    strErrorMessage += "No Position Selected."
                'End If
                'If String.IsNullOrEmpty(txtAlternateBranch.Text) Then
                '    strErrorMessage += "No Alternate Branch Selected."
                'End If
                'If String.IsNullOrEmpty(txtAlternatePosition.Text) Then
                '    strErrorMessage += "No Alternate Position Selected."
                'End If
                'If String.IsNullOrEmpty(txtPlafond.Text) Then
                '    strErrorMessage += "Plafond Must Be Filled In."
                'Else
                '    If Not IsNumeric(txtPlafond.Text) Then
                '        strErrorMessage += "Plafond Must Be Numeric Only."
                '    End If
                'End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Dim Total As Decimal = 0
                Dim dtWorking As New DataTable
                dtWorking = ViewState("WorkingHour_Edit.dtWorking")

                If Not String.IsNullOrEmpty(dtWorking.Rows(0).Item(0).ToString) Then
                    dtWorking.Rows.Add()
                Else
                    'gvWorking.Rows(0).Cells(7).Visible = True
                    'gvWorking.Rows(0).Cells(6).Visible = True
                End If
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1") = txtDateWork1.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork2") = txtDateWork2.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork3") = txtDateWork3.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork4") = txtDateWork4.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork5") = txtDateWork5.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork6") = txtDateWork6.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork7") = txtDateWork7.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork8") = txtDateWork8.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork9") = txtDateWork9.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork10") = txtDateWork10.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork11") = txtDateWork11.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork12") = txtDateWork12.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork13") = txtDateWork13.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork14") = txtDateWork14.Text
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork15") = txtDateWork15.Text

                'ViewState("Total") += dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1")
                dtWorking.Rows(dtWorking.Rows.Count - 1).Item("Total") = FormatNumber((Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork2")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork3")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork4")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork5")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork6")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork7")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork8")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork9")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork10")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork11")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork12")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork13")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork14")) + Convert.ToDecimal(dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork15"))), 0)
                For i As Integer = 0 To dtWorking.Rows.Count - 1
                    If dtWorking.Rows(i).Item("Total") Is DBNull.Value Then
                        dtWorking.Rows(i).Item("Total") = Convert.ToDecimal(0)
                    End If
                    Total = Total + FormatNumber(dtWorking.Rows(i).Item("Total"), 0)

                Next
                ViewState("WorkingHour_Edit.dtWorking") = dtWorking

                gvAccNo.DataSource = dtWorking
                gvAccNo.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvAccNo.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim txtDateWork1 As TextBox = e.Row.FindControl("txtDateWork1")
                Dim txtDateWork2 As TextBox = e.Row.FindControl("txtDateWork2")
                Dim txtDateWork3 As TextBox = e.Row.FindControl("txtDateWork3")
                Dim txtDateWork4 As TextBox = e.Row.FindControl("txtDateWork4")
                Dim txtDateWork5 As TextBox = e.Row.FindControl("txtDateWork5")
                Dim txtDateWork6 As TextBox = e.Row.FindControl("txtDateWork6")
                Dim txtDateWork7 As TextBox = e.Row.FindControl("txtDateWork7")
                Dim txtDateWork8 As TextBox = e.Row.FindControl("txtDateWork8")
                Dim txtDateWork9 As TextBox = e.Row.FindControl("txtDateWork9")
                Dim txtDateWork10 As TextBox = e.Row.FindControl("txtDateWork10")
                Dim txtDateWork11 As TextBox = e.Row.FindControl("txtDateWork11")
                Dim txtDateWork12 As TextBox = e.Row.FindControl("txtDateWork12")
                Dim txtDateWork13 As TextBox = e.Row.FindControl("txtDateWork13")
                Dim txtDateWork14 As TextBox = e.Row.FindControl("txtDateWork14")
                Dim txtDateWork15 As TextBox = e.Row.FindControl("txtDateWork15")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvAccNo.EditIndex = -1
            Dim dtApproval As New DataTable
            dtApproval = ViewState("WorkingHour_Edit.dtWorking")
            gvAccNo.DataSource = dtApproval
            gvAccNo.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvAccNo.RowDeleting
        Try
            Dim dtWorking As New DataTable
            dtWorking = ViewState("WorkingHour_Edit.dtWorking")

            dtWorking.Rows.RemoveAt(e.RowIndex)

            If dtWorking.Rows.Count = 0 Then
                dtWorking.Rows.Add()

                ViewState("WorkingHour_Edit.dtWorking") = dtWorking

                gvAccNo.DataSource = dtWorking
                gvAccNo.DataBind()

                'gvAccNo.Rows(0).Cells(7).Visible = False
                'gvAccNo.Rows(0).Cells(6).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("WorkingHour_Edit.dtWorking") = dtWorking

                gvAccNo.DataSource = dtWorking
                gvAccNo.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvAccNo_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvAccNo.RowEditing
        Try
            gvAccNo.EditIndex = e.NewEditIndex
            Dim dtDate1 As New DataTable
            dtDate1 = ViewState("WorkingHour_Edit.dtWorking")
            gvAccNo.DataSource = dtDate1
            gvAccNo.DataBind()

            Dim txtDateWork1Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork1Edit")
            Dim txtDateWork2Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork2Edit")
            Dim txtDateWork3Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork3Edit")
            Dim txtDateWork4Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork4Edit")
            Dim txtDateWork5Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork5Edit")
            Dim txtDateWork6Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork6Edit")
            Dim txtDateWork7Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork7Edit")
            Dim txtDateWork8Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork8Edit")
            Dim txtDateWork9Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork9Edit")
            Dim txtDateWork10Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork10Edit")
            Dim txtDateWork11Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork11Edit")
            Dim txtDateWork12Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork12Edit")
            Dim txtDateWork13Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork13Edit")
            Dim txtDateWork14Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork14Edit")
            Dim txtDateWork15Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork15Edit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")


            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvAccNo_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
        Try
            Dim Total As Decimal = 0
            Dim dtdtDate1Update As New DataTable
            dtdtDate1Update = ViewState("WorkingHour_Edit.dtWorking")

            Dim txtDateWork1Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork1Edit")
            Dim txtDateWork2Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork2Edit")
            Dim txtDateWork3Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork3Edit")
            Dim txtDateWork4Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork4Edit")
            Dim txtDateWork5Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork5Edit")
            Dim txtDateWork6Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork6Edit")
            Dim txtDateWork7Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork7Edit")
            Dim txtDateWork8Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork8Edit")
            Dim txtDateWork9Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork9Edit")
            Dim txtDateWork10Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork10Edit")
            Dim txtDateWork11Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork11Edit")
            Dim txtDateWork12Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork12Edit")
            Dim txtDateWork13Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork13Edit")
            Dim txtDateWork14Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork14Edit")
            Dim txtDateWork15Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork15Edit")
            'Dim txtDateWork31Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork31Edit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork1") = txtDateWork1Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork2") = txtDateWork2Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork3") = txtDateWork3Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork4") = txtDateWork4Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork5") = txtDateWork5Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork6") = txtDateWork6Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork7") = txtDateWork7Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork8") = txtDateWork8Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork9") = txtDateWork9Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork10") = txtDateWork10Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork11") = txtDateWork11Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork12") = txtDateWork12Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork13") = txtDateWork13Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork14") = txtDateWork14Edit.Text
            dtdtDate1Update.Rows(gvAccNo.EditIndex).Item("DateWork15") = txtDateWork15Edit.Text
            ' dtCard.Rows(gvAccNo.EditIndex).Item("Total") = lbtotal.Text
            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Total") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork1")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork2")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork3")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork4")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork5")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork6")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork7")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork8")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork9")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork10")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork11")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork12")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork13")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork14")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("DateWork15"))), 0)
            For i As Integer = 0 To dtdtDate1Update.Rows.Count - 1
                If dtdtDate1Update.Rows(i).Item("Total") Is DBNull.Value Then
                    dtdtDate1Update.Rows(i).Item("Total") = Convert.ToDecimal(0)
                End If
                Total = Total + FormatNumber(dtdtDate1Update.Rows(i).Item("Total"), 0)

            Next
            ViewState("WorkingHour_Edit.dtWorking") = dtdtDate1Update

            gvAccNo.EditIndex = -1
            gvAccNo.DataSource = dtdtDate1Update
            gvAccNo.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWorking_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvWorking.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim txtDateWork16 As TextBox = e.Row.FindControl("txtDateWork16")
                Dim txtDateWork17 As TextBox = e.Row.FindControl("txtDateWork17")
                Dim txtDateWork18 As TextBox = e.Row.FindControl("txtDateWork18")
                Dim txtDateWork19 As TextBox = e.Row.FindControl("txtDateWork19")
                Dim txtDateWork20 As TextBox = e.Row.FindControl("txtDateWork20")
                Dim txtDateWork21 As TextBox = e.Row.FindControl("txtDateWork21")
                Dim txtDateWork22 As TextBox = e.Row.FindControl("txtDateWork22")
                Dim txtDateWork23 As TextBox = e.Row.FindControl("txtDateWork23")
                Dim txtDateWork24 As TextBox = e.Row.FindControl("txtDateWork24")
                Dim txtDateWork25 As TextBox = e.Row.FindControl("txtDateWork25")
                Dim txtDateWork26 As TextBox = e.Row.FindControl("txtDateWork26")
                Dim txtDateWork27 As TextBox = e.Row.FindControl("txtDateWork27")
                Dim txtDateWork28 As TextBox = e.Row.FindControl("txtDateWork28")
                Dim txtDateWork29 As TextBox = e.Row.FindControl("txtDateWork29")
                Dim txtDateWork30 As TextBox = e.Row.FindControl("txtDateWork30")
                Dim txtDateWork31 As TextBox = e.Row.FindControl("txtDateWork31")
                ' Dim lblTotal As Label = e.Row.FindControl("lblLabel")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvWorking_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvWorking.RowDeleting
        Try
            Dim dtWorking1 As New DataTable
            dtWorking1 = ViewState("WorkingHour_Edit.dtWorking1")

            dtWorking1.Rows.RemoveAt(e.RowIndex)

            If dtWorking1.Rows.Count = 0 Then
                dtWorking1.Rows.Add()

                ViewState("WorkingHour_Edit.dtWorking1") = dtWorking1

                gvWorking.DataSource = dtWorking1
                gvWorking.DataBind()

                'gvAccNo.Rows(0).Cells(7).Visible = False
                'gvAccNo.Rows(0).Cells(6).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("WorkingHour_Edit.dtWorking1") = dtWorking1

                gvWorking.DataSource = dtWorking1
                gvWorking.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvWorking_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvWorking.RowEditing
        Try
            gvWorking.EditIndex = e.NewEditIndex
            Dim dtItem1 As New DataTable
            dtItem1 = ViewState("WorkingHour_Edit.dtWorking1")
            gvWorking.DataSource = dtItem1
            gvWorking.DataBind()

            Dim txtDateWork16Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork16Edit")
            Dim txtDateWork17Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork17Edit")
            Dim txtDateWork18Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork18Edit")
            Dim txtDateWork19Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork19Edit")
            Dim txtDateWork20Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork20Edit")
            Dim txtDateWork21Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork21Edit")
            Dim txtDateWork22Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork22Edit")
            Dim txtDateWork23Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork23Edit")
            Dim txtDateWork24Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork24Edit")
            Dim txtDateWork25Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork25Edit")
            Dim txtDateWork26Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork26Edit")
            Dim txtDateWork27Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork27Edit")
            Dim txtDateWork28Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork28Edit")
            Dim txtDateWork29Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork29Edit")
            Dim txtDateWork30Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork30Edit")
            Dim txtDateWork31Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork31Edit")
            'Dim lbtotal As Label = gvWorking.Rows(gvWorking.EditIndex).FindControl("lbltotal")


            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWorking_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
        Try
            Dim Total1 As Decimal = 0
            Dim dtCard1 As New DataTable
            dtCard1 = ViewState("WorkingHour_Edit.dtWorking1")

            Dim txtDateWork16Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork16Edit")
            Dim txtDateWork17Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork17Edit")
            Dim txtDateWork18Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork18Edit")
            Dim txtDateWork19Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork19Edit")
            Dim txtDateWork20Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork20Edit")
            Dim txtDateWork21Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork21Edit")
            Dim txtDateWork22Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork22Edit")
            Dim txtDateWork23Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork23Edit")
            Dim txtDateWork24Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork24Edit")
            Dim txtDateWork25Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork25Edit")
            Dim txtDateWork26Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork26Edit")
            Dim txtDateWork27Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork27Edit")
            Dim txtDateWork28Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork28Edit")
            Dim txtDateWork29Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork29Edit")
            Dim txtDateWork30Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork30Edit")
            Dim txtDateWork31Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork31Edit")
            'Dim lbtotal As Label = gvWorking.Rows(gvWorking.EditIndex).FindControl("lbltotal")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork16") = txtDateWork16Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork17") = txtDateWork17Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork18") = txtDateWork18Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork19") = txtDateWork19Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork20") = txtDateWork20Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork21") = txtDateWork21Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork22") = txtDateWork22Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork23") = txtDateWork23Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork24") = txtDateWork24Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork25") = txtDateWork25Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork26") = txtDateWork26Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork27") = txtDateWork27Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork28") = txtDateWork28Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork29") = txtDateWork29Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork30") = txtDateWork30Edit.Text
            dtCard1.Rows(gvWorking.EditIndex).Item("DateWork31") = txtDateWork31Edit.Text
            'dtCard1.Rows(gvWorking.EditIndex).Item("Total") = lbtotal.Text
            dtCard1.Rows(dtCard1.Rows.Count - 1).Item("Total") = FormatNumber((Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork16")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork17")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork18")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork19")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork20")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork21")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork22")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork23")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork24")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork25")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork26")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork27")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork28")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork29")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork30")) + Convert.ToDecimal(dtCard1.Rows(dtCard1.Rows.Count - 1).Item("DateWork31"))), 0)
            For i As Integer = 0 To dtCard1.Rows.Count - 1
                If dtCard1.Rows(i).Item("Total") Is DBNull.Value Then
                    dtCard1.Rows(i).Item("Total") = Convert.ToDecimal(0)
                End If
                Total1 = Total1 + FormatNumber(dtCard1.Rows(i).Item("Total"), 0)

            Next
            ViewState("WorkingHour_Edit.dtWorking1") = dtCard1

            gvWorking.EditIndex = -1
            gvWorking.DataSource = dtCard1
            gvWorking.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWorking_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvWorking.EditIndex = -1
            Dim dtWorking1 As New DataTable
            dtWorking1 = ViewState("WorkingHour_Edit.dtWorking1")
            gvWorking.DataSource = dtWorking1
            gvWorking.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWorking_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtDateWork16 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork16")
                Dim txtDateWork17 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork17")
                Dim txtDateWork18 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork18")
                Dim txtDateWork19 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork19")
                Dim txtDateWork20 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork20")
                Dim txtDateWork21 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork21")
                Dim txtDateWork22 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork22")
                Dim txtDateWork23 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork23")
                Dim txtDateWork24 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork24")
                Dim txtDateWork25 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork25")
                Dim txtDateWork26 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork26")
                Dim txtDateWork27 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork27")
                Dim txtDateWork28 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork28")
                Dim txtDateWork29 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork29")
                Dim txtDateWork30 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork30")
                Dim txtDateWork31 As TextBox = gvWorking.FooterRow.FindControl("txtDateWork31")
                'Dim lblTotal As Label = gvWorking.FooterRow.FindControl("lblLabel")

                'strErrorMessage = ""
                'If String.IsNullOrEmpty(txtBranchs.Text) Then
                '    strErrorMessage += "No Branch Selected."
                'End If
                'If String.IsNullOrEmpty(txtPosition.Text) Then
                '    strErrorMessage += "No Position Selected."
                'End If
                'If String.IsNullOrEmpty(txtAlternateBranch.Text) Then
                '    strErrorMessage += "No Alternate Branch Selected."
                'End If
                'If String.IsNullOrEmpty(txtAlternatePosition.Text) Then
                '    strErrorMessage += "No Alternate Position Selected."
                'End If
                'If String.IsNullOrEmpty(txtPlafond.Text) Then
                '    strErrorMessage += "Plafond Must Be Filled In."
                'Else
                '    If Not IsNumeric(txtPlafond.Text) Then
                '        strErrorMessage += "Plafond Must Be Numeric Only."
                '    End If
                'End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim Total1 As Decimal = 0
                Dim dtWorking1 As New DataTable
                dtWorking1 = ViewState("WorkingHour_Edit.dtWorking1")

                If Not String.IsNullOrEmpty(dtWorking1.Rows(0).Item(0).ToString) Then
                    dtWorking1.Rows.Add()
                Else
                    'gvWorking.Rows(0).Cells(7).Visible = True
                    'gvWorking.Rows(0).Cells(6).Visible = True
                End If
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork16") = txtDateWork16.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork17") = txtDateWork17.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork18") = txtDateWork18.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork19") = txtDateWork19.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork20") = txtDateWork20.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork21") = txtDateWork21.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork22") = txtDateWork22.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork23") = txtDateWork23.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork24") = txtDateWork24.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork25") = txtDateWork25.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork26") = txtDateWork26.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork27") = txtDateWork27.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork28") = txtDateWork28.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork29") = txtDateWork29.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork30") = txtDateWork30.Text
                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork31") = txtDateWork31.Text
                'dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("Total") = txtDateWork25.Text

                dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("Total") = FormatNumber((Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork16")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork17")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork18")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork19")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork20")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork21")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork22")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork23")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork24")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork25")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork26")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork27")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork28")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork29")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork30")) + Convert.ToDecimal(dtWorking1.Rows(dtWorking1.Rows.Count - 1).Item("DateWork31"))), 0)
                For i As Integer = 0 To dtWorking1.Rows.Count - 1
                    If dtWorking1.Rows(i).Item("Total") Is DBNull.Value Then
                        dtWorking1.Rows(i).Item("Total") = Convert.ToDecimal(0)
                    End If
                    Total1 = Total1 + FormatNumber(dtWorking1.Rows(i).Item("Total"), 0)

                Next
                ViewState("WorkingHour_Edit.dtWorking1") = dtWorking1

                gvWorking.DataSource = dtWorking1
                gvWorking.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub TypeWorkingHour()
        If rbHeadOffice.SelectedValue = "1-15" Then
            pnlGridview.Visible = True
            Panel1.Visible = False
        ElseIf rbHeadOffice.SelectedValue = "16-31" Then
            pnlGridview.Visible = False
            Panel1.Visible = True

        End If
    End Sub
    Protected Sub rbHeadOffice_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rbHeadOffice.SelectedIndexChanged
        TypeWorkingHour()
        Kartu()
    End Sub
    Protected Sub txtDateWorkEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("WorkingHour_Edit.dtWorking")

            Dim txtDateWork1Edit As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork1Edit")
            Dim txtDateWork2Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork2Edit")
            Dim txtDateWork3Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork3Edit")
            Dim txtDateWork4Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork4Edit")
            Dim txtDateWork5Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork5Edit")
            Dim txtDateWork6Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork6Edit")
            Dim txtDateWork7Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork7Edit")
            Dim txtDateWork8Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork8Edit")
            Dim txtDateWork9Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork9Edit")
            Dim txtDateWork10Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork10Edit")
            Dim txtDateWork11Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork11Edit")
            Dim txtDateWork12Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork12Edit")
            Dim txtDateWork13Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork13Edit")
            Dim txtDateWork14Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork14Edit")
            Dim txtDateWork15Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork15Edit")
            Dim txtTotal As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtTotal")

            txtTotal.Text = Convert.ToDecimal(txtDateWork1Edit.Text) + Convert.ToDecimal(txtDateWork2Edit.Text) + Convert.ToDecimal(txtDateWork3Edit.Text) + Convert.ToDecimal(txtDateWork4Edit.Text) + Convert.ToDecimal(txtDateWork5Edit.Text) + Convert.ToDecimal(txtDateWork6Edit.Text) + Convert.ToDecimal(txtDateWork7Edit.Text) + Convert.ToDecimal(txtDateWork8Edit.Text) + Convert.ToDecimal(txtDateWork9Edit.Text) + Convert.ToDecimal(txtDateWork10Edit.Text) + Convert.ToDecimal(txtDateWork11Edit.Text) + Convert.ToDecimal(txtDateWork12Edit.Text) + Convert.ToDecimal(txtDateWork13Edit.Text) + Convert.ToDecimal(txtDateWork14Edit.Text) + Convert.ToDecimal(txtDateWork15Edit.Text)

            'dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = txtServiceFeeEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text

            Dim Total As Decimal = 0
            'Dim fee As Decimal = 0
            'asd()

            For i As Integer = 0 To dtItem.Rows.Count - 1
                Total = Total + dtItem.Rows(i).Item("Total")
                'fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtTotal.Text = FormatNumber(txtTotal, 0)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtDateWork1Edit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem1 As New DataTable
            dtItem1 = ViewState("WorkingHour_Edit.dtWorking1")

            Dim txtDateWork16Edit As Label = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork16Edit")
            Dim txtDateWork17Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork17Edit")
            Dim txtDateWork18Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork18Edit")
            Dim txtDateWork19Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork19Edit")
            Dim txtDateWork20Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork20Edit")
            Dim txtDateWork21Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork21Edit")
            Dim txtDateWork22Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork22Edit")
            Dim txtDateWork23Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork23Edit")
            Dim txtDateWork24Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork24Edit")
            Dim txtDateWork25Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork25Edit")
            Dim txtDateWork26Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork26Edit")
            Dim txtDateWork27Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork27Edit")
            Dim txtDateWork28Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork28Edit")
            Dim txtDateWork29Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork29Edit")
            Dim txtDateWork30Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork30Edit")
            Dim txtDateWork31Edit As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtDateWork31Edit")
            Dim txtTotal1 As TextBox = gvWorking.Rows(gvWorking.EditIndex).FindControl("txtTotal1")


            txtTotal1.Text = Convert.ToDecimal(txtDateWork16Edit.Text) + Convert.ToDecimal(txtDateWork17Edit.Text) + Convert.ToDecimal(txtDateWork18Edit.Text) + Convert.ToDecimal(txtDateWork19Edit.Text) + Convert.ToDecimal(txtDateWork20Edit.Text) + Convert.ToDecimal(txtDateWork21Edit.Text) + Convert.ToDecimal(txtDateWork22Edit.Text) + Convert.ToDecimal(txtDateWork23Edit.Text) + Convert.ToDecimal(txtDateWork24Edit.Text) + Convert.ToDecimal(txtDateWork25Edit.Text) + Convert.ToDecimal(txtDateWork26Edit.Text) + Convert.ToDecimal(txtDateWork27Edit.Text) + Convert.ToDecimal(txtDateWork28Edit.Text) + Convert.ToDecimal(txtDateWork29Edit.Text) + Convert.ToDecimal(txtDateWork30Edit.Text) + Convert.ToDecimal(txtDateWork31Edit.Text)

            'dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = txtServiceFeeEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text

            Dim Total1 As Decimal = 0
            'Dim fee As Decimal = 0
            'asd()

            For i As Integer = 0 To dtItem1.Rows.Count - 1
                Total1 = Total1 + dtItem1.Rows(i).Item("Total")
                'fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtTotal1.Text = FormatNumber(txtTotal1, 0)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub Kartu()
        Dim dtWorking As New DataTable
        dtWorking = ViewState("WorkingHour_Edit.dtWorking")

        Dim dtWorking1 As New DataTable
        dtWorking1 = ViewState("WorkingHour_Edit.dtWorking1")

        If rbHeadOffice.SelectedValue = "1-15" Then
            ViewState("WorkingHour_Edit.dtWorking") = dtWorking
            gvAccNo.DataSource = dtWorking
            gvAccNo.DataBind()
            ViewState("WorkingHour_Edit.dtWorking1") = dtWorking1
            gvWorking.DataSource = Nothing
            gvWorking.DataBind()


        ElseIf rbHeadOffice.SelectedValue = "16-31" Then
            ViewState("WorkingHour_Edit.dtWorking") = dtWorking
            gvAccNo.DataSource = Nothing
            gvAccNo.DataBind()
            ViewState("WorkingHour_Edit.dtWorking1") = dtWorking1
            gvWorking.DataSource = dtWorking1
            gvWorking.DataBind()
        End If
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtdateworking.Text) Then
                strErrorMessage += "Working Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtdepartworking.Text) Then
                strErrorMessage += "Department Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New clsHRD
            cBranch.PkWorking = Session("WorkingEdit.Pk")
            'cBranch.WorkingCode = txtworkingcode.Text
            cBranch.WorkingDate = CDate(txtdateworking.Text)
            cBranch.FkDepartmentWorking = hfdepartworking.Value
            cBranch.PeriodWorking = rbHeadOffice.SelectedValue
            If rbHeadOffice.SelectedValue = "1-15" Then
                cBranch.dtWorking = ViewState("WorkingHour_Edit.dtWorking")
            End If

            If rbHeadOffice.SelectedValue = "16-31" Then
                cBranch.dtWorking1 = ViewState("WorkingHour_Edit.dtWorking1")
            End If
            cBranch.DescriptionWorking = txtDescription.Text
            cBranch.PICByWorking = Session("UserPK")
            cBranch.PICDateWorking = Date.Now
            If cBranch.EditWorkingHour(strErrorMessage) Then
                Dim cAuditTrail As New clsHRD
                cAuditTrail.TypeWorking = "Edit"
                cAuditTrail.PICByWorking = Session("UserPK")
                cAuditTrail.PICDateWorking = Date.Now
                cAuditTrail.PageWorking = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionWorking = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Date " & txtdateworking.Text
                If Not cAuditTrail.CreateActionTrailWorking(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("WorkingHour_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class