Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class ProductionActual_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseMaterialCode.Attributes.Add("onclick", "javascript:return OpenPopupMaterialPPIC('" & hfMaterialCode.ClientID & "','" & txtMaterialCode.ClientID & "','" & lblMaterialName.ClientID & "','" & lblGrade.ClientID & "')")
                            txtMaterialCode.Attributes.Add("readonly", "readonly")
                            lblMaterialName.Attributes.Add("readonly", "readonly")
                            lblGrade.Attributes.Add("readonly", "readonly")

                            'btnBrowseToolingMale.Attributes.Add("onclick", "javascript:return OpenPopupToolingMale('" & hfToolingMale.ClientID & "','" & txtToolingMale.ClientID & "','" & txtMachine.ClientID & "','" & txtChamber.ClientID & "')")
                            'txtToolingMale.Attributes.Add("readonly", "readonly")

                            'btnBrowseToolingFemale.Attributes.Add("onclick", "javascript:return OpenPopupToolingFemale('" & hfToolingFemale.ClientID & "','" & txtToolingFemale.ClientID & "')")
                            'txtToolingFemale.Attributes.Add("readonly", "readonly")

                            btnBrowseChamber.Attributes.Add("onclick", "javascript:return OpenPopupChamber('" & hfChamber.ClientID & "','" & txtChamber.ClientID & "')")
                            txtChamber.Attributes.Add("readonly", "readonly")

                            btnBrowseMachine.Attributes.Add("onclick", "javascript:return OpenPopupMachine('" & hfMachine.ClientID & "','" & txtMachine.ClientID & "')")
                            txtMachine.Attributes.Add("readonly", "readonly")

                            btnBrowseWOCodeP1.Attributes.Add("onclick", "javascript:return OpenPopupWorkOrderProduction('" & hfWOCodeP1.ClientID & "','" & txtWOCodeP1.ClientID & "','" & lblItemCode.ClientID & "','" & lblItemName.ClientID & "','" & txtTooling.ClientID & "','" & txtToolingGender.ClientID & "','" & txtChamber.ClientID & "','" & txtMachine.ClientID & "','" & txtCavity.ClientID & "','" & txtCycleTime.ClientID & "','" & txtDurationStartDate.ClientID & "','" & txtDurationEndDate.ClientID & "','" & lblTotalTime.ClientID & "')")
                            txtWOCodeP1.Attributes.Add("readonly", "readonly")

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

                            If String.IsNullOrEmpty(Session("ProductionActualEdit.Pk").ToString) Then
                                Response.Redirect("ProductionActual_View.aspx")
                            End If

                            Dim PkId As String = Session("ProductionActualEdit.Pk")

                            Dim cProductionActual As New ClsMasterProduction
                            cProductionActual.Pk_TrProductionActualHeader = PkId
                            If cProductionActual.RetrieveProductionActualByPk(strErrorMessage) Then
                                lblProductionActualCode.Text = cProductionActual.ProductionActualCode
                                lblDate.Text = cProductionActual.ProductionActualDate.ToString("dd-MMM-yyyy")
                                hfPlantName.Value = cProductionActual.Fk_MsPlantActual
                                txtPlantName.Text = cProductionActual.PlantNameActual
                                ddlProductionActualType.SelectedValue = cProductionActual.ProductionActualType
                                lblProductionActualProcess.Text = cProductionActual.ProductionActualProcess
                                txtWOCodeP1.Text = cProductionActual.WorkOrderCodeActual
                                hfItemCode.Value = cProductionActual.Fk_MsItemActual
                                lblItemCode.Text = cProductionActual.ItemCodeActual
                                lblItemName.Text = cProductionActual.ItemNameActual
                                hfMaterialCode.Value = cProductionActual.Fk_MsMaterialActual
                                txtMaterialCode.Text = cProductionActual.MaterialCodeActual
                                lblMaterialName.Text = cProductionActual.MaterialNameActual
                                lblGrade.Text = cProductionActual.MaterialGradeActual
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
                                txtDurationStartDate.Text = cProductionActual.DurationStartDateTime.ToString("dd-MMM-yyyy")
                                tsDurationStartTime.Hour = cProductionActual.DurationStartDateTime.ToString("HH")
                                tsDurationStartTime.Minute = cProductionActual.DurationStartDateTime.ToString("mm")
                                tsDurationStartTime.Second = cProductionActual.DurationStartDateTime.ToString("ss")
                                txtDurationEndDate.Text = cProductionActual.DurationFinishDateTime.ToString("dd-MMM-yyyy")
                                tsDurationEndTime.Hour = cProductionActual.DurationFinishDateTime.ToString("HH")
                                tsDurationEndTime.Minute = cProductionActual.DurationFinishDateTime.ToString("mm")
                                tsDurationEndTime.Second = cProductionActual.DurationFinishDateTime.ToString("ss")
                                lblTotalTime.Text = cProductionActual.TotalTimeActual
                                txtProdResultCounterStart.Text = cProductionActual.ProdResultCounterStart
                                txtProdResultCounterFinish.Text = cProductionActual.ProdResultCounterFinish
                                lblQuantityPlan.Text = cProductionActual.QuantityFromPlanP1
                                txtProdResultNG.Text = cProductionActual.ProdResultNG
                                txtProdResultFG.Text = cProductionActual.ProdResultFG
                                txtRemarks.Text = cProductionActual.RemarksActual


                                If lblProductionActualProcess.Text = "P1" Then
                                    MaterialCode.Visible = False
                                    MaterialName.Visible = False
                                    MaterialGrade.Visible = False
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    txtTooling.Enabled = False
                                    txtToolingGender.Enabled = False
                                ElseIf lblProductionActualProcess.Text = "P2" Then
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    txtTooling.Enabled = False
                                    txtToolingGender.Enabled = False
                                ElseIf lblProductionActualProcess.Text = "P3" Then
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    txtTooling.Enabled = False
                                    txtToolingGender.Enabled = False
                                ElseIf lblProductionActualProcess.Text = "P4" Then
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    Condition.Visible = True
                                    lblCondition.Text = "STOP"
                                ElseIf lblProductionActualProcess.Text = "P4" Then
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    Condition.Visible = True
                                    lblCondition.Text = "SERVICE"
                                    txtTooling.Enabled = False
                                    txtToolingGender.Enabled = False
                                End If

                                Dim cAuditTrail As New ClsMasterProduction
                                cAuditTrail.PICByActual = Session("UserPK")
                                cAuditTrail.PICDateActual = Date.Now
                                cAuditTrail.PageActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                                cAuditTrail.DescriptionActual = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailProductionActual(strErrorMessage) Then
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
            txtToolingGender.Text = cProductionPlan.ToolingGender
            txtTooling.Text = cProductionPlan.ToolingName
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


    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ProductionActual_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim datPlantoStartDateTime As DateTime
        Dim datPlantoEndDateTime As DateTime
        Try
            strErrorMessage = ""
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

            Dim cProductionActual As New ClsMasterProduction
            cProductionActual.Pk_TrProductionActualHeader = Session("ProductionActualEdit.Pk")
            cProductionActual.ProductionActualType = ddlProductionActualType.SelectedValue
            cProductionActual.WorkOrderCodeActual = txtWOCodeP1.Text
            cProductionActual.Fk_MsItemActual = hfItemCode.Value
            If txtMaterialCode.Text = "" Then
                cProductionActual.Fk_MsMaterialActual = 0
            Else
                cProductionActual.Fk_MsMaterialActual = hfMaterialCode.Value
            End If
            cProductionActual.Fk_MsToolingPlan = hfTooling.Value
            'cProductionActual.Fk_MsToolingMaleActual = hfToolingMale.Value
            'cProductionActual.Fk_MsToolingFemaleActual = hfToolingFemale.Value
            cProductionActual.Fk_MsSteamChamberActual = hfChamber.Value
            cProductionActual.Fk_MsMachineActual = hfMachine.Value
            cProductionActual.CavityActual = txtCavity.Text
            cProductionActual.CycleTimeActual = txtCycleTime.Text
            cProductionActual.DurationStartDateTime = datPlantoStartDateTime
            cProductionActual.DurationFinishDateTime = datPlantoEndDateTime
            cProductionActual.TotalTimeActual = lblTotalTime.Text
            cProductionActual.ProdResultCounterStart = txtProdResultCounterStart.Text
            cProductionActual.ProdResultCounterFinish = txtProdResultCounterFinish.Text
            cProductionActual.ProdResultNG = txtProdResultNG.Text
            cProductionActual.ProdResultFG = txtProdResultFG.Text
            cProductionActual.RemarksActual = txtRemarks.Text
            cProductionActual.PICByActual = Session("UserPK")
            cProductionActual.PICDateActual = Date.Now

            If lblProductionActualProcess.Text = "P1" Then
                cProductionActual.EditProductionActualStatusActualDone(strErrorMessage)
            End If

            If cProductionActual.EditProductionActual(strErrorMessage) Then
                Dim cAuditTrail As New ClsMasterProduction
                cAuditTrail.TypeActual = "Edit"
                cAuditTrail.PICByActual = Session("UserPK")
                cAuditTrail.PICDateActual = Date.Now
                cAuditTrail.PageActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionActual = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cProductionActual.ProductionActualCode
                If Not cAuditTrail.CreateActionTrailProductionActual(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("ProductionActual_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub ddlProductionActualType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlProductionActualType.SelectedIndexChanged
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

        If lblProductionActualProcess.Text = "P1" Then
            WOCodeP1.Visible = True
            txtWOCodeP1.Enabled = True
            btnBrowseWOCodeP1.Visible = True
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

            btnGetTotalTime.Visible = False
            btnReset.Visible = False
            lblNotif.Visible = False

            hfWOCodeP1.Value = 0
            txtWOCodeP1.Text = ""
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

            If lblProductionActualProcess.Text = "P1" Then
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
        If lblProductionActualProcess.Text = "P1" Then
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

        ElseIf lblProductionActualProcess.Text = "P2" Then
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

End Class