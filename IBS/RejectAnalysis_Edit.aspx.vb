Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Public Class RejectAnalysis_Edit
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
                            If String.IsNullOrEmpty(Session("RejectAnalysisEdit.Pk")) Then
                                Response.Redirect("RejectAnalysis_View.aspx")
                            End If

                            btnBrowseItemReject.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemReject.ClientID & "','" & txtitemrejectcode.ClientID & "','" & txtitemrejectname.ClientID & "')")
                            txtitemrejectcode.Attributes.Add("readonly", "readonly")
                            txtitemrejectname.Attributes.Add("readonly", "readonly")

                            'BtnBrowseMachineReject.Attributes.Add("onclick", "javascript:return OpenPopupMachineReject('" & hfMachineReject.ClientID & "','" & txtmachinereject.ClientID & "')")
                            'txtmachinereject.Attributes.Add("readonly", "readonly")

                            BtnBrowsePlantReject.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlantReject.ClientID & "','" & txtplantReject.ClientID & "')")
                            txtplantReject.Attributes.Add("readonly", "readonly")

                            btnWoReject.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderCode('" & hfWo.ClientID & "','" & txtWoReject.ClientID & "','" & txtitemrejectcode.ClientID & "','" & txtitemrejectname.ClientID & "','" & txtWeight.ClientID & "','" & hfPlantReject.ClientID & "')")
                            txtWoReject.Attributes.Add("readonly", "readonly")
                            txtitemrejectcode.Attributes.Add("readonly", "readonly")
                            txtitemrejectname.Attributes.Add("readonly", "readonly")
                            txtWeight.Attributes.Add("readonly", "readonly")

                            btnWH.Attributes.Add("onclick", "javascript:return OpenPopupWarehouse('" & HfWarehouse.ClientID & "','" & txtWH.ClientID & "')")
                            txtWH.Attributes.Add("readonly", "readonly")

                            Dim PkId As String = Session("RejectAnalysisEdit.Pk")

                            Dim cRejectAnalysis As New ClsQC
                            cRejectAnalysis.Pk_TrRejectAnalysis = PkId
                            If cRejectAnalysis.RetrieveRejectAnalysisByPk(dsData, strErrorMessage) Then
                                txtrejectcode.Text = cRejectAnalysis.RejectAnalysisCode
                                txtrejectdate.Text = cRejectAnalysis.RejectAnalysisDate.ToString("dd-MMM-yyyy")
                                hfWo.Value = cRejectAnalysis.FkWorkOrderRejectAnalysis
                                txtWoReject.Text = cRejectAnalysis.WorkOrderReject
                                hfItemReject.Value = cRejectAnalysis.FkAssetReject
                                txtitemrejectcode.Text = cRejectAnalysis.ItemReject
                                txtitemrejectname.Text = cRejectAnalysis.ItemNameReject
                                'hfMachineReject.Value = cRejectAnalysis.FkMachineRejectAnalysis
                                txtWeight.Text = cRejectAnalysis.WeightReject
                                hfPlantReject.Value = cRejectAnalysis.FkPlantRejectAnalysis
                                txtplantReject.Text = cRejectAnalysis.PlantReject
                                RdbCustType.SelectedValue = cRejectAnalysis.StockType
                                DropDownList1.SelectedValue = cRejectAnalysis.TypeReject
                                DropDownList2.SelectedValue = cRejectAnalysis.RejectDestination
                                HfWarehouse.Value = cRejectAnalysis.FkWarehouseReject
                                txtWH.Text = cRejectAnalysis.WarehouseReject

                                If DropDownList1.SelectedValue = "Titik Plant" Or DropDownList1.SelectedValue = "Finished Good" Or DropDownList1.SelectedValue = "Return Customer" Or DropDownList1.SelectedValue = "Silo" Or DropDownList1.SelectedValue = "Expander" Then
                                    PanelPacking.Visible = False
                                Else
                                    PanelPacking.Visible = True
                                End If


                                Dim dsDataDetail As New DataTable
                                If cRejectAnalysis.RetrieveDetilRejectAnalysis(dsDataDetail, strErrorMessage) Then

                                    ViewState("RejectAnalysis_Edit.dtReject") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvReject.DataSource = dsDataDetail
                                        gvReject.DataBind()

                                    Else
                                        gvReject.DataSource = dsDataDetail
                                        gvReject.DataBind()
                                    End If
                                End If

                                'If DropDownList1.SelectedValue = "Titik Plant Produksi" Then
                                '    Dim dsDataDetail2 As New DataTable
                                '    If cRejectAnalysis.RetrieveDetilRejectAnalysis(dsDataDetail2, strErrorMessage) Then

                                '        ViewState("RejectAnalysis_Edit.dtReject") = dsDataDetail2
                                '        If dsDataDetail2.Rows.Count = 0 Then
                                '            dsDataDetail2.Rows.Add()
                                '            gvReject.DataSource = dsDataDetail2
                                '            gvReject.DataBind()

                                '        Else
                                '            gvReject.DataSource = dsDataDetail2
                                '            gvReject.DataBind()
                                '        End If
                                '    End If

                                Dim dsDataDetail1 As New DataTable
                                    If cRejectAnalysis.RetrieveDetilPackingRejectAnalysis(dsDataDetail1, strErrorMessage) Then

                                        ViewState("RejectAnalysis_Edit.dtPackig") = dsDataDetail1
                                        If dsDataDetail1.Rows.Count = 0 Then
                                            dsDataDetail1.Rows.Add()
                                            gvPacking.DataSource = dsDataDetail1
                                            gvPacking.DataBind()

                                        Else
                                            gvPacking.DataSource = dsDataDetail1
                                            gvPacking.DataBind()
                                        End If
                                    End If
                                'End If

                                Dim cAuditTrail As New ClsQC
                                cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                                cAuditTrail.PICDateRejectAnalysis = Date.Now
                                cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                    'End If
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtrejectdate.Text) Then
                strErrorMessage += "Reject Date Must Be Selected.<br />"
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

            If String.IsNullOrEmpty(txtWH.Text) Then
                strErrorMessage += "Warehouse Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(gvReject.Rows(0).Cells(1).ToString) Then
                strErrorMessage += "List Of Transaction Must Be Filled In.<br />"
            End If

            Dim cReject As New ClsQC
            Dim dtDetail As New DataTable
            dtDetail = ViewState("RejectAnalysis_Edit.dtReject")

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

            Dim CRejectAnalysis As New ClsQC

            CRejectAnalysis.Pk_TrRejectAnalysis = Session("RejectAnalysisEdit.Pk")
            CRejectAnalysis.RejectAnalysisCode = txtrejectcode.Text
            CRejectAnalysis.RejectAnalysisDate = CDate(txtrejectdate.Text)
            CRejectAnalysis.FkPlantRejectAnalysis = hfPlantReject.Value
            CRejectAnalysis.StockType = RdbCustType.SelectedValue
            CRejectAnalysis.TypeReject = DropDownList1.SelectedValue
            CRejectAnalysis.FkWorkOrderRejectAnalysis = hfWo.Value
            CRejectAnalysis.FkAssetReject = hfItemReject.Value
            CRejectAnalysis.WeightReject = txtWeight.Text
            CRejectAnalysis.RejectDestination = DropDownList2.SelectedValue
            CRejectAnalysis.FkWarehouseReject = HfWarehouse.Value
            CRejectAnalysis.PICByRejectAnalysis = Session("UserPK")
            CRejectAnalysis.PICDateRejectAnalysis = Date.Now
            CRejectAnalysis.PICPositionRejectAnalysis = Session("PkPosition")

            If DropDownList1.SelectedValue = "Titik Proses Produksi" Then
                CRejectAnalysis.dtRejectAnalysis = ViewState("RejectAnalysis_Edit.dtReject")
                CRejectAnalysis.dtPacking = ViewState("RejectAnalysis_Edit.dtPackig")
            Else
                CRejectAnalysis.dtRejectAnalysis = ViewState("RejectAnalysis_Edit.dtReject")
            End If

            If CRejectAnalysis.EditRejectAnalysis(strErrorMessage) Then
                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeRejectAnalysis = "Edit"
                cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                cAuditTrail.PICDateRejectAnalysis = Date.Now
                cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionRejectAnalysis = "Editing Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtrejectcode.Text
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
                ' Dim txtnotok As TextBox = gvReject.FooterRow.FindControl("txtnotok")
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
                dtWeight = ViewState("RejectAnalysis_Edit.dtReject")

                If Not String.IsNullOrEmpty(dtWeight.Rows(0).Item(0).ToString) Then
                    dtWeight.Rows.Add()
                Else
                    'gvReject.Rows(0).Cells(9).Visible = True
                    'gvReject.Rows(0).Cells(10).Visible = True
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
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("NotOk") = txtnotok.Text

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
                ViewState("RejectAnalysis_Edit.dtReject") = dtWeight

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
                ' Dim txtnotok As TextBox = e.Row.FindControl("txtnotok")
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
            dtApproval = ViewState("RejectAnalysis_Edit.dtReject")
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
            dtWeight = ViewState("RejectAnalysis_Edit.dtReject")

            dtWeight.Rows.RemoveAt(e.RowIndex)

            If dtWeight.Rows.Count = 0 Then
                dtWeight.Rows.Add()

                ViewState("RejectAnalysis_Edit.dtWeight") = dtWeight

                gvReject.DataSource = dtWeight
                gvReject.DataBind()

                gvReject.Rows(0).Cells(16).Visible = False
                gvReject.Rows(0).Cells(17).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("RejectAnalysis_Edit.dtReject") = dtWeight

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
            dtDate1 = ViewState("RejectAnalysis_Edit.dtReject")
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
            'Dim txtnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtnotokEdit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")


            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvReject_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
        Try
            Dim Total As Decimal = 0
            Dim dtdtDate1Update As New DataTable
            dtdtDate1Update = ViewState("RejectAnalysis_Edit.dtReject")

            Dim txttimeEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txttimeEdit")
            Dim txtrawEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtrawEdit")
            Dim txtcrackEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtcrackEdit")
            Dim txtshrinkEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtshrinkEdit")
            Dim txtfillEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtfillEdit")
            Dim txtinjectEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtinjectEdit")
            Dim txtothersEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtothersEdit")
            Dim txtgramEdit1 As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtgramEdit")
            Dim txtokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtokEdit")
            Dim txtpcsokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsokEdit")
            Dim txtpcsnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtpcsnotokEdit")
            'Dim txtnotokEdit As TextBox = gvReject.Rows(gvReject.EditIndex).FindControl("txtnotokEdit")
            'Dim txtDateWork31Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork31Edit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtdtDate1Update.Rows(gvReject.EditIndex).Item("TimeReject") = txttimeEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Raw") = txtrawEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Crack") = txtcrackEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Shrink") = txtshrinkEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Fill") = txtfillEdit.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Inject2x") = txtinjectEdit1.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Other") = txtothersEdit1.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Gram") = txtgramEdit1.Text
            dtdtDate1Update.Rows(gvReject.EditIndex).Item("Ok") = txtokEdit.Text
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
            ViewState("RejectAnalysis_Edit.dtReject") = dtdtDate1Update

            gvReject.EditIndex = -1
            gvReject.DataSource = dtdtDate1Update
            gvReject.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPacking_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtTimeEdit1 As TextBox = gvPacking.FooterRow.FindControl("txttime")
                Dim txtrawEdit1 As TextBox = gvPacking.FooterRow.FindControl("txtraw")
                Dim txtcrackEdit1 As TextBox = gvPacking.FooterRow.FindControl("txtcrack")
                Dim txtshrinkEdit1 As TextBox = gvPacking.FooterRow.FindControl("txtshrink")
                Dim txtfillEdit1 As TextBox = gvPacking.FooterRow.FindControl("txtfill")
                Dim txtinjectEdit As TextBox = gvPacking.FooterRow.FindControl("txtinject")
                Dim txtothersEdit As TextBox = gvPacking.FooterRow.FindControl("txtothers")
                Dim txtgramEdit As TextBox = gvPacking.FooterRow.FindControl("txtgram")
                Dim txtokEdit As TextBox = gvPacking.FooterRow.FindControl("txtok")
                Dim txtpcsokEdit As TextBox = gvPacking.FooterRow.FindControl("txtPcsok")
                Dim txtpcsnotokEdit As TextBox = gvPacking.FooterRow.FindControl("txtPcsnotok")
                ' Dim txtnotok As TextBox = gvPacking.FooterRow.FindControl("txtnotok")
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
                Dim dtPackig As New DataTable
                dtPackig = ViewState("RejectAnalysis_Edit.dtPackig")

                If Not String.IsNullOrEmpty(dtPackig.Rows(0).Item(0).ToString) Then
                    dtPackig.Rows.Add()
                Else
                    'gvPacking.Rows(0).Cells(9).Visible = True
                    'gvPacking.Rows(0).Cells(10).Visible = True
                End If
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("TimeReject") = txtTimeEdit1.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Raw") = txtrawEdit1.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Crack") = txtcrackEdit1.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Shrink") = txtshrinkEdit1.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Fill") = txtfillEdit1.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Inject2x") = txtinjectEdit.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Other") = txtothersEdit.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Gram") = txtgramEdit.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Ok") = txtokEdit.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("PcsOk") = txtpcsokEdit.Text
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("PcsNotOk") = txtpcsnotokEdit.Text
                'dtPackig.Rows(dtPackig.Rows.Count - 1).Item("NotOk") = txtnotok.Text

                'ViewState("Total") += dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1")
                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("TotalReject") = FormatNumber((Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Raw")) + Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Crack")) + Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Shrink")) + Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Fill")) + Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Inject2x")) + Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Other")) + Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Gram"))), 0)

                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("GramOk") = FormatNumber((Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("PcsOk")) * FormatNumber(txtWeight.Text)))

                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("NotOk") = FormatNumber((Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("TotalReject")) - FormatNumber((Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("Ok"))), 0)))

                dtPackig.Rows(dtPackig.Rows.Count - 1).Item("GramNotOk") = FormatNumber((Convert.ToDecimal(dtPackig.Rows(dtPackig.Rows.Count - 1).Item("PcsNotOk")) * FormatNumber(txtWeight.Text)))
                'For i As Integer = 0 To dtPackig.Rows.Count - 1
                '    If dtPackig.Rows(i).Item("TotalReject") Is DBNull.Value Then
                '        dtPackig.Rows(i).Item("TotalReject") = Convert.ToDecimal(0)
                '    End If

                '    If dtPackig.Rows(i).Item("NotOk") Is DBNull.Value Then
                '        dtPackig.Rows(i).Item("NotOk") = Convert.ToDecimal(0)
                '    End If

                '    Total = Total + FormatNumber(dtPackig.Rows(i).Item("TotalReject"), 0)
                '    Total = Total + FormatNumber(dtPackig.Rows(i).Item("NotOk"), 0)

                'Next
                ViewState("RejectAnalysis_Edit.dtPackig") = dtPackig

                gvPacking.DataSource = dtPackig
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
            dtApproval = ViewState("RejectAnalysis_Edit.dtPackig")
            gvPacking.DataSource = dtApproval
            gvPacking.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPacking_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPacking.RowDeleting
        Try
            Dim dtWeight As New DataTable
            dtWeight = ViewState("RejectAnalysis_Edit.dtPackig")

            dtWeight.Rows.RemoveAt(e.RowIndex)

            If dtWeight.Rows.Count = 0 Then
                dtWeight.Rows.Add()

                ViewState("RejectAnalysis_Edit.dtWeight") = dtWeight

                gvPacking.DataSource = dtWeight
                gvPacking.DataBind()

                gvPacking.Rows(0).Cells(16).Visible = False
                gvPacking.Rows(0).Cells(17).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("RejectAnalysis_Edit.dtPackig") = dtWeight

                gvPacking.DataSource = dtWeight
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
            dtDate1 = ViewState("RejectAnalysis_Edit.dtPackig")
            gvPacking.DataSource = dtDate1
            gvPacking.DataBind()

            Dim txttimeEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txttimeEdit")
            Dim txtrawEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtrawEdit")
            Dim txtcrackEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtcrackEdit")
            Dim txtshrinkEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtshrinkEdit")
            Dim txtfillEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtfillEdit")
            Dim txtinjectEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtinjectEdit")
            Dim txtothersEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtothersEdit")
            Dim txtgramEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtgramEdit")
            Dim txtokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtokEdit")
            Dim txtpcsokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtpcsokEdit")
            Dim txtpcsnotokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtpcsnotokEdit")
            'Dim txtnotokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtnotokEdit")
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
            dtdtDate1Update = ViewState("RejectAnalysis_Edit.dtPackig")

            Dim txtTimeEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtTimeEdit1")
            Dim txtrawEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtrawEdit1")
            Dim txtcrackEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtcrackEdit1")
            Dim txtshrinkEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtshrinkEdit1")
            Dim txtfillEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtfillEdit1")
            Dim txtinjectEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtinjectEdit1")
            Dim txtothersEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtothersEdit1")
            Dim txtgramEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtgramEdit1")
            Dim txtTotalreject1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtTotalreject1")
            Dim txtokEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtokEdit1")
            Dim txtpcsokEdit1 As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtpcsokEdit1")
            'Dim txtnotokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtnotokEdit")
            'Dim txtDateWork31Edit As TextBox = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("txtDateWork31Edit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("TimeReject") = txtTimeEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Raw") = txtrawEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Crack") = txtcrackEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Shrink") = txtshrinkEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Fill") = txtfillEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Inject2x") = txtinjectEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Other") = txtothersEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Gram") = txtgramEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("Ok") = txtTotalreject1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("PcsOK") = txtpcsokEdit1.Text
            dtdtDate1Update.Rows(gvPacking.EditIndex).Item("PcsNotOK") = txtpcsokEdit1.Text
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
            ViewState("RejectAnalysis_Edit.dtPackig") = dtdtDate1Update

            gvPacking.EditIndex = -1
            gvPacking.DataSource = dtdtDate1Update
            gvPacking.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtrawEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("RejectAnalysis_Edit.dtPackig")

            Dim txttimeEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txttimeEdit")
            Dim txtrawEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtrawEdit")
            Dim txtcrackEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtcrackEdit")
            Dim txtshrinkEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtshrinkEdit")
            Dim txtfillEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtfillEdit")
            Dim txtinjectEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtinjectEdit")
            Dim txtothersEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtothersEdit")
            Dim txtgramEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtgramEdit")
            Dim txtokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtokEdit")
            Dim txtnotokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtnotokEdit")
            Dim txtpcsokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtpcsokEdit")
            Dim txtgramokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtgramokEdit")
            Dim txtpcsnotokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtpcsnotokEdit")
            Dim txtgramnotokEdit As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtgramnotokEdit")
            Dim txtTotalreject As TextBox = gvPacking.Rows(gvPacking.EditIndex).FindControl("txtTotalreject")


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


    'Protected Sub txtWoReject_TextChanged(sender As Object, e As EventArgs) Handles txtWoReject.TextChanged
    '    Dim cProductionPlan As New ClsMasterProduction
    '    'cProductionPlan.WorkOrderCodeActual = txtWoReject.Text
    '    'If cProductionPlan.RetrieveProductionActualByPkWO(strErrorMessage) Then
    '    '    txtWoReject.Text = cProductionPlan.WorkOrderCodeActual
    '    '    txtWeight.Text = cProductionPlan.WeightActual
    '    '    'hfMachineReject.Value = cProductionPlan.Fk_MsMachinePlan
    '    '    hfItemReject.Value = cProductionPlan.Fk_MsItemActual
    '    '    'txtmachinereject.Text = cProductionPlan.MachinePlan
    '    cProductionPlan.Pk_TrProductionActualHeader = hfWo.Value

    '    If cProductionPlan.RetrieveProductionActualByPkforRejectAnalysis(strErrorMessage) Then
    '        hfItemReject.Value = cProductionPlan.Fk_MsItemActual
    '        txtitemrejectcode.Text = cProductionPlan.ItemCodeActual
    '        txtitemrejectname.Text = cProductionPlan.ItemNameActual
    '        txtWeight.Text = cProductionPlan.WeightActual
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub
    Protected Sub DropDownList1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles DropDownList1.SelectedIndexChanged
        If DropDownList1.SelectedValue = "Finished Good" Or DropDownList1.SelectedValue = "Return Customer" Or DropDownList1.SelectedValue = "Silo" Or DropDownList1.SelectedValue = "Expander" Then
            btnBrowseItemReject.Visible = True
            btnWoReject.Visible = False
            WO.Visible = False

        Else
            btnBrowseItemReject.Visible = False
            btnWoReject.Visible = True
            WO.Visible = True
        End If

        If DropDownList1.SelectedValue = "Titik Proses Produksi" Then
            btnBrowseItemReject.Visible = True
            btnWoReject.Visible = False
            WO.Visible = False
            PanelPacking.Visible = True
        End If
    End Sub

    Protected Sub txtplantReject_TextChanged(sender As Object, e As EventArgs) Handles txtplantReject.TextChanged
        Dim cBranch As New clsBranch
        cBranch.PkBranch = hfPlantReject.Value
        If cBranch.RetrieveBranchPK(strErrorMessage) Then
            txtplantReject.Text = cBranch.BranchCode & "-" & cBranch.BranchName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub BtnBrowsePlantReject_Click(sender As Object, e As EventArgs) Handles BtnBrowsePlantReject.Click

    End Sub
End Class