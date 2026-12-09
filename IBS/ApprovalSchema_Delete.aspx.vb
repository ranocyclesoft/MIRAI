Imports System.IO
Imports ClsMaxfoss
Public Class ApprovalSchema_Delete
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
                            If String.IsNullOrEmpty(Session("ApprovalSchema_Delete.Pk")) Then
                                Response.Redirect("ApprovalSchema_View.aspx")
                            End If
                            Dim PkId As String = Session("ApprovalSchema_Delete.Pk")

                            Dim cApprovalSchema As New ClsApprovalSchema
                            cApprovalSchema.Pk = PkId
                            Dim dsType As New DataSet
                            If cApprovalSchema.RetrieveApprovalType(dsType, strErrorMessage) Then
                                ddlApprovalType.DataSource = dsType.Tables(0)
                                ddlApprovalType.DataTextField = "Name_ApprovalType"
                                ddlApprovalType.DataValueField = "Pk_MsApprovalType"
                                ddlApprovalType.DataBind()
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            If cApprovalSchema.RetrieveApprovalSchema(strErrorMessage) Then
                                txtCode.Text = cApprovalSchema.Code
                                txtName.Text = cApprovalSchema.Name
                                ddlApprovalType.SelectedValue = cApprovalSchema.FkApprovalType
                                hfBranch.Value = cApprovalSchema.FkBranch
                                txtBranch.Text = cApprovalSchema.CodeBranch

                                txtDescription.Text = cApprovalSchema.Description.Replace("[newline]", Environment.NewLine)



                                Dim dsDataDetail As New DataSet
                                If cApprovalSchema.RetrieveApprovalSchemaDetail(dsDataDetail, strErrorMessage) Then
                                    ViewState("ApprovalSchema_Delete.dtApproval") = ""
                                    Dim dtApproval As DataTable = dsDataDetail.Tables(0)
                                    ViewState("ApprovalSchema_Delete.dtApproval") = dtApproval
                                    If dtApproval.Rows.Count = 0 Then
                                        dtApproval.Rows.Add()
                                        gvApproval.DataSource = dtApproval
                                        gvApproval.DataBind()
                                        gvApproval.Rows(0).Cells(4).Visible = False
                                        gvApproval.Rows(0).Cells(5).Visible = False
                                    Else
                                        gvApproval.DataSource = dtApproval
                                        gvApproval.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsApprovalSchema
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("ApprovalSchema_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cApprovalSchema As New ClsApprovalSchema
            cApprovalSchema.Pk = Session("ApprovalSchema_Delete.Pk")
            cApprovalSchema.PICBy = Session("UserPK")
            cApprovalSchema.PICDate = Date.Now


            If cApprovalSchema.RemoveApprovalSchema(strErrorMessage) Then
                Dim cAuditTrail As New ClsApprovalSchema
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("UserPK")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("ApprovalSchema_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class