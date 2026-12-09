Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class ProductReturn_Delete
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
                            If String.IsNullOrEmpty(Session("ProductReturn.Pk")) Then
                                Response.Redirect("ProductReturn_View.aspx")
                            Else
                                Dim PkId As String = Session("ProductReturn.Pk")

                                Dim ProductReturn As New clsExpedisi
                                ProductReturn.Pk_TrProductReturnHeader = PkId

                                If ProductReturn.RetrieveProductReturnHeader_ByPk(strErrorMessage) Then
                                    txtProductReturnCode.Text = ProductReturn.ProductReturnCode
                                    txtProductReturnDate.Text = ProductReturn.ProductReturnDate.ToString("dd-MM-yyyy")
                                    txSupplier.Text = ProductReturn.SupplierNameProdRH
                                    txtReturnCode.Text = ProductReturn.ReturnCodeProdR
                                    txtDescription.Text = ProductReturn.DescriptionProdRH

                                    lblCreatedBy.Text = ProductReturn.CreatorUserNameProdRH
                                    lblLastApprovedBy.Text = ProductReturn.EditorUserNameProdRH
                                    lblLastApprovalDate.Text = ProductReturn.LastEditorDateProdRH
                                    lblApprovalRemarks.Text = ProductReturn.ApprovalRemarks_ProdReturn
                                    lblApprovalStatus.Text = ProductReturn.ApprovalStatus_ProdReturn

                                    Dim dtDetailProductReturn As New DataTable
                                    If ProductReturn.RetrieveProductReturnDetail_ByPk(dtDetailProductReturn, strErrorMessage) Then
                                        ViewState("listGrid") = dtDetailProductReturn
                                        If dtDetailProductReturn.Rows.Count = 0 Then
                                            gvDetail.DataSource = dtDetailProductReturn
                                            gvDetail.DataBind()
                                        Else
                                            gvDetail.DataSource = dtDetailProductReturn
                                            gvDetail.DataBind()
                                        End If
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                                Dim cAuditTrail As New clsExpedisi
                                cAuditTrail.TypeProductReturn = "Accessing Page"
                                cAuditTrail.Fk_CreatorUserProdRH = Session("UserPK")
                                cAuditTrail.CreatorDateProdRH = Date.Now
                                cAuditTrail.PageProductReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                cAuditTrail.Description_Audit_ProdR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtProductReturnCode.Text
                                If Not cAuditTrail.CreateAccessTrailProductReturn(strErrorMessage) Then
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
        Response.Redirect("ProductReturn_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim DeleteProdReturn As New clsExpedisi
            DeleteProdReturn.Pk_TrProductReturnHeader = Session("ProductReturn.Pk")
            DeleteProdReturn.Fk_EditorUserProdRH = Session("UserPK")
            DeleteProdReturn.EditorPositionProdRH = Session("PkPosition")

            If DeleteProdReturn.RemoveProductReturn(strErrorMessage) Then
                'create auditrail
                Dim cAuditTrail As New clsExpedisi
                cAuditTrail.TypeProductReturn = "Delete"
                cAuditTrail.Fk_CreatorUserProdRH = Session("UserPK")
                cAuditTrail.CreatorDateProdRH = Date.Now
                cAuditTrail.PageProductReturn = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.Description_Audit_ProdR = "Delete Page " & Path.GetFileName(Request.PhysicalPath) & " With Reference Code " & txtProductReturnCode.Text
                If Not cAuditTrail.CreateActionTrailProductReturn(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ProductReturn_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class