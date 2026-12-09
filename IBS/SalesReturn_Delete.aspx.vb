Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class SalesReturn_Delete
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
                            If String.IsNullOrEmpty(Session("SalesReturn.Pk")) Then
                                Response.Redirect("DeliveryNote_View.aspx")
                            Else
                                Dim PkId As String = Session("SalesReturn.Pk")

                                Dim SalesReturn As New clsExpedisi
                                SalesReturn.Pk_TrSalesReturnHeader = PkId

                                If SalesReturn.RetrieveSalesReturnHeader_ByPk(strErrorMessage) Then
                                    txtSalesReturnCode.Text = SalesReturn.SalesReturnCode
                                    txtSalesReturnDate.Text = SalesReturn.SalesReturnDate.ToString("dd-MM-yyyy")
                                    txtCustomer.Text = SalesReturn.CustNameSRH
                                    txtReturnCode.Text = SalesReturn.ReturnCode
                                    txtDescription.Text = SalesReturn.DescriptionSRH

                                    lblCreatedBy.Text = SalesReturn.CreatorUserNameSRH
                                    lblLastApprovedBy.Text = SalesReturn.EditorUserNameSRH
                                    lblLastApprovalDate.Text = SalesReturn.LastEditorDateSRH
                                    lblApprovalRemarks.Text = SalesReturn.ApprovalRemarks_SalesReturn
                                    lblApprovalStatus.Text = SalesReturn.ApprovalStatus_SalesReturn

                                    Dim dtDetailSalesReturn As New DataTable
                                    If SalesReturn.RetrieveSalesReturnDetail_ByPk(dtDetailSalesReturn, strErrorMessage) Then
                                        ViewState("DN_Detail") = dtDetailSalesReturn
                                        If dtDetailSalesReturn.Rows.Count = 0 Then
                                            gvDN.DataSource = dtDetailSalesReturn
                                            gvDN.DataBind()
                                        Else
                                            gvDN.DataSource = dtDetailSalesReturn
                                            gvDN.DataBind()
                                        End If
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim cAuditTrail As New clsExpedisi
                                cAuditTrail.TypeSalesReturn = "Accessing Page"
                                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                                cAuditTrail.CreatorDateSRH = Date.Now
                                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                cAuditTrail.Description_Audit_SRH = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtSalesReturnCode.Text
                                If Not cAuditTrail.CreateAccessTrailSalesReturn(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    End If
                Next
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("SalesReturn_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim DeleteSR As New clsExpedisi
            DeleteSR.Pk_TrSalesReturnHeader = Session("SalesReturn.Pk")
            DeleteSR.Fk_EditorUserSRH = Session("UserPK")
            DeleteSR.EditorPositionSRH = Session("PkPosition")

            If DeleteSR.RemoveSalesReturn(strErrorMessage) Then
                'create auditrail
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeSalesReturn = "Delete"
                cAuditTrail.Fk_CreatorUserSRH = Session("UserPK")
                cAuditTrail.CreatorDateSRH = Date.Now
                cAuditTrail.PageSalesReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.Description_Audit_SRH = "Delete Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtSalesReturnCode.Text
                If Not cAuditTrail.CreateActionTrailSalesReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("SalesReturn_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception

        End Try
    End Sub
End Class