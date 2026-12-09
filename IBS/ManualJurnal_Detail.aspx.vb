Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class ManualJurnal_Detail
    Inherits System.Web.UI.Page
    Dim strerrormessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("ManualJurnal.Code")) Then
                                Response.Redirect("ManualJurnal_View.aspx")
                            End If
                            Dim PkId As String = Session("ManualJurnal.Code")

                            Dim cManualJurnal As New clsFinCon
                            cManualJurnal.PkManualJurnal = PkId
                            If cManualJurnal.RetrieveManualJurnalbypk(strerrormessage) Then
                                txtMJCode.Text = cManualJurnal.ManualJurnalCode
                                txtMJDate.Text = cManualJurnal.ManualJurnalDate.ToString("dd-MMM-yyyy")
                                txtPlant.Text = cManualJurnal.PlantName
                                txtDescription.Text = cManualJurnal.DescJurnal.Replace("[newline]", Environment.NewLine)

                                Dim dsDataDetail As New DataTable
                                If cManualJurnal.RetrieveManualJurnalDetail(dsDataDetail, strerrormessage) Then

                                    ViewState("dtManualJurnal") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strerrormessage)
                            End If

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strerrormessage) Then
                                Throw New Exception(strerrormessage)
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

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("ManualJurnal_View.aspx")
    End Sub
End Class