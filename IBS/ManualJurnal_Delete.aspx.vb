Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class ManualJurnal_Delete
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
                            If String.IsNullOrEmpty(Session("ManualJurnal.Code")) Then
                                Response.Redirect("ManualJurnal_View.aspx")
                            End If
                            Dim PkId As String = Session("ManualJurnal.Code")

                            Dim cManualJurnal As New clsFinCon
                            cManualJurnal.PkManualJurnal = PkId
                            If cManualJurnal.RetrieveManualJurnalbypk(strErrorMessage) Then
                                txtMJCode.Text = cManualJurnal.ManualJurnalCode
                                txtMJDate.Text = cManualJurnal.ManualJurnalDate.ToString("dd-MMM-yyyy")
                                txtPlant.Text = cManualJurnal.PlantName
                                txtDescription.Text = cManualJurnal.DescJurnal.Replace("[newline]", Environment.NewLine)

                                Dim dsDataDetail As New DataTable
                                If cManualJurnal.RetrieveManualJurnalDetail(dsDataDetail, strErrorMessage) Then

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
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsAuditTrail
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("ManualJurnal_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cManualJournal As New clsFinCon
            cManualJournal.PkManualJurnal = Session("ManualJurnal.Code")
            cManualJournal.PICJurnal = Session("UserPK")


            If cManualJournal.RemoveManualJurnal(strErrorMessage) Then
                Dim cAuditTrail As New clsAuditTrail
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtMJCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ManualJurnal_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class