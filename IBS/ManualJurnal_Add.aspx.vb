Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient

Public Class ManualJurnal_Add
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
                            'Session("fkPlant") = ""
                            ' btnBrowseCOA.Enabled = False
                            btnBrowsePlant.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlant.ClientID & "','" & txtPlant.ClientID & "')")
                            txtPlant.Attributes.Add("readonly", "readonly")

                            btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOA.ClientID & "','" & txtCOA.ClientID & "','" & txtCOAName.ClientID & "')")
                            txtCOA.Attributes.Add("readonly", "readonly")
                            txtCOAName.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If


                            'txtMJDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("fk_MsCOA")
                            dtSource.Columns.Add("COACode")
                            dtSource.Columns.Add("COAName")
                            dtSource.Columns.Add("DrCr")
                            dtSource.Columns.Add("Nilai")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()

                            dr("Fk_MsCOA") = ""
                            dr("COACode") = ""
                            dr("COAName") = ""
                            dr("DrCr") = ""
                            dr("Nilai") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("dtCOA") = dtSource

                            gvItem.DataSource = dtSource
                            gvItem.DataBind()
                            gvItem.Rows(0).Cells(5).Visible = False
                            gvItem.Rows(0).Cells(6).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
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

    Protected Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCOA.Text) Then
                strErrorMessage += "COA Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOAName.Text) Then
                strErrorMessage += "COA Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNilai.Text) Then
                strErrorMessage += "Value Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(cboDrCR.Text) Then
                strErrorMessage += "Debet / Credit Must Be Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtCOA")
            Dim TotDr As Integer = 0, TotCr As Integer = 0

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("DrCr") = "D" Then
                    If dtHeader.Rows(i).Item("Nilai") = "" Then
                        TotDr = TotDr + 0
                    Else
                        TotDr = TotDr + CDbl(dtHeader.Rows(i).Item("Nilai"))
                    End If
                Else
                    If dtHeader.Rows(i).Item("Nilai") = "" Then
                        TotCr = TotCr + 0
                    Else
                        TotCr = TotCr + CDbl(dtHeader.Rows(i).Item("Nilai"))
                    End If

                End If

                If dtHeader.Rows(i).Item("Fk_MsCOA").ToString = hfCOA.Value Then
                    Throw New Exception("COA Already Exist")
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_MsCOA") = hfCOA.Value
            dr("COACode") = txtCOA.Text
            dr("COAName") = txtCOAName.Text
            dr("Nilai") = FormatNumber(txtNilai.Text, 2)
            dr("DrCr") = cboDrCR.SelectedValue.ToString
            dtHeader.Rows.Add(dr)


            If TotDr = 0 And TotCr = 0 Then
                If cboDrCR.SelectedValue = "D" Then
                    TotDr = txtNilai.Text
                Else
                    TotCr = txtNilai.Text
                End If
            Else
                If cboDrCR.SelectedValue = "D" Then
                    TotDr = TotDr + txtNilai.Text
                Else
                    TotCr = TotCr + txtNilai.Text
                End If
            End If

            hfCOA.Value = ""
            txtCOA.Text = ""
            txtCOAName.Text = ""
            txtNilai.Text = 0
            cboDrCR.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If


            ViewState("dtCOA") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            lblBalance.Text = FormatNumber(TotDr - TotCr, 2)
            TotCr = 0
            TotDr = 0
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
            dtHeader = ViewState("dtCOA")
            Dim FkCOA As String = dtHeader.Rows(e.RowIndex).Item("Fk_MsCOA")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtCOA") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(5).Visible = False
                gvItem.Rows(0).Cells(6).Visible = False
            Else
                ViewState("dtCOA") = dtHeader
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
            dtHeader = ViewState("dtCOA")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCOA")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsCOA") = RefNo1.Value) Then
                        hfCOA.Value = dtHeader.Rows(i).Item("Fk_MsCOA")
                        txtCOA.Text = dtHeader.Rows(i).Item("COACode")
                        txtCOAName.Text = dtHeader.Rows(i).Item("COAName")
                        txtNilai.Text = dtHeader.Rows(i).Item("Nilai")
                        cboDrCR.SelectedValue = dtHeader.Rows(i).Item("DrCr")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_MsCOA") = ""
                dr("COACode") = ""
                dr("COAName") = ""
                dr("DrCr") = ""
                dr("Nilai") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtCOA") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(5).Visible = False
                gvItem.Rows(0).Cells(6).Visible = False
            Else
                ViewState("dtCOA") = dtHeader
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ManualJurnal_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtMJdate.Text) Then
                strErrorMessage += "Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If
            Dim dtHeader As New DataTable

            dtHeader = ViewState("dtCOA")
            gvItem.DataSource = dtHeader

            If dtHeader.Rows.Count = 0 Then
                strErrorMessage += "Detail Must Be Add In.<br />"
            End If


            If lblBalance.Text <> "0.00" Then
                strErrorMessage += "Transaction Not Balance. <br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            If txtPlant.Text = "P1" Then
                cCounter.ModuleCounter = "Manual Journal"
                cCounter.FkPlant = "1"
            End If
            If txtPlant.Text = "P2" Then
                cCounter.ModuleCounter = "Manual Journal"
                cCounter.FkPlant = "2"
            End If

            'CODE LAMA MEMAKAI PLANNAME untuk pengecekan. sedangkan hasil popup berupa code plant
            'If Session("Plant") = "Bitung" Then
            '    cCounter.ModuleCounter = "Manual Journal"
            '    cCounter.FkPlant = "1"
            'End If
            'If Session("Plant") = "Karawang" Then
            '    cCounter.ModuleCounter = "Manual Journal"
            '    cCounter.FkPlant = "2"
            'End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If
            Dim cFinCon As New clsFinCon
            cFinCon.ManualJurnalCode = strCode
            cFinCon.ManualJurnalDate = CDate(txtMJdate.Text)
            cFinCon.FkPlant = hfPlant.Value
            cFinCon.DescJurnal = txtDescription.Text

            cFinCon.PICJurnal = Session("UserPK")
            cFinCon.PICDateJurnal = Date.Now
            cFinCon.dtCOA = ViewState("dtCOA")

            If cFinCon.CreateManualJurnal(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                If Session("Plant") = "Bitung" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Manual Journal' and Fk_Plant = 1 "
                ElseIf Session("Plant") = "Karawang" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Manual Journal' and Fk_Plant = 2 "
                End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()


                Dim cAuditTrail As New clsAuditTrail
                cAuditTrail.Type = "Create New"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMJCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ManualJurnal_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtNilai_TextChanged(sender As Object, e As EventArgs) Handles txtNilai.TextChanged
        txtNilai.Text = FormatNumber(txtNilai.Text, 2)
    End Sub

End Class