Imports System.IO
Imports ClsMaxfoss
Public Class ProcessCost_Edit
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

                            If String.IsNullOrEmpty(Session("ProcessCostEdit.Code").ToString) Then
                                Response.Redirect("ProcessCost_View.aspx")
                            End If
                            Dim PkId As String = Session("ProcessCostEdit.Code")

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
                            cAuditTrail.PICByProcessCost = Session("UserPK")
                            cAuditTrail.PICDateProcessCost = Date.Now
                            cAuditTrail.PageProcessCost = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ProcessCost_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtProcessCostCode.Text) Then
                strErrorMessage += "Process Cost Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtProcessCostName.Text) Then
                strErrorMessage += "Process Cost Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtValue.Text) Then
                strErrorMessage += "Value Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateStart.Text) Then
                strErrorMessage += "Date Start Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateEnd.Text) Then
                strErrorMessage += "Date End Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cProcessCost As New clsFinCon
            cProcessCost.Pk_MsProcessCost = Session("ProcessCostEdit.Code")
            cProcessCost.ProcessCostName = txtProcessCostName.Text
            cProcessCost.ProcessCostValue = FormatNumber(txtValue.Text, 0)
            cProcessCost.ProcessCostDateStart = txtDateStart.Text
            cProcessCost.ProcessCostDateEnd = txtDateEnd.Text
            cProcessCost.PICByProcessCost = Session("UserPK")
            cProcessCost.PICDateProcessCost = Date.Now
            If cProcessCost.EditProcessCost(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeProcessCost = "Edit"
                cAuditTrail.PICByProcessCost = Session("UserPK")
                cAuditTrail.PICDateProcessCost = Date.Now
                cAuditTrail.PageProcessCost = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionProcessCost = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtProcessCostCode.Text
                If Not cAuditTrail.CreateActionTrailProcessCost(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("ProcessCost_View.aspx")
                    Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub txtValue_TextChanged(sender As Object, e As EventArgs) Handles txtValue.TextChanged
        txtValue.Text = FormatNumber(txtValue.Text, 2)
    End Sub
End Class