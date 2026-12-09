Imports System.IO
Imports ClsMaxfoss
Public Class ProcessCostAcc_Delete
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
                            If String.IsNullOrEmpty(Session("ProcessCostAccDelete.Code").ToString) Then
                                Response.Redirect("ProcessCostAcc_View.aspx")
                            End If
                            Dim PkId As String = Session("ProcessCostAccDelete.Code")

                            Dim cProcessCostAccAcc As New clsFinCon
                            cProcessCostAccAcc.Pk_MsProcessCostAcc = PkId
                            If cProcessCostAccAcc.RetrieveProcessCostAccBypk(strErrorMessage) Then
                                txtProcessCostAccCode.Text = cProcessCostAccAcc.ProcessCostAccCode
                                txtProcessCostAccName.Text = cProcessCostAccAcc.ProcessCostAccName
                                hfCOACode.Value = cProcessCostAccAcc.Fk_MsCOAProcessCostAcc
                                txtCOACode.Text = cProcessCostAccAcc.ProcessCostAccCOACode
                                txtCOAName.Text = cProcessCostAccAcc.ProcessCostAccCOAName
                                txtValue.Text = FormatNumber(cProcessCostAccAcc.ProcessCostAccValue, 0)
                                txtDateStart.Text = cProcessCostAccAcc.ProcessCostAccDateStart.ToString("dd-MMM-yyyy")
                                txtDateEnd.Text = cProcessCostAccAcc.ProcessCostAccDateEnd.ToString("dd-MMM-yyyy")
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByProcessCostAcc = Session("UserPK")
                            cAuditTrail.PICDateProcessCostAcc = Date.Now
                            cAuditTrail.PageProcessCostAcc = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionProcessCostAcc = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailProcessCostAcc(strErrorMessage) Then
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
            Dim cProcessCostAcc As New clsFinCon
            cProcessCostAcc.Pk_MsProcessCostAcc = Session("ProcessCostAccDelete.Code")
            cProcessCostAcc.PICByProcessCostAcc = Session("UserPK")
            cProcessCostAcc.PICDateProcessCostAcc = Date.Now
            'If cProcessCostAcc.CheckPackaging(strErrorMessage) Then
            If cProcessCostAcc.RemoveProcessCostAcc(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeProcessCostAcc = "Delete"
                cAuditTrail.PICByProcessCostAcc = Session("UserPK")
                cAuditTrail.PICDateProcessCostAcc = Date.Now
                cAuditTrail.PageProcessCostAcc = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionProcessCostAcc = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtProcessCostAccCode.Text
                If Not cAuditTrail.CreateActionTrailProcessCostAcc(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ProcessCostAcc_View.aspx")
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
        Response.Redirect("ProcessCostAcc_View.aspx")
    End Sub
End Class