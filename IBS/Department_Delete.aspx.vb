Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class Department_Delete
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

                            ' BindddlShift()

                            If String.IsNullOrEmpty(Session("DepartmentDelete.Pk").ToString) Then
                                Response.Redirect("Department_View.aspx")
                            End If
                            Dim PkId As String = Session("DepartmentDelete.Pk")

                            Dim cBranch As New clsFinCon
                            cBranch.PkDepartment = PkId
                            If cBranch.RetrieveDepartmentViewXLS(dsData, strErrorMessage) Then
                                txtCode.Text = cBranch.DepartmentCode
                                txtName.Text = cBranch.DepartmentName
                                txtdivisi.Text = cBranch.Division
                                txtcoa.Text = cBranch.COADepartment
                                If cBranch.DescriptionDepartment.ToString <> Nothing Then
                                    txtDescription.Text = cBranch.DescriptionDepartment.Replace("[newline]", Environment.NewLine)
                                End If

                                Dim cAuditTrail As New clsFinCon
                                cAuditTrail.PICByDepartment = Session("UserPK")
                                cAuditTrail.PICDateDepartment = Date.Now
                                cAuditTrail.PageDepartment = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cBranch As New clsFinCon
            cBranch.PkDepartment = Session("DepartmentDelete.Pk")
            cBranch.PICByDepartment = Session("UserPK")
            cBranch.PICDateDepartment = Date.Now

            If cBranch.RemoveDepartment(strErrorMessage) Then
                    Dim cAuditTrail As New clsFinCon
                    cAuditTrail.TypeDepartment = "Delete"
                    cAuditTrail.PICByDepartment = Session("UserPK")
                    cAuditTrail.PICDateDepartment = Date.Now
                cAuditTrail.PageDepartment = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionDepartment = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                    If Not cAuditTrail.CreateActionTrailDepartment(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("Department_View.aspx")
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Department_View.aspx")
    End Sub
End Class