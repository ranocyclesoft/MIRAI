Imports System.IO
Imports ClsMaxfoss

Public Class Salesman_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseEmployee.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeSalesman('" & hfEmployee.ClientID & "','" & txtEmployee.ClientID & "')")
                            txtEmployee.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New ClsSales
                            cAuditTrail.PICBySalesman = Session("SalesmankPK")
                            cAuditTrail.PICDateSalesman = Date.Now
                            cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSalesmanName.Text) Then
                strErrorMessage += "Sales Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSalesmanCode.Text) Then
                strErrorMessage += "Sales Code Must Be Filled In.<br />"

            End If
            If RdbType.SelectedValue = "Internal" Then
                If String.IsNullOrEmpty(txtEmployee.Text) Then
                    strErrorMessage += "Employee Must Be Selected.<br />"
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cSalesman As New ClsSales
            cSalesman.SalesmanCode = txtSalesmanCode.Text
            cSalesman.SalesmanType = RdbType.SelectedValue
            cSalesman.FkEmployeeSalesman = hfEmployee.Value
            cSalesman.SalesmanName = txtSalesmanName.Text
            cSalesman.DescriptionSalesman = txtDescription.Text
            cSalesman.PICBySalesman = Session("UserPK")
            cSalesman.PICDateSalesman = Date.Now
            If cSalesman.CheckSalesman(strErrorMessage) Then
                If cSalesman.ResultSalesman = 0 Then
                    If cSalesman.CreateSalesman(strErrorMessage) Then
                        Dim cAuditTrail As New clsSales
                        cAuditTrail.TypeSalesman = "Create New"
                        cAuditTrail.PICBySalesman = Session("UserPK")
                        cAuditTrail.PICDateSalesman = Date.Now
                        cAuditTrail.PageSalesman = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionSalesman = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSalesmanCode.Text
                        If Not cAuditTrail.CreateActionTrailSalesman(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Salesman_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Sales Code Already Exist. Please Insert Different Sales Code.")
                End If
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