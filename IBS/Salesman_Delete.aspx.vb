Imports System.IO
Imports ClsMaxfoss
Public Class Salesman_Delete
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
                            If String.IsNullOrEmpty(Session("MsSalesman_Delete.Pk").ToString) Then
                                Response.Redirect("Salesman_View.aspx")
                            End If
                            Dim PkId As String = Session("MsSalesman_Delete.Pk")

                            Dim cSales As New ClsSales
                            cSales.PkSales = PkId
                            If cSales.RetrieveSalesmanSearchByPK(dsData, strErrorMessage) Then
                                txtSalesCode.Text = cSales.SalesmanCode
                                txtSalesName.Text = cSales.SalesmanName
                                txtDescription.Text = cSales.DescriptionSalesman.Replace("[newline]", Environment.NewLine)
                                hfEmployee.Value = cSales.FkEmployeeSalesman
                                txtEmployee.Text = cSales.EmployeeName
                                If RdbType.SelectedValue = "Internal" Then
                                    trEmployee.Visible = True
                                Else
                                    RdbType.SelectedValue = "Eksternal"
                                    trEmployee.Visible = False
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsSales
                            cAuditTrail.PICBySalesman = Session("UserPK")
                            cAuditTrail.PICDateSalesman = Date.Now
                            cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cSales As New ClsSales
            cSales.PkSales = Session("MsSalesman_Delete.Pk")
            cSales.PICBySalesman = Session("UserPK")
            cSales.PICDateSalesman = Date.Now
            If cSales.RemoveSalesman(strErrorMessage) Then
                Dim cAuditTrail As New ClsSales
                cAuditTrail.TypeSalesman = "Delete"
                cAuditTrail.PICBySalesman = Session("UserPK")
                cAuditTrail.PICDateSalesman = Date.Now
                cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionSalesman = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSalesCode.Text
                If Not cAuditTrail.CreateActionTrailSalesman(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("salesman_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Salesman_View.aspx")
    End Sub
End Class