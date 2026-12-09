Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class OverHeadCost_Detail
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
                            If String.IsNullOrEmpty(Session("OverHeadDetail.Code")) Then
                                Response.Redirect("OverHeadCost_View.aspx")
                            End If
                            Dim PkId As String = Session("OverHeadDetail.Code")

                            Dim cOverHead As New clsFinCon
                            cOverHead.PkOverHeadCost = PkId
                            If cOverHead.RetrieveOverHeadbypk(strErrorMessage) Then
                                txtOHCode.Text = cOverHead.OHCode
                                txtOHDate.Text = cOverHead.OHDate.ToString("dd-MMM-yyyy")
                                hfDept.Value = cOverHead.FkDeptOH
                                txtDepartment.Text = cOverHead.DeptOH
                                hfCOA.Value = cOverHead.FkCOAOH
                                txtCOA.Text = cOverHead.COACodeOH
                                txtAmount.Text = FormatNumber(cOverHead.OHAmount, 2)
                                txtDescription.Text = cOverHead.DescHeaderOH.Replace("[newline]", Environment.NewLine)
                                txtOHtype.Text = cOverHead.OHType


                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByOH = Session("UserPK")
                            cAuditTrail.PICDateOH = Date.Now
                            cAuditTrail.PageOH = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionOH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailOverHead(strErrorMessage) Then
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
        Response.Redirect("OverHeadCost_View.aspx")
    End Sub

End Class