Imports System.IO
Imports ClsMaxfoss
Public Class ProcessCost_Delete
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
                            If String.IsNullOrEmpty(Session("ProcessCostDelete.Code").ToString) Then
                                Response.Redirect("ProcessCost_View.aspx")
                            End If
                            Dim PkId As String = Session("ProcessCostDelete.Code")

                            Dim cProcessCost As New clsFinCon
                            cProcessCost.Pk_MsProcessCost = PkId
                            If cProcessCost.RetrieveProcessCostBypk(strErrorMessage) Then
                                txtProcessCostCode.Text = cProcessCost.ProcessCostCode
                                txtProcessCostName.Text = cProcessCost.ProcessCostName
                                txtValue.Text = FormatNumber(cProcessCost.ProcessCostValue, 0)
                                txtDateStart.Text = cProcessCost.ProcessCostDateStart.ToString("dd-MMM-yyyy")
                                txtDateEnd.Text = cProcessCost.ProcessCostDateEnd.ToString("dd-MMM-yyyy")

                                'If cProcessCost.DescriptionPackaging.ToString <> Nothing Then
                                '    txtDescriptionPackaging.Text = cProcessCost.DescriptionPackaging.Replace("[newline]", Environment.NewLine)
                                'End If      

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByProcessCost = Session("UserPK")
                            cAuditTrail.PICDateProcessCost = Date.Now
                            cAuditTrail.PageProcessCost = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionProcessCost = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailProcessCost(strErrorMessage) Then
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
            Dim cProcessCost As New clsFinCon
            cProcessCost.Pk_MsProcessCost = Session("ProcessCostDelete.Code")
            cProcessCost.PICByProcessCost = Session("UserPK")
            cProcessCost.PICDateProcessCost = Date.Now
            'If cProcessCost.CheckPackaging(strErrorMessage) Then
            If cProcessCost.RemoveProcessCost(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeProcessCost = "Delete"
                cAuditTrail.PICByProcessCost = Session("UserPK")
                cAuditTrail.PICDateProcessCost = Date.Now
                cAuditTrail.PageProcessCost = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionProcessCost = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtProcessCostCode.Text
                If Not cAuditTrail.CreateActionTrailProcessCost(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ProcessCost_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ProcessCost_View.aspx")
    End Sub
End Class