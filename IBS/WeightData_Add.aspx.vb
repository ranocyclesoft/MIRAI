Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class WeightData_Add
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
                            'btnBrowseItemweight.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemweight.ClientID & "','" & txtitemweightcode.ClientID & "','" & txtitemweightname.ClientID & "')")
                            'txtitemweightcode.Attributes.Add("readonly", "readonly")
                            'txtitemweightname.Attributes.Add("readonly", "readonly")

                            BtnBrowsePlantWeight.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfPlantWeight.ClientID & "','" & txtplantweight.ClientID & "')")
                            txtplantweight.Attributes.Add("readonly", "readonly")

                            BtnBrowseWo.Attributes.Add("onclick", "javascript:return OpenPopupWOWeightData('" & hfWo.ClientID & "','" & txtWoReject.ClientID & "','" & txtitemweightcode.ClientID & "','" & txtitemweightname.ClientID & "','" & hfItemweight.ClientID & "')")
                            txtWoReject.Attributes.Add("readonly", "readonly")
                            txtitemweightcode.Attributes.Add("readonly", "readonly")
                            txtitemweightname.Attributes.Add("readonly", "readonly")

                            ViewState("WeightData_Add.dtWeight") = ""
                            Dim dtWeight As New DataTable
                            dtWeight.Columns.Add("TimeWeight")
                            dtWeight.Columns.Add("1")
                            dtWeight.Columns.Add("2")
                            dtWeight.Columns.Add("3")
                            dtWeight.Columns.Add("4")
                            dtWeight.Columns.Add("5")
                            dtWeight.Columns.Add("6")
                            dtWeight.Columns.Add("7")
                            dtWeight.Columns.Add("8")
                            dtWeight.Columns.Add("9")
                            dtWeight.Columns.Add("10")
                            dtWeight.Columns.Add("11")
                            dtWeight.Columns.Add("12")
                            dtWeight.Columns.Add("13")
                            dtWeight.Columns.Add("14")
                            dtWeight.Columns.Add("15")
                            dtWeight.Columns.Add("16")
                            dtWeight.Columns.Add("17")
                            dtWeight.Columns.Add("18")
                            dtWeight.Columns.Add("19")
                            dtWeight.Columns.Add("20")
                            dtWeight.Columns.Add("21")
                            dtWeight.Columns.Add("22")
                            dtWeight.Columns.Add("23")
                            dtWeight.Columns.Add("24")
                            dtWeight.Columns.Add("25")
                            dtWeight.Columns.Add("26")
                            dtWeight.Columns.Add("27")
                            dtWeight.Columns.Add("28")
                            dtWeight.Columns.Add("29")
                            dtWeight.Columns.Add("30")
                            dtWeight.Columns.Add("31")
                            dtWeight.Columns.Add("32")
                            dtWeight.Columns.Add("33")
                            dtWeight.Columns.Add("34")
                            dtWeight.Columns.Add("35")
                            dtWeight.Columns.Add("36")
                            dtWeight.Columns.Add("37")
                            dtWeight.Columns.Add("38")
                            dtWeight.Columns.Add("39")
                            dtWeight.Columns.Add("40")
                            dtWeight.Columns.Add("TotalWeight")
                            ViewState("WeightData_Add.dtWeight") = dtWeight
                            dtWeight.Rows.Add()
                            gvWeight.DataSource = dtWeight
                            gvWeight.DataBind()
                            gvWeight.Rows(0).Cells(43).Visible = False
                            gvWeight.Rows(0).Cells(44).Visible = False
                        End If

                        Dim cAuditTrail As New ClsQC
                        cAuditTrail.PICByWeightData = Session("UserPK")
                        cAuditTrail.PICDateWeightData = Date.Now
                        cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionWeightData = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailWeightData(strErrorMessage) Then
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
        Response.Redirect("WeightData_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtweightdate.Text) Then
                strErrorMessage += "Weight Date Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtplantweight.Text) Then
                strErrorMessage += "Plant Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtWoReject.Text) Then
                strErrorMessage += "Work Order Must Be Selected.<br />"
            End If
            'If String.IsNullOrEmpty(txtitemweightcode.Text) Then
            '    strErrorMessage += "Item Must Be Selected.<br />"
            'End If

            Dim cWeight As New ClsQC
            Dim dtDetail As New DataTable
            dtDetail = ViewState("WeightData_Add.dtWeight")

            For i As Integer = 0 To dtDetail.Rows.Count - 1
                Dim Transaction As String = String.Empty
                '    Dim Payment As String = String.Empty


                If Not DBNull.Value.Equals(dtDetail.Rows(i).Item("TimeWeight").ToString) Then
                    Transaction = dtDetail.Rows(i).Item("TimeWeight").ToString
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
            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Weight Data"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Weight Data"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If


            Dim CWeightData As New ClsQC
            CWeightData.WeightDataCode = strCode
            CWeightData.FkWorkOrderWeightData = hfWo.Value
            CWeightData.FkItemWeightData = hfItemweight.Value
            CWeightData.FkPlantWeightData = hfPlantWeight.Value
            CWeightData.WeightDate = CDate(txtweightdate.Text)
            CWeightData.PICByWeightData = Session("UserPK")
            CWeightData.PICDateWeightData = Date.Now
            CWeightData.PICPositionWeightData = Session("PkPosition")
            CWeightData.dtWeightData = ViewState("WeightData_Add.dtWeight")

            If CWeightData.CreateWeightData(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                If Session("Plant") = "Bitung" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Weight Data' and Fk_Plant = 1 "
                ElseIf Session("Plant") = "Karawang" Then
                    cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Weight Data' and Fk_Plant = 2 "
                End If
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsQC
                cAuditTrail.TypeWeightData = "Create New"
                cAuditTrail.PICByWeightData = Session("UserPK")
                cAuditTrail.PICDateWeightData = Date.Now
                cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionWeightData = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtweightcode.Text
                If Not cAuditTrail.CreateActionTrailWeightData(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                'End If
                Response.Redirect("WeightData_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWeight_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txttime As TextBox = gvWeight.FooterRow.FindControl("txttime")
                Dim txt1 As TextBox = gvWeight.FooterRow.FindControl("txt1")
                Dim txt2 As TextBox = gvWeight.FooterRow.FindControl("txt2")
                Dim txt3 As TextBox = gvWeight.FooterRow.FindControl("txt3")
                Dim txt4 As TextBox = gvWeight.FooterRow.FindControl("txt4")
                Dim txt5 As TextBox = gvWeight.FooterRow.FindControl("txt5")
                Dim txt6 As TextBox = gvWeight.FooterRow.FindControl("txt6")
                Dim txt7 As TextBox = gvWeight.FooterRow.FindControl("txt7")
                Dim txt8 As TextBox = gvWeight.FooterRow.FindControl("txt8")
                Dim txt9 As TextBox = gvWeight.FooterRow.FindControl("txt9")
                Dim txt10 As TextBox = gvWeight.FooterRow.FindControl("txt10")
                Dim txt11 As TextBox = gvWeight.FooterRow.FindControl("txt11")
                Dim txt12 As TextBox = gvWeight.FooterRow.FindControl("txt12")
                Dim txt13 As TextBox = gvWeight.FooterRow.FindControl("txt13")
                Dim txt14 As TextBox = gvWeight.FooterRow.FindControl("txt14")
                Dim txt15 As TextBox = gvWeight.FooterRow.FindControl("txt15")
                Dim txt16 As TextBox = gvWeight.FooterRow.FindControl("txt16")
                Dim txt17 As TextBox = gvWeight.FooterRow.FindControl("txt17")
                Dim txt18 As TextBox = gvWeight.FooterRow.FindControl("txt18")
                Dim txt19 As TextBox = gvWeight.FooterRow.FindControl("txt19")
                Dim txt20 As TextBox = gvWeight.FooterRow.FindControl("txt20")
                Dim txt21 As TextBox = gvWeight.FooterRow.FindControl("txt21")
                Dim txt22 As TextBox = gvWeight.FooterRow.FindControl("txt22")
                Dim txt23 As TextBox = gvWeight.FooterRow.FindControl("txt23")
                Dim txt24 As TextBox = gvWeight.FooterRow.FindControl("txt24")
                Dim txt25 As TextBox = gvWeight.FooterRow.FindControl("txt25")
                Dim txt26 As TextBox = gvWeight.FooterRow.FindControl("txt26")
                Dim txt27 As TextBox = gvWeight.FooterRow.FindControl("txt27")
                Dim txt28 As TextBox = gvWeight.FooterRow.FindControl("txt28")
                Dim txt29 As TextBox = gvWeight.FooterRow.FindControl("txt29")
                Dim txt30 As TextBox = gvWeight.FooterRow.FindControl("txt30")
                Dim txt31 As TextBox = gvWeight.FooterRow.FindControl("txt31")
                Dim txt32 As TextBox = gvWeight.FooterRow.FindControl("txt32")
                Dim txt33 As TextBox = gvWeight.FooterRow.FindControl("txt33")
                Dim txt34 As TextBox = gvWeight.FooterRow.FindControl("txt34")
                Dim txt35 As TextBox = gvWeight.FooterRow.FindControl("txt35")
                Dim txt36 As TextBox = gvWeight.FooterRow.FindControl("txt36")
                Dim txt37 As TextBox = gvWeight.FooterRow.FindControl("txt37")
                Dim txt38 As TextBox = gvWeight.FooterRow.FindControl("txt38")
                Dim txt39 As TextBox = gvWeight.FooterRow.FindControl("txt39")
                Dim txt40 As TextBox = gvWeight.FooterRow.FindControl("txt40")
                Dim txtTotalweight As Label = gvWeight.FooterRow.FindControl("txtTotalweight")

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

                'If txt1.Text <> "" Then

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim Total As Decimal = 0
                    Dim dtWeight As New DataTable
                    dtWeight = ViewState("WeightData_Add.dtWeight")

                    If Not String.IsNullOrEmpty(dtWeight.Rows(0).Item(0).ToString) Then
                        dtWeight.Rows.Add()
                    Else
                    gvWeight.Rows(0).Cells(43).Visible = False
                    gvWeight.Rows(0).Cells(44).Visible = False
                End If


                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("32") = txt32.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("33") = txt33.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("34") = txt34.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("35") = txt35.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("36") = txt36.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("37") = txt37.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("38") = txt38.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("39") = txt39.Text
                'dtWeight.Rows(dtWeight.Rows.Count - 1).Item("40") = txt40.Text

                'ViewState("Total") += dtWorking.Rows(dtWorking.Rows.Count - 1).Item("DateWork1")


                ViewState("mantyaf") = 0

                If txt40.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt39.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt38.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt37.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt36.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt35.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt34.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt33.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt32.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt31.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt30.Text <> 0 Then

                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt29.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt28.Text <> 0 Then
                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt27.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt26.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt25.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt24.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt23.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt22.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt21.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt20.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt19.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt18.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt17.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt16.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt15.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt14.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt13.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                If txt12.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If

                If txt11.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If

                If txt10.Text <> 0 Then

                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                If txt9.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If


                    If txt8.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If


                    If txt7.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If


                    If txt6.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If



                    If txt5.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If


                    If txt4.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If


                If txt3.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If


                If txt2.Text <> 0 Then

                        ViewState("mantyaf") = ViewState("mantyaf") + 1
                    End If

                If txt1.Text <> 0 Then

                    ViewState("mantyaf") = ViewState("mantyaf") + 1
                End If

                Dim a As Decimal
                'Dim i As Integer


                a = (CDec(txt1.Text) + CDec(txt2.Text) + CDec(txt3.Text) + CDec(txt4.Text) + CDec(txt5.Text) + CDec(txt6.Text) + CDec(txt7.Text) + CDec(txt8.Text) + CDec(txt9.Text) + CDec(txt10.Text) + CDec(txt11.Text) + CDec(txt12.Text) + CDec(txt13.Text) + CDec(txt14.Text) + CDec(txt15.Text) + CDec(txt16.Text) + CDec(txt17.Text) + CDec(txt18.Text) + CDec(txt19.Text) + CDec(txt20.Text) + CDec(txt21.Text) + CDec(txt22.Text) + CDec(txt23.Text) + CDec(txt24.Text) + CDec(txt25.Text) + CDec(txt26.Text) + CDec(txt27.Text) + CDec(txt28.Text) + CDec(txt29.Text) + CDec(txt30.Text) + CDec(txt31.Text) + CDec(txt32.Text) + CDec(txt33.Text) + CDec(txt34.Text) + CDec(txt35.Text) + CDec(txt36.Text) + CDec(txt37.Text) + CDec(txt38.Text) + CDec(txt39.Text) + CDec(txt40.Text)) / CDec(ViewState("mantyaf"))


                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("TimeWeight") = txttime.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("1") = txt1.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("2") = txt2.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("3") = txt3.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("4") = txt4.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("5") = txt5.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("6") = txt6.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("7") = txt7.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("8") = txt8.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("9") = txt9.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("10") = txt10.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("11") = txt11.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("12") = txt12.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("13") = txt13.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("14") = txt14.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("15") = txt15.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("16") = txt16.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("17") = txt17.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("18") = txt18.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("19") = txt19.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("20") = txt20.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("21") = txt21.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("22") = txt22.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("23") = txt23.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("24") = txt24.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("25") = txt25.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("26") = txt26.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("27") = txt27.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("28") = txt28.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("29") = txt29.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("30") = txt30.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("31") = txt31.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("32") = txt32.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("33") = txt33.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("34") = txt34.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("35") = txt35.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("36") = txt36.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("37") = txt37.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("38") = txt38.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("39") = txt39.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("40") = txt40.Text
                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("TotalWeight") = a

                dtWeight.Rows(dtWeight.Rows.Count - 1).Item("TotalWeight") = FormatNumber(a, 2)
                'dtWeight.Rows(i).Item("TotalWeight") = a

                'For i As Integer = 0 To dtWeight.Rows.Count - 1
                '    If dtWeight.Rows(i).Item("TotalWeight") Is DBNull.Value Then
                '        dtWeight.Rows(i).Item("TotalWeight") = Convert.ToDecimal(0)
                '    End If
                '    'Total = Total + CDec(dtWeight.Rows(i).Item("TotalWeight"))
                '    'txtTotalweight.Text = CDec(dtWeight.Rows(i).Item("TotalWeight"))
                'Next
                ViewState("WeightData_Add.dtWeight") = dtWeight

                    gvWeight.DataSource = dtWeight
                    gvWeight.DataBind()
                'Else
                '    strErrorMessage += "Please fill in the detail first"
                'End If
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWeight_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvWeight.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""
                Dim txttime As TextBox = e.Row.FindControl("txttime")
                Dim tx1 As TextBox = e.Row.FindControl("txt1")
                Dim txt2 As TextBox = e.Row.FindControl("txt2")
                Dim txt3 As TextBox = e.Row.FindControl("txt3")
                Dim txt4 As TextBox = e.Row.FindControl("txt4")
                Dim txt5 As TextBox = e.Row.FindControl("txt5")
                Dim txt6 As TextBox = e.Row.FindControl("txt6")
                Dim txt7 As TextBox = e.Row.FindControl("txt7")
                Dim txt8 As TextBox = e.Row.FindControl("txt8")
                Dim txt9 As TextBox = e.Row.FindControl("txt9")
                Dim txt10 As TextBox = e.Row.FindControl("txt10")
                Dim txt11 As TextBox = e.Row.FindControl("txt11")
                Dim txt12 As TextBox = e.Row.FindControl("txt12")
                Dim txt13 As TextBox = e.Row.FindControl("txt13")
                Dim txt14 As TextBox = e.Row.FindControl("txt14")
                Dim txt15 As TextBox = e.Row.FindControl("txt15")
                Dim txt16 As TextBox = e.Row.FindControl("txt16")
                Dim txt17 As TextBox = e.Row.FindControl("txt17")
                Dim txt18 As TextBox = e.Row.FindControl("txt18")
                Dim txt19 As TextBox = e.Row.FindControl("txt19")
                Dim txt20 As TextBox = e.Row.FindControl("txt20")
                Dim txt21 As TextBox = e.Row.FindControl("txt21")
                Dim txt22 As TextBox = e.Row.FindControl("txt22")
                Dim txt23 As TextBox = e.Row.FindControl("txt23")
                Dim txt24 As TextBox = e.Row.FindControl("txt24")
                Dim txt25 As TextBox = e.Row.FindControl("txt25")
                Dim txt26 As TextBox = e.Row.FindControl("txt26")
                Dim txt27 As TextBox = e.Row.FindControl("txt27")
                Dim txt28 As TextBox = e.Row.FindControl("txt28")
                Dim txt29 As TextBox = e.Row.FindControl("txt29")
                Dim txt30 As TextBox = e.Row.FindControl("txt30")
                Dim txt31 As TextBox = e.Row.FindControl("txt31")
                Dim txt32 As TextBox = e.Row.FindControl("txt32")
                Dim txt33 As TextBox = e.Row.FindControl("txt33")
                Dim txt34 As TextBox = e.Row.FindControl("txt34")
                Dim txt35 As TextBox = e.Row.FindControl("txt35")
                Dim txt36 As TextBox = e.Row.FindControl("txt36")
                Dim txt37 As TextBox = e.Row.FindControl("txt37")
                Dim txt38 As TextBox = e.Row.FindControl("txt38")
                Dim txt39 As TextBox = e.Row.FindControl("txt39")
                Dim txt40 As TextBox = e.Row.FindControl("txt40")

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWeight_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvWeight.EditIndex = -1
            Dim dtApproval As New DataTable
            dtApproval = ViewState("WeightData_Add.dtWeight")
            gvWeight.DataSource = dtApproval
            gvWeight.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWeight_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvWeight.RowDeleting
        Try
            Dim dtWeight As New DataTable
            dtWeight = ViewState("WeightData_Add.dtWeight")

            dtWeight.Rows.RemoveAt(e.RowIndex)

            If dtWeight.Rows.Count = 0 Then
                dtWeight.Rows.Add()

                ViewState("WeightData_Add.dtWeight") = dtWeight

                gvWeight.DataSource = dtWeight
                gvWeight.DataBind()

                gvWeight.Rows(0).Cells(43).Visible = False
                gvWeight.Rows(0).Cells(44).Visible = False
            Else
                'For i As Integer = 0 To dtWorking.Rows.Count - 1
                '    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                'Next
                ViewState("WeightData_Add.dtWeight") = dtWeight

                gvWeight.DataSource = dtWeight
                gvWeight.DataBind()
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvWeight_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvWeight.RowEditing
        Try
            gvWeight.EditIndex = e.NewEditIndex
            Dim dtDate1 As New DataTable
            dtDate1 = ViewState("WeightData_Add.dtWeight")
            gvWeight.DataSource = dtDate1
            gvWeight.DataBind()

            Dim txttimeEdit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txttimeEdit")
            Dim txt1Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt1Edit")
            Dim txt2Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt2Edit")
            Dim txt3Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt3Edit")
            Dim txt4Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt4Edit")
            Dim txt5Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt5Edit")
            Dim txt6Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt6Edit")
            Dim txt7Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt7Edit")
            Dim txt8Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt8Edit")
            Dim txt9Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt9Edit")
            Dim txt10Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt10Edit")
            Dim txt11Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt11Edit")
            Dim txt12Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt12Edit")
            Dim txt13Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt13Edit")
            Dim txt14Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt14Edit")
            Dim txt15Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt15Edit")
            Dim txt16Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt16Edit")
            Dim txt17Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt17Edit")
            Dim txt18Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt18Edit")
            Dim txt19Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt19Edit")
            Dim txt20Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt20Edit")
            Dim txt21Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt21Edit")
            Dim txt22Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt22Edit")
            Dim txt23Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt23Edit")
            Dim txt24Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt24Edit")
            Dim txt25Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt25Edit")
            Dim txt26Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt26Edit")
            Dim txt27Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt27Edit")
            Dim txt28Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt28Edit")
            Dim txt29Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt29Edit")
            Dim txt30Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt30Edit")
            Dim txt31Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt31Edit")
            Dim txt32Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt32Edit")
            Dim txt33Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt33Edit")
            Dim txt34Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt34Edit")
            Dim txt35Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt35Edit")
            Dim txt36Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt36Edit")
            Dim txt37Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt37Edit")
            Dim txt38Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt38Edit")
            Dim txt39Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt39Edit")
            Dim txt40Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt40Edit")
            Dim txtTotalweightEdit As Label = gvWeight.FooterRow.FindControl("txtTotalweightEdit")
            'Dim lbtotal As Label = gvAccNo.Rows(gvAccNo.EditIndex).FindControl("lbltotal")


            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvWeight_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs)
        Try
            Dim Total As Decimal = 0
            Dim dtdtDate1Update As New DataTable
            dtdtDate1Update = ViewState("WeightData_Add.dtWeight")
            Dim txttimeEdit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txttimeEdit")
            Dim txt1Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt1Edit")
            Dim txt2Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt2Edit")
            Dim txt3Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt3Edit")
            Dim txt4Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt4Edit")
            Dim txt5Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt5Edit")
            Dim txt6Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt6Edit")
            Dim txt7Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt7Edit")
            Dim txt8Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt8Edit")
            Dim txt9Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt9Edit")
            Dim txt10Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt10Edit")
            Dim txt11Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt11Edit")
            Dim txt12Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt12Edit")
            Dim txt13Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt13Edit")
            Dim txt14Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt14Edit")
            Dim txt15Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt15Edit")
            Dim txt16Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt16Edit")
            Dim txt17Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt17Edit")
            Dim txt18Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt18Edit")
            Dim txt19Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt19Edit")
            Dim txt20Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt20Edit")
            Dim txt21Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt21Edit")
            Dim txt22Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt22Edit")
            Dim txt23Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt23Edit")
            Dim txt24Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt24Edit")
            Dim txt25Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt25Edit")
            Dim txt26Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt26Edit")
            Dim txt27Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt27Edit")
            Dim txt28Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt28Edit")
            Dim txt29Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt29Edit")
            Dim txt30Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt30Edit")
            Dim txt31Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt31Edit")
            Dim txt32Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt32Edit")
            Dim txt33Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt33Edit")
            Dim txt34Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt34Edit")
            Dim txt35Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt35Edit")
            Dim txt36Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt36Edit")
            Dim txt37Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt37Edit")
            Dim txt38Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt38Edit")
            Dim txt39Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt39Edit")
            Dim txt40Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt40Edit")
            Dim txtTotalweightEdit As Label = gvWeight.Rows(gvWeight.EditIndex).FindControl("txtTotalweightEdit")

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("TimeWeight") = txttimeEdit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("1") = txt1Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("2") = txt2Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("3") = txt3Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("4") = txt4Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("5") = txt5Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("6") = txt6Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("7") = txt7Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("8") = txt8Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("9") = txt9Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("10") = txt10Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("11") = txt11Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("12") = txt12Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("13") = txt13Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("14") = txt14Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("15") = txt15Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("16") = txt16Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("17") = txt17Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("18") = txt18Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("19") = txt19Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("20") = txt20Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("21") = txt21Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("22") = txt22Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("23") = txt23Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("24") = txt24Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("25") = txt25Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("26") = txt26Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("27") = txt27Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("28") = txt28Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("29") = txt29Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("30") = txt30Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("31") = txt31Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("32") = txt32Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("33") = txt33Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("34") = txt34Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("35") = txt35Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("36") = txt36Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("37") = txt37Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("38") = txt38Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("39") = txt39Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("40") = txt40Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("TotalWeight") = txtTotalweightEdit.Text

            ViewState("mantyafEdit") = 0

            If txt40Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt39Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt38Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt37Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt36Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt35Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt34Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt33Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt32Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt31Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt30Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt29Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            If txt28Edit.Text <> 0 Then
                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt27Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt26Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt25Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt24Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt23Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt22Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt21Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt20Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt19Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt18Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt17Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt16Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt15Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt14Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt13Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt12Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt11Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt10Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt9Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt8Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt7Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt6Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt5Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt4Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt3Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt2Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If
            If txt1Edit.Text <> 0 Then

                ViewState("mantyafEdit") = ViewState("mantyafEdit") + 1
            End If

            Dim a As Decimal

            a = (CDec(txt1Edit.Text) + CDec(txt2Edit.Text) + CDec(txt3Edit.Text) + CDec(txt4Edit.Text) + CDec(txt5Edit.Text) + CDec(txt6Edit.Text) + CDec(txt7Edit.Text) + CDec(txt8Edit.Text) + CDec(txt9Edit.Text) + CDec(txt10Edit.Text) + CDec(txt11Edit.Text) + CDec(txt12Edit.Text) + CDec(txt13Edit.Text) + CDec(txt14Edit.Text) + CDec(txt15Edit.Text) + CDec(txt16Edit.Text) + CDec(txt17Edit.Text) + CDec(txt18Edit.Text) + CDec(txt19Edit.Text) + CDec(txt20Edit.Text) + CDec(txt21Edit.Text) + CDec(txt22Edit.Text) + CDec(txt23Edit.Text) + CDec(txt24Edit.Text) + CDec(txt25Edit.Text) + CDec(txt26Edit.Text) + CDec(txt27Edit.Text) + CDec(txt28Edit.Text) + CDec(txt29Edit.Text) + CDec(txt30Edit.Text) + CDec(txt31Edit.Text) + CDec(txt32Edit.Text) + CDec(txt33Edit.Text) + CDec(txt34Edit.Text) + CDec(txt35Edit.Text) + CDec(txt36Edit.Text) + CDec(txt37Edit.Text) + CDec(txt38Edit.Text) + CDec(txt39Edit.Text) + CDec(txt40Edit.Text)) / CDec(ViewState("mantyafEdit"))

            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("TimeWeight") = txttimeEdit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("1") = txt1Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("2") = txt2Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("3") = txt3Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("4") = txt4Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("5") = txt5Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("6") = txt6Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("7") = txt7Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("8") = txt8Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("9") = txt9Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("10") = txt10Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("11") = txt11Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("12") = txt12Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("13") = txt13Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("14") = txt14Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("15") = txt15Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("16") = txt16Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("17") = txt17Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("18") = txt18Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("19") = txt19Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("20") = txt20Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("21") = txt21Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("22") = txt22Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("23") = txt23Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("24") = txt24Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("25") = txt25Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("26") = txt26Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("27") = txt27Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("28") = txt28Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("29") = txt29Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("30") = txt30Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("31") = txt31Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("32") = txt32Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("33") = txt33Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("34") = txt34Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("35") = txt35Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("36") = txt36Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("37") = txt37Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("38") = txt38Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("39") = txt39Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("40") = txt40Edit.Text
            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("TotalWeight") = a

            dtdtDate1Update.Rows(gvWeight.EditIndex).Item("TotalWeight") = FormatNumber(a, 2)
            'For i As Integer = 0 To dtdtDate1Update.Rows.Count - 1
            '    If dtdtDate1Update.Rows(i).Item("TotalWeight") Is DBNull.Value Then
            '        dtdtDate1Update.Rows(i).Item("TotalWeight") = Convert.ToDecimal(0)
            '    End If
            '    Total = Total + FormatNumber(dtdtDate1Update.Rows(i).Item("TotalWeight"), 1)

            'Next
            ViewState("WeightData_Add.dtWeight") = dtdtDate1Update

            gvWeight.EditIndex = -1
            gvWeight.DataSource = dtdtDate1Update
            gvWeight.DataBind()
            'txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txt1Edit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("WeightData_Add.dtWeight")

            Dim txttimeEdit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txttimeEdit")
            Dim txt1Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt1Edit")
            Dim txt2Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt2Edit")
            Dim txt3Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt3Edit")
            Dim txt4Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt4Edit")
            Dim txt5Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt5Edit")
            Dim txt6Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt6Edit")
            Dim txt7Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt7Edit")
            Dim txt8Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt8Edit")
            Dim txt9Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt9Edit")
            Dim txt10Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt10Edit")
            Dim txt11Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt11Edit")
            Dim txt12Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt12Edit")
            Dim txt13Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt13Edit")
            Dim txt14Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt14Edit")
            Dim txt15Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt15Edit")
            Dim txt16Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt16Edit")
            Dim txt17Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt17Edit")
            Dim txt18Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt18Edit")
            Dim txt19Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt19Edit")
            Dim txt20Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt20Edit")
            Dim txt21Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt21Edit")
            Dim txt22Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt22Edit")
            Dim txt23Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt23Edit")
            Dim txt24Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt24Edit")
            Dim txt25Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt25Edit")
            Dim txt26Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt26Edit")
            Dim txt27Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt27Edit")
            Dim txt28Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt28Edit")
            Dim txt29Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt29Edit")
            Dim txt30Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt30Edit")
            Dim txt31Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt31Edit")
            'Dim txtTotalweightEdit As Label = gvWeight.FooterRow.FindControl("txtTotalweightEdit")
            Dim txt32Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt32Edit")
            Dim txt33Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt33Edit")
            Dim txt34Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt34Edit")
            Dim txt35Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt35Edit")
            Dim txt36Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt36Edit")
            Dim txt37Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt37Edit")
            Dim txt38Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt38Edit")
            Dim txt39Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt39Edit")
            Dim txt40Edit As TextBox = gvWeight.Rows(gvWeight.EditIndex).FindControl("txt40Edit")
            Dim txtTotalweight As Label = gvWeight.Rows(gvWeight.EditIndex).FindControl("txtTotalweight")

            txtTotalweight.Text = (CDec(txt1Edit.Text) + CDec(txt2Edit.Text) + CDec(txt3Edit.Text) + CDec(txt4Edit.Text) + CDec(txt5Edit.Text) + CDec(txt6Edit.Text) + CDec(txt7Edit.Text) + CDec(txt8Edit.Text) + CDec(txt9Edit.Text) + CDec(txt10Edit.Text) + CDec(txt11Edit.Text) + CDec(txt12Edit.Text) + CDec(txt13Edit.Text) + CDec(txt14Edit.Text) + CDec(txt15Edit.Text) + CDec(txt16Edit.Text) + CDec(txt17Edit.Text) + CDec(txt18Edit.Text) + CDec(txt19Edit.Text) + CDec(txt20Edit.Text) + CDec(txt21Edit.Text) + CDec(txt22Edit.Text) + CDec(txt23Edit.Text) + CDec(txt24Edit.Text) + CDec(txt25Edit.Text) + CDec(txt26Edit.Text) + CDec(txt27Edit.Text) + CDec(txt28Edit.Text) + CDec(txt29Edit.Text) + CDec(txt30Edit.Text) + CDec(txt31Edit.Text) + CDec(txt32Edit.Text) + CDec(txt33Edit.Text) + CDec(txt34Edit.Text) + CDec(txt35Edit.Text) + CDec(txt36Edit.Text) + CDec(txt37Edit.Text) + CDec(txt38Edit.Text) + CDec(txt39Edit.Text) + CDec(txt40Edit.Text))

            'dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = txtServiceFeeEdit.Text
            'dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text

            Dim Total As Decimal = 0
            'Dim fee As Decimal = 0
            'asd()

            For i As Integer = 0 To dtItem.Rows.Count - 1
                Total = Total + dtItem.Rows(i).Item("TotalWeight")
                'fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtTotalweight.Text = CDec(txtTotalweight.Text)
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    'Protected Sub txtWoReject_TextChanged(sender As Object, e As EventArgs) Handles txtWoReject.TextChanged
    '    Dim cProductionPlan As New ClsMasterProduction
    '    cProductionPlan.Pk_TrProductionActualHeader = hfWo.Value
    '    If cProductionPlan.RetrieveProductionActualByPkforRejectAnalysis(strErrorMessage) Then
    '        hfItemweight.Value = cProductionPlan.Fk_MsItemActual
    '        'txtitemweightcode.Text = cProductionPlan.ItemCodeActual
    '        'txtitemweightname.Text = cProductionPlan.ItemNameActual
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub

    'Protected Sub txtplantweight_TextChanged(sender As Object, e As EventArgs) Handles txtplantweight.TextChanged
    '    Dim cBranch As New clsBranch
    '    cBranch.PkBranch = hfPlantWeight.Value
    '    If cBranch.RetrieveBranchPK(strErrorMessage) Then
    '        txtplantweight.Text = cBranch.BranchCode & "-" & cBranch.BranchName
    '    Else
    '        Throw New Exception(strErrorMessage)
    '    End If
    'End Sub

    'Protected Sub txtitemweightcode_TextChanged(sender As Object, e As EventArgs)

    'End Sub
End Class