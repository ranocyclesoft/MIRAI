Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ProcessCostAcc_Detail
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
                            If String.IsNullOrEmpty(Session("ProcessCostAccDetail.Code")) Then
                                Response.Redirect("ProcessCostAcc_View.aspx")
                            End If
                            Dim PkId As String = Session("ProcessCostAccDetail.Code")

                            Dim cProcessCostAcc As New clsFinCon
                            cProcessCostAcc.Pk_MsProcessCostAcc = PkId
                            If cProcessCostAcc.RetrieveProcessCostAccBypk(strErrorMessage) Then
                                txtProcessCostAccCode.Text = cProcessCostAcc.ProcessCostAccCode
                                txtProcessCostAccName.Text = cProcessCostAcc.ProcessCostAccName
                                hfCOACode.Value = cProcessCostAcc.Fk_MsCOAProcessCostAcc
                                txtCOACode.Text = cProcessCostAcc.ProcessCostAccCOACode
                                txtCOAName.Text = cProcessCostAcc.ProcessCostAccCOAName
                                txtValue.Text = FormatNumber(cProcessCostAcc.ProcessCostAccValue, 0)
                                txtDateStart.Text = cProcessCostAcc.ProcessCostAccDateStart.ToString("dd-MMM-yyyy")
                                txtDateEnd.Text = cProcessCostAcc.ProcessCostAccDateEnd.ToString("dd-MMM-yyyy")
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
        Response.Redirect("ProcessCostAcc_View.aspx")
    End Sub
End Class