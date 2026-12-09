Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class ProductionPlan_Optimize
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

                            btnBrowseMachine.Attributes.Add("onclick", "javascript:return OpenPopupMachine('" & hfMachine.ClientID & "','" & txtMachine.ClientID & "')")
                            txtMachine.Attributes.Add("readonly", "readonly")

                            hfMachine.Value = 0
                            txtOptimizeHour.Text = 0

                            Dim cProductionPlan As New ClsMasterProduction
                            cProductionPlan.PICByPlan = Session("UserPK")
                            cProductionPlan.CheckOptimize(strErrorMessage)
                            If cProductionPlan.ResultPlan = 0 Then
                                strErrorMessage += "Must Have Data to Optimize."
                                txtMachine.Enabled = False
                                btnBrowseMachine.Visible = False
                                rdbOptimizeType.Enabled = False
                                txtOptimizeHour.Enabled = False
                                btnUpdate.Visible = False
                            Else
                                txtMachine.Enabled = True
                                btnBrowseMachine.Visible = True
                                rdbOptimizeType.Enabled = True
                                txtOptimizeHour.Enabled = True
                                btnUpdate.Visible = True
                            End If

                            If Not String.IsNullOrEmpty(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsMasterProduction
                            cAuditTrail.PICByPlan = Session("UserPK")
                            cAuditTrail.PICDatePlan = Date.Now
                            cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Optimize.aspx"
                            cAuditTrail.DescriptionPlan = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailProductionPlan(strErrorMessage) Then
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
        Response.Redirect("ProductionPlan_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click

        Try
            strErrorMessage = ""

            If hfMachine.Value = 0 Then
                strErrorMessage += "Machine Must Be Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtOptimizeHour.Text) Then
                strErrorMessage += "Optimize Hour Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cProductionPlan As New ClsMasterProduction
            cProductionPlan.Fk_MsMachinePlan = hfMachine.Value
            cProductionPlan.OptimizeStatus = rdbOptimizeType.SelectedValue
            cProductionPlan.OptimizeHour = txtOptimizeHour.Text
            cProductionPlan.PICByPlan = Session("UserPK")
            If cProductionPlan.EditOptimizedDate(strErrorMessage) Then
                Dim cAuditTrail As New ClsMasterProduction
                cAuditTrail.TypePlan = "Optimize"
                cAuditTrail.PICByPlan = Session("UserPK")
                cAuditTrail.PICDatePlan = Date.Now
                cAuditTrail.PagePlan = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Optimize.aspx"
                cAuditTrail.DescriptionPlan = "Optimize " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " with status " & rdbOptimizeType.SelectedValue & " for " & txtOptimizeHour.Text & " hour"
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

End Class