Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class RejectAnalysis_Detail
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

                            If String.IsNullOrEmpty(Session("RejectAnalysisDetail.Pk")) Then
                                Response.Redirect("RejectAnalysis_View.aspx")
                            End If
                            Dim PkId As String = Session("RejectAnalysisDetail.Pk")

                            Dim cRejectAnalysis As New ClsQC
                            cRejectAnalysis.Pk_TrRejectAnalysis = PkId
                            If cRejectAnalysis.RetrieveRejectAnalysisByPk(dsData, strErrorMessage) Then
                                txtrejectcode.Text = cRejectAnalysis.RejectAnalysisCode
                                txtrejectdate.Text = cRejectAnalysis.RejectAnalysisDate.ToString("dd-MMM-yyyy")
                                txtWoReject.Text = cRejectAnalysis.WorkOrderReject
                                txtweight.Text = cRejectAnalysis.WeightReject
                                txtplantReject.Text = cRejectAnalysis.PlantReject
                                RdbCustType.SelectedValue = cRejectAnalysis.StockType
                                txtitemrejectcode.Text = cRejectAnalysis.ItemReject
                                txtitemrejectname.Text = cRejectAnalysis.ItemNameReject
                                DropDownList1.SelectedValue = cRejectAnalysis.TypeReject
                                DropDownList2.SelectedValue = cRejectAnalysis.RejectDestination
                                txtwh.Text = cRejectAnalysis.WarehouseReject

                                If DropDownList1.SelectedValue = "Titik Plant" Or DropDownList1.SelectedValue = "Finished Good" Or DropDownList1.SelectedValue = "Return Customer" Or DropDownList1.SelectedValue = "Silo" Or DropDownList1.SelectedValue = "Expander" Then
                                    PanelPacking.Visible = False
                                Else
                                    PanelPacking.Visible = True
                                End If


                                lblCreatedBy.Text = cRejectAnalysis.CreatorByReject
                                    lblLastApprovedBy.Text = cRejectAnalysis.LastEditorByReject
                                    lblLastApprovalDate.Text = cRejectAnalysis.LastEditorDateReject
                                    lblApprovalRemarks.Text = cRejectAnalysis.ApprovalRemarksRejectAnalysis
                                    lblApprovalStatus.Text = cRejectAnalysis.ApprovalStatusRejectAnalysis

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            End If

                                Dim dsDataDetail As New DataTable
                            If cRejectAnalysis.RetrieveDetilRejectAnalysis(dsDataDetail, strErrorMessage) Then

                                ViewState("RejectAnalysis_Detail.dtWeight") = dsDataDetail
                                If dsDataDetail.Rows.Count = 0 Then
                                    dsDataDetail.Rows.Add()
                                    gvWeight.DataSource = dsDataDetail
                                    gvWeight.DataBind()

                                Else
                                    gvWeight.DataSource = dsDataDetail
                                    gvWeight.DataBind()
                                End If
                            End If

                            Dim dsDataDetail2 As New DataTable
                            If cRejectAnalysis.RetrieveDetilPackingRejectAnalysis(dsDataDetail2, strErrorMessage) Then

                                ViewState("RejectAnalysis_Detail.dtPacking") = dsDataDetail2
                                If dsDataDetail2.Rows.Count = 0 Then
                                    dsDataDetail2.Rows.Add()
                                    gvPacking.DataSource = dsDataDetail2
                                    gvPacking.DataBind()

                                Else
                                    gvPacking.DataSource = dsDataDetail2
                                    gvPacking.DataBind()
                                End If
                            End If

                            Dim cAuditTrail As New ClsQC
                            cAuditTrail.PICByRejectAnalysis = Session("UserPK")
                            cAuditTrail.PICDateRejectAnalysis = Date.Now
                            cAuditTrail.PageRejectAnalysis = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionRejectAnalysis = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailRejectAnalysis(strErrorMessage) Then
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
        Response.Redirect("RejectAnalysis_View.aspx")
    End Sub
End Class