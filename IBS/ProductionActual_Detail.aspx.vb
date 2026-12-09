Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ProductionActual_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("ProductionActualDetail.Pk").ToString) Then
                                Response.Redirect("ProductionActual_View.aspx")
                            End If
                            Dim PkId As String = Session("ProductionActualDetail.Pk")

                            Dim cProductionActual As New ClsMasterProduction
                            cProductionActual.Pk_TrProductionActualHeader = PkId
                            If cProductionActual.RetrieveProductionActualByPk(strErrorMessage) Then
                                lblProductionActualCode.Text = cProductionActual.ProductionActualCode
                                lblDate.Text = cProductionActual.ProductionActualDate.ToString("dd-MMM-yyyy")
                                hfPlantName.Value = cProductionActual.Fk_MsPlantActual
                                txtPlantName.Text = cProductionActual.PlantNameActual
                                lblProductionActualType.Text = cProductionActual.ProductionActualType
                                lblProductionActualProcess.Text = cProductionActual.ProductionActualProcess
                                hfWOCode.Value = cProductionActual.Fk_TrProductionPlan
                                lblWOCode.Text = cProductionActual.WorkOrderCodeActual
                                hfItemCode.Value = cProductionActual.Fk_MsItemActual
                                lblItemCode.Text = cProductionActual.ItemCodeActual
                                lblItemName.Text = cProductionActual.ItemNameActual
                                hfMaterialCode.Value = cProductionActual.Fk_MsMaterialActual
                                lblMaterialCode.Text = cProductionActual.MaterialCodeActual
                                lblMaterialName.Text = cProductionActual.MaterialNameActual
                                lblGrade.Text = cProductionActual.MaterialGradeActual
                                lblTooling.Text = cProductionActual.ToolingName
                                lblToolingGender.Text = cProductionActual.ToolingGender
                                'hfToolingMale.Value = cProductionPlan.Fk_MsToolingPlan
                                'lblToolingMale.Text = cProductionPlan.ToolingPlan
                                'hfToolingMale.Value = cProductionActual.Fk_MsToolingMaleActual
                                'lblToolingMale.Text = cProductionActual.ToolingMaleActual
                                'hfToolingFemale.Value = cProductionActual.Fk_MsToolingFemaleActual
                                'lblToolingFemale.Text = cProductionActual.ToolingFemaleActual
                                hfChamber.Value = cProductionActual.Fk_MsSteamChamberActual
                                lblChamber.Text = cProductionActual.SteamChamberActual
                                hfMachine.Value = cProductionActual.Fk_MsMachineActual
                                lblMachine.Text = cProductionActual.MachineActual
                                lblCavity.Text = cProductionActual.CavityActual
                                lblCycleTime.Text = cProductionActual.CycleTimeActual
                                lblDurationStartDate.Text = cProductionActual.DurationStartDateTime.ToString("dd-MMM-yyyy")
                                tsDurationStartTime.Hour = cProductionActual.DurationStartDateTime.ToString("HH")
                                tsDurationStartTime.Minute = cProductionActual.DurationStartDateTime.ToString("mm")
                                tsDurationStartTime.Second = cProductionActual.DurationStartDateTime.ToString("ss")
                                lblDurationEndDate.Text = cProductionActual.DurationFinishDateTime.ToString("dd-MMM-yyyy")
                                tsDurationEndTime.Hour = cProductionActual.DurationFinishDateTime.ToString("HH")
                                tsDurationEndTime.Minute = cProductionActual.DurationFinishDateTime.ToString("mm")
                                tsDurationEndTime.Second = cProductionActual.DurationFinishDateTime.ToString("ss")
                                lblTotalTime.Text = cProductionActual.TotalTimeActual
                                lblProdResultCounterStart.Text = cProductionActual.ProdResultCounterStart
                                lblProdResultCounterFinish.Text = cProductionActual.ProdResultCounterFinish
                                lblQuantityPlan.Text = cProductionActual.QuantityFromPlanP1
                                lblProdResultNG.Text = cProductionActual.ProdResultNG
                                lblProdResultFG.Text = cProductionActual.ProdResultFG
                                txtRemarks.Text = cProductionActual.RemarksActual

                                If lblProductionActualProcess.Text = "P1" Then
                                    MaterialCode.Visible = False
                                    MaterialName.Visible = False
                                    MaterialGrade.Visible = False
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                ElseIf lblProductionActualProcess.Text = "P2" Then
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                ElseIf lblProductionActualProcess.Text = "P3" Then
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    Condition.Visible = False
                                    lblCondition.Text = ""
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
                                End If

                                Dim cAuditTrail As New ClsMasterProduction
                                cAuditTrail.PICByActual = Session("UserPK")
                                cAuditTrail.PICDateActual = Date.Now
                                cAuditTrail.PageActual = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("ProductionActual_View.aspx")
    End Sub
End Class