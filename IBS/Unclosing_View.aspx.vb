Imports ClsMaxfoss
Imports System.IO
Imports System.Data.SqlClient
Imports System.Data

Public Class Unclosing_View
    Inherits System.Web.UI.Page
    Dim strerrormessage As String

    Sub BindPlant()
        Dim ConnectionString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString

        Dim SDA As SqlDataAdapter = New SqlDataAdapter("select pk_msBranch,BranchCode from ms_Branch where isactive = 1 ", ConnectionString)

        Dim DT As New DataTable

        SDA.Fill(DT)

        ddlPlant.DataSource = DT
        ddlPlant.DataTextField = "BranchCode"
        ddlPlant.DataValueField = "pk_msBranch"
        ddlPlant.DataBind()
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")

                    If Not Page.IsPostBack Then

                        BindPlant()

                        Dim cAuditTrail As New clsAuditTrail
                        cAuditTrail.PICBy = Session("UserPK")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrail(strerrormessage) Then
                            Throw New Exception(strerrormessage)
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

    Protected Sub btnProcess_Click(sender As Object, e As EventArgs) Handles btnProcess.Click
        Try
            If String.IsNullOrEmpty(txtStarttime.Text) Or String.IsNullOrEmpty(ddlPlant.SelectedValue) Then
                Throw New Exception("Please Fill Period and Plant to Process!")
            Else
                Dim cClosing As New clsFinCon
                cClosing.Period = txtStarttime.Text
                cClosing.FkPlant = ddlPlant.SelectedValue
                cClosing.PIC = Session("UserPK")
                If cClosing.CheckUnClosing(strerrormessage) Then
                    If cClosing.ResultClosing > 0 Then
                        If cClosing.ProsesUnClosing(strerrormessage) Then
                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.Type = "Process UnClosing"
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Process UnClosing " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Period " & txtStarttime.Text
                            If Not cAuditTrail.CreateActionTrail(strerrormessage) Then
                                Throw New Exception(strerrormessage)
                            End If
                            Response.Write("<script>alert('Process Done')</script>")
                        Else
                            Throw New Exception(strerrormessage)
                        End If
                    Else
                        Throw New Exception("Period Have Not Been Closing")
                    End If
                Else
                    Throw New Exception(strerrormessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class