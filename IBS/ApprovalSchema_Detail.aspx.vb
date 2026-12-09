Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class ApprovalSchema_Detail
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
                            If String.IsNullOrEmpty(Session("ApprovalSchema_Detail.Pk")) Then
                                Response.Redirect("ApprovalSchema_View.aspx")
                            End If
                            Dim PkId As String = Session("ApprovalSchema_Detail.Pk")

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
                                'hfBranch.Value = cApprovalSchema.FkBranch
                                txtBranch.Text = cApprovalSchema.CodeBranch
                                ddlApprovalType.SelectedValue = cApprovalSchema.FkApprovalType
                                txtCode.Text = cApprovalSchema.Code
                                txtName.Text = cApprovalSchema.Name

                                txtDescription.Text = cApprovalSchema.Description.Replace("[newline]", Environment.NewLine)



                                Dim dsDataDetail As New DataSet
                                If cApprovalSchema.RetrieveApprovalSchemaDetail(dsDataDetail, strErrorMessage) Then
                                    ViewState("ApprovalSchema_Detail.dtApproval") = ""
                                    Dim dtApproval As DataTable = dsDataDetail.Tables(0)
                                    ViewState("ApprovalSchema_Detail.dtApproval") = dtApproval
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("ApprovalSchema_View.aspx")
    End Sub
End Class