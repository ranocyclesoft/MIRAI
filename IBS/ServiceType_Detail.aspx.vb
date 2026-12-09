Imports System.Data
Imports System.IO

Partial Public Class ServiceType_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    End If
                Next
                If Not Page.IsPostBack Then
                    If String.IsNullOrEmpty(Session("ServiceTypeDetail.Pk").ToString) Then
                        Response.Redirect("ServiceType_View.aspx")
                    End If
                    Dim PkId As String = Session("ServiceTypeDetail.Pk")

                    Dim cServiceType As New ClsMaxfoss.clsServiceType
                    cServiceType.Pk = PkId
                    If cServiceType.RetrieveServiceTypes(dsData, strErrorMessage) Then
                        txtServiceTypeCode.Text = cServiceType.ServiceTypeCode
                        txtServiceTypeName.Text = cServiceType.ServiceTypeName
                        txtDescription.Text = cServiceType.Description.Replace("[newline]", Environment.NewLine)

                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New ClsMaxfoss.ClsServiceType
                    cAuditTrail.PIC = Session("UserPK")
                    'cAuditTrail.Type = "Accessing File"
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                    If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ServiceType_View.aspx")
    End Sub

End Class