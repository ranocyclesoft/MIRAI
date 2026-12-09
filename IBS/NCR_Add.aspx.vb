Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class NCR_Add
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

                            hfDepartmentFrom.Value = Session("PkDepartment")
                            txtDepartmentfrom.Text = Session("Department")

                            RootCause.Visible = False
                            Corrective.Visible = False

                            'btnBrowseDepartmentFrom.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartmentFrom.ClientID & "','" & txtDepartmentFrom.ClientID & "')")
                            'txtDepartmentFrom.Attributes.Add("readonly", "readonly")

                            btnBrowseDepartmentTo.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartmentTo.ClientID & "','" & txtDepartmentTo.ClientID & "')")
                            txtDepartmentTo.Attributes.Add("readonly", "readonly")


                            'txtdateroot.Text = Date.Now.ToString("dd-MMM-yyyy")
                            'txtdateaction.Text = Date.Now.ToString("dd-MMM-yyyy")

                            Dim cAuditTrail As New ClsIncompatibility
                            cAuditTrail.PICByIncom = Session("UserPK")
                            cAuditTrail.PICDateIncom = Date.Now
                            cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter
            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtCode.Text) Then
            '    strErrorMessage += "Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtDateIncom.Text) Then
                strErrorMessage += "Date Must Be Selected.<br />"
            End If

            'If String.IsNullOrEmpty(txtDepartmentFrom.Text) Then
            '    strErrorMessage += "Department From Must Be Selected.<br />"
            'End If

            If String.IsNullOrEmpty(txtDepartmentTo.Text) Then
                strErrorMessage += "Department To Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtDesc.Text) Then
                strErrorMessage += "Description Must Be Filled In.<br />"
            End If

            'If String.IsNullOrEmpty(txtRoot.Text) Then
            '    strErrorMessage += "Root Cause Be Filled In.<br />"
            'End If
            'If String.IsNullOrEmpty(txtCorective.Text) Then
            '    strErrorMessage += "Corective Must Be Filled In.<br />"
            'End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strSalt As String = Guid.NewGuid.ToString()

            Dim strCode As String
            cCounter.ModuleCounter = "NCR"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cNCR As New ClsIncompatibility
            cNCR.CodeIncom = strCode
            cNCR.DateIncom = CDate(txtDateIncom.Text)
            cNCR.DepartmentIncom = hfDepartmentFrom.Value
            cNCR.DepartmentToIncom = hfDepartmentTo.Value
            cNCR.DescCon = txtDesc.Text
            'cNCR.RootIncom = txtRoot.Text
            'cNCR.DateRoot = txtdateroot.Text
            'cNCR.CorectiveIncom = txtCorective.Text
            'cNCR.DateAction = txtdateaction.Text
            cNCR.PICByIncom = Session("UserPK")
            cNCR.PICDateIncom = Date.Now
            'If cNCR.CheckIncom(strErrorMessage) Then
            '    If cNCR.ResultIncom = 0 Then
            If cNCR.CreateIncom(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'NCR' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsIncompatibility
                cAuditTrail.TypeIncom = "Create New"
                cAuditTrail.PICByIncom = Session("UserPK")
                cAuditTrail.PICDateIncom = Date.Now
                cAuditTrail.PageIncom = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionIncom = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailIncom(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("NCR_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
                    End If
            '    Else
            '        Throw New Exception("NCR Code Already Exist. Please Insert Different NCR Code.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class