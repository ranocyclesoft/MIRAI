Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Salesman_Detail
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
                            If String.IsNullOrEmpty(Session("MsSalesman_Detail.Pk")) Then
                                Response.Redirect("Salesman_View.aspx")
                            End If
                            Dim PkId As String = Session("MsSalesman_Detail.Pk")

                            Dim cSales As New clsSales
                            cSales.PkSales = PkId
                            If cSales.RetrieveSalesmanSearchByPK(dsData, strErrorMessage) Then
                                txtSalesCode.Text = cSales.SalesmanCode
                                txtSalesName.Text = cSales.SalesmanName
                                txtEmployee.Text = cSales.EmployeeName
                                hfEmployee.Value = cSales.FkEmployeeSalesman
                                If RdbType.SelectedValue = "Internal" Then
                                    trEmployee.Visible = True
                                Else
                                    RdbType.SelectedValue = "Eksternal"
                                    trEmployee.Visible = False
                                End If
                                txtDescription.Text = cSales.DescriptionSalesman.Replace("[newline]", Environment.NewLine)
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsSales
                            cAuditTrail.PICBySalesman = Session("UserPK")
                            cAuditTrail.PICDateSalesman = Date.Now
                            cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionSalesman = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailSalesman(strErrorMessage) Then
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
        Response.Redirect("Salesman_View.aspx")
    End Sub
End Class