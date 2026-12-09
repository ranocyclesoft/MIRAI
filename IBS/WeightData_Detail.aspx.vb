Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient

Public Class WeightData_Detail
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

                            If String.IsNullOrEmpty(Session("WeightDataDetail.Pk")) Then
                                Response.Redirect("WeightData_View.aspx")
                            End If
                            Dim PkId As String = Session("WeightDataDetail.Pk")

                            Dim cWeightData As New ClsQC
                            cWeightData.Pk_TrWeightData = PkId
                            If cWeightData.RetrieveWeightDataByPk(dsData, strErrorMessage) Then
                                txtweightcode.Text = cWeightData.WeightDataCode
                                txtweightdate.Text = cWeightData.WeightDate.ToString("dd-MMM-yyyy")
                                txtWoReject.Text = cWeightData.WorkOrderWeight
                                txtitemrejectcode.Text = cWeightData.ItemCodeWeight
                                txtitemrejectname.Text = cWeightData.ItemNameWeight
                                txtplantweight.Text = cWeightData.PlantWeight

                                lblCreatedBy.Text = cWeightData.CreatorByWeightData
                                lblLastApprovedBy.Text = cWeightData.LastEditorByWeightData
                                lblLastApprovalDate.Text = cWeightData.LastEditDateWeightData
                                lblApprovalRemarks.Text = cWeightData.ApprovalRemarksWeightData
                                lblApprovalStatus.Text = cWeightData.ApprovalStatusWeightData

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            End If

                            Dim dsDataDetail As New DataSet
                            If cWeightData.RetrieveDetilWeightData(dsDataDetail, strErrorMessage) Then
                                Dim dtWeight As DataTable = dsDataDetail.Tables(0)
                                gvWeight.DataSource = dtWeight
                                gvWeight.DataBind()
                                ViewState("WeightData_Detail.dtWeight") = dtWeight
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsQC
                            cAuditTrail.PICByWeightData = Session("UserPK")
                            cAuditTrail.PICDateWeightData = Date.Now
                            cAuditTrail.PageWeightData = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionWeightData = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailWeightData(strErrorMessage) Then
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
        Response.Redirect("WeightData_View.aspx")
    End Sub
End Class