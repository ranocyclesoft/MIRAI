Imports System.IO
Imports ClsMaxfoss
Public Class ProductionPlan_Delete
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

                            If String.IsNullOrEmpty(Session("ProductionPlanDelete.Pk").ToString) Then
                                Response.Redirect("ProductionPlan_View.aspx")
                            End If
                            Dim PkId As String = Session("ProductionPlanDelete.Pk")

                            Dim cProductionPlan As New ClsMasterProduction
                            cProductionPlan.Pk_TrProductionPlan = PkId
                            If cProductionPlan.RetrieveProductionPlanByPk(strErrorMessage) Then
                                lblProductionPlanCode.Text = cProductionPlan.ProductionPlanCode
                                lblDate.Text = cProductionPlan.ProductionPlanDate.ToString("dd-MMM-yyyy")
                                hfPlantName.Value = cProductionPlan.Fk_MsPlantPlan
                                txtPlantName.Text = cProductionPlan.PlantNamePlan
                                lblProductionPlanType.Text = cProductionPlan.ProductionPlanType
                                lblProductionPlanProcess.Text = cProductionPlan.ProductionPlanProcess
                                hfSalesOrder.Value = cProductionPlan.Fk_TrSalesOrderPlan
                                lblSalesOrder.Text = cProductionPlan.SalesOrderCodePlan
                                lblWOCode.Text = cProductionPlan.WorkOrderCodePlan
                                hfCustomer.Value = cProductionPlan.Fk_MsCustomerPlan
                                lblCustomer.Text = cProductionPlan.CustomerNamePlan
                                hfItemCode.Value = cProductionPlan.Fk_MsItemPlan
                                lblItemCode.Text = cProductionPlan.ItemCodePlan
                                lblItemName.Text = cProductionPlan.ItemNamePlan
                                hfMaterialCode.Value = cProductionPlan.Fk_MsMaterialPlan
                                lblMaterialCode.Text = cProductionPlan.MaterialCodePlan
                                lblMaterialName.Text = cProductionPlan.MaterialNamePlan
                                lblGrade.Text = cProductionPlan.MaterialGradePlan
                                lblStock.Text = cProductionPlan.StockPlan
                                lblQuantity.Text = cProductionPlan.QuantityPlan
                                hfUomQuantity.Value = cProductionPlan.Fk_UomQuantityPlan
                                lblUomQuantity.Text = cProductionPlan.UomQuantityPlan
                                hfToolingMale.Value = cProductionPlan.Fk_MsToolingPlan
                                lblToolingMale.Text = cProductionPlan.ToolingPlan
                                hfChamber.Value = cProductionPlan.Fk_MsSteamChamberPlan
                                lblChamber.Text = cProductionPlan.SteamChamberPlan
                                hfMachine.Value = cProductionPlan.Fk_MsMachinePlan
                                lblMachine.Text = cProductionPlan.MachinePlan
                                lblCavity.Text = cProductionPlan.CavityPlan
                                lblCycleTime.Text = cProductionPlan.CycleTimePlan
                                lblProdPlanStartDate.Text = cProductionPlan.ProdPlanStartDateTime.ToString("dd-MMM-yyyy")
                                tsProdStartTime.Hour = cProductionPlan.ProdPlanStartDateTime.ToString("HH")
                                tsProdStartTime.Minute = cProductionPlan.ProdPlanStartDateTime.ToString("mm")
                                tsProdStartTime.Second = cProductionPlan.ProdPlanStartDateTime.ToString("ss")
                                lblProdPlanEndDate.Text = cProductionPlan.ProdPlanFinishDateTime.ToString("dd-MMM-yyyy")
                                tsProdEndTime.Hour = cProductionPlan.ProdPlanFinishDateTime.ToString("HH")
                                tsProdEndTime.Minute = cProductionPlan.ProdPlanFinishDateTime.ToString("mm")
                                tsProdEndTime.Second = cProductionPlan.ProdPlanFinishDateTime.ToString("ss")
                                lblTotalTime.Text = FormatNumber(cProductionPlan.TotalTimePlan, 2)
                                lblDeliveryDate.Text = cProductionPlan.DeliveryDatePlan.ToString("dd-MMM-yyyy")
                                txtRemarks.Text = cProductionPlan.RemarksPlan

                                If lblProductionPlanProcess.Text = "P1" Then
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    MaterialCode.Visible = False
                                    MaterialName.Visible = False
                                    MaterialGrade.Visible = False
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                ElseIf lblProductionPlanProcess.Text = "P2" Then
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    TotalTimeProd.Visible = True
                                    lblTotalTimeProd.Text = (CInt(lblQuantity.Text) / CInt(lblCavity.Text)) * CInt(lblCycleTime.Text)
                                ElseIf lblProductionPlanProcess.Text = "P3" Then
                                    Condition.Visible = False
                                    lblCondition.Text = ""
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                ElseIf lblProductionPlanProcess.Text = "P4" Then
                                    Condition.Visible = True
                                    lblCondition.Text = "STOP"
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                ElseIf lblProductionPlanProcess.Text = "P5" Then
                                    Condition.Visible = True
                                    lblCondition.Text = "SERVICE"
                                    MaterialCode.Visible = True
                                    MaterialName.Visible = True
                                    MaterialGrade.Visible = True
                                    TotalTimeProd.Visible = False
                                    lblTotalTimeProd.Text = 0
                                End If

                                Dim cAuditTrail As New ClsMasterProduction
                                cAuditTrail.PICByPlan = Session("UserPK")
                                cAuditTrail.PICDatePlan = Date.Now
                                cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                cAuditTrail.DescriptionPlan = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailProductionPlan(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.Pk_TrProductionPlan = Session("ProductionPlanDelete.Pk")
            cProductionPlan.PICByPlan = Session("UserPK")
            cProductionPlan.PICDatePlan = Date.Now

            If cProductionPlan.RemoveProductionPlan(strErrorMessage) Then
                Dim cAuditTrail As New ClsMasterProduction
                cAuditTrail.TypePlan = "Delete"
                cAuditTrail.PICByPlan = Session("UserPK")
                cAuditTrail.PICDatePlan = Date.Now
                cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionPlan = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cProductionPlan.ProductionPlanCode
                If Not cAuditTrail.CreateActionTrailProductionPlan(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ProductionPlan_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ProductionPlan_View.aspx")
    End Sub
End Class