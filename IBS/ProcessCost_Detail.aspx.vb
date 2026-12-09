Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ProcessCost_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("ProcessCostDetail.Code")) Then
                                Response.Redirect("ProcessCost_View.aspx")
                            End If
                            Dim PkId As String = Session("ProcessCostDetail.Code")

                            Dim cProcessCost As New clsFinCon
                            cProcessCost.Pk_MsProcessCost = PkId
                            If cProcessCost.RetrieveProcessCostBypk(strErrorMessage) Then
                                txtProcessCostCode.Text = cProcessCost.ProcessCostCode
                                txtProcessCostName.Text = cProcessCost.ProcessCostName
                                txtValue.Text = FormatNumber(cProcessCost.ProcessCostValue, 0)
                                txtDateStart.Text = cProcessCost.ProcessCostDateStart.ToString("dd-MMM-yyyy")
                                txtDateEnd.Text = cProcessCost.ProcessCostDateEnd.ToString("dd-MMM-yyyy")


                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByProcessCostAcc = Session("UserPK")
                            cAuditTrail.PICDateProcessCostAcc = Date.Now
                            cAuditTrail.PageProcessCostAcc = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("ProcessCost_View.aspx")
    End Sub
End Class