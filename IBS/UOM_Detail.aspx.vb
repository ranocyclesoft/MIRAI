Imports System.IO
Imports ClsMaxfoss

Public Class UOM_Detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("UOMDetail.Code")) Then
                                Response.Redirect("UOM_View.aspx")
                            End If
                            Dim PkId As String = Session("UOMDetail.Code")

                            Dim cUOM As New ClsPPIC
                            cUOM.PkUOM = PkId
                            If cUOM.RetrieveUOMByPk(dsData, strErrorMessage) Then
                                lblUOMCode.Text = cUOM.UOMCode
                                lblUOMName.Text = cUOM.UOMName
                                lblUOMConvertionValue.Text = cUOM.UOMConversionValue
                                lblUOMConvertion.Text = cUOM.UOMNameConversion
                                txtDescription.Text = cUOM.DescriptionUOM
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsPPIC
                            cAuditTrail.PICByUOM = Session("UserPK")
                            cAuditTrail.PICDateUOM = Date.Now
                            cAuditTrail.PageUOM = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionUOM = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailUOM(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("UOM_View.aspx")
    End Sub

End Class