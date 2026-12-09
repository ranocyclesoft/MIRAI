Imports System.IO
Imports ClsMaxfoss
Public Class StockOpname_Delete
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
                            If String.IsNullOrEmpty(Session("StockOpnameDelete.Code").ToString) Then
                                Response.Redirect("StockOpname_View.aspx")
                            End If
                            Dim PkId As String = Session("StockOpnameDelete.Code")

                            Dim cStockOpname As New ClsStockOpname
                            cStockOpname.Pk_TrStockOpnameHeader = PkId
                            If cStockOpname.RetrieveStockOpnamebypk(strErrorMessage) Then
                                lblStockOpnameCode.Text = cStockOpname.StockOpnameCode
                                lblDate.Text = cStockOpname.StockOpnameDate.ToString("dd-MMM-yyyy")
                                hfWarehouse.Value = cStockOpname.FkWarehouse
                                txtWH.Text = cStockOpname.WarehouseName

                                lblCreatedBy.Text = cStockOpname.CreatorByOpname
                                lblLastApprovedBy.Text = cStockOpname.LastEditorByOpname
                                lblLastApprovalDate.Text = cStockOpname.LastEditorDate.ToString("dd-MMM-yyyy")
                                lblApprovalRemarks.Text = cStockOpname.ApprovalRemaksopname
                                lblApprovalStatus.Text = cStockOpname.ApprovalStatusopname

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

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsStockOpname
                            cAuditTrail.PICByStockOpname = Session("UserPK")
                            cAuditTrail.PICDateStockOpname = Date.Now
                            cAuditTrail.PageStockOpname = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cStockOpname As New ClsStockOpname
            cStockOpname.Pk_TrStockOpnameHeader = Session("StockOpnameDelete.Code")
            cStockOpname.PICByStockOpname = Session("UserPK")
            cStockOpname.PICDateStockOpname = Date.Now
            If cStockOpname.RemoveStockOpname(strErrorMessage) Then
                Dim cAuditTrail As New ClsNPD
                cAuditTrail.TypeMaterial = "Delete"
                cAuditTrail.PICByMaterial = Session("UserPK")
                cAuditTrail.PICDateMaterial = Date.Now
                cAuditTrail.PageMaterial = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionMaterial = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cStockOpname.StockOpnameCode
                If Not cAuditTrail.CreateActionTrailMaterial(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("StockOpname_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("StockOpname_View.aspx")
    End Sub
End Class