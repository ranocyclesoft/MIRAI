Imports System.IO
Imports ClsMaxfoss
Public Class Machine_Delete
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
                            If String.IsNullOrEmpty(Session("MachineDelete.Code").ToString) Then
                                Response.Redirect("Machine_View.aspx")
                            End If
                            Dim PkId As String = Session("MachineDelete.Code")

                            Dim cMachine As New ClsPPIC
                            cMachine.Pk_MsMachine = PkId
                            If cMachine.RetrieveMachineBypk(strErrorMessage) Then
                                lblMachineCode.Text = cMachine.MachineCode
                                hfMachineName.Value = cMachine.Fk_TrAssetRegistrationMachine
                                lblMachineName.Text = cMachine.MachineName
                                hfPlant.Value = cMachine.Fk_MsPlantMachine
                                lblPlant.Text = cMachine.PlantMachine
                                lblYearPurchase.Text = cMachine.YearPurchase
                                lblMachineType.Text = cMachine.MachineType
                                lblMachineStatus.Text = cMachine.MachineStatus
                                lblMachineStatus.Text = cMachine.MachineStatus
                                lblLocation.Text = cMachine.AreaMachine
                                hfDepartment.Value = cMachine.Fk_MsDepartmentMachine
                                lblDepartment.Text = cMachine.DepartmentMachine
                                hfChamber.Value = cMachine.Fk_MsChamberMachine
                                lblChamber.Text = cMachine.ChamberNameMachine
                                txtMachineLength.Text = cMachine.MachineLength
                                txtMachineWidth.Text = cMachine.MachineWidth
                                lblUomDimension.Text = cMachine.UomMachineDimension
                                txtDescription.Text = cMachine.MachineDescription.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByMachine = Session("UserPK")
                            cAuditTrail.PICDateMachine = Date.Now
                            cAuditTrail.PageMachine = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionMachine = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMachine(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cMachine As New ClsPPIC
            cMachine.Pk_MsMachine = Session("MachineDelete.Code")
            cMachine.PICByMachine = Session("UserPK")
            cMachine.PICDateMachine = Date.Now
            If cMachine.RemoveMachine(strErrorMessage) Then
                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeMachine = "Delete"
                cAuditTrail.PICByMachine = Session("UserPK")
                cAuditTrail.PICDateMachine = Date.Now
                cAuditTrail.PageMachine = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionMachine = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cMachine.MachineCode
                If Not cAuditTrail.CreateActionTrailMachine(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Machine_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Machine_View.aspx")
    End Sub
End Class