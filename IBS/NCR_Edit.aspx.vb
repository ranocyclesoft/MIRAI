Imports System.IO
Imports ClsMaxfoss

Public Class NCR_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            hfDepartmentFrom.Value = Session("PkDepartment")
                            txtDepartmentfrom.Text = Session("Department")

                            RootCause.Visible = False
                            Corrective.Visible = False

                            'btnBrowseDepartment.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDepartment.ClientID & "')")
                            'txtDepartment.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartmentTo.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartmentTo.ClientID & "','" & txtDepartmentTo.ClientID & "')")
                            txtDepartmentTo.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("IncompatibilityEdit.Pk").ToString) Then
                                Response.Redirect("Incompatibility_View.aspx")
                            End If
                            Dim PkId As String = Session("IncompatibilityEdit.Pk")


                            Dim cNCR As New ClsIncompatibility
                            cNCR.PkIncom = PkId
                            If cNCR.RetrieveIncoms(strErrorMessage) Then
                                txtCode.Text = cNCR.CodeIncom
                                txtDateIncom.Text = cNCR.DateIncom.ToString("dd-MMM-yyyy")
                                hfDepartmentFrom.Value = cNCR.DepartmentIncom
                                txtDepartmentfrom.Text = cNCR.DepartmentIncompa
                                hfDepartmentTo.Value = cNCR.DepartmentToIncom
                                txtDepartmentTo.Text = cNCR.DepartmentToIncompa
                                txtDesc.Text = cNCR.DescCon
                                'txtRoot.Text = cNCR.RootIncom
                                'txtdateroot.Text = cNCR.DateRoot
                                'txtCorective.Text = cNCR.CorectiveIncom
                                'txtdateaction.Text = cNCR.DateAction
                            Else
                                Throw New Exception(strErrorMessage)
                            End If


                            'If txtCorective.Text = "" Then
                            '    txtCode.Enabled = True
                            '    txtDepartment.Enabled = True
                            '    txtDepartmentTo.Enabled = True
                            '    txtDesc.Enabled = True
                            '    txtRoot.Enabled = True
                            'Else
                            '    txtCode.Enabled = False
                            '    txtDepartment.Enabled = False
                            '    txtDepartmentTo.Enabled = False
                            '    txtDesc.Enabled = False
                            '    txtRoot.Enabled = False
                            'End If

                            Dim cAuditTrail As New ClsIncompatibility
                            cAuditTrail.PICByIncom = Session("UserPK")
                            cAuditTrail.PICDateIncom = Date.Now
                            cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionIncom = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailIncom(strErrorMessage) Then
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
        Response.Redirect("NCR_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Dim datTimeCause As DateTime
        Dim datTime As DateTime
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateIncom.Text) Then
                strErrorMessage += "Date Must Be Selected.<br />"
            End If

            'If String.IsNullOrEmpty(txtDepartment.Text) Then
            '    strErrorMessage += "Department From Must Be Filled In.<br />"
            'End If

            If String.IsNullOrEmpty(txtDepartmentTo.Text) Then
                strErrorMessage += "Department To Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtDesc.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If

            'If String.IsNullOrEmpty(txtRoot.Text) Then
            '    strErrorMessage += "Root Cause Be Filled In.<br />"

            'ElseIf String.IsNullOrEmpty(txtCorective.Text) Then
            '    strErrorMessage += "Corective Must Be Filled In.<br />"
            'End If

            'If cbDone.Checked = False Then
            '    strErrorMessage += "NCR Done Must Be Checked.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            datTimeCause = CDate(txtDateIncom.Text)
            datTime = CDate(txtDateIncom.Text)

            Dim strSalt As String = Guid.NewGuid.ToString()

            Dim cNCR As New ClsIncompatibility
            cNCR.PkIncom = Session("IncompatibilityEdit.Pk")
            cNCR.CodeIncom = txtCode.Text
            cNCR.DateIncom = CDate(txtDateIncom.Text)
            cNCR.DepartmentIncom = hfDepartmentFrom.Value
            cNCR.DepartmentToIncom = hfDepartmentTo.Value
            cNCR.DescCon = txtDesc.Text
            'cNCR.RootIncom = txtRoot.Text
            'cNCR.DateRoot = txtdateroot.Text
            'cNCR.CorectiveIncom = txtCorective.Text
            'cNCR.DateAction = txtdateaction.Text
            cNCR.Status = CheckBox1.Checked
            cNCR.PICByIncom = Session("UserPK")
            cNCR.PICDateIncom = Date.Now
            'If cArea.CheckIncom(strErrorMessage) Then
            '    If cArea.ResultIncom = 0 Then
            If cNCR.EditIncom(strErrorMessage) Then
                Dim cAuditTrail As New ClsIncompatibility
                cAuditTrail.TypeIncom = "Edit"
                cAuditTrail.PICByIncom = Session("UserPK")
                cAuditTrail.PICDateIncom = Date.Now
                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionIncom = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailIncom(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("NCR_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            'Throw New Exception("Incompatibility Code Already Exist. Please Insert Different Incompatibility Code.")
            '    End If
            'Else
            'Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class