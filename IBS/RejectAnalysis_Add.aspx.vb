Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class RejectAnalysis_Add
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

                            hfWo.Value = 0


                            btnBrowseItemReject.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemReject.ClientID & "','" & txtitemrejectcode.ClientID & "','" & txtitemrejectname.ClientID & "')")
                            txtitemrejectcode.Attributes.Add("readonly", "readonly")
                            txtitemrejectname.Attributes.Add("readonly", "readonly")

                            'BtnBrowseMachineReject.Attributes.Add("onclick", "javascript:return OpenPopupMachineReject('" & hfMachineReject.ClientID & "','" & txtmachinereject.ClientID & "')")
                            'txtmachinereject.Attributes.Add("readonly", "readonly")

                            BtnBrowsePlantReject.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlantReject.ClientID & "','" & txtplantReject.ClientID & "')")
                            txtplantReject.Attributes.Add("readonly", "readonly")

                            btnWoReject.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderCode('" & hfWo.ClientID & "','" & txtWoReject.ClientID & "','" & txtitemrejectcode.ClientID & "','" & txtitemrejectname.ClientID & "','" & txtWeight.ClientID & "','" & hfItemReject.ClientID & "')")
                            txtWoReject.Attributes.Add("readonly", "readonly")
                            txtitemrejectcode.Attributes.Add("readonly", "readonly")
                            txtitemrejectname.Attributes.Add("readonly", "readonly")
                            txtWeight.Attributes.Add("readonly", "readonly")

                            btnWH.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & HfWarehouse.ClientID & "','" & txtWH.ClientID & "')")
                            txtWH.Attributes.Add("readonly", "readonly")

                            'Produksi
                            ViewState("RejectAnalysis_Add.dtWeight") = ""
                            Dim dtWeight As New DataTable
                            dtWeight.Columns.Add("TimeReject")
                            dtWeight.Columns.Add("Raw")
                            dtWeight.Columns.Add("Crack")
                            dtWeight.Columns.Add("Shrink")
                            dtWeight.Columns.Add("Fill")
                            dtWeight.Columns.Add("Inject2x")
                            dtWeight.Columns.Add("Other")
                            dtWeight.Columns.Add("Gram")
                            dtWeight.Columns.Add("TotalReject")
                            dtWeight.Columns.Add("Ok")
                            dtWeight.Columns.Add("PcsOk")
                            dtWeight.Columns.Add("GramOk")
                            dtWeight.Columns.Add("NotOk")
                            dtWeight.Columns.Add("PcsNotOk")
                            dtWeight.Columns.Add("GramNotOk")
                            ViewState("RejectAnalysis_Add.dtWeight") = dtWeight
                            dtWeight.Rows.Add()
                            gvReject.DataSource = dtWeight
                            gvReject.DataBind()
                            gvReject.Rows(0).Cells(16).Visible = False
                            gvReject.Rows(0).Cells(17).Visible = False

                            'Packing
                            ViewState("RejectAnalysis_Add.dtPacking") = ""
                            Dim dtPacking As New DataTable
                            dtPacking.Columns.Add("TimeReject")
                            dtPacking.Columns.Add("Raw")
                            dtPacking.Columns.Add("Crack")
                            dtPacking.Columns.Add("Shrink")
                            dtPacking.Columns.Add("Fill")
                            dtPacking.Columns.Add("Inject2x")
                            dtPacking.Columns.Add("Other")
                            dtPacking.Columns.Add("Gram")
                            dtPacking.Columns.Add("TotalReject")
                            dtPacking.Columns.Add("Ok")
                            dtPacking.Columns.Add("PcsOk")
                            dtPacking.Columns.Add("GramOk")
                            dtPacking.Columns.Add("NotOk")
                            dtPacking.Columns.Add("PcsNotOk")
                            dtPacking.Columns.Add("GramNotOk")
                            ViewState("RejectAnalysis_Add.dtPacking") = dtPacking
                            dtPacking.Rows.Add()
                            gvPacking.DataSource = dtPacking
                            gvPacking.DataBind()
                            gvPacking.Rows(0).Cells(16).Visible = False
                            gvPacking.Rows(0).Cells(17).Visible = False
                        End If

                        btnBrowseItemReject.Visible = False

                        Dim cAuditTrail As New ClsQC
                        cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                        cAuditTrail.PICDateRejectAnalysis = Date.Now
                        cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
        Response.Redirect("RejectAnalysis_View.aspx")
    End Sub

    ''' <summary>
    ''' 
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtrejectdate.Text) Then
                strErrorMessage += "Reject Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtplantReject.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If DropDownList1.SelectedValue = "Titik Plant" Or DropDownList1.SelectedValue = "Titik Proses Produksi" Or DropDownList1.SelectedValue = "Return Supplier" Then

                If String.IsNullOrEmpty(txtWoReject.Text) Then
                    strErrorMessage += "Work Order Must Be Selected.<br />"
                End If
            End If

            If DropDownList1.SelectedValue = "Finished Good" Or DropDownList1.SelectedValue = "Silo" Or DropDownList1.SelectedValue = "Expander" Then
                If String.IsNullOrEmpty(txtitemrejectcode.Text) Then
                    strErrorMessage += "Item Must Be Selected.<br />"
                End If
            End If

            If DropDownList1.SelectedValue = "Titik Proses Produksi" Or DropDownList1.SelectedValue = "Finished Good" Or DropDownList1.SelectedValue = "Return Customer" Or DropDownList1.SelectedValue = "Return Supplier" Then
                If String.IsNullOrEmpty(txtWeight.Text) Then
                    strErrorMessage += "Weight Must Be Filled In.<br />"
                End If
            End If
            'If String.IsNullOrEmpty(txtmachinereject.Text) Then
            '    strErrorMessage += "Machine Must Be Selected.<br />"
            'End If
            If String.IsNullOrEmpty(txtWH.Text) Then
                strErrorMessage += "Warehouse Must Be Selected.<br />"
            End If
            Dim cReject As New ClsQC
            Dim dtDetail As New DataTable
            dtDetail = ViewState("RejectAnalysis_Add.dtWeight")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("TimeReject").ToString) Then
                    Transaction = dtDetail.Rows(i).Item("TimeReject").ToString
                End If
                '    'If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString) Then
                '    '    Transaction = dtDetail.Rows(i).Item("PaymentType_StaffClaim").ToString
                '    'End If
                If String.IsNullOrEmpty(Transaction) Then
                    strErrorMessage += "List Of Transaction Must Be Filled In. <br/>"
                End If

            Next

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            Session("Plant") = txtplantReject.Text

            If Session("Plant") = "P1" Then
                cCounter.ModuleCounter = "Reject Analysis"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "P2" Then
                cCounter.ModuleCounter = "Reject Analysis"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim CRejectAnalysis As New ClsQC

            CRejectAnalysis.RejectAnalysisCode = strCode
            CRejectAnalysis.FkWorkOrderRejectAnalysis = hfWo.Value
            CRejectAnalysis.FkAssetReject = hfItemReject.Value
            CRejectAnalysis.WeightReject = txtWeight.Text
            CRejectAnalysis.RejectAnalysisDate = CDate(txtrejectdate.Text)
            CRejectAnalysis.FkPlantRejectAnalysis = hfPlantReject.Value
            CRejectAnalysis.StockType = RdbStockType.SelectedValue
            CRejectAnalysis.TypeReject = DropDownList1.SelectedValue
            CRejectAnalysis.RejectDestination = DropDownList2.SelectedValue
            CRejectAnalysis.FkWarehouseReject = HfWarehouse.Value
            CRejectAnalysis.PICByRejectAnalysis = Session("UserPK")
            CRejectAnalysis.PICDateRejectAnalysis = Date.Now
            CRejectAnalysis.PICPositionRejectAnalysis = Session("PkPosition")
            CRejectAnalysis.dtRejectAnalysis = ViewState("RejectAnalysis_Add.dtWeight")
            CRejectAnalysis.dtPacking = ViewState("RejectAnalysis_Add.dtPacking")

            'If CRejectAnalysis.ResultRejectAnalysis = 0 Then

            If CRejectAnalysis.CreateRejectAnalysis(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                If Session("Plant") = "P1-Bitung" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Reject Analysis' and Fk_Plant = 1 "
                ElseIf Session("Plant") = "P2-Karawang" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Reject Analysis' and Fk_Plant = 2 "
                End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeRejectAnalysis = "Create New"
                cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                cAuditTrail.PICDateRejectAnalysis = Date.Now
                cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionRejectAnalysis = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtrejectcode.Text
                If Not cAuditTrail.CreateActionTrailRejectAnalysis(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                'End If
                Response.Redirect("RejectAnalysis_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvReject_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txttime As TextBox = gvReject.FooterRow.FindControl("txttime")
                Dim txtraw As TextBox = gvReject.FooterRow.FindControl("txtraw")
                Dim txtcrack As TextBox = gvReject.FooterRow.FindControl("txtcrack")
                Dim txtshrink As TextBox = gvReject.FooterRow.FindControl("txtshrink")
                Dim txtfill As TextBox = gvReject.FooterRow.FindControl("txtfill")
                Dim txtinject As TextBox = gvReject.FooterRow.FindControl("txtinject")
                Dim txtothers As TextBox = gvReject.FooterRow.FindControl("txtothers")
                Dim txtgram As TextBox = gvReject.FooterRow.FindControl("txtgram")
                Dim txtok As TextBox = gvReject.FooterRow.FindControl("txtok")
                Dim txtPcsok As TextBox = gvReject.FooterRow.FindControl("txtPcsok")
                Dim txtPcsnotok As TextBox = gvReject.FooterRow.FindControl("txtPcsnotok")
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
                Dim dtWeight As New DataTable
                dtWeight = ViewState("RejectAnalysis_Add.dtWeight")

                If Not String.IsNullOrEmpty(dtWeight.Rows(0).Item(0).ToString) Then
                    dtWeight.Rows.Add()
                Else
                    'gvReject.Rows(0).Cells(7).Visible = True
                    'gvReject.Rows(0).Cells(6).Visible = True
                End If
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("TimeReject") = txttime.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Raw") = txtraw.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Crack") = txtcrack.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Shrink") = txtshrink.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Fill") = txtfill.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Inject2x") = txtinject.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Other") = txtothers.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Gram") = txtgram.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Ok") = txtok.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("PcsOk") = txtPcsok.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("PcsNotOk") = txtPcsnotok.Text

                'ViewState("Total") += dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1")
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("TotalReject") = FormatNumber((Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Raw")) + Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Crack")) + Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Shrink")) + Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Fill")) + Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Inject2x")) + Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Other")) + Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Gram"))), 0)

                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("GramOk") = FormatNumber((Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("PcsOk")) * FormatNumber(txtWeight.Text)))

                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("NotOk") = FormatNumber((Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("TotalReject")) - FormatNumber((Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("Ok"))), 0)))

                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("GramNotOk") = FormatNumber((Convert.ToDecimal(dtWeight.Rows(dtWeight.Rows.Count - 1).Item("PcsNotOk")) * FormatNumber(txtWeight.Text)))
                'For i As Integer = 0 To dtWeight.Rows.Count - 1
                '    If dtWeight.Rows(i).Item("TotalReject") Is DBNull.Value Then
                '        dtWeight.Rows(i).Item("TotalReject") = Convert.ToDecimal(0)
                '    End If
                '    If dtWeight.Rows(i).Item("NotOk") Is DBNull.Value Then
                '        dtWeight.Rows(i).Item("NotOk") = Convert.ToDecimal(0)
                '    End If
                '    Total = Total + FormatNumber(dtWeight.Rows(i).Item("TotalReject"), 0)
                '    Total = Total + FormatNumber(dtWeight.Rows(i).Item("NotOk"), 0)

                'Next
                ViewState("RejectAnalysis_Add.dtWeight") = dtWeight

                gvReject.DataSource = dtWeight
                gvReject.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvReject_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvReject.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim txttime As TextBox = e.Row.FindControl("txttime")
                Dim txtraw As TextBox = e.Row.FindControl("txtraw")
                Dim txtcrack As TextBox = e.Row.FindControl("txtcrack")
                Dim txtshrink As TextBox = e.Row.FindControl("txtshrink")
                Dim txtfill As TextBox = e.Row.FindControl("txtfill")
                Dim txtinject As TextBox = e.Row.FindControl("txtinject")
                Dim txtothers As TextBox = e.Row.FindControl("txtothers")
                Dim txtgram As TextBox = e.Row.FindControl("txtgram")
                Dim txtok As TextBox = e.Row.FindControl("txtok")
                Dim txtpcsok As TextBox = e.Row.FindControl("txtpcsok")
                Dim txtpcsnotok As TextBox = e.Row.FindControl("txtpcsnotok")
                'Dim txtpcsok As TextBox = e.Row.FindControl("txtpcsok")
                'Dim txtpcsnotok As TextBox = e.Row.FindControl("txtpcsnotok")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvReject_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvReject.EditIndex = -1
            Dim dtApproval As New DataTable
            dtApproval = ViewState("RejectAnalysis_Add.dtWeight")
            gvReject.DataSource = dtApproval
            gvReject.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvReject_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvReject.RowDeleting
        Try
            Dim dtWeight As New DataTable
            dtWeight = ViewState("RejectAnalysis_Add.dtWeight")

            dtWeight.Rows.RemoveAt(e.RowIndex)

            If dtWeight.Rows.Count = 0 Then
                dtWeight.Rows.Add()

                ViewState("RejectAnalysis_Add.dtWeight") = dtWeight

                gvReject.DataSource = dtWeight
                gvReject.DataBind()

                gvReject.Rows(0).Cells(16).Visible = False
                gvReject.Rows(0).Cells(17).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("RejectAnalysis_Add.dtWeight") = dtWeight

                gvReject.DataSource = dtWeight
                gvReject.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvReject_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvReject.RowEditing
        Try
            gvReject.EditIndex = e.NewEditIndex
            Dim dtDate1 As New DataTable
            dtDate1 = ViewState("RejectAnalysis_Add.dtWeight")
            gvReject.DataSource = dtDate1
            gvReject.DataBind()

            Dim txttimeEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txttimeEdit")
            Dim txtrawEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtrawEdit")
            Dim txtcrackEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtcrackEdit")
            Dim txtshrinkEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit")
            Dim txtfillEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtfillEdit")
            Dim txtinjectEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtinjectEdit")
            Dim txtothersEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtothersEdit")
            Dim txtgramEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramEdit")
            Dim txtokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtokEdit")
            Dim txtpcsokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit")
            Dim txtpcsnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit")

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvReject_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
        Try
            Dim Total As Decimal = 0
            Dim dtdtDate1Update As New DataTable
            dtdtDate1Update = ViewState("RejectAnalysis_Add.dtWeight")

            Dim txttimeEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txttimeEdit")
            Dim txtrawEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtrawEdit")
            Dim txtcrackEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtcrackEdit")
            Dim txtshrinkEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit")
            Dim txtfillEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtfillEdit")
            Dim txtinjectEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtinjectEdit")
            Dim txtothersEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtothersEdit")
            Dim txtgramEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramEdit")
            Dim txtokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtokEdit")
            Dim txtpcsokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit")
            Dim txtpcsnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtdtDate1Update.Rows(gvReject.EditIndex).Item("TimeReject") = txttimeEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Raw") = txtrawEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Crack") = txtcrackEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Shrink") = txtshrinkEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Fill") = txtfillEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Inject2x") = txtinjectEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Other") = txtothersEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Gram") = txtgramEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("OK") = txtokEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("PcsOK") = txtpcsokEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("PcsNotOK") = txtpcsnotokEdit.Text
            ' dtCard.Rows(gvAccNo.EditIndex).Item("Total") = lbtotal.Text
            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("TotalReject") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Raw")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Crack")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Shrink")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Fill")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Inject2x")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Other")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Gram"))), 0)

            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("GramOk") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("PcsOk")) * FormatNumber(txtWeight.Text)))

            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("NotOk") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("TotalReject")) - FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Ok"))), 0)))

            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("GramNotOk") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("PcsNotOk")) * FormatNumber(txtWeight.Text)))

            'For i As Integer = 0 To dtdtDate1Update.Rows.Count - 1
            '    If dtdtDate1Update.Rows(i).Item("TotalReject") Is DBNull.Value Then
            '        dtdtDate1Update.Rows(i).Item("TotalReject") = Convert.ToDecimal(0)
            '    End If
            '    If dtdtDate1Update.Rows(i).Item("NotOk") Is DBNull.Value Then
            '        dtdtDate1Update.Rows(i).Item("NotOk") = Convert.ToDecimal(0)
            '    End If
            '    Total = Total + FormatNumber(dtdtDate1Update.Rows(i).Item("TotalReject"), 0)
            '    Total = Total + FormatNumber(dtdtDate1Update.Rows(i).Item("NotOk"), 0)

            'Next
            ViewState("RejectAnalysis_Add.dtWeight") = dtdtDate1Update

            gvReject.EditIndex = -1
            gvReject.DataSource = dtdtDate1Update
            gvReject.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtrawEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("RejectAnalysis_Add.dtWeight")

            Dim txttimeEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txttimeEdit")
            Dim txtrawEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtrawEdit")
            Dim txtcrackEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtcrackEdit")
            Dim txtshrinkEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit")
            Dim txtfillEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtfillEdit")
            Dim txtinjectEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtinjectEdit")
            Dim txtothersEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtothersEdit")
            Dim txtgramEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramEdit")
            Dim txtokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtokEdit")
            Dim txtnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtnotokEdit")
            Dim txtpcsokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit")
            Dim txtgramokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramokEdit")
            Dim txtpcsnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit")
            Dim txtgramnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramnotokEdit")
            Dim txtTotalreject As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtTotalreject")

            txtTotalreject.Text = Convert.ToDecimal(txtrawEdit.Text) + Convert.ToDecimal(txtcrackEdit.Text) + Convert.ToDecimal(txtshrinkEdit.Text) + Convert.ToDecimal(txtfillEdit.Text) + Convert.ToDecimal(txtinjectEdit.Text) + Convert.ToDecimal(txtothersEdit.Text) + Convert.ToDecimal(txtgramEdit.Text)
            txtnotokEdit.Text = Convert.ToDecimal(txtTotalreject.Text) - Convert.ToDecimal(txtokEdit.Text)
            'dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = txtServiceFeeEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text

            Dim Total As Decimal = 0
            'Dim fee As Decimal = 0
            'asd()

            For i As Integer = 0 To dtItem.Rows.Count - 1
                Total = Total + dtItem.Rows(i).Item("TotalReject")
                Total = Total + dtItem.Rows(i).Item("NotOk")
                Total = Total + dtItem.Rows(i).Item("GramOk")
                Total = Total + dtItem.Rows(i).Item("GramNotOk")
                'fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtTotalreject.Text = CDec(txtTotalreject.Text)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPacking_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txttime1 As TextBox = gvPacking.FooterRow.FindControl("txttime1")
                Dim txtraw1 As TextBox = gvPacking.FooterRow.FindControl("txtraw1")
                Dim txtcrack1 As TextBox = gvPacking.FooterRow.FindControl("txtcrack1")
                Dim txtshrink1 As TextBox = gvPacking.FooterRow.FindControl("txtshrink1")
                Dim txtfill1 As TextBox = gvPacking.FooterRow.FindControl("txtfill1")
                Dim txtinject1 As TextBox = gvPacking.FooterRow.FindControl("txtinject1")
                Dim txtothers1 As TextBox = gvPacking.FooterRow.FindControl("txtothers1")
                Dim txtgram1 As TextBox = gvPacking.FooterRow.FindControl("txtgram1")
                Dim txtok1 As TextBox = gvPacking.FooterRow.FindControl("txtok1")
                Dim txtpcsok1 As TextBox = gvPacking.FooterRow.FindControl("txtpcsok1")
                Dim txtpcsnotok1 As TextBox = gvPacking.FooterRow.FindControl("txtpcsnotok1")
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
                Dim dtPacking As New DataTable
                dtPacking = ViewState("RejectAnalysis_Add.dtPacking")

                If Not String.IsNullOrEmpty(dtPacking.Rows(0).Item(0).ToString) Then
                    dtPacking.Rows.Add()
                Else
                    'gvReject.Rows(0).Cells(7).Visible = True
                    'gvReject.Rows(0).Cells(6).Visible = True
                End If
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("TimeReject") = txttime1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Raw") = txtraw1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Crack") = txtcrack1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Shrink") = txtshrink1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Fill") = txtfill1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Inject2x") = txtinject1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Other") = txtothers1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Gram") = txtgram1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Ok") = txtok1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("PcsOk") = txtpcsok1.Text
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("PcsNotOk") = txtpcsnotok1.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("NotOk") = txtnotok.Text

                'ViewState("Total") += dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1")
                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("TotalReject") = FormatNumber((Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Raw")) + Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Crack")) + Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Shrink")) + Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Fill")) + Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Inject2x")) + Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Other")) + Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Gram"))), 0)

                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("GramOk") = FormatNumber((Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("PcsOk")) * FormatNumber(txtWeight.Text)))

                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("NotOk") = FormatNumber((Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("TotalReject")) - FormatNumber((Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("Ok"))), 0)))

                dtPacking.Rows(dtPacking.Rows.Count - 1).Item("GramNotOk") = FormatNumber((Convert.ToDecimal(dtPacking.Rows(dtPacking.Rows.Count - 1).Item("PcsNotOk")) * FormatNumber(txtWeight.Text)))

                'For i As Integer = 0 To dtWeight.Rows.Count - 1
                '    If dtWeight.Rows(i).Item("TotalReject") Is DBNull.Value Then
                '        dtWeight.Rows(i).Item("TotalReject") = Convert.ToDecimal(0)
                '    End If
                '    If dtWeight.Rows(i).Item("NotOk") Is DBNull.Value Then
                '        dtWeight.Rows(i).Item("NotOk") = Convert.ToDecimal(0)
                '    End If
                '    Total = Total + FormatNumber(dtWeight.Rows(i).Item("TotalReject"), 0)
                '    Total = Total + FormatNumber(dtWeight.Rows(i).Item("NotOk"), 0)

                'Next
                ViewState("RejectAnalysis_Add.dtPacking") = dtPacking

                gvPacking.DataSource = dtPacking
                gvPacking.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPacking_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPacking.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim txttime1 As TextBox = e.Row.FindControl("txttime1")
                Dim txtraw1 As TextBox = e.Row.FindControl("txtraw1")
                Dim txtcrack1 As TextBox = e.Row.FindControl("txtcrack1")
                Dim txtshrink1 As TextBox = e.Row.FindControl("txtshrink1")
                Dim txtfill1 As TextBox = e.Row.FindControl("txtfill1")
                Dim txtinject1 As TextBox = e.Row.FindControl("txtinject1")
                Dim txtothers1 As TextBox = e.Row.FindControl("txtothers1")
                Dim txtgram1 As TextBox = e.Row.FindControl("txtgram1")
                Dim txtok1 As TextBox = e.Row.FindControl("txtok1")
                Dim txtpcsok1 As TextBox = e.Row.FindControl("txtpcsok1")
                Dim txtpcsnotok1 As TextBox = e.Row.FindControl("txtpcsnotok1")
                ' Dim txtnotok As TextBox = e.Row.FindControl("txtnotok")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPacking_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvPacking.EditIndex = -1
            Dim dtApproval As New DataTable
            dtApproval = ViewState("RejectAnalysis_Add.dtPacking")
            gvPacking.DataSource = dtApproval
            gvPacking.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPacking_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPacking.RowDeleting
        Try
            Dim dtPacking As New DataTable
            dtPacking = ViewState("RejectAnalysis_Add.dtPacking")

            dtPacking.Rows.RemoveAt(e.RowIndex)

            If dtPacking.Rows.Count = 0 Then
                dtPacking.Rows.Add()

                ViewState("RejectAnalysis_Add.dtPacking") = dtPacking

                gvPacking.DataSource = dtPacking
                gvPacking.DataBind()

                gvPacking.Rows(0).Cells(17).Visible = False
                gvPacking.Rows(0).Cells(16).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("RejectAnalysis_Add.dtPacking") = dtPacking

                gvPacking.DataSource = dtPacking
                gvPacking.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPacking_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPacking.RowEditing
        Try
            gvPacking.EditIndex = e.NewEditIndex
            Dim dtDate1 As New DataTable
            dtDate1 = ViewState("RejectAnalysis_Add.dtPacking")
            gvPacking.DataSource = dtDate1
            gvPacking.DataBind()

            Dim txttimeEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txttimeEdit1")
            Dim txtrawEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtrawEdit1")
            Dim txtcrackEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtcrackEdit1")
            Dim txtshrinkEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit1")
            Dim txtfillEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtfillEdit1")
            Dim txtinjectEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtinjectEdit1")
            Dim txtothersEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtothersEdit1")
            Dim txtgramEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramEdit1")
            Dim txtokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtokEdit1")
            Dim txtpcsokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit1")
            Dim txtpcsnotokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit1")
            ' Dim txtnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtnotokEdit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")


            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPacking_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
        Try
            Dim Total As Decimal = 0
            Dim dtdtDate1Update As New DataTable
            dtdtDate1Update = ViewState("RejectAnalysis_Add.dtPacking")

            Dim txttimeEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txttimeEdit1")
            Dim txtrawEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtrawEdit1")
            Dim txtcrackEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtcrackEdit1")
            Dim txtshrinkEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit1")
            Dim txtfillEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtfillEdit1")
            Dim txtinjectEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtinjectEdit1")
            Dim txtothersEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtothersEdit1")
            Dim txtgramEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtgramEdit1")
            Dim txtokEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtokEdit1")
            Dim txtpcsokEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit1")
            Dim txtpcsnotokEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit1")
            'Dim txtnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtnotokEdit")
            'Dim txtDateWork31Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork31Edit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("TimeReject") = txttimeEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Raw") = txtrawEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Crack") = txtcrackEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Shrink") = txtshrinkEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Fill") = txtfillEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Inject2x") = txtinjectEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Other") = txtothersEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Gram") = txtgramEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("OK") = txtokEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("PcsOK") = txtpcsokEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("PcsNotOK") = txtpcsnotokEdit1.Text
            ' dtdtDate1Update.Rows(gvReject.EditIndex).Item("NotOK") = txtnotokEdit.Text
            ' dtCard.Rows(gvAccNo.EditIndex).Item("Total") = lbtotal.Text
            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("TotalReject") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Raw")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Crack")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Shrink")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Fill")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Inject2x")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Other")) + Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Gram"))), 0)

            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("GramOk") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("PcsOk")) * FormatNumber(txtWeight.Text)))

            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("NotOk") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("TotalReject")) - FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("Ok"))), 0)))

            dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("GramNotOk") = FormatNumber((Convert.ToDecimal(dtdtDate1Update.Rows(dtdtDate1Update.Rows.Count - 1).Item("PcsNotOk")) * FormatNumber(txtWeight.Text)))

            'For i As Integer = 0 To dtdtDate1Update.Rows.Count - 1
            '    If dtdtDate1Update.Rows(i).Item("TotalReject") Is DBNull.Value Then
            '        dtdtDate1Update.Rows(i).Item("TotalReject") = Convert.ToDecimal(0)
            '    End If
            '    If dtdtDate1Update.Rows(i).Item("NotOk") Is DBNull.Value Then
            '        dtdtDate1Update.Rows(i).Item("NotOk") = Convert.ToDecimal(0)
            '    End If
            '    Total = Total + FormatNumber(dtdtDate1Update.Rows(i).Item("TotalReject"), 0)
            '    Total = Total + FormatNumber(dtdtDate1Update.Rows(i).Item("NotOk"), 0)

            'Next
            ViewState("RejectAnalysis_Add.dtPacking") = dtdtDate1Update

            gvPacking.EditIndex = -1
            gvPacking.DataSource = dtdtDate1Update
            gvPacking.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtrawEdit1_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("RejectAnalysis_Add.dtPacking")

            Dim txttimeEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txttimeEdit1")
            Dim txtrawEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtrawEdit1")
            Dim txtcrackEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtcrackEdit1")
            Dim txtshrinkEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit1")
            Dim txtfillEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtfillEdit1")
            Dim txtinjectEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtinjectEdit1")
            Dim txtothersEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtothersEdit1")
            Dim txtgramEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtgramEdit1")
            Dim txtokEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtokEdit1")
            Dim txtnotokEdit1 As TextBox = gvPacking.Rows(gvReject.EditIndex).FindControl("txtnotokEdit1")
            Dim txtpcsokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit1")
            Dim txtgramokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramokEdit1")
            Dim txtpcsnotokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit1")
            Dim txtgramnotokEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramnotokEdit1")
            Dim txtTotalreject1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtTotalreject1")

            txtTotalreject1.Text = Convert.ToDecimal(txtrawEdit1.Text) + Convert.ToDecimal(txtcrackEdit1.Text) + Convert.ToDecimal(txtshrinkEdit1.Text) + Convert.ToDecimal(txtfillEdit1.Text) + Convert.ToDecimal(txtinjectEdit1.Text) + Convert.ToDecimal(txtothersEdit1.Text) + Convert.ToDecimal(txtgramEdit1.Text)
            txtnotokEdit1.Text = Convert.ToDecimal(txtTotalreject1.Text) - Convert.ToDecimal(txtokEdit1.Text)
            'dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = txtServiceFeeEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text

            Dim Total As Decimal = 0
            'Dim fee As Decimal = 0
            'asd()

            For i As Integer = 0 To dtItem.Rows.Count - 1
                Total = Total + dtItem.Rows(i).Item("TotalReject")
                Total = Total + dtItem.Rows(i).Item("NotOk")
                Total = Total + dtItem.Rows(i).Item("GramOk")
                Total = Total + dtItem.Rows(i).Item("GramNotOk")
                'fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtTotalreject1.Text = CDec(txtTotalreject1.Text)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    'Protected Sub txtWoReject_TextChanged(sender As Object, e As EventArgs) Handles txtWoReject.TextChanged
    '    Dim cProductionPlan As New ClsMasterProduction
    '    cProductionPlan.Pk_TrProductionActualHeader = hfWo.Value

    '    If cProductionPlan.RetrieveProductionActualByPkforRejectAnalysis(strErrorMessage) Then
    '        hfItemReject.Value = cProductionPlan.Fk_MsItemActual
    '        txtitemrejectcode.Text = cProductionPlan.ItemCodeActual
    '        txtitemrejectname.Text = cProductionPlan.ItemNameActual
    '        txtWeight.Text = cProductionPlan.WeightActual
    '        'hfMachineReject.Value = cProductionPlan.Fk_MsMachinePlan

    '        'txtmachinereject.Text = cProductionPlan.MachinePlan
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub
    'Protected Sub txtWH_TextChanged(sender As Object, e As EventArgs) Handles txtWH.TextChanged
    '    Dim cStocReject As New ClsPPIC
    '    cStocReject.WarehouseName = txtWH.Text
    '    If cStocReject.RetrieveWarehouseOpname(strErrorMessage) Then
    '        'txtWoReject.Text = cProductionPlan.WorkOrderReject
    '        'hfMachineReject.Value = cProductionPlan.Fk_MsMachinePlan
    '        HfWarehouse.Value = cStocReject.PkGudang
    '        'txtmachinereject.Text = cProductionPlan.MachinePlan
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub

    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged
        If DropDownList1.SelectedValue = "Finished Good" Or DropDownList1.SelectedValue = "Return Customer" Or DropDownList1.SelectedValue = "Silo" Or DropDownList1.SelectedValue = "Expander" Then
            btnBrowseItemReject.Visible = True
            btnWoReject.Visible = False
            WO.Visible = False
            txtitemrejectcode.Text = ""
            txtitemrejectname.Text = ""
            txtWeight.Text = ""

        Else
            btnBrowseItemReject.Visible = False
            btnWoReject.Visible = True
            WO.Visible = True
            hfWo.Value = 0
        End If

        If DropDownList1.SelectedValue = "Titik Proses Produksi" Then
            btnBrowseItemReject.Visible = True
            btnWoReject.Visible = True
            WO.Visible = True
            Panel2.Visible = True
            txtWoReject.Text = ""
            txtitemrejectcode.Text = ""
            txtitemrejectname.Text = ""
            txtWeight.Text = ""
        Else
            Panel2.Visible = False
        End If
    End Sub

    'Protected Sub btnBrowseItemReject_Click(sender As Object, e As EventArgs)

    'End Sub

    'Protected Sub gvPacking_SelectedIndexChanged(sender As Object, e As EventArgs) Handles gvPacking.SelectedIndexChanged

    'End Sub

    'Protected Sub txtitemrejectcode_TextChanged(sender As Object, e As EventArgs) Handles txtitemrejectcode.TextChanged
    '    Dim dsItem As New DataSet
    '    Dim cItem As New ClsNPD
    '    cItem.Pk_MsItemParent = hfItemReject.Value
    '    If cItem.RetrieveItembypk(strErrorMessage) Then
    '        txtitemrejectname.Text = cItem.ItemParentName
    '        txtWeight.Text = cItem.Weight
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub

    Protected Sub txtplantReject_TextChanged(sender As Object, e As EventArgs) Handles txtplantReject.TextChanged
        Dim cBranch As New clsBranch
        cBranch.PkBranch = hfPlantReject.Value
        If cBranch.RetrieveBranchPK(strErrorMessage) Then
            txtplantReject.Text = cBranch.BranchCode & "-" & cBranch.BranchName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    'Protected Sub txtWeight_TextChanged(sender As Object, e As EventArgs) Handles txtWeight.TextChanged

    'End Sub

    'Protected Sub txtitemrejectname_TextChanged(sender As Object, e As EventArgs) Handles txtitemrejectname.TextChanged

    'End Sub
End Class