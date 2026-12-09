Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class StockOpname_Detail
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
                            If String.IsNullOrEmpty(Session("StockOpnameDetail.Code")) Then
                                Response.Redirect("StockOpname_View.aspx")
                            End If
                            Dim PkId As String = Session("StockOpnameDetail.Code")

                            Dim cStockOpname As New ClsStockOpname
                            cStockOpname.Pk_TrStockOpnameHeader = PkId
                            If cStockOpname.RetrieveStockOpnamebypk(strErrorMessage) Then
                                lblStockOpnameCode.Text = cStockOpname.StockOpnameCode
                                lblDate.Text = cStockOpname.StockOpnameDate.ToString("dd-MMM-yyyy")
                                HfWarehouse.Value = cStockOpname.FkWarehouse
                                txtWH.Text = cStockOpname.WarehouseName

                                Dim dsDataDetail As New DataTable
                                If cStockOpname.RetrieveStockOpnameDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("StockOpname_New.dtItem") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()

                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If

                                lblCreatedBy.Text = cStockOpname.CreatorByOpname
                                lblLastApprovedBy.Text = cStockOpname.LastEditorByOpname
                                lblLastApprovalDate.Text = cStockOpname.LastEditorDate.ToString("dd-MMM-yyyy")
                                lblApprovalRemarks.Text = cStockOpname.ApprovalRemaksopname
                                lblApprovalStatus.Text = cStockOpname.ApprovalStatusopname

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsStockOpname
                            cAuditTrail.PICByStockOpname = Session("UserPK")
                            cAuditTrail.PICDateStockOpname = Date.Now
                            cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Detail.aspx"
                            cAuditTrail.DescriptionStockOpname = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailStockOpname(strErrorMessage) Then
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
        Response.Redirect("StockOpname_View.aspx")
    End Sub
End Class