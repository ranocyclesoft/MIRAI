Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class Department_Edit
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
                            btnBrowseCOA.Attributes.Add("onclick", "javascript:return OpenPopupCOAPlant('" & hfCOA.ClientID & "','" & txtcoa.ClientID & "')")
                            txtcoa.Attributes.Add("readonly", "readonly")

                            'btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployee('" & hfName.ClientID & "','" & txtnamecontact.ClientID & "')")
                            'txtnamecontact.Attributes.Add("readonly", "readonly")

                            'BindddlShift()

                            If String.IsNullOrEmpty(Session("DepartmentEdit.Pk").ToString) Then
                                Response.Redirect("Department_View.aspx")
                            End If

                            Dim PkId As String = Session("DepartmentEdit.Pk")

                            Dim cBranch As New clsFinCon
                            cBranch.PkDepartment = PkId
                            If cBranch.RetrieveDepartmentViewXLS(dsData, strErrorMessage) Then
                                txtCode.Text = cBranch.DepartmentCode
                                txtName.Text = cBranch.DepartmentName
                                txtdivisi.Text = cBranch.Division
                                txtcoa.Text = cBranch.COADepartment
                                hfCOA.Value = cBranch.FkCoaDepartment
                                If cBranch.DescriptionDepartment.ToString <> Nothing Then
                                    txtDescription.Text = cBranch.DescriptionDepartment.Replace("[newline]", Environment.NewLine)
                                End If

                                Dim cAuditTrail As New clsFinCon
                                cAuditTrail.PICByDepartment = Session("UserPK")
                                cAuditTrail.PICDateDepartment = Date.Now
                                cAuditTrail.PageDepartment = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                                cAuditTrail.DescriptionDepartment = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailDepartment(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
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

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Department Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtdivisi.Text) Then
                strErrorMessage += "Divison Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Department Name Must Be Filled In.<br />"
            End If
            'If String.IsNullOrEmpty(ddlShift.SelectedValue) Then
            '    strErrorMessage += "Type Shift Must Be Selected. <br />"
            'End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New clsFinCon
            cBranch.PkDepartment = Session("DepartmentEdit.Pk")
            cBranch.DepartmentCode = txtCode.Text
            cBranch.DepartmentName = txtName.Text
            cBranch.Division = txtdivisi.Text
            cBranch.FkCoaDepartment = hfCOA.Value
            cBranch.DescriptionDepartment = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cBranch.PICByDepartment = Session("UserPK")
            cBranch.PICDateDepartment = Date.Now
            'cBranch.FkBank = hfBank.Value
            'cBranch.FkEmployee = hfName.Value
            'If cBranch.CheckBranch(strErrorMessage) Then
            '    If cBranch.Result = 0 Then
            If cBranch.EditDepartment(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeDepartment = "Edit"
                cAuditTrail.PICByDepartment = Session("UserPK")
                cAuditTrail.PICDateDepartment = Date.Now
                cAuditTrail.PageDepartment = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionDepartment = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailDepartment(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("Department_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    End If
            'End If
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
End Class