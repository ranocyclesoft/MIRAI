Imports System.IO
Imports ClsMaxfoss
Public Class Salesman_Edit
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

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeSalesman('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("MsSalesman_Edit.Pk").ToString) Then
                                Response.Redirect("Salesman_View.aspx")

                            End If
                            Dim PkId As String = Session("MsSalesman_Edit.Pk")

                            Dim cSales As New clsSales
                            cSales.PkSales = PkId
                            If cSales.RetrieveSalesmanSearchByPK(dsData, strErrorMessage) Then
                                txtSalesCode.Text = cSales.SalesmanCode
                                txtSalesName.Text = cSales.SalesmanName
                                txtDescription.Text = cSales.DescriptionSalesman.Replace("[newline]", Environment.NewLine)
                                txtEmployee.Text = cSales.EmployeeName
                                hfEmployee.Value = cSales.FkEmployeeSalesman
                                If RdbType.SelectedValue = "Internal" Then
                                    trEmployee.Visible = True
                                Else
                                    RdbType.SelectedValue = "Eksternal"
                                    trEmployee.Visible = False
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsSales
                            cAuditTrail.PICBySalesman = Session("UserPK")
                            cAuditTrail.PICDateSalesman = Date.Now
                            cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Salesman_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSalesCode.Text) Then
                strErrorMessage += "Sales Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSalesName.Text) Then
                strErrorMessage += "Sales Name Must Be Filled In.<br />"
            End If
            If RdbType.SelectedValue = "Internal" Then
                If String.IsNullOrEmpty(txtEmployee.Text) Then
                    strErrorMessage += "Employee Must Be Selected.<br />"
                End If
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSales As New clsSales
            cSales.PkSales = Session("MsSalesman_Edit.Pk")
            cSales.SalesmanName = txtSalesName.Text
            cSales.SalesmanCode = txtSalesCode.Text
            cSales.FkEmployeeSalesman = hfEmployee.Value
            cSales.DescriptionSalesman = txtDescription.Text
            cSales.PICBySalesman = Session("UserPK")
            cSales.PICDateSalesman = Date.Now
            If cSales.EditSalesman(strErrorMessage) Then
                Dim cAuditTrail As New clsSales
                cAuditTrail.TypeSalesman = "Edit"
                cAuditTrail.PICBySalesman = Session("UserPK")
                cAuditTrail.PICDateSalesman = Date.Now
                cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionSalesman = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSalesCode.Text
                If Not cAuditTrail.CreateActionTrailSalesman(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Salesman_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Public Sub CheckType1()
        If RdbType.SelectedValue = "Internal" Then
            trEmployee.Visible = True
        Else
            trEmployee.Visible = False
            txtEmployee.Text = ""
            hfEmployee.Value = "0"
        End If
    End Sub

    Protected Sub RdbType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles RdbType.SelectedIndexChanged
        CheckType1()
    End Sub
End Class