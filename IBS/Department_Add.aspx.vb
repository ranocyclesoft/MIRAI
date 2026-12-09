Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient

Public Class Department_Add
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

                            'btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtcoa.ClientID & "')")
                            'txtcoa.Attributes.Add("readonly", "readonly")

                            btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            ' BindddlShift()


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByDepartment = Session("UserPK")
                            cAuditTrail.PICDateDepartment = Date.Now
                            cAuditTrail.PageDepartment = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionDepartment = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailDepartment(strErrorMessage) Then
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
        Response.Redirect("Department_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Department Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Department Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtdivisi.Text) Then
                strErrorMessage += "Division Must Be Filled In. <br />"
            End If
            'If String.IsNullOrEmpty(txtcoa.Text) Then
            '    strErrorMessage += "COA Must Be Selected.<br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New clsFinCon
            cBranch.DepartmentCode = txtCode.Text
            cBranch.DepartmentName = txtName.Text
            cBranch.Division = txtdivisi.Text
            cBranch.FkCoaDepartment = hfCOA.Value
            cBranch.DescriptionDepartment = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cBranch.PICByDepartment = Session("UserPK")
            cBranch.PICDateDepartment = Date.Now
            If cBranch.CheckDepartment(strErrorMessage) Then
                If cBranch.ResultDepartment = 0 Then
                    If cBranch.CreateDepartment(strErrorMessage) Then
                        Dim cAuditTrail As New clsFinCon
                        cAuditTrail.TypeDepartment = "Create New"
                        cAuditTrail.PICByDepartment = Session("UserPK")
                        cAuditTrail.PICDateDepartment = Date.Now
                        cAuditTrail.PageDepartment = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                        cAuditTrail.DescriptionDepartment = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateActionTrailDepartment(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If

                        Response.Redirect("Department_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                Else
                    Throw New Exception("Department Code Already Exist. Please Insert Different Branch Code.")
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    'Sub BindddlShift()

    '    Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

    '    Dim SDA As SqlDataAdapter = New SqlDataAdapter("SELECT mp.Pk_MsWorkShift, mp.ShiftCode FROM Ms_WorkShift AS mp WHERE mp.isActive = 1 ORDER BY mp.ShiftCode ", ConnectionString)

    '    Dim DT As New DataTable

    '    SDA.Fill(DT)

    '    ddlShift.Items.Clear()

    '    ddlShift.DataSource = DT
    '    ddlShift.DataTextField = "ShiftCode"
    '    ddlShift.DataValueField = "Pk_MsWorkShift"
    '    ddlShift.DataBind()
    '    ddlShift.Items.Insert(0, New ListItem("...", 0))

    'End Sub
    'Private Sub GetShift()

    '    Try
    '        Dim conGetDept As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
    '        Dim cmdGetDept As New SqlCommand("EXEC GetShift", conGetDept)
    '        Dim sdaGetDept As New SqlDataAdapter(cmdGetDept)
    '        Dim dtGetDept As New DataTable()
    '        sdaGetDept.Fill(dtGetDept)
    '        ddDepartment.DataSource = dtGetDept
    '        ddDepartment.DataTextField = "ShiftType"
    '        ddDepartment.DataValueField = "Pk_MsWorkShift"
    '        ddDepartment.DataBind()
    '        ddDepartment.Items.Insert(0, New ListItem(" ", "0"))
    '        ddDepartment.SelectedIndex = 0
    '        conGetDept.Close()

    '    Catch ex As Exception
    '        cvErrorMessage.IsValid = False
    '        cvErrorMessage.ErrorMessage = ex.Message
    '    End Try

    'End Sub
End Class