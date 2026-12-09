Imports System.IO
Imports ClsMaxfoss
Public Class CIP_Delete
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
                            If String.IsNullOrEmpty(Session("CIPDelete.Code").ToString) Then
                                Response.Redirect("CIP_View.aspx")
                            End If
                            Dim PkId As String = Session("CIPDelete.Code")

                            Dim cCIP As New ClsAsset
                            cCIP.Pk_TrCIP = PkId
                            If cCIP.RetrieveCIPbypk(strErrorMessage) Then
                                lblCIPCode.Text = cCIP.CIPCode
                                lblDate.Text = cCIP.CIPDate.ToString("dd-MMM-yyyy")
                                lblCIPName.Text = cCIP.CIPName
                                lblCIPMonth.Text = cCIP.CIPMonth
                                txtDescription.Text = cCIP.CIPDescription.Replace("[newline]", Environment.NewLine)
                                lblClosing.Text = cCIP.CIPClosingDetail

                                lblTotalPrice.Text = FormatNumber(cCIP.CIPValue, 0)

                                Dim dsCIP As New DataSet
                                If cCIP.RetrieveCIPDetail(dsCIP, strErrorMessage) Then
                                    ViewState("CIPDetail") = ""
                                    Dim dtCIP As DataTable = dsCIP.Tables(0)
                                    ViewState("CIPDetail") = dtCIP
                                    If dtCIP.Rows.Count = 0 Then
                                        dtCIP.Rows.Add()
                                        gvItem.DataSource = dtCIP
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dtCIP
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByCIP = Session("UserPK")
                            cAuditTrail.PICDateCIP = Date.Now
                            cAuditTrail.PageCIP = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionCIP = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCIP(strErrorMessage) Then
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cCIP As New ClsAsset
            cCIP.Pk_TrCIP = Session("CIPDelete.Code")
            cCIP.PICByCIP = Session("UserPK")
            cCIP.PICDateCIP = Date.Now
            If cCIP.RemoveCIP(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeCIP = "Delete"
                cAuditTrail.PICByCIP = Session("UserPK")
                cAuditTrail.PICDateCIP = Date.Now
                cAuditTrail.PageCIP = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionCIP = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cCIP.CIPCode
                If Not cAuditTrail.CreateActionTrailCIP(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("CIP_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("CIP_View.aspx")
    End Sub
End Class