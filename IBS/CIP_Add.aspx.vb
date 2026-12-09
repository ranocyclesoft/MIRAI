Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class CIP_New
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            btnBrowseUomQuantity.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomQuantity.ClientID & "','" & txtUomQuantity.ClientID & "')")
                            txtUomQuantity.Attributes.Add("readonly", "readonly")

                            btnBrowseCIPDetailNameGR.Attributes.Add("onclick", "javascript:return OpenPopupGoodReceiveCIP('" & hfCIPDetailNameGR.ClientID & "','" & txtCIPDetailName.ClientID & "','" & txtQuantity.ClientID & "','" & txtUomQuantity.ClientID & "')")
                            'txtCIPDetailName.Attributes.Add("readonly", "readonly")
                            'txtQuantity.Attributes.Add("readonly", "readonly")
                            txtUomQuantity.Attributes.Add("readonly", "readonly")

                            btnBrowseCOADetail.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOADetail.ClientID & "','" & txtCOADetail.ClientID & "','" & txtCOADetailName.ClientID & "')")
                            txtCOADetail.Attributes.Add("readonly", "readonly")
                            txtCOADetailName.Attributes.Add("readonly", "readonly")

                            txtQuantity.Text = 0
                            txtPrice.Text = 0

                            ViewState("TotalPrice") = 0

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByCIP = Session("UserPK")
                            cAuditTrail.PICDateCIP = Date.Now
                            cAuditTrail.PageCIP = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionCIP = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailCIP(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim dtSource As DataTable = New DataTable()

                            dtSource.Columns.Add("Fk_TrGoodReceive")
                            dtSource.Columns.Add("CIPDetailName")
                            dtSource.Columns.Add("Quantity")
                            dtSource.Columns.Add("Fk_UomQuantity")
                            dtSource.Columns.Add("UomQuantity")
                            dtSource.Columns.Add("Fk_MsCOA")
                            dtSource.Columns.Add("COACode")
                            dtSource.Columns.Add("COAName")
                            dtSource.Columns.Add("Price")

                            Dim dr As DataRow
                            dr = dtSource.NewRow()
                            dr("Fk_TrGoodReceive") = ""
                            dr("CIPDetailName") = ""
                            dr("Quantity") = ""
                            dr("Fk_UomQuantity") = ""
                            dr("UomQuantity") = ""
                            dr("Fk_MsCOA") = ""
                            dr("COACode") = ""
                            dr("COAName") = ""
                            dr("Price") = ""

                            dtSource.Rows.Add(dr)

                            ViewState("CIPDetail") = dtSource

                            gvItem.DataSource = dtSource
                            gvItem.DataBind()

                            gvItem.Rows(0).Cells(7).Visible = False
                            gvItem.Rows(0).Cells(8).Visible = False
                            If String.IsNullOrEmpty(dtSource.Rows(0).Item(0).ToString) Then
                                dtSource.Rows.RemoveAt(0)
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
        Response.Redirect("CIP_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim cCounter As New ClsCounter
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCIPName.Text) Then
                strErrorMessage += "CIP Name Must Be Filled In.<br />"

            End If

            If String.IsNullOrEmpty(txtCIPMonth.Text) Then
                strErrorMessage += "CIP Month Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If


            Dim strCode As String
            cCounter.ModuleCounter = "Construction in Progress"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cCIP As New ClsAsset
            cCIP.CIPCode = strCode
            cCIP.CIPDate = lblDate.Text
            cCIP.CIPName = txtCIPName.Text
            cCIP.CIPValue = FormatNumber(lblTotalPrice.Text, 0)
            cCIP.CIPMonth = txtCIPMonth.Text
            cCIP.CIPDescription = txtDescription.Text
            cCIP.dtCIP = ViewState("CIPDetail")
            cCIP.PICByCIP = Session("UserPK")
            cCIP.PICDateCIP = Date.Now

            If cCIP.CreateCIP(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Construction In Progress' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeCIP = "Create New"
                cAuditTrail.PICByCIP = Session("UserPK")
                cAuditTrail.PICDateCIP = Date.Now
                cAuditTrail.PageCIP = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionCIP = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cCIP.CIPCode
                If Not cAuditTrail.CreateActionTrailCIP(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("CIP_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnAddCIPDetail_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddCIPDetail.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtCIPDetailName.Text) Then
                strErrorMessage += "CIP Detail Name Must Be Filled In.<br />"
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
            dtHeader = ViewState("CIPDetail")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrGoodReceive").ToString = hfCIPDetailNameGR.Value Then
                    If dtHeader.Rows(i).Item("CIPDetailName").ToString = txtCIPDetailName.Text Then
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
                End If

            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()

            If rdbCIPType.SelectedValue = "Manual" Then
                dr("Fk_TrGoodReceive") = 0
            Else
                dr("Fk_TrGoodReceive") = hfCIPDetailNameGR.Value
            End If

            dr("CIPDetailName") = txtCIPDetailName.Text
            dr("Quantity") = txtQuantity.Text
            dr("Fk_UomQuantity") = hfUomQuantity.Value
            dr("UomQuantity") = txtUomQuantity.Text
            dr("Fk_MsCOA") = hfCOADetail.Value
            dr("COACode") = txtCOADetail.Text
            dr("COAName") = txtCOADetailName.Text
            dr("Price") = txtPrice.Text
            dtHeader.Rows.Add(dr)

            hfCIPDetailNameGR.Value = 0
            txtCIPDetailName.Text = ""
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

            ViewState("CIPDetail") = dtHeader
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            TotalPrice.Visible = True

            rdbCIPType.Enabled = True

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
            dtHeader = ViewState("CIPDetail")
            ViewState("TotalPrice") -= dtHeader.Rows(e.RowIndex).Item("Price")
            Dim FkGoodReceive As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrGoodReceive")
            Dim FkUomQuantity As String = dtHeader.Rows(e.RowIndex).Item("Fk_UomQuantity")
            Dim FkCOA As String = dtHeader.Rows(e.RowIndex).Item("Fk_msCOA")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("CIPDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            Else
                ViewState("CIPDetail") = dtHeader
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
            dtHeader = ViewState("CIPDetail")
            gvItem.DataSource = dtHeader
            gvItem.DataBind()

            Dim RefNo1 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCIPDetailNameGR")
            Dim RefNo2 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblCIPDetailName")
            Dim RefNo3 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblQuantity")
            Dim RefNo4 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfUomQuantity")
            Dim RefNo5 As HiddenField = gvItem.Rows(gvItem.EditIndex).FindControl("hfCOADetail")
            Dim RefNo6 As Label = gvItem.Rows(gvItem.EditIndex).FindControl("lblPrice")

            ViewState("TotalPrice") -= dtHeader.Rows(gvItem.EditIndex).Item("Price")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrGoodReceive") = RefNo1.Value) And (dtHeader.Rows(i).Item("CIPDetailName") = RefNo2.Text) And (dtHeader.Rows(i).Item("Quantity") = RefNo3.Text) And (dtHeader.Rows(i).Item("Fk_UomQuantity") = RefNo4.Value) And (dtHeader.Rows(i).Item("Fk_MsCOA") = RefNo5.Value) And (dtHeader.Rows(i).Item("Price") = RefNo6.Text) Then
                        hfCIPDetailNameGR.Value = dtHeader.Rows(i).Item("Fk_TrGoodReceive")
                        txtCIPDetailName.Text = dtHeader.Rows(i).Item("CIPDetailName")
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

                dr("Fk_TrGoodReceive") = ""
                dr("CIPDetailName") = ""
                dr("Quantity") = ""
                dr("Fk_UomQuantity") = ""
                dr("UomQuantity") = ""
                dr("Fk_MsCOA") = ""
                dr("COACode") = ""
                dr("COAName") = ""
                dr("Price") = ""
                dtHeader.Rows.Add(dr)

                ViewState("CIPDetail") = dtHeader

                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
            Else
                ViewState("CIPDetail") = dtHeader
                gvItem.DataSource = dtHeader
                gvItem.DataBind()
                gvItem.Rows(0).Cells(7).Visible = False
                gvItem.Rows(0).Cells(8).Visible = False
                CalculateSubTotalPrice()
            End If

            rdbCIPType.Enabled = False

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
            dtHeader = ViewState("CIPDetail")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalPrice.Text = FormatNumber(CDec(d_TotalPrice) + CDec(dtHeader.Rows(i)("Price")), 2)
            Next

            lblTotalPrice.Text = FormatNumber(ViewState("TotalPrice"), 2)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub rdbCIPType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbCIPType.SelectedIndexChanged
        If rdbCIPType.SelectedValue = "Good Receive" Then
            btnBrowseCIPDetailNameGR.Visible = True
            'txtCIPDetailName.Enabled = False
            txtQuantity.Enabled = False
            txtUomQuantity.Enabled = False
            btnBrowseUomQuantity.Visible = False
            hfCIPDetailNameGR.Value = 0
            txtCIPDetailName.Text = ""
            txtQuantity.Text = 0
            hfUomQuantity.Value = 0
            txtUomQuantity.Text = ""
            hfCOADetail.Value = 0
            txtCOADetail.Text = ""
            txtCOADetailName.Text = ""
            txtPrice.Text = 0
        Else
            btnBrowseCIPDetailNameGR.Visible = False
            'txtCIPDetailName.Enabled = True
            txtQuantity.Enabled = True
            txtUomQuantity.Enabled = True
            btnBrowseUomQuantity.Visible = True
            hfCIPDetailNameGR.Value = 0
            txtCIPDetailName.Text = ""
            txtQuantity.Text = 0
            hfUomQuantity.Value = 0
            txtUomQuantity.Text = ""
            hfCOADetail.Value = 0
            txtCOADetail.Text = ""
            txtCOADetailName.Text = ""
            txtPrice.Text = 0
        End If
    End Sub

    Protected Sub txtCIPDetailName_TextChanged(sender As Object, e As EventArgs) Handles txtCIPDetailName.TextChanged
        If rdbCIPType.SelectedValue = "Good Receive" Then
            Dim cCIP As New ClsAsset
            cCIP.Pk_TrGoodReceiveCIP = hfCIPDetailNameGR.Value
            If cCIP.RetrieveGoodReceivePopCIPbypk(strErrorMessage) Then
                'txtCIPDetailName.Text = cCIP.GoodReceiveCodeCIP + " - " + cCIP.PurchasePartNameCIP
                txtCIPDetailName.Text = cCIP.PurchasePartNameCIP
                txtQuantity.Text = cCIP.QuantityCIP
                hfUomQuantity.Value = cCIP.Fk_UomQuantityCIP
                txtUomQuantity.Text = cCIP.UomQuantityCIP
            Else
                Throw New Exception(strErrorMessage)
            End If
        End If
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