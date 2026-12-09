Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient
Partial Public Class ProductionActual_Add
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
                            If ddlProductionActualType.SelectedValue = "EPS Shape Moulding" Then
                                Session("ItemCategoryPPIC") = "('EPS Box','EPS Helm','EPS Support','EPS Beads')"
                            End If

                            btnBrowseMaterialCode.Attributes.Add("onclick", "javascript:return OpenPopupMaterialPPIC('" & hfMaterialCode.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "')")
                            txtMaterialCode.Attributes.Add("readonly", "readonly")
                            lblMaterialName.Attributes.Add("readonly", "readonly")
                            lblGrade.Attributes.Add("readonly", "readonly")

                            'btnBrowseTooling.Attributes.Add("onclick", "javascript:return OpenPopupToolingName('" & hfTooling.ClientID & "','" & txtTooling.ClientID & "','" & txtToolingGender.ClientID & "')")
                            'txtTooling.Attributes.Add("readonly", "readonly")
                            'txtToolingGender.Attributes.Add("readonly", "readonly")

                            'btnBrowseToolingMale.Attributes.Add("onclick", "javascript:return OpenPopupToolingMale('" & hfToolingMale.ClientID & "','" & txtToolingMale.ClientID & "','" & txtMachine.ClientID & "','" & txtChamber.ClientID & "')")
                            'txtToolingMale.Attributes.Add("readonly", "readonly")

                            'btnBrowseToolingFemale.Attributes.Add("onclick", "javascript:return OpenPopupToolingFemale('" & hfToolingFemale.ClientID & "','" & txtToolingFemale.ClientID & "')")
                            'txtToolingFemale.Attributes.Add("readonly", "readonly")

                            'btnBrowseChamber.Attributes.Add("onclick", "javascript:return OpenPopupChamber('" & hfChamber.ClientID & "','" & txtChamber.ClientID & "')")
                            'txtChamber.Attributes.Add("readonly", "readonly")

                            'btnBrowseMachine.Attributes.Add("onclick", "javascript:return OpenPopupMachine('" & hfMachine.ClientID & "','" & txtMachine.ClientID & "')")
                            'txtMachine.Attributes.Add("readonly", "readonly")

                            btnBrowseWOCodeP1.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderProduction('" & hfWOCodeP1.ClientID & "','" & txtWOCodeP1.ClientID & "','" & lblItemCode.ClientID & "','" & lblItemName.ClientID & "','" & txtTooling.ClientID & "','" & txtToolingGender.ClientID & "','" & txtChamber.ClientID & "','" & txtMachine.ClientID & "','" & txtCavity.ClientID & "','" & txtCycleTime.ClientID & "','" & txtDurationStartDate.ClientID & "','" & txtDurationEndDate.ClientID & "','" & lblTotalTime.ClientID & "')")
                            txtWOCodeP1.Attributes.Add("readonly", "readonly")

                            btnBrowseWOCodeEPSBlock.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderEPSBlock('" & hfWOCodeEPSBlock.ClientID & "','" & txtWOCodeEPSBlock.ClientID & "','" & lblItemCode.ClientID & "','" & lblItemName.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "','" & txtTooling.ClientID & "','" & txtToolingGender.ClientID & "','" & txtChamber.ClientID & "','" & txtMachine.ClientID & "','" & txtCavity.ClientID & "','" & txtCycleTime.ClientID & "','" & txtDurationStartDate.ClientID & "','" & txtDurationEndDate.ClientID & "','" & lblTotalTime.ClientID & "')")
                            txtWOCodeEPSBlock.Attributes.Add("readonly", "readonly")

                            btnBrowseWOCodeP2toP5.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderActual('" & txtWOCodeP2toP5.ClientID & "','" & lblItemCode.ClientID & "','" & lblItemName.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "','" & txtTooling.ClientID & "','" & txtToolingGender.ClientID & "','" & txtChamber.ClientID & "','" & txtMachine.ClientID & "','" & txtCavity.ClientID & "','" & txtCycleTime.ClientID & "','" & txtDurationStartDate.ClientID & "','" & txtProdResultCounterStart.ClientID & "')")
                            txtWOCodeP2toP5.Attributes.Add("readonly", "readonly")

                            Session("Type") = ddlProductionActualType.SelectedValue
                            Session("Process") = ddlProductionActualProcess.SelectedValue

                            tsDurationStartTime.Hour = TimeOfDay.Hour
                            tsDurationEndTime.Hour = TimeOfDay.Hour
                            tsDurationStartTime.Minute = TimeOfDay.Minute
                            tsDurationEndTime.Minute = TimeOfDay.Minute
                            tsDurationStartTime.Second = TimeOfDay.Second
                            tsDurationEndTime.Second = TimeOfDay.Second

                            hfPlantName.Value = Session("PKPlant")
                            txtPlantName.Text = Session("Plant")

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            txtCavity.Text = 0
                            txtCycleTime.Text = 0
                            lblTotalTime.Text = 0

                            hfItemCode.Value = 0
                            hfMaterialCode.Value = 0
                            hfTooling.Value = 0
                            'hfToolingMale.Value = 0
                            'hfToolingFemale.Value = 0
                            hfMachine.Value = 0
                            hfChamber.Value = 0

                            txtProdResultCounterStart.Text = 0
                            txtProdResultCounterFinish.Text = 0
                            txtProdResultNG.Text = 0
                            txtProdResultFG.Text = 0
                            lblQuantityPlan.Text = 0

                            Dim cAuditTrail As New ClsMasterProduction
                            cAuditTrail.PICByActual = Session("UserPK")
                            cAuditTrail.PICDateActual = Date.Now
                            cAuditTrail.PageActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionActual = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailProductionActual(strErrorMessage) Then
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
        Response.Redirect("ProductionActual_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim datPlantoStartDateTime As DateTime
        Dim datPlantoEndDateTime As DateTime

        Try
            Dim cCounter As New ClsCounter

            strErrorMessage = ""
            If ddlProductionActualProcess.SelectedValue = "P1" Then
                If String.IsNullOrEmpty(txtWOCodeP1.Text) Then
                    strErrorMessage += "Work Order Code Must Be Selected.<br />"
                End If
            ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
                If String.IsNullOrEmpty(txtWOCodeEPSBlock.Text) Then
                    strErrorMessage += "Work Order Code Must Be Selected.<br />"
                End If
            Else
                If String.IsNullOrEmpty(txtWOCodeP2toP5.Text) Then
                    strErrorMessage += "Work Order Code Must Be Selected.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfTooling.Value = 0 Then
                strErrorMessage += "Tooling Must Be Selected.<br />"
            End If

            'If hfToolingMale.Value = 0 Then
            '    strErrorMessage += "Tooling Male Must Be Selected.<br />"
            'End If
            'If hfToolingFemale.Value = 0 Then
            '    strErrorMessage += "Tooling Female Must Be Selected.<br />"
            'End If
            If hfChamber.Value = 0 Then
                strErrorMessage += "Chamber Must Be Selected.<br />"
            End If
            If hfMachine.Value = 0 Then
                strErrorMessage += "Machine Must Be Selected.<br />"
            End If
            If CDate(txtDurationEndDate.Text) < CDate(txtDurationStartDate.Text) Then
                strErrorMessage += "Duration End Date Cannot be less than Start Date.<br />"
            End If
            If CInt(lblTotalTime.Text) < 0 Then
                strErrorMessage += "Duration Start Time or End Time is not Valid.<br />"
            End If
            If btnReset.Visible = False Then
                strErrorMessage += "Total Time Must Get Total Time First.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            datPlantoStartDateTime = CDate(txtDurationStartDate.Text)
            datPlantoEndDateTime = CDate(txtDurationEndDate.Text)

            datPlantoStartDateTime = CDate(txtDurationStartDate.Text & " " & tsDurationStartTime.Hour & ":" & tsDurationStartTime.Minute & ":" & tsDurationStartTime.Second)
            datPlantoEndDateTime = CDate(txtDurationEndDate.Text & " " & tsDurationEndTime.Hour & ":" & tsDurationEndTime.Minute & ":" & tsDurationEndTime.Second)

            Dim intervalDayStartAndEnd As Integer = DateDiff(DateInterval.Day, CDate(txtDurationStartDate.Text), CDate(txtDurationEndDate.Text))

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String

            If Session("Plant") = "Bitung" Then
                cCounter.ModuleCounter = "Production Actual"
                cCounter.FkPlant = "1"
            End If
            If Session("Plant") = "Karawang" Then
                cCounter.ModuleCounter = "Production Actual"
                cCounter.FkPlant = "2"
            End If

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cProductionActual As New ClsMasterProduction
            cProductionActual.ProductionActualCode = strCode
            cProductionActual.ProductionActualDate = lblDate.Text
            cProductionActual.Fk_MsPlantActual = hfPlantName.Value
            cProductionActual.ProductionActualType = ddlProductionActualType.Text
            cProductionActual.ProductionActualProcess = ddlProductionActualProcess.Text

            If ddlProductionActualProcess.SelectedValue = "P1" Then
                cProductionActual.WorkOrderCodeActual = txtWOCodeP1.Text
            ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
                cProductionActual.WorkOrderCodeActual = txtWOCodeEPSBlock.Text
            Else
                cProductionActual.WorkOrderCodeActual = txtWOCodeP2toP5.Text
            End If

            cProductionActual.Fk_MsItemActual = hfItemCode.Value
            If txtMaterialCode.Text = "" Then
                cProductionActual.Fk_MsMaterialActual = 0
            Else
                cProductionActual.Fk_MsMaterialActual = hfMaterialCode.Value
            End If
            'cProductionActual.Fk_MsToolingMaleActual = hfToolingMale.Value
            'cProductionActual.Fk_MsToolingFemaleActual = hfToolingFemale.Value
            cProductionActual.Fk_MsToolingPlan = hfTooling.Value
            cProductionActual.Fk_MsSteamChamberActual = hfChamber.Value
            cProductionActual.Fk_MsMachineActual = hfMachine.Value
            cProductionActual.CavityActual = txtCavity.Text
            cProductionActual.CycleTimeActual = txtCycleTime.Text
            cProductionActual.DurationStartDateTime = datPlantoStartDateTime
            cProductionActual.DurationFinishDateTime = datPlantoEndDateTime
            cProductionActual.TotalTimeActual = FormatNumber(lblTotalTime.Text, 2)
            cProductionActual.ProdResultCounterStart = txtProdResultCounterStart.Text
            cProductionActual.ProdResultCounterFinish = txtProdResultCounterFinish.Text
            cProductionActual.ProdResultNG = txtProdResultNG.Text
            cProductionActual.ProdResultFG = txtProdResultFG.Text
            cProductionActual.RemarksActual = txtRemarks.Text
            cProductionActual.PICByActual = Session("UserPK")
            cProductionActual.PICDateActual = Date.Now

            'Status
            If ddlProductionActualProcess.SelectedValue = "P1" Then
                cProductionActual.StatusActual = "Not Done"
            ElseIf ddlProductionActualProcess.SelectedValue = "P2" Then
                cProductionActual.StatusActual = "Not Done"
            ElseIf ddlProductionActualProcess.SelectedValue = "P3" Then
                cProductionActual.StatusActual = "Done"
            ElseIf ddlProductionActualProcess.SelectedValue = "P4" Then
                cProductionActual.StatusActual = "Not Done"
            ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
                cProductionActual.StatusActual = "Not Done"
            End If

            If cProductionActual.CheckConflictedActual(strErrorMessage) Then
                If cProductionActual.ResultActual = 0 Then

                    'Status Disabled Edit
                    If ddlProductionActualProcess.SelectedValue = "P1" Then
                        cProductionActual.EditProductionPlanStatusActualDone(strErrorMessage)
                    ElseIf ddlProductionActualProcess.SelectedValue = "P2" Then
                        cProductionActual.EditProductionActualStatus(strErrorMessage)
                        cProductionActual.EditProductionPlanStatusActualDone(strErrorMessage)
                    ElseIf ddlProductionActualProcess.SelectedValue = "P3" Then
                        cProductionActual.EditProductionActualStatus(strErrorMessage)
                        cProductionActual.EditProductionPlanStatusActualDone(strErrorMessage)
                        'Update Optimized to 1 Agar tidak ke update tanggalnya disaat mau optimized
                        cProductionActual.EditProductionPlanOptimized(strErrorMessage)
                    ElseIf ddlProductionActualProcess.SelectedValue = "P4" Then
                        cProductionActual.EditProductionActualStatus(strErrorMessage)
                        cProductionActual.EditProductionPlanStatusActualDone(strErrorMessage)
                    ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
                        cProductionActual.EditProductionActualStatus(strErrorMessage)
                        cProductionActual.EditProductionPlanStatusActualDone(strErrorMessage)
                    End If

                    'Status Disabled Edit
                    If ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
                        cProductionActual.EditProductionPlanStatusActual(strErrorMessage)
                        cProductionActual.EditProductionPlanOptimized(strErrorMessage)
                    End If

                    If cProductionActual.CreateProductionActual(strErrorMessage) Then

                        Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                        Dim con2 As New SqlConnection(constr2)
                        Dim cmd2 As New SqlCommand
                        con2.Open()
                        cmd2.CommandType = CommandType.Text

                        If Session("Plant") = "Bitung" Then
                            cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Production Actual' and Fk_Plant = 1 "
                        ElseIf Session("Plant") = "Karawang" Then
                            cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Production Actual' and Fk_Plant = 2 "
                        End If

                        cmd2.Connection = con2
                        cmd2.ExecuteNonQuery()

                        con2.Close()

                        Dim cAuditTrail As New ClsMasterProduction
                        cAuditTrail.TypeActual = "Create New"
                        cAuditTrail.PICByActual = Session("UserPK")
                        cAuditTrail.PICDateActual = Date.Now
                        cAuditTrail.PageActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionActual = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cProductionActual.ProductionActualCode
                        If Not cAuditTrail.CreateActionTrailProductionActual(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Response.Redirect("ProductionActual_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Production Actual Start Date or Finish Date and Machine Conflicted.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtMaterialCode_TextChanged(sender As Object, e As EventArgs) Handles txtMaterialCode.TextChanged
        Dim cMaterial As New ClsNPD
        cMaterial.Pk_MsMaterial = hfMaterialCode.Value
        If cMaterial.RetrieveMaterialbypk(strErrorMessage) Then
            lblMaterialName.Text = cMaterial.MaterialName
            lblGrade.Text = cMaterial.MaterialGrade
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtWOCodeP1_TextChanged(sender As Object, e As EventArgs) Handles txtWOCodeP1.TextChanged
        Dim cProductionPlan As New ClsMasterProduction
        cProductionPlan.Pk_TrProductionPlan = hfWOCodeP1.Value
        If cProductionPlan.RetrieveProductionPlanByPk(strErrorMessage) Then
            txtWOCodeP1.Text = cProductionPlan.WorkOrderCodePlan
            hfItemCode.Value = cProductionPlan.Fk_MsItemPlan
            lblItemCode.Text = cProductionPlan.ItemCodePlan
            lblItemName.Text = cProductionPlan.ItemNamePlan
            hfTooling.Value = cProductionPlan.Fk_MsToolingPlan
            txtTooling.Text = cProductionPlan.ToolingName
            txtToolingGender.Text = cProductionPlan.ToolingGender
            'hfToolingMale.Value = cProductionPlan.Fk_MsToolingPlan
            'txtToolingMale.Text = cProductionPlan.ToolingPlan
            hfChamber.Value = cProductionPlan.Fk_MsSteamChamberPlan
            txtChamber.Text = cProductionPlan.SteamChamberPlan
            hfMachine.Value = cProductionPlan.Fk_MsMachinePlan
            txtMachine.Text = cProductionPlan.MachinePlan
            txtCavity.Text = cProductionPlan.CavityPlan
            txtCycleTime.Text = cProductionPlan.CycleTimePlan
            txtDurationStartDate.Text = cProductionPlan.ProdPlanStartDateTime.ToString("dd-MMM-yyyy")
            tsDurationStartTime.Hour = cProductionPlan.ProdPlanStartDateTime.ToString("HH")
            tsDurationStartTime.Minute = cProductionPlan.ProdPlanStartDateTime.ToString("mm")
            tsDurationStartTime.Second = cProductionPlan.ProdPlanStartDateTime.ToString("ss")
            txtDurationEndDate.Text = cProductionPlan.ProdPlanFinishDateTime.ToString("dd-MMM-yyyy")
            tsDurationEndTime.Hour = cProductionPlan.ProdPlanFinishDateTime.ToString("HH")
            tsDurationEndTime.Minute = cProductionPlan.ProdPlanFinishDateTime.ToString("mm")
            tsDurationEndTime.Second = cProductionPlan.ProdPlanFinishDateTime.ToString("ss")
            lblTotalTime.Text = FormatNumber(cProductionPlan.TotalTimePlan, 2)
            lblQuantityPlan.Text = cProductionPlan.QuantityFromPlanP1

            ddlProductionActualType.Enabled = False
            ddlProductionActualProcess.Enabled = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnGetTotalTime.Visible = False
            btnReset.Visible = True
            lblNotif.Visible = False

        End If
    End Sub
    Protected Sub txtWOCodeP2toP5_TextChanged(sender As Object, e As EventArgs) Handles txtWOCodeP2toP5.TextChanged
        Dim cProductionActual As New ClsMasterProduction
        cProductionActual.WorkOrderCodeActual = txtWOCodeP2toP5.Text
        If cProductionActual.RetrieveProductionActualByPkWO(strErrorMessage) Then
            txtWOCodeP2toP5.Text = cProductionActual.WorkOrderCodeActual
            hfItemCode.Value = cProductionActual.Fk_MsItemActual
            lblItemCode.Text = cProductionActual.ItemCodeActual
            lblItemName.Text = cProductionActual.ItemNameActual
            hfMaterialCode.Value = cProductionActual.Fk_MsMaterialActual

            If hfMaterialCode.Value = 0 Then
                lblMaterialName.Text = "[Material Name]"
                lblGrade.Text = "[Grade]"
            Else
                txtMaterialCode.Text = cProductionActual.MaterialCodeActual
                lblMaterialName.Text = cProductionActual.MaterialNameActual
                lblGrade.Text = cProductionActual.MaterialGradeActual
            End If
            hfTooling.Value = cProductionActual.Fk_MsToolingPlan
            txtTooling.Text = cProductionActual.ToolingName
            txtToolingGender.Text = cProductionActual.ToolingGender
            'hfToolingMale.Value = cProductionActual.Fk_MsToolingMaleActual
            'txtToolingMale.Text = cProductionActual.ToolingMaleActual
            'hfToolingFemale.Value = cProductionActual.Fk_MsToolingFemaleActual
            'txtToolingFemale.Text = cProductionActual.ToolingFemaleActual
            hfChamber.Value = cProductionActual.Fk_MsSteamChamberActual
            txtChamber.Text = cProductionActual.SteamChamberActual
            hfMachine.Value = cProductionActual.Fk_MsMachineActual
            txtMachine.Text = cProductionActual.MachineActual
            txtCavity.Text = cProductionActual.CavityActual
            txtCycleTime.Text = cProductionActual.CycleTimeActual

            'Start Date dari End Date Proses sebelum nya
            txtDurationStartDate.Text = cProductionActual.DurationFinishDateTime.ToString("dd-MMM-yyyy")
            tsDurationStartTime.Hour = cProductionActual.DurationFinishDateTime.ToString("HH")
            tsDurationStartTime.Minute = cProductionActual.DurationFinishDateTime.ToString("mm")
            tsDurationStartTime.Second = cProductionActual.DurationFinishDateTime.ToString("ss")

            'Prod Result Start diambil dari Finish
            txtProdResultCounterStart.Text = cProductionActual.ProdResultCounterFinish
            txtProdResultCounterFinish.Text = cProductionActual.ProdResultCounterFinish

            lblQuantityPlan.Text = cProductionActual.QuantityFromPlanP1

            If ddlProductionActualProcess.SelectedValue = "P4" Then
                Condition.Visible = True
                lblCondition.Text = "STOP"
            ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
                Condition.Visible = True
                lblCondition.Text = "SERVICE"
            Else
                Condition.Visible = False
                lblCondition.Text = ""
            End If

            If ddlProductionActualProcess.SelectedValue = "P2" Then
                txtMaterialCode.Enabled = True
                btnBrowseMaterialCode.Visible = True
                txtTooling.Enabled = False
                txtToolingGender.Enabled = False
                'txtToolingMale.Enabled = True
                'btnBrowseToolingMale.Visible = True
                'txtToolingFemale.Enabled = True
                'btnBrowseToolingFemale.Visible = True
                txtChamber.Enabled = True
                btnBrowseChamber.Visible = True
                txtMachine.Enabled = True
                btnBrowseMachine.Visible = True
                txtCavity.Enabled = True
                txtCycleTime.Enabled = True

                txtDurationStartDate.Enabled = False
                tsDurationStartTime.ReadOnly = True
                txtDurationEndDate.Enabled = True
                tsDurationEndTime.ReadOnly = False

                txtProdResultCounterStart.Enabled = False
                txtProdResultCounterFinish.Enabled = True
                txtProdResultNG.Enabled = True
                txtProdResultFG.Enabled = True

                btnGetTotalTime.Visible = True
                btnReset.Visible = False
                lblNotif.Visible = True
            Else
                txtMaterialCode.Enabled = False
                btnBrowseMaterialCode.Visible = False
                txtTooling.Enabled = False
                txtToolingGender.Enabled = False
                'txtToolingMale.Enabled = False
                'btnBrowseToolingMale.Visible = False
                'txtToolingFemale.Enabled = False
                'btnBrowseToolingFemale.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False
                txtCavity.Enabled = False
                txtCycleTime.Enabled = False

                txtDurationStartDate.Enabled = False
                tsDurationStartTime.ReadOnly = True
                txtDurationEndDate.Enabled = True
                tsDurationEndTime.ReadOnly = False

                txtProdResultCounterStart.Enabled = False
                txtProdResultCounterFinish.Enabled = False
                txtProdResultNG.Enabled = False
                txtProdResultFG.Enabled = False

                btnGetTotalTime.Visible = True
                btnReset.Visible = False
                lblNotif.Visible = True

            End If

        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub ddlProductionActualProcess_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProductionActualProcess.SelectedIndexChanged
        Session("Process") = ddlProductionActualProcess.SelectedValue
        Session("Type") = ddlProductionActualType.SelectedValue

        If ddlProductionActualType.SelectedValue = "EPS Shape Moulding" Then
            Session("ItemCategoryPPIC") = "('EPS Box','EPS Helm','EPS Support','EPS Beads')"
        ElseIf ddlProductionActualType.SelectedValue = "EPP Shape Moulding" Then
            Session("ItemCategoryPPIC") = "('EPP Box','EPP Helm','EPP Support','EPP Beads')"
        ElseIf ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            Session("ItemCategoryPPIC") = "('EPS Block','EPP Beads')"
        ElseIf ddlProductionActualType.SelectedValue = "EPS Craft" Then
            Session("ItemCategoryPPIC") = "('EPS Craft')"
        ElseIf ddlProductionActualType.SelectedValue = "EPP Craft" Then
            Session("ItemCategoryPPIC") = "('EPP Craft')"
        End If

        If ddlProductionActualProcess.SelectedValue = "P2" Then
            Session("Process") = "('P1','P4','P5')"
        ElseIf ddlProductionActualProcess.SelectedValue = "P3" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionActualProcess.SelectedValue = "P4" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
            Session("Process") = "('P2')"
        End If

        If ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            ddlProductionActualProcess.SelectedValue = "P2"
            ddlProductionActualProcess.Enabled = False
        Else
            ddlProductionActualProcess.Enabled = True
        End If

        If ddlProductionActualProcess.SelectedValue = "P1" Then
            WOCodeP1.Visible = True
            txtWOCodeP1.Enabled = True
            btnBrowseWOCodeP1.Visible = True
            WOCodeP2toP5.Visible = False
            txtWOCodeP2toP5.Enabled = False
            btnBrowseWOCodeP2toP5.Visible = False
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = False
            MaterialName.Visible = False
            MaterialGrade.Visible = False
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionactualType.SelectedValue = "EPS Shape Moulding" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionactualType.SelectedValue = "EPP Shape Moulding" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = False
            txtWOCodeP2toP5.Enabled = False
            btnBrowseWOCodeP2toP5.Visible = False
            WOCodeEPSBlock.Visible = True
            txtWOCodeEPSBlock.Enabled = True
            btnBrowseWOCodeEPSBlock.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Craft" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""
        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPP Craft" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P3" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P4" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "STOP"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "SERVICE"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""
        End If

    End Sub

    Protected Sub ddlProductionActualType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProductionActualType.SelectedIndexChanged
        Session("Process") = ddlProductionActualProcess.SelectedValue
        Session("Type") = ddlProductionActualType.SelectedValue

        If ddlProductionActualType.SelectedValue = "EPS Shape Moulding" Then
            Session("ItemCategoryPPIC") = "('EPS Box','EPS Helm','EPS Support','EPS Beads')"
        ElseIf ddlProductionActualType.SelectedValue = "EPP Shape Moulding" Then
            Session("ItemCategoryPPIC") = "('EPP Box','EPP Helm','EPP Support','EPP Beads')"
        ElseIf ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            Session("ItemCategoryPPIC") = "('EPS Block','EPP Beads')"
        ElseIf ddlProductionActualType.SelectedValue = "EPS Craft" Then
            Session("ItemCategoryPPIC") = "('EPS Craft')"
        ElseIf ddlProductionActualType.SelectedValue = "EPP Craft" Then
            Session("ItemCategoryPPIC") = "('EPP Craft')"
        End If

        If ddlProductionActualProcess.SelectedValue = "P2" Then
            Session("Process") = "('P1','P4','P5')"
        ElseIf ddlProductionActualProcess.SelectedValue = "P3" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionActualProcess.SelectedValue = "P4" Then
            Session("Process") = "('P2')"
        ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
            Session("Process") = "('P2')"
        End If

        If ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            ddlProductionActualProcess.SelectedValue = "P2"
            ddlProductionActualProcess.Enabled = False
        Else
            ddlProductionActualProcess.Enabled = True
        End If

        If ddlProductionActualProcess.SelectedValue = "P1" Then
            WOCodeP1.Visible = True
            txtWOCodeP1.Enabled = True
            btnBrowseWOCodeP1.Visible = True
            WOCodeP2toP5.Visible = False
            txtWOCodeP2toP5.Enabled = False
            btnBrowseWOCodeP2toP5.Visible = False
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = False
            MaterialName.Visible = False
            MaterialGrade.Visible = False
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionactualType.SelectedValue = "EPS Shape Moulding" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionactualType.SelectedValue = "EPP Shape Moulding" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = False
            txtWOCodeP2toP5.Enabled = False
            btnBrowseWOCodeP2toP5.Visible = False
            WOCodeEPSBlock.Visible = True
            txtWOCodeEPSBlock.Enabled = True
            btnBrowseWOCodeEPSBlock.Visible = True
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Craft" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""
        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPP Craft" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P3" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = False
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = ""
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P4" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "STOP"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""

        ElseIf ddlProductionActualProcess.SelectedValue = "P5" Then
            WOCodeP1.Visible = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            WOCodeP2toP5.Visible = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            WOCodeEPSBlock.Visible = False
            txtWOCodeEPSBlock.Enabled = False
            btnBrowseWOCodeEPSBlock.Visible = False
            Condition.Visible = True
            MaterialCode.Visible = True
            MaterialName.Visible = True
            MaterialGrade.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnReset.Visible = False
            btnGetTotalTime.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
            txtWOCodeP2toP5.Text = ""
            hfWOCodeEPSBlock.Value = 0
            txtWOCodeEPSBlock.Text = ""
            hfItemCode.Value = 0
            lblItemCode.Text = "[FG Code]"
            lblItemName.Text = "[FG Name]"
            lblCondition.Text = "SERVICE"
            hfMaterialCode.Value = 0
            txtMaterialCode.Text = ""
            lblMaterialName.Text = "[Material Name]"
            lblGrade.Text = "[Grade]"
            hfTooling.Value = 0
            txtTooling.Text = ""
            txtToolingGender.Text = ""
            'hfToolingMale.Value = 0
            'txtToolingMale.Text = ""
            'hfToolingFemale.Value = 0
            'txtToolingFemale.Text = ""
            hfChamber.Value = 0
            txtChamber.Text = ""
            hfMachine.Value = 0
            txtMachine.Text = ""
            txtCavity.Text = 0
            txtCycleTime.Text = 0

            txtDurationStartDate.Text = ""
            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

            txtProdResultCounterStart.Text = 0
            txtProdResultCounterFinish.Text = 0
            txtProdResultNG.Text = 0
            txtProdResultFG.Text = 0
            lblQuantityPlan.Text = 0

            txtRemarks.Text = ""
        End If
    End Sub

    Protected Sub btnGetTotalTime_Click(sender As Object, e As EventArgs) Handles btnGetTotalTime.Click
        Try
            strErrorMessage = ""

            If txtDurationStartDate.Text = "" Then
                strErrorMessage += "Prod Plan Start Date Must Be Selected.<br />"
            End If
            If txtDurationEndDate.Text = "" Then
                strErrorMessage += "Prod Plan End Date Must Be Selected.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim Startdate As DateTime
            Dim EndDate As DateTime
            Startdate = CDate(txtDurationStartDate.Text & " " & tsDurationStartTime.Hour & ":" & tsDurationStartTime.Minute & ":" & tsDurationStartTime.Second)
            EndDate = CDate(txtDurationEndDate.Text & " " & tsDurationEndTime.Hour & ":" & tsDurationEndTime.Minute & ":" & tsDurationEndTime.Second)

            Dim intervalDayStartAndEnd As Decimal = DateDiff(DateInterval.Second, Startdate, EndDate)
            lblTotalTime.Text = intervalDayStartAndEnd / 3600
            lblTotalTime.Text = FormatNumber(lblTotalTime.Text, 2)


            If CDate(txtDurationEndDate.Text) < CDate(txtDurationStartDate.Text) Then
                strErrorMessage += "Production Plan End Date Cannot be less than Start Date.<br />"
                lblTotalTime.Text = 0
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If CInt(lblTotalTime.Text) < 0 Then
                strErrorMessage += "Total Time is not Valid.<br />"
                lblTotalTime.Text = 0
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If ddlProductionActualProcess.SelectedValue = "P1" Then
                ddlProductionActualProcess.Enabled = False
                ddlProductionActualType.Enabled = False
                txtWOCodeP1.Enabled = False
                btnBrowseWOCodeP1.Visible = False
                txtTooling.Enabled = False
                txtToolingGender.Enabled = False
                'txtToolingMale.Enabled = False
                'btnBrowseToolingMale.Visible = False
                'txtToolingFemale.Enabled = False
                'btnBrowseToolingFemale.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False
                txtCavity.Enabled = False
                txtCycleTime.Enabled = False
                txtDurationStartDate.Enabled = False
                tsDurationStartTime.ReadOnly = True
                txtDurationEndDate.Enabled = False
                tsDurationEndTime.ReadOnly = True
                txtProdResultCounterStart.Enabled = False
                txtProdResultCounterFinish.Enabled = False
                txtProdResultNG.Enabled = False
                txtProdResultFG.Enabled = False
            Else
                ddlProductionActualProcess.Enabled = False
                ddlProductionActualType.Enabled = False
                txtWOCodeP2toP5.Enabled = False
                btnBrowseWOCodeP2toP5.Visible = False
                txtMaterialCode.Enabled = False
                btnBrowseMaterialCode.Visible = False
                txtTooling.Enabled = False
                txtToolingGender.Enabled = False
                'txtToolingMale.Enabled = False
                'btnBrowseToolingMale.Visible = False
                'txtToolingFemale.Enabled = False
                'btnBrowseToolingFemale.Visible = False
                txtChamber.Enabled = False
                btnBrowseChamber.Visible = False
                txtMachine.Enabled = False
                btnBrowseMachine.Visible = False
                txtCavity.Enabled = False
                txtCycleTime.Enabled = False
                txtDurationStartDate.Enabled = False
                tsDurationStartTime.ReadOnly = True
                txtDurationEndDate.Enabled = False
                tsDurationEndTime.ReadOnly = True
                txtProdResultCounterStart.Enabled = False
                txtProdResultCounterFinish.Enabled = False
                txtProdResultNG.Enabled = False
                txtProdResultFG.Enabled = False
            End If

            btnGetTotalTime.Visible = False
            btnReset.Visible = True
            lblNotif.Visible = False

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        If ddlProductionActualProcess.SelectedValue = "P1" Then
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP1.Enabled = True
            btnBrowseWOCodeP1.Visible = True
            txtTooling.Enabled = True
            txtToolingGender.Enabled = True
            'txtToolingMale.Enabled = True
            'btnBrowseToolingMale.Visible = True
            'txtToolingFemale.Enabled = True
            'btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtCavity.Enabled = True
            txtCycleTime.Enabled = True
            txtDurationStartDate.Enabled = True
            tsDurationStartTime.ReadOnly = False
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            lblTotalTime.Text = 0

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Shape Moulding" Then
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtTooling.Enabled = True
            txtToolingGender.Enabled = True
            'txtToolingMale.Enabled = True
            'btnBrowseToolingMale.Visible = True
            'txtToolingFemale.Enabled = True
            'btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtCavity.Enabled = True
            txtCycleTime.Enabled = True
            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = True
            txtProdResultNG.Enabled = True
            txtProdResultFG.Enabled = True

            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPP Shape Moulding" Then
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtTooling.Enabled = True
            txtToolingGender.Enabled = True
            'txtToolingMale.Enabled = True
            'btnBrowseToolingMale.Visible = True
            'txtToolingFemale.Enabled = True
            'btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtCavity.Enabled = True
            txtCycleTime.Enabled = True
            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = True
            txtProdResultNG.Enabled = True
            txtProdResultFG.Enabled = True

            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0
        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Block Moulding" Then
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtTooling.Enabled = True
            txtToolingGender.Enabled = True
            'txtToolingMale.Enabled = True
            'btnBrowseToolingMale.Visible = True
            'txtToolingFemale.Enabled = True
            'btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtCavity.Enabled = True
            txtCycleTime.Enabled = True
            txtDurationStartDate.Enabled = True
            tsDurationStartTime.ReadOnly = False
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = True
            txtProdResultNG.Enabled = True
            txtProdResultFG.Enabled = True

            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0

        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPS Craft" Then
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtTooling.Enabled = True
            txtToolingGender.Enabled = True
            'txtToolingMale.Enabled = True
            'btnBrowseToolingMale.Visible = True
            'txtToolingFemale.Enabled = True
            'btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtCavity.Enabled = True
            txtCycleTime.Enabled = True
            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = True
            txtProdResultNG.Enabled = True
            txtProdResultFG.Enabled = True

            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0
        ElseIf ddlProductionActualProcess.SelectedValue = "P2" And ddlProductionActualType.SelectedValue = "EPP Craft" Then
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            txtMaterialCode.Enabled = True
            btnBrowseMaterialCode.Visible = True
            txtTooling.Enabled = True
            txtToolingGender.Enabled = True
            'txtToolingMale.Enabled = True
            'btnBrowseToolingMale.Visible = True
            'txtToolingFemale.Enabled = True
            'btnBrowseToolingFemale.Visible = True
            txtChamber.Enabled = True
            btnBrowseChamber.Visible = True
            txtMachine.Enabled = True
            btnBrowseMachine.Visible = True
            txtCavity.Enabled = True
            txtCycleTime.Enabled = True
            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = True
            txtProdResultNG.Enabled = True
            txtProdResultFG.Enabled = True

            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0
        Else
            ddlProductionActualProcess.Enabled = True
            ddlProductionActualType.Enabled = True
            txtWOCodeP2toP5.Enabled = True
            btnBrowseWOCodeP2toP5.Visible = True
            txtMaterialCode.Enabled = False
            btnBrowseMaterialCode.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False
            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = True
            tsDurationEndTime.ReadOnly = False
            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            txtDurationEndDate.Text = ""
            lblTotalTime.Text = 0
        End If

        btnGetTotalTime.Visible = True
        btnReset.Visible = False
        lblNotif.Visible = True
    End Sub

    Protected Sub txtWOCodeEPSBlock_TextChanged(sender As Object, e As EventArgs) Handles txtWOCodeEPSBlock.TextChanged
        Dim cProductionPlan As New ClsMasterProduction
        cProductionPlan.Pk_TrProductionPlan = hfWOCodeEPSBlock.Value
        If cProductionPlan.RetrieveProductionPlanByPk(strErrorMessage) Then
            txtWOCodeP1.Text = cProductionPlan.WorkOrderCodePlan
            hfItemCode.Value = cProductionPlan.Fk_MsItemPlan
            lblItemCode.Text = cProductionPlan.ItemCodePlan
            lblItemName.Text = cProductionPlan.ItemNamePlan
            hfMaterialCode.Value = cProductionPlan.Fk_MsMaterialPlan
            If hfMaterialCode.Value = 0 Then
                lblMaterialName.Text = "[Material Name]"
                lblGrade.Text = "[Grade]"
            Else
                txtMaterialCode.Text = cProductionPlan.MaterialCodePlan
                lblMaterialName.Text = cProductionPlan.MaterialNamePlan
                lblGrade.Text = cProductionPlan.MaterialGradePlan
            End If
            hfTooling.Value = cProductionPlan.Fk_MsToolingPlan
            txtTooling.Text = cProductionPlan.ToolingName
            txtToolingGender.Text = cProductionPlan.ToolingGender
            'hfToolingMale.Value = cProductionPlan.Fk_MsToolingPlan
            'txtToolingMale.Text = cProductionPlan.ToolingPlan
            hfChamber.Value = cProductionPlan.Fk_MsSteamChamberPlan
            txtChamber.Text = cProductionPlan.SteamChamberPlan
            hfMachine.Value = cProductionPlan.Fk_MsMachinePlan
            txtMachine.Text = cProductionPlan.MachinePlan
            txtCavity.Text = cProductionPlan.CavityPlan
            txtCycleTime.Text = cProductionPlan.CycleTimePlan
            txtDurationStartDate.Text = cProductionPlan.ProdPlanStartDateTime.ToString("dd-MMM-yyyy")
            tsDurationStartTime.Hour = cProductionPlan.ProdPlanStartDateTime.ToString("HH")
            tsDurationStartTime.Minute = cProductionPlan.ProdPlanStartDateTime.ToString("mm")
            tsDurationStartTime.Second = cProductionPlan.ProdPlanStartDateTime.ToString("ss")
            txtDurationEndDate.Text = cProductionPlan.ProdPlanFinishDateTime.ToString("dd-MMM-yyyy")
            tsDurationEndTime.Hour = cProductionPlan.ProdPlanFinishDateTime.ToString("HH")
            tsDurationEndTime.Minute = cProductionPlan.ProdPlanFinishDateTime.ToString("mm")
            tsDurationEndTime.Second = cProductionPlan.ProdPlanFinishDateTime.ToString("ss")
            lblTotalTime.Text = FormatNumber(cProductionPlan.TotalTimePlan, 2)
            lblQuantityPlan.Text = cProductionPlan.QuantityPlan

            ddlProductionActualType.Enabled = False
            ddlProductionActualProcess.Enabled = False
            txtWOCodeP1.Enabled = False
            btnBrowseWOCodeP1.Visible = False
            txtTooling.Enabled = False
            txtToolingGender.Enabled = False
            'txtToolingMale.Enabled = False
            'btnBrowseToolingMale.Visible = False
            'txtToolingFemale.Enabled = False
            'btnBrowseToolingFemale.Visible = False
            txtChamber.Enabled = False
            btnBrowseChamber.Visible = False
            txtMachine.Enabled = False
            btnBrowseMachine.Visible = False
            txtCavity.Enabled = False
            txtCycleTime.Enabled = False

            txtDurationStartDate.Enabled = False
            tsDurationStartTime.ReadOnly = True
            txtDurationEndDate.Enabled = False
            tsDurationEndTime.ReadOnly = True

            txtProdResultCounterStart.Enabled = False
            txtProdResultCounterFinish.Enabled = False
            txtProdResultNG.Enabled = False
            txtProdResultFG.Enabled = False

            btnGetTotalTime.Visible = False
            btnReset.Visible = True
            lblNotif.Visible = False

        End If
    End Sub
End Class

