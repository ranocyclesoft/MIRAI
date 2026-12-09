Imports System.IO
Imports ClsMaxfoss
Public Class IntangibleAsset_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowseUomQuantity.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomQuantity.ClientID & "','" & txtUomQuantity.ClientID & "')")
                            txtUomQuantity.Attributes.Add("readonly", "readonly")

                            btnBrowseCOADetail.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOADetail.ClientID & "','" & txtCOADetail.ClientID & "','" & txtCOADetailName.ClientID & "')")
                            txtCOADetail.Attributes.Add("readonly", "readonly")
                            txtCOADetailName.Attributes.Add("readonly", "readonly")

                            txtQuantity.Text = 0
                            txtPrice.Text = 0

                            If String.IsNullOrEmpty(Session("IntangibleAssetEdit.Code").ToString) Then
                                Response.Redirect("IntangibleAsset_View.aspx")
                            End If
                            Dim PkId As String = Session("IntangibleAssetEdit.Code")

                            Dim cIntangibleAsset As New ClsAsset
                            cIntangibleAsset.Pk_TrIntangibleAsset = PkId
                            If cIntangibleAsset.RetrieveIntangibleAssetbypk(strErrorMessage) Then
                                lblIntangibleAssetCode.Text = cIntangibleAsset.IntangibleAssetCode
                                lblDate.Text = cIntangibleAsset.IntangibleAssetDate.ToString("dd-MMM-yyyy")
                                txtIntangibleAssetName.Text = cIntangibleAsset.IntangibleAssetName
                                txtIntangibleAssetMonth.Text = cIntangibleAsset.IntangibleAssetMonth
                                txtDescription.Text = cIntangibleAsset.IntangibleAssetDescription.Replace("[newline]", Environment.NewLine)

                                lblTotalPrice.Text = FormatNumber(cIntangibleAsset.IntangibleAssetValue, 0)

                                Dim dsIntangibleAsset As New DataSet
                                If cIntangibleAsset.RetrieveIntangibleAssetDetail(dsIntangibleAsset, strErrorMessage) Then
                                    ViewState("IntangibleDetail") = ""
                                    Dim dtIntangibleAsset As DataTable = dsIntangibleAsset.Tables(0)

                                    Dim TotalPrice As Decimal
                                    For Each dtTotalPrice As DataRow In dtIntangibleAsset.Rows
                                        TotalPrice += dtTotalPrice.Item("Price")
                                    Next
                                    ViewState("TotalPrice") = TotalPrice

                                    ViewState("IntangibleDetail") = dtIntangibleAsset
                                    If dtIntangibleAsset.Rows.Count = 0 Then
                                        dtIntangibleAsset.Rows.Add()
                                        gvItem.DataSource = dtIntangibleAsset
                                        gvItem.DataBind()
                                        gvItem.Rows(0).Cells(7).Visible = False
                                        gvItem.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvItem.DataSource = dtIntangibleAsset
                                        gvItem.DataBind()

                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByIntangibleAsset = Session("UserPK")
                            cAuditTrail.PICDateIntangibleAsset = Date.Now
                            cAuditTrail.PageIntangibleAsset = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionIntangibleAsset = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailIntangibleAsset(strErrorMessage) Then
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
        Response.Redirect("IntangibleAsset_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtIntangibleAssetName.Text) Then
                strErrorMessage += "Intangible Asset Name Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtIntangibleAssetMonth.Text) Then
                strErrorMessage += "Intangible Asset Month Must Be Filled In.<br />"

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cIntangibleAsset As New ClsAsset
            cIntangibleAsset.Pk_TrIntangibleAsset = Session("IntangibleAssetEdit.Code")
            cIntangibleAsset.IntangibleAssetName = txtIntangibleAssetName.Text
            cIntangibleAsset.IntangibleAssetValue = FormatNumber(lblTotalPrice.Text, 0)
            cIntangibleAsset.IntangibleAssetMonth = txtIntangibleAssetMonth.Text
            cIntangibleAsset.IntangibleAssetDescription = txtDescription.Text

            If RdbClosing.SelectedValue = "Yes" Then
                cIntangibleAsset.IntangibleAssetClosing = True
            Else
                cIntangibleAsset.IntangibleAssetClosing = False
            End If

            cIntangibleAsset.dtIntangibleAsset = ViewState("IntangibleDetail")
            cIntangibleAsset.PICByIntangibleAsset = Session("UserPK")
            cIntangibleAsset.PICDateIntangibleAsset = Date.Now
            If cIntangibleAsset.EditIntangibleAsset(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeIntangibleAsset = "Edit"
                cAuditTrail.PICByIntangibleAsset = Session("UserPK")
                cAuditTrail.PICDateIntangibleAsset = Date.Now
                cAuditTrail.PageIntangibleAsset = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionIntangibleAsset = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cIntangibleAsset.IntangibleAssetCode
                If Not cAuditTrail.CreateActionTrailIntangibleAsset(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("IntangibleAsset_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddIntangibleDetail_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddIntangibleDetail.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtIntangibleAssetDetailName.Text) Then
                strErrorMessage += "Intangible Asset Detail Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtQuantity.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(hfUomQuantity.Value) Then
                strErrorMessage += "Uom Quantity Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("IntangibleDetail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("IntangibleAssetDetailName").ToString = txtIntangibleAssetDetailName.Text Then
                    If dtHeader.Rows(i).Item("Quantity").ToString = txtQuantity.Text Then
                        If dtHeader.Rows(i).Item("Fk_UomQuantity").ToString = hfUomQuantity.Value Then
                            If dtHeader.Rows(i).Item("UomQuantity").ToString = txtUomQuantity.Text Then
                                If dtHeader.Rows(i).Item("Fk_MsCOA").ToString = hfCOADetail.Value Then
                                    If dtHeader.Rows(i).Item("COACode").ToString = txtCOADetail.Text Then
                                        If dtHeader.Rows(i).Item("COAName").ToString = txtCOADetailName.Text Then
                                            If dtHeader.Rows(i).Item("Price").ToString = txtPrice.Text Then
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
            dr("IntangibleAssetDetailName") = txtIntangibleAssetDetailName.Text
            dr("Quantity") = txtQuantity.Text
            dr("Fk_UomQuantity") = hfUomQuantity.Value
            dr("UomQuantity") = txtUomQuantity.Text
            dr("Fk_MsCOA") = hfCOADetail.Value
            dr("COACode") = txtCOADetail.Text
            dr("COAName") = txtCOADetailName.Text
            dr("Price") = txtPrice.Text
            dtHeader.Rows.Add(dr)

            txtIntangibleAssetDetailName.Text = ""
            txtQuantity.Text = 0
            hfUomQuantity.Value = 0
            txtUomQuantity.Text = ""
            hfCOADetail.Value = 0
            txtCOADetail.Text = ""
            txtCOADetailName.Text = ""
            txtPrice.Text = 0

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("TotalPrice") += dtHeader.Rows(dtHeader.Rows.Count - 1).Item("Price")

            ViewState("IntangibleDetail") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            CalculateSubTotalPrice()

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
            dtHeader = ViewState("IntangibleDetail")
            ViewState("TotalPrice") -= dtHeader.Rows(e.RowIndex).Item("Price")
            Dim FkUomQuantity As String = dtHeader.Rows(e.RowIndex).Item("Fk_UomQuantity")
            Dim FkCOA As String = dtHeader.Rows(e.RowIndex).Item("Fk_msCOA")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("IntangibleDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            Else
                ViewState("IntangibleDetail") = dtHeader
                CalculateSubTotalPrice()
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
            dtHeader = ViewState("IntangibleDetail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            Dim RefNo1 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblIntangibleAssetDetailName")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblQuantity")
            Dim RefNo3 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfUomQuantity")
            Dim RefNo4 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCOADetail")
            Dim RefNo5 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblPrice")

            ViewState("TotalPrice") -= dtHeader.Rows(gvItem.EditIndex).Item("Price")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("IntangibleAssetDetailName") = RefNo1.Text) And (dtHeader.Rows(i).Item("Quantity") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_UomQuantity") = RefNo3.Value) And (dtHeader.Rows(i).Item("Fk_MsCOA") = RefNo4.Value) And (dtHeader.Rows(i).Item("Price") = RefNo5.Text) Then
                        txtIntangibleAssetDetailName.Text = dtHeader.Rows(i).Item("IntangibleAssetDetailName")
                        txtQuantity.Text = dtHeader.Rows(i).Item("Quantity")
                        hfUomQuantity.Value = dtHeader.Rows(i).Item("Fk_UomQuantity")
                        txtUomQuantity.Text = dtHeader.Rows(i).Item("UomQuantity")
                        hfCOADetail.Value = dtHeader.Rows(i).Item("Fk_MsCOA")
                        txtCOADetail.Text = dtHeader.Rows(i).Item("COACode")
                        txtCOADetailName.Text = dtHeader.Rows(i).Item("COAName")
                        txtPrice.Text = dtHeader.Rows(i).Item("Price")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvItem.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("IntangibleAssetDetailName") = ""
                dr("Quantity") = ""
                dr("Fk_UomQuantity") = ""
                dr("UomQuantity") = ""
                dr("Fk_MsCOA") = ""
                dr("COACode") = ""
                dr("COAName") = ""
                dr("Price") = ""
                dtHeader.Rows.Add(dr)

                ViewState("IntangibleDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            Else
                ViewState("IntangibleDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
                CalculateSubTotalPrice()
            End If

        Catch ex As Exception
            gvItem.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub
    Protected Sub txtPrice_TextChanged(sender As Object, e As EventArgs) Handles txtPrice.TextChanged
        txtPrice.Text = FormatNumber(txtPrice.Text, 2)
    End Sub
    Public Sub CalculateSubTotalPrice()
        Try

            Dim bool_TotalPrice As Boolean

            Dim d_TotalPrice As Double = 0

            Double.TryParse(lblTotalPrice.Text, bool_TotalPrice)


            If bool_TotalPrice Then
                d_TotalPrice = Double.Parse(lblTotalPrice.Text)
                lblTotalPrice.Text = FormatNumber(lblTotalPrice.Text, 2)
            Else
                lblTotalPrice.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("IntangibleDetail")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalPrice.Text = FormatNumber(CDec(d_TotalPrice) + CDec(dtHeader.Rows(i)("Price")), 2)
            Next

            lblTotalPrice.Text = FormatNumber(ViewState("TotalPrice"), 2)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtCOADetail_TextChanged(sender As Object, e As EventArgs) Handles txtCOADetail.TextChanged
        Dim dsdata As New DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCOADetail.Value
        If cCOA.RetrieveCOAViewXLS(dsdata, strErrorMessage) Then
            txtCOADetailName.Text = cCOA.COAName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class