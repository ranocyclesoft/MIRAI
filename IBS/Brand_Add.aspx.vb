Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient

Public Class Brand_Add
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

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByBrand = Session("UserPK")
                            cAuditTrail.PICDateBrand = Date.Now
                            cAuditTrail.PageBrand = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionBrand = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBrand(strErrorMessage) Then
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
        Response.Redirect("Brand_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New ClsCounter

            strErrorMessage = ""
            'If String.IsNullOrEmpty(txtBrandCode.Text) Then
            '    strErrorMessage += "Brand Code Must Be Filled In.<br />"
            'End If
            If String.IsNullOrEmpty(txtBrandName.Text) Then
                strErrorMessage += "Brand Name Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Brand"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cBranch As New ClsPPIC
            cBranch.BrandCode = strCode
            cBranch.BrandName = txtBrandName.Text
            cBranch.DescriptionBrand = txtDescription.Text
            cBranch.PICByBrand = Session("UserPK")
            cBranch.PICDateBrand = Date.Now
            'If cBranch.CheckBrand(strErrorMessage) Then
            '    If cBranch.Result = 0 Then
            If cBranch.CreateBrand(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Brand' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New ClsPPIC
                cAuditTrail.TypeBrand = "Create New"
                cAuditTrail.PICByBrand = Session("UserPK")
                cAuditTrail.PICDateBrand = Date.Now
                cAuditTrail.PageBrand = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionBrand = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cBranch.BrandCode
                If Not cAuditTrail.CreateActionTrailBrand(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("Brand_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            '        Throw New Exception("Brand Code Already Exist. Please Insert Different Branch Code.")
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