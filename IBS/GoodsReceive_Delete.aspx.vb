Imports ClsMaxfoss
Imports System.Data
Imports System.IO

Public Class GoodsReceive_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            
                            If String.IsNullOrEmpty(Session("GoodsReceiveDelete.Code")) Then
                                Response.Redirect("GoodsReceive_View.aspx")
                            End If

                            Dim PkId As String = Session("GoodsReceiveDelete.Code")

                            Dim cGoodsReceive As New clsPurchasing
                            cGoodsReceive.Pk_MsGoodsReceive = PkId
                            If cGoodsReceive.RetrieveGoodsReceivebypk(strErrorMessage) Then
                                txtCode.Text = cGoodsReceive.GoodsReceiveCode
                                txtDate.Text = cGoodsReceive.GoodsReceiveDate.ToString("dd-MMM-yyyy")

                                txtPurchaseOrder.Text = cGoodsReceive.PurchaseOrderGR

                                txtSupplierName.Text = cGoodsReceive.SupplierNameGR
                                txtNOSJFaktur.Text = cGoodsReceive.SJFakturGR
                                txtSenderGR.Text = cGoodsReceive.SenderGR
                                txtDescriptionGR.Text = cGoodsReceive.DescriptionGR.Replace("[newline]", Environment.NewLine)

                                txtWH.Text = cGoodsReceive.WarehouseGR
                                lblRack.Text = cGoodsReceive.Rackname

                                lblCreatedBy.Text = cGoodsReceive.CreatedByGR
                                lblLastApprovedBy.Text = cGoodsReceive.LastApprovedByGR
                                lblLastApprovalDate.Text = cGoodsReceive.LastEditorDateGR
                                lblApprovalRemarks.Text = cGoodsReceive.ApprovalRemarksGR
                                lblApprovalStatus.Text = cGoodsReceive.ApprovalStatusGR

                                If lblApprovalStatus.Text = "Full Approved" Then
                                    lblFinish.Text = "Yes"
                                Else
                                    lblFinish.Text = "No"
                                End If


                                Dim dsDataDetail As New DataTable
                                If cGoodsReceive.RetrieveGoodsReceiveDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("GoodsReceive_New.dtItem") = dsDataDetail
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

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByGoodsReceive = Session("UserPK")
                            cAuditTrail.PICDateGoodsReceive = Date.Now
                            cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionGoodsReceive = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailGoodsReceive(strErrorMessage) Then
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



    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("GoodsReceive_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("GoodsReceive_New.dtItem")

            Dim txtQuantityEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")
            Dim txtReceivedEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtReceivedEdit")
            Dim txtRemainsEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtRemainsEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtReceivedEdit.Text) Then
                strErrorMessage += "Received Qty Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtReceivedEdit.Text) Then
                    strErrorMessage += "Received Qty Must Be Numeric Only.<br />"
                Else
                    If Convert.ToInt32(txtReceivedEdit.Text) > Convert.ToInt32(txtQuantityEdit.Text) Then
                        strErrorMessage += "Received Qty Must Be Less Or Same With Qty Order.<br />"
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If Convert.ToInt32(txtRemainsEdit.Text) = Convert.ToInt32(txtQuantityEdit.Text) Then
                txtRemainsEdit.Text = Convert.ToInt32(txtQuantityEdit.Text) - Convert.ToInt32(txtReceivedEdit.Text)
            Else
                txtRemainsEdit.Text = (Convert.ToInt32(txtRemainsEdit.Text) - Convert.ToInt32(txtRemainsEdit.Text)) + (Convert.ToInt32(txtQuantityEdit.Text) - Convert.ToInt32(txtReceivedEdit.Text))
            End If
            '- Convert.ToInt32(txtQuantityEdit.Text)

            If Convert.ToInt32(txtRemainsEdit.Text) < 0 Then
                strErrorMessage += "Quantity Received Excess. <br />"
                txtRemainsEdit.Text = Convert.ToInt32(txtQuantityEdit.Text)
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            dtItem.Rows(gvItem.EditIndex).Item("QuantityGR") = txtReceivedEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("Remains") = txtRemainsEdit.Text

            ViewState("GoodsReceive_New.dtItem") = dtItem

            gvItem.EditIndex = -1
            gvItem.DataSource = dtItem
            gvItem.DataBind()

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("GoodsReceive_New.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        Response.Redirect("GoodsReceive_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cGoodsReceive As New clsPurchasing
            cGoodsReceive.Pk_MsGoodsReceive = Session("GoodsReceiveDelete.Code")
            cGoodsReceive.PICByGoodsReceive = Session("UserPK")
            cGoodsReceive.PICPositionGR = Session("PkPosition")


            If cGoodsReceive.RemoveGoodsReceive(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypeGoodsReceive = "Delete"
                cAuditTrail.PICByGoodsReceive = Session("UserPK")
                cAuditTrail.PICDateGoodsReceive = Date.Now
                cAuditTrail.PageGoodsReceive = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionGoodsReceive = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailGoodsReceive(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("GoodsReceive_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class