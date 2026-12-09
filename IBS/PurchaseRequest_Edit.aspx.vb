Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class PurchaseRequest_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            btnBrowsePP.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePartTypeBrand('" & hfPurchasePart.ClientID & "','" & txtPurchasePartCode.ClientID & "','" & txtPurchasePartName.ClientID & "','" & txtTypeDetail.ClientID & "','" & txtBrandDetail.ClientID & "')")
                            txtPurchasePartCode.Attributes.Add("readonly", "readonly")
                            txtPurchasePartName.Attributes.Add("readonly", "readonly")
                            txtTypeDetail.Attributes.Add("readonly", "readonly")
                            txtBrandDetail.Attributes.Add("readonly", "readonly")

                            btnBrowseDept.Attributes.Add("onclick", "javascript:return OpenPopupDepartment('" & hfDepartment.ClientID & "','" & txtDept.ClientID & "')")
                            txtDept.Attributes.Add("readonly", "readonly")



                            If String.IsNullOrEmpty(Session("PurchaseRequestEdit.Code")) Then
                                Response.Redirect("PurchaseRequest_View.aspx")
                            End If

                            Dim PkId As String = Session("PurchaseRequestEdit.Code")

                            Dim cPurchaseRequest As New clsPurchasing
                            cPurchaseRequest.Pk_MsPurchaseRequest = PkId
                            If cPurchaseRequest.RetrievePurchaseRequestbypk(strErrorMessage) Then
                                txtPRCode.Text = cPurchaseRequest.PurchaseRequestCode
                                txtPRDate.Text = cPurchaseRequest.PurchaseRequestDate.ToString("dd-MMM-yyyy")
                                hfEmployee.Value = cPurchaseRequest.FkEmployee
                                hfDepartment.Value = cPurchaseRequest.FkDepartment
                                txtDescription.Text = cPurchaseRequest.DescriptionPurchaseRequest.Replace("[newline]", Environment.NewLine)
                                txtRequestor.Text = cPurchaseRequest.EmployeeName
                                txtDept.Text = cPurchaseRequest.DepartmentName


                                Dim dsDataDetail As New DataTable
                                If cPurchaseRequest.RetrievePurchaseRequestDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                        gvItem.Rows(0).Cells(8).Visible = False
                                        gvItem.Rows(0).Cells(9).Visible = False
                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchaseRequest = Session("UserPK")
                            cAuditTrail.PICDatePurchaseRequest = Date.Now
                            cAuditTrail.PagePurchaseRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPurchaseRequest(strErrorMessage) Then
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



    Protected Sub btnAddDetail_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAddDetail.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPurchasePartCode.Text) Then
                strErrorMessage += "Purchase Part Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPurchasePartName.Text) Then
                strErrorMessage += "Purchase Part Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTypeDetail.Text) Then
                strErrorMessage += "Type Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBrandDetail.Text) Then
                strErrorMessage += "Brand Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantity.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNeededDate.Text) Then
                strErrorMessage += "Needed Date Must Be Selected.<br />"
            End If

            If DateDiff(DateInterval.Day, Convert.ToDateTime(txtNeededDate.Text.Replace("-", "/")), Convert.ToDateTime(txtPRDate.Text.Replace("-", "/"))) >= 0 Then
                strErrorMessage += "Date Not Valid.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If hfPurchasePart.Value = dtHeader.Rows(i).Item("Fk_MsPurchasePart").ToString Then
                    Throw New Exception("Purchase Part Already Selected.")
                End If
            Next


            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_MsPurchasePart").ToString = hfPurchasePart.Value Then
                    If dtHeader.Rows(i).Item("PurchasePartCode").ToString = txtPurchasePartCode.Text Then
                        If dtHeader.Rows(i).Item("PurchasePartName").ToString = txtPurchasePartName.Text Then
                            If dtHeader.Rows(i).Item("Type").ToString = txtTypeDetail.Text Then
                                If dtHeader.Rows(i).Item("BrandName").ToString = txtBrandDetail.Text Then
                                    If dtHeader.Rows(i).Item("Quantity").ToString = txtQuantity.Text Then
                                        If dtHeader.Rows(i).Item("NeededDate").ToString = txtNeededDate.Text Then
                                            If dtHeader.Rows(i).Item("DescriptionDetail").ToString = txtDescriptionDetail.Text Then
                                                Throw New Exception(strErrorMessage)
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                    End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_MsPurchasePart") = hfPurchasePart.Value
            dr("PurchasePartCode") = txtPurchasePartCode.Text
            dr("PurchasePartName") = txtPurchasePartName.Text

            dr("Type") = txtTypeDetail.Text
            dr("BrandName") = txtBrandDetail.Text

            dr("Quantity") = txtQuantity.Text
            dr("NeededDate") = txtNeededDate.Text
            dr("DescriptionDetail") = txtDescriptionDetail.Text
            dtHeader.Rows.Add(dr)

            hfPurchasePart.Value = ""
            txtPurchasePartCode.Text = ""
            txtPurchasePartName.Text = ""

            txtTypeDetail.Text = ""
            txtBrandDetail.Text = ""

            txtQuantity.Text = ""
            txtNeededDate.Text = ""
            txtDescriptionDetail.Text = ""

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(2).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("dtAccount") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub


    Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvItem.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub gvItem_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvItem.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            Dim FkPurchasePart As String = dtHeader.Rows(e.RowIndex).Item("Fk_MsPurchasePart")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("dtAccount") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(8).Visible = False
                gvItem.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvItem.RowEditing
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()
            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfPurchasePart")
            'Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblPurchasePartName")
            'Dim RefNo3 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblQuantity")
            'Dim RefNo4 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblNeededDate")
            'Dim RefNo5 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblDescriptionDetail")
            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_MsPurchasePart") = RefNo1.Value) Then
                        hfPurchasePart.Value = dtHeader.Rows(i).Item("Fk_MsPurchasePart")
                        txtPurchasePartCode.Text = dtHeader.Rows(i).Item("PurchasePartCode")
                        txtPurchasePartName.Text = dtHeader.Rows(i).Item("PurchasePartName")

                        txtTypeDetail.Text = dtHeader.Rows(i).Item("Type")
                        txtBrandDetail.Text = dtHeader.Rows(i).Item("BrandName")

                        txtQuantity.Text = dtHeader.Rows(i).Item("Quantity")
                        txtNeededDate.Text = dtHeader.Rows(i).Item("NeededDate")
                        txtDescriptionDetail.Text = dtHeader.Rows(i).Item("DescriptionDetail")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_MsPurchasePart") = ""
                dr("PurchasePartCode") = ""
                dr("PurchasePartName") = ""

                dr("Type") = ""
                dr("BrandName") = ""

                dr("Quantity") = ""
                dr("NeededDate") = ""
                dr("DescriptionDetail") = ""
                dtHeader.Rows.Add(dr)

                ViewState("dtAccount") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(8).Visible = False
                gvItem.Rows(0).Cells(9).Visible = False
            Else
                ViewState("dtAccount") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(8).Visible = False
                gvItem.Rows(0).Cells(9).Visible = False
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PurchaseRequest_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPRCode.Text) Then
                strErrorMessage += "Purchase Request Code Must Be Filled In.<br />"
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("dtAccount")
            gvItem.DataSource = dtHeader

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0)) Then
                strErrorMessage += "Detail Must Be Add In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPurchaseRequest As New clsPurchasing
            cPurchaseRequest.Pk_MsPurchaseRequest = Session("PurchaseRequestEdit.Code")
            cPurchaseRequest.PurchaseRequestCode = txtPRCode.Text
            cPurchaseRequest.PurchaseRequestDate = txtPRDate.Text
            cPurchaseRequest.FkDepartment = hfDepartment.Value
            cPurchaseRequest.FkEmployee = hfEmployee.Value
            cPurchaseRequest.DescriptionPurchaseRequest = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cPurchaseRequest.PICPositionPR = Session("PkPosition")
            cPurchaseRequest.PICBy = Session("UserPK")
            cPurchaseRequest.PICDate = Date.Now
            cPurchaseRequest.dtHeader = ViewState("dtAccount")


            If cPurchaseRequest.EditPurchaseRequest(strErrorMessage) Then 'And cPurchaseRequest.CreatePaymentVoucherDetail(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseRequest = "Edit"
                cAuditTrail.PICByPurchaseRequest = Session("UserPK")
                cAuditTrail.PICDatePurchaseRequest = Date.Now
                cAuditTrail.PagePurchaseRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionPR = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPRCode.Text
                If Not cAuditTrail.CreateActionTrailPurchaseRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseRequest_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtPurchasePartName_TextChanged(sender As Object, e As EventArgs) Handles txtPurchasePartName.TextChanged

    End Sub
End Class