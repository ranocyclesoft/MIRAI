Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Public Class MatrixCosting_Add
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

                            btnBrowsePlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtPlant.ClientID & "')")
                            txtPlant.Attributes.Add("readonly", "readonly")



                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByMC = Session("UserPK")
                            cAuditTrail.PICDateMC = Date.Now
                            cAuditTrail.PageMC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionMC = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMatrixCosting(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            txtYear.Text = Year(Date.Now)

                            ViewState("MatrixCosting.dtItem") = ""
                            Dim dtItem As New DataTable
                            dtItem.Columns.Add("CostingType")
                            dtItem.Columns.Add("Fk_MsCOA")
                            dtItem.Columns.Add("COAName")
                            dtItem.Columns.Add("PercentageCOA")
                            dtItem.Columns.Add("WIP1EXPBalok")
                            dtItem.Columns.Add("WIP2CETAKBalok")
                            dtItem.Columns.Add("WIP1EXPCetakEPS")
                            dtItem.Columns.Add("WIP2CETAKCetakEPS")
                            dtItem.Columns.Add("WIP3PACKCetakEPS")

                            dtItem.Columns.Add("WIP1AGINGCetakEPP")
                            dtItem.Columns.Add("WIP2CETAKCetakEPP")
                            dtItem.Columns.Add("WIP3PACKCetakEPP")

                            dtItem.Columns.Add("WIPCRAFT")
                            dtItem.Columns.Add("RECYCLEWIP")
                            dtItem.Columns.Add("TotalCostingPercent")

                            ViewState("MatrixCosting.dtItem") = dtItem
                            dtItem.Rows.Add()
                            gvItem.DataSource = dtItem
                            gvItem.DataBind()
                            gvItem.Rows(0).Cells(15).Visible = False
                            gvItem.Rows(0).Cells(16).Visible = False

                            ddlMonth.SelectedValue = MonthName(Date.Now.Month, False)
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
        Response.Redirect("MatrixCosting_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtYear.Text) Then
                strErrorMessage += "Year Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cMatrix As New clsFinCon

            Dim cCounter As New ClsCounter

            Dim strCode As String
            cCounter.ModuleCounter = "Matrix Costing"
            cCounter.FkPlant = hfPlant.Value
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            cMatrix.MatrixCode = strCode  '"2123"
            cMatrix.MatrixYear = txtYear.Text
            cMatrix.FkPlantMC = hfPlant.Value
            cMatrix.MatrixMonth = ddlMonth.SelectedValue
            cMatrix.DescHeaderMC = txtDescription.Text
            cMatrix.dtMatrix = ViewState("MatrixCosting.dtItem")

            cMatrix.PICPositionMC = Session("PkPosition")
            cMatrix.PICByMC = Session("UserPK")
            cMatrix.PICDateMC = Date.Now



            If cMatrix.CreateMatrixCosting(strErrorMessage) Then


                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Matrix Costing' and Fk_Plant = " + hfPlant.Value
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeMC = "Create New"
                cAuditTrail.PICByMC = Session("UserPK")
                cAuditTrail.PICDateMC = Date.Now
                cAuditTrail.PageMC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionMC = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCostingCode.Text
                If Not cAuditTrail.CreateActionTrailMatrixCosting(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("MatrixCosting_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim ddlCostingType As DropDownList = gvItem.FooterRow.FindControl("ddlCostingType")
                Dim hfCostingType As HiddenField = gvItem.FooterRow.FindControl("hfCostingType")
                Dim hfCOA As HiddenField = gvItem.FooterRow.FindControl("hfCOA")
                Dim txtCOA As TextBox = gvItem.FooterRow.FindControl("txtCOA")
                Dim txtPercentage As TextBox = gvItem.FooterRow.FindControl("txtPercentage")
                Dim txtWIP1EXPBalok As TextBox = gvItem.FooterRow.FindControl("txtWIP1EXPBalok")
                Dim txtWIP2CETAKBalok As TextBox = gvItem.FooterRow.FindControl("txtWIP2CETAKBalok")
                Dim txtWIP1EXPCetakEPS As TextBox = gvItem.FooterRow.FindControl("txtWIP1EXPCetakEPS")
                Dim txtWIP2CETAKCetakEPS As TextBox = gvItem.FooterRow.FindControl("txtWIP2CETAKCetakEPS")
                Dim txtWIP3PACKCetakEPS As TextBox = gvItem.FooterRow.FindControl("txtWIP3PACKCetakEPS")

                Dim txtWIP1AGINGCetakEPP As TextBox = gvItem.FooterRow.FindControl("txtWIP1AGINGCetakEPP")
                Dim txtWIP2CETAKCetakEPP As TextBox = gvItem.FooterRow.FindControl("txtWIP2CETAKCetakEPP")
                Dim txtWIP3PACKCetakEPP As TextBox = gvItem.FooterRow.FindControl("txtWIP3PACKCetakEPP")

                Dim txtWIPCRAFT As TextBox = gvItem.FooterRow.FindControl("txtWIPCRAFT")
                Dim txtRECYCLEWIP As TextBox = gvItem.FooterRow.FindControl("txtRECYCLEWIP")
                Dim txtTotalPercentage As TextBox = gvItem.FooterRow.FindControl("txtTotalPercentage")


                strErrorMessage = ""
                If String.IsNullOrEmpty(txtCOA.Text) Then
                    strErrorMessage += "No COA Selected.<br />"
                End If

                If String.IsNullOrEmpty(txtPercentage.Text) Then
                    strErrorMessage += "Percentage Must Be Filled In.<br />"

                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                'Dim FileHarga As Integer = txtPercentage.Text * Price
                'Dim Totalharga As Integer = Session("TotalHarga")
                'Totalharga += FileHarga


                Dim dtItem As New DataTable
                dtItem = ViewState("MatrixCosting.dtItem")

                For i As Integer = 0 To dtItem.Rows.Count - 1
                    If hfCOA.Value = dtItem.Rows(i).Item("Fk_MsCOA").ToString And ddlCostingType.SelectedValue = dtItem.Rows(i).Item("CostingType").ToString Then
                        Throw New Exception("COA And Costing Type Already Selected.")
                    End If
                Next

                If txtTotalPercentage.Text = "" Then
                    txtTotalPercentage.Text = 0
                End If

                If txtWIP1EXPBalok.Text = "" Then
                    txtWIP1EXPBalok.Text = 0
                End If

                If txtWIP2CETAKBalok.Text = "" Then
                    txtWIP2CETAKBalok.Text = 0
                End If

                If txtWIP1EXPCetakEPS.Text = "" Then
                    txtWIP1EXPCetakEPS.Text = 0
                End If

                If txtWIP2CETAKCetakEPS.Text = "" Then
                    txtWIP2CETAKCetakEPS.Text = 0
                End If

                If txtWIP3PACKCetakEPS.Text = "" Then
                    txtWIP3PACKCetakEPS.Text = 0
                End If


                If txtWIP1AGINGCetakEPP.Text = "" Then
                    txtWIP1AGINGCetakEPP.Text = 0
                End If

                If txtWIP2CETAKCetakEPP.Text = "" Then
                    txtWIP2CETAKCetakEPP.Text = 0
                End If

                If txtWIP3PACKCetakEPP.Text = "" Then
                    txtWIP3PACKCetakEPP.Text = 0
                End If


                If txtWIPCRAFT.Text = "" Then
                    txtWIPCRAFT.Text = 0
                End If

                If txtRECYCLEWIP.Text = "" Then
                    txtRECYCLEWIP.Text = 0
                End If


                txtTotalPercentage.Text = Convert.ToDecimal(txtWIP1EXPBalok.Text) + Convert.ToDecimal(txtWIP2CETAKBalok.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPS.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPS.Text) +
                Convert.ToDecimal(txtWIP3PACKCetakEPS.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPP.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPP.Text) +
                Convert.ToDecimal(txtWIP3PACKCetakEPP.Text) +
                Convert.ToDecimal(txtWIPCRAFT.Text) +
                Convert.ToDecimal(txtRECYCLEWIP.Text)

                If txtTotalPercentage.Text < 100 Then
                    Throw New Exception("Total Percentage Less Than 100%")
                ElseIf txtTotalPercentage.Text > 100 Then
                    Throw New Exception("Total Percentage More Than 100%")

                End If

                If Not String.IsNullOrEmpty(dtItem.Rows(0).Item(0).ToString) Then
                    dtItem.Rows.Add()
                Else
                    gvItem.Rows(0).Cells(15).Visible = True
                    gvItem.Rows(0).Cells(16).Visible = True
                End If

                dtItem.Rows(dtItem.Rows.Count - 1).Item("CostingType") = ddlCostingType.SelectedValue
                dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_MsCOA") = hfCOA.Value
                dtItem.Rows(dtItem.Rows.Count - 1).Item("COAName") = txtCOA.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("PercentageCOA") = txtPercentage.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP1EXPBalok") = txtWIP1EXPBalok.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP2CETAKBalok") = txtWIP2CETAKBalok.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP1EXPCetakEPS") = txtWIP1EXPCetakEPS.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP2CETAKCetakEPS") = txtWIP2CETAKCetakEPS.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP3PACKCetakEPS") = txtWIP3PACKCetakEPS.Text

                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP1AGINGCetakEPP") = txtWIP1AGINGCetakEPP.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP2CETAKCetakEPP") = txtWIP2CETAKCetakEPP.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIP3PACKCetakEPP") = txtWIP3PACKCetakEPP.Text

                dtItem.Rows(dtItem.Rows.Count - 1).Item("WIPCRAFT") = txtWIPCRAFT.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("RECYCLEWIP") = txtRECYCLEWIP.Text
                dtItem.Rows(dtItem.Rows.Count - 1).Item("TotalCostingPercent") = txtTotalPercentage.Text

                ViewState("MatrixCosting.dtItem") = dtItem
                'Session("TotalHarga") = Totalharga
                gvItem.DataSource = dtItem
                gvItem.DataBind()



            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting.dtItem")


            'Dim TotalHarga As Integer = Session("TotalHarga")
            'Session("TotalHarga") = TotalHarga - (dtItem.Rows(e.RowIndex).Item("Qty_PurchaseRequestDetail") * Price)

            dtItem.Rows.RemoveAt(e.RowIndex)

            If dtItem.Rows.Count = 0 Then
                dtItem.Rows.Add()

                ViewState("MatrixCosting.dtItem") = dtItem

                gvItem.DataSource = dtItem
                gvItem.DataBind()

                gvItem.Rows(0).Cells(15).Visible = False
                gvItem.Rows(0).Cells(16).Visible = False
            Else
                ViewState("MatrixCosting.dtItem") = dtItem

                gvItem.DataSource = dtItem
                gvItem.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()

            Dim ddlCostingTypeEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlCostingTypeEdit")
            Dim hfCostingTypeEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCostingTypeEdit")
            Dim hfCOAEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCOAEdit")
            Dim txtCOAEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtCOAEdit")
            Dim txtPercentageEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPercentageEdit")
            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")
            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")
            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")
            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")
            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")
            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")
            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")

            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")
            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")
            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            Dim btnBrowseCOAEdit As Button = gvItem.Rows(gvItem.EditIndex).FindControl("btnBrowseCOAEdit")



            btnBrowseCOAEdit.Attributes.Add("onclick", "javascript:OpenPopupCOAPlant('" & hfCOAEdit.ClientID & "','" & txtCOAEdit.ClientID & "')")
            txtCOAEdit.Attributes.Add("readonly", "readonly")

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting.dtItem")

            'Dim txtItemEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtItemEdit")
            Dim ddlCostingTypeEdit As DropDownList = gvItem.Rows(gvItem.EditIndex).FindControl("ddlCostingTypeEdit")
            Dim hfCostingTypeEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCostingTypeEdit")
            Dim hfCOAEdit As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCOAEdit")
            Dim txtCOAEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtCOAEdit")
            Dim txtPercentageEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPercentageEdit")
            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")
            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")
            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")
            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")
            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")
            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")
            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")

            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")
            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")
            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")


            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCOAEdit.Text) Then
                strErrorMessage += "No COA Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtPercentageEdit.Text) Then
                strErrorMessage += "Percentage Must Be Filled In.<br />"

            End If



            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            'Dim FileHarga As Integer = txtQuantityEdit.Text * Price
            'Dim Totalharga As Integer = Session("TotalHarga")
            'Totalharga += FileHarga


            For i As Integer = 0 To dtItem.Rows.Count - 1
                        If i <> gvItem.EditIndex Then
                    If hfCOAEdit.Value = dtItem.Rows(i).Item("Fk_MsCOA").ToString And ddlCostingTypeEdit.SelectedValue = dtItem.Rows(i).Item("CostingType").ToString Then
                        Throw New Exception("COA And Costing Type Already Selected.")
                    End If
                End If
                    Next
            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If


            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If

            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If


            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) +
                Convert.ToDecimal(txtRECYCLEWIPEdit.Text)

            If txtTotalPercentageEdit.Text < 100 Then
                Throw New Exception("Total Percentage Less Than 100%")
            ElseIf txtTotalPercentageEdit.Text > 100 Then
                Throw New Exception("Total Percentage More Than 100%")

            End If




            dtItem.Rows(gvItem.EditIndex).Item("CostingType") = ddlCostingTypeEdit.SelectedValue
            dtItem.Rows(gvItem.EditIndex).Item("Fk_MsCOA") = hfCOAEdit.Value
            dtItem.Rows(gvItem.EditIndex).Item("COAName") = txtCOAEdit.Text

            dtItem.Rows(gvItem.EditIndex).Item("PercentageCOA") = txtPercentageEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP1EXPBalok") = txtWIP1EXPBalokEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP2CETAKBalok") = txtWIP2CETAKBalokEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP1EXPCetakEPS") = txtWIP1EXPCetakEPSEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP2CETAKCetakEPS") = txtWIP2CETAKCetakEPSEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP3PACKCetakEPS") = txtWIP3PACKCetakEPSEdit.Text

            dtItem.Rows(gvItem.EditIndex).Item("WIP1AGINGCetakEPP") = txtWIP1AGINGCetakEPPEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP2CETAKCetakEPP") = txtWIP2CETAKCetakEPPEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("WIP3PACKCetakEPP") = txtWIP3PACKCetakEPPEdit.Text

            dtItem.Rows(gvItem.EditIndex).Item("WIPCRAFT") = txtWIPCRAFTEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("RECYCLEWIP") = txtRECYCLEWIPEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("TotalCostingPercent") = txtTotalPercentageEdit.Text



            ViewState("MatrixCosting.dtItem") = dtItem
            'Session("TotalHarga") = Totalharga
            gvItem.EditIndex = -1
            gvItem.DataSource = dtItem
                    gvItem.DataBind()



        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""


                Dim ddlCostingType As DropDownList = e.Row.FindControl("ddlCostingType")
                Dim hfCOA As HiddenField = e.Row.FindControl("hfCOA")
                Dim txtCOA As TextBox = e.Row.FindControl("txtCOA")
                Dim txtPercentage As TextBox = e.Row.FindControl("txtPercentage")
                Dim txtWIP1EXPBalok As TextBox = e.Row.FindControl("txtWIP1EXPBalok")
                Dim txtWIP2CETAKBalok As TextBox = e.Row.FindControl("txtWIP2CETAKBalok")
                Dim txtWIP1EXPCetakEPS As TextBox = e.Row.FindControl("txtWIP1EXPCetakEPS")
                Dim txtWIP2CETAKCetakEPS As TextBox = e.Row.FindControl("txtWIP2CETAKCetakEPS")
                Dim txtWIP3PACKCetakEPS As TextBox = e.Row.FindControl("txtWIP3PACKCetakEPS")

                Dim txtWIP1AGINGCetakEPP As TextBox = e.Row.FindControl("txtWIP1AGINGCetakEPP")
                Dim txtWIP2CETAKCetakEPP As TextBox = e.Row.FindControl("txtWIP2CETAKCetakEPP")
                Dim txtWIP3PACKCetakEPP As TextBox = e.Row.FindControl("txtWIP3PACKCetakEPP")

                Dim txtWIPCRAFT As TextBox = e.Row.FindControl("txtWIPCRAFT")
                Dim txtRECYCLEWIP As TextBox = e.Row.FindControl("txtRECYCLEWIP")
                Dim txtTotalPercentage As TextBox = e.Row.FindControl("txtTotalPercentage")



                Dim btnBrowseCOA As Button = e.Row.FindControl("btnBrowseCOA")

                btnBrowseCOA.Attributes.Add("onclick", "javascript:OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "')")
                txtCOA.Attributes.Add("readonly", "readonly")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub txtWIP1EXPBalokEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)



        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtWIP2CETAKBalokEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtWIP1EXPCetakEPSEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtWIP2CETAKCetakEPSEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtWIP3PACKCetakEPSEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub




    Protected Sub txtWIP1AGINGCetakEPPEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub txtWIP2CETAKCetakEPPEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtWIP3PACKCetakEPPEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub










    Protected Sub txtWIPCRAFTEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)




        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub



    Protected Sub txtRECYCLEWIPEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("MatrixCosting_New.dtItem")

            Dim txtWIP1EXPBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPBalokEdit")

            Dim txtWIP2CETAKBalokEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKBalokEdit")

            Dim txtWIP1EXPCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1EXPCetakEPSEdit")

            Dim txtWIP2CETAKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPSEdit")

            Dim txtWIP3PACKCetakEPSEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPSEdit")

            Dim txtWIP1AGINGCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP1AGINGCetakEPPEdit")

            Dim txtWIP2CETAKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP2CETAKCetakEPPEdit")

            Dim txtWIP3PACKCetakEPPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIP3PACKCetakEPPEdit")


            Dim txtWIPCRAFTEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtWIPCRAFTEdit")

            Dim txtRECYCLEWIPEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtRECYCLEWIPEdit")

            Dim txtTotalPercentageEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtTotalPercentageEdit")

            If txtTotalPercentageEdit.Text = "" Then
                txtTotalPercentageEdit.Text = 0
            End If

            If txtWIP1EXPBalokEdit.Text = "" Then
                txtWIP1EXPBalokEdit.Text = 0
            End If

            If txtWIP2CETAKBalokEdit.Text = "" Then
                txtWIP2CETAKBalokEdit.Text = 0
            End If

            If txtWIP1EXPCetakEPSEdit.Text = "" Then
                txtWIP1EXPCetakEPSEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPSEdit.Text = "" Then
                txtWIP2CETAKCetakEPSEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPSEdit.Text = "" Then
                txtWIP3PACKCetakEPSEdit.Text = 0
            End If

            If txtWIP1AGINGCetakEPPEdit.Text = "" Then
                txtWIP1AGINGCetakEPPEdit.Text = 0
            End If

            If txtWIP2CETAKCetakEPPEdit.Text = "" Then
                txtWIP2CETAKCetakEPPEdit.Text = 0
            End If

            If txtWIP3PACKCetakEPPEdit.Text = "" Then
                txtWIP3PACKCetakEPPEdit.Text = 0
            End If


            If txtWIPCRAFTEdit.Text = "" Then
                txtWIPCRAFTEdit.Text = 0
            End If

            If txtRECYCLEWIPEdit.Text = "" Then
                txtRECYCLEWIPEdit.Text = 0
            End If



            txtTotalPercentageEdit.Text = Convert.ToDecimal(txtWIP1EXPBalokEdit.Text) + Convert.ToDecimal(txtWIP2CETAKBalokEdit.Text) +
                Convert.ToDecimal(txtWIP1EXPCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPSEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPSEdit.Text) +
                Convert.ToDecimal(txtWIP1AGINGCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP2CETAKCetakEPPEdit.Text) + Convert.ToDecimal(txtWIP3PACKCetakEPPEdit.Text) +
                Convert.ToDecimal(txtWIPCRAFTEdit.Text) + Convert.ToDecimal(txtRECYCLEWIPEdit.Text)



        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub




End Class



