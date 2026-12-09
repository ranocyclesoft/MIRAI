Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Partial Public Class ProcessCostAcc_New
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

                            btnBrowseCOACode.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOACode.ClientID & "','" & txtCOACode.ClientID & "','" & txtCOAName.ClientID & "')")
                            txtCOACode.Attributes.Add("readonly", "readonly")
                            txtCOAName.Attributes.Add("readonly", "readonly")

                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByProcessCostAcc = Session("UserPK")
                            cAuditTrail.PICDateProcessCostAcc = Date.Now
                            cAuditTrail.PageProcessCostAcc = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ProcessCostAcc_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            'If String.IsNullOrEmpty(lblPackagingCode.Text) Then
            '    strErrorMessage += "Packaging Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtProcessCostAccCode.Text) Then
                strErrorMessage += "Process Cost Acc Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtProcessCostAccName.Text) Then
                strErrorMessage += "Process Cost Acc Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfCOACode.Value) Then
                strErrorMessage += "COA Must Be Filled In.<br />"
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

            'If String.IsNullOrEmpty(txtWarehouse.Text) Then
            '    strErrorMessage += "Warehouse Must Be Selected.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim cProcessCostAcc As New clsFinCon
            cProcessCostAcc.ProcessCostAccCode = txtProcessCostAccCode.Text
            cProcessCostAcc.ProcessCostAccName = txtProcessCostAccName.Text
            cProcessCostAcc.Fk_MsCOAProcessCostAcc = hfCOACode.Value
            cProcessCostAcc.ProcessCostAccValue = FormatNumber(txtValue.Text, 0)
            cProcessCostAcc.ProcessCostAccDateStart = txtDateStart.Text
            cProcessCostAcc.ProcessCostAccDateEnd = txtDateEnd.Text
            cProcessCostAcc.PICByProcessCostAcc = Session("UserPK")
            cProcessCostAcc.PICDateProcessCostAcc = Date.Now
            If cProcessCostAcc.CheckProcessCostAcc(strErrorMessage) Then
                If cProcessCostAcc.ResultProcessCostAcc = 0 Then
                    If cProcessCostAcc.CreateProcessCostAcc(strErrorMessage) Then
                        Dim cAuditTrail As New clsFinCon
                        cAuditTrail.TypeProcessCostAcc = "Create New"
                        cAuditTrail.PICByProcessCostAcc = Session("UserPK")
                        cAuditTrail.PICDateProcessCostAcc = Date.Now
                        cAuditTrail.PageProcessCostAcc = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionProcessCostAcc = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtProcessCostAccCode.Text
                        If Not cAuditTrail.CreateActionTrailProcessCostAcc(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("ProcessCostAcc_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Process Cost Accounting Code Already Exist. Please Insert Different Process Cost Accounting Code.")
                End If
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

    Protected Sub txtCOACode_TextChanged(sender As Object, e As EventArgs) Handles txtCOACode.TextChanged
        Dim dsCOA As New DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCOACode.Value
        If cCOA.RetrieveCOAViewXLS(dsCOA, strErrorMessage) Then
            txtCOAName.Text = cCOA.COAName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class