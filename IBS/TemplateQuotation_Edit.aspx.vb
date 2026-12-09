Imports System.IO
Imports ClsMaxfoss
Public Class TemplateQuotation_Edit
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


                            btnBrowsePP.Attributes.Add("onclick", "javascript:return OpenPopupPurchasePart('" & hfPurchasePart.ClientID & "','" & txtPurchasePartCode.ClientID & "','" & txtPurchasePartName.ClientID & "')")
                            txtPurchasePartCode.Attributes.Add("readonly", "readonly")
                            txtPurchasePartName.Attributes.Add("readonly", "readonly")

                            btnBrowseToolingCode.Attributes.Add("onclick", "javascript:return OpenPopupTooling('" & hfToolingCode.ClientID & "','" & txtToolingCode.ClientID & "','" & txtToolingName.ClientID & "')")
                            txtToolingCode.Attributes.Add("readonly", "readonly")
                            txtToolingName.Attributes.Add("readonly", "readonly")

                            btnBrowseProcessCost.Attributes.Add("onclick", "javascript:return OpenPopupProcessCost('" & hfProcessCost.ClientID & "','" & txtProcessCost.ClientID & "')")
                            txtProcessCost.Attributes.Add("readonly", "readonly")

                            btnBrowseCurrencyPP.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrencyPP.ClientID & "','" & txtCurrencyPP.ClientID & "')")
                            txtCurrencyPP.Attributes.Add("readonly", "readonly")

                            btnBrowseCurrencyMaterial.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrencyMaterial.ClientID & "','" & txtCurrencyMaterial.ClientID & "')")
                            txtCurrencyMaterial.Attributes.Add("readonly", "readonly")

                            btnBrowseUomCTSec.Attributes.Add("onclick", "javascript:return OpenPopupUOM('" & hfUomCTSec.ClientID & "','" & txtUomCTSec.ClientID & "')")
                            txtUomCTSec.Attributes.Add("readonly", "readonly")

                            btnBrowseMaterial.Attributes.Add("onclick", "javascript:return OpenPopupWarehouseStockQuotation('" & hfMaterial.ClientID & "','" & txtMaterial.ClientID & "')")
                            txtMaterial.Attributes.Add("readonly", "readonly")

                            ViewState("TotalAmount") = 0
                            ViewState("TotalPartValue") = 0
                            ViewState("TotalProcessValue") = 0
                            ViewState("TotalCostPiece") = 0
                            ViewState("TotalOtherValue") = 0

                            If String.IsNullOrEmpty(Session("TemplateQuotationEdit.Code").ToString) Then
                                Response.Redirect("TemplateQuotation_View.aspx")
                            End If
                            Dim PkId As String = Session("TemplateQuotationEdit.Code")

                            Dim cTemplateQuotation As New clsQuotation
                            cTemplateQuotation.Pk_MsTemplateQuotation = PkId
                            If cTemplateQuotation.RetrieveTemplateQuotationbypk(strErrorMessage) Then
                                txtTemplateQuotationCode.Text = cTemplateQuotation.TemplateQuotationCode
                                txtTemplateQuotationName.Text = cTemplateQuotation.TemplateQuotationName
                                txtDescription.Text = cTemplateQuotation.TemplateQuotationDescription
                                lblTotalAmount.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalAmount, 2)
                                lblTotalPartValue.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalPartValue, 2)
                                lblTotalProcessValue.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalProcessValue, 2)
                                lblTotalCostPiece.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalCostPiece, 2)
                                lblTotalOtherValue.Text = FormatNumber(cTemplateQuotation.TemplateQuotationTotalOtherValue, 2)

                                Dim dsMaterial As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationMaterial(dsMaterial, strErrorMessage) Then
                                    ViewState("Material") = ""
                                    Dim dtMaterial As DataTable = dsMaterial.Tables(0)

                                    Dim TotalAmount As Decimal
                                    For Each dtTotalAmount As DataRow In dtMaterial.Rows
                                        TotalAmount += dtTotalAmount.Item("Amount")
                                    Next
                                    ViewState("TotalAmount") = TotalAmount

                                    ViewState("Material") = dtMaterial
                                    If dtMaterial.Rows.Count = 0 Then
                                        dtMaterial.Rows.Add()
                                        gvMaterial.DataSource = dtMaterial
                                        gvMaterial.DataBind()
                                        gvMaterial.Rows(0).Cells(6).Visible = False
                                        gvMaterial.Rows(0).Cells(7).Visible = False
                                    Else
                                        gvMaterial.DataSource = dtMaterial
                                        gvMaterial.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsPurchasePart As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationPurchasePart(dsPurchasePart, strErrorMessage) Then
                                    ViewState("PurchasePart") = ""
                                    Dim dtPurchasePart As DataTable = dsPurchasePart.Tables(0)

                                    Dim TotalPartValue As Decimal
                                    For Each dtTotalPartValue As DataRow In dtPurchasePart.Rows
                                        TotalPartValue += dtTotalPartValue.Item("PartValue")
                                    Next
                                    ViewState("TotalPartValue") = TotalPartValue

                                    ViewState("PurchasePart") = dtPurchasePart
                                    If dtPurchasePart.Rows.Count = 0 Then
                                        dtPurchasePart.Rows.Add()
                                        gvPurchasePart.DataSource = dtPurchasePart
                                        gvPurchasePart.DataBind()
                                        gvPurchasePart.Rows(0).Cells(7).Visible = False
                                        gvPurchasePart.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvPurchasePart.DataSource = dtPurchasePart
                                        gvPurchasePart.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsProcessCost As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationProcessCost(dsProcessCost, strErrorMessage) Then
                                    ViewState("ProcessCost") = ""
                                    Dim dtProcessCost As DataTable = dsProcessCost.Tables(0)

                                    Dim TotalProcessValue As Decimal
                                    For Each dtTotalProcessValue As DataRow In dtProcessCost.Rows
                                        TotalProcessValue += dtTotalProcessValue.Item("ProcessesValue")
                                    Next
                                    ViewState("TotalProcessValue") = TotalProcessValue

                                    ViewState("ProcessCost") = dtProcessCost
                                    If dtProcessCost.Rows.Count = 0 Then
                                        dtProcessCost.Rows.Add()
                                        gvProcessCost.DataSource = dtProcessCost
                                        gvProcessCost.DataBind()
                                        gvProcessCost.Rows(0).Cells(7).Visible = False
                                        gvProcessCost.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvProcessCost.DataSource = dtProcessCost
                                        gvProcessCost.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If


                                Dim dsOther As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationOther(dsOther, strErrorMessage) Then
                                    ViewState("Other") = ""
                                    Dim dtOther As DataTable = dsOther.Tables(0)

                                    Dim TotalOtherValue As Decimal
                                    For Each dtTotalOtherValue As DataRow In dtOther.Rows
                                        TotalOtherValue += dtTotalOtherValue.Item("OtherValue")
                                    Next
                                    ViewState("TotalOtherValue") = TotalOtherValue


                                    ViewState("Other") = dtOther
                                    If dtOther.Rows.Count = 0 Then
                                        dtOther.Rows.Add()
                                        gvOther.DataSource = dtOther
                                        gvOther.DataBind()
                                        gvOther.Rows(0).Cells(5).Visible = False
                                        gvOther.Rows(0).Cells(6).Visible = False
                                    Else
                                        gvOther.DataSource = dtOther
                                        gvOther.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsTooling As New DataSet
                                If cTemplateQuotation.RetrieveTemplateQuotationTooling(dsTooling, strErrorMessage) Then
                                    ViewState("Tooling") = ""
                                    Dim dtTooling As DataTable = dsTooling.Tables(0)

                                    Dim TotalCostPiece As Decimal
                                    For Each dtTotalCostPiece As DataRow In dtTooling.Rows
                                        TotalCostPiece += dtTotalCostPiece.Item("CostPiece")
                                    Next
                                    ViewState("TotalCostPiece") = TotalCostPiece

                                    ViewState("Tooling") = dtTooling
                                    If dtTooling.Rows.Count = 0 Then
                                        dtTooling.Rows.Add()
                                        gvTooling.DataSource = dtTooling
                                        gvTooling.DataBind()
                                        gvTooling.Rows(0).Cells(7).Visible = False
                                        gvTooling.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvTooling.DataSource = dtTooling
                                        gvTooling.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsQuotation
                            cAuditTrail.PICByTemplateQuotation = Session("UserPK")

                            cAuditTrail.PICDateTemplateQuotation = Date.Now
                            cAuditTrail.PageTemplateQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                            cAuditTrail.DescriptionTemplateQuotation = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailTemplateQuotation(strErrorMessage) Then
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
        Response.Redirect("TemplateQuotation_View.aspx")
    End Sub
    Protected Sub btnAddMaterial_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddMaterial.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfMaterial.Value) Then
                strErrorMessage += "Material Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCostMaterial.Text) Then
                strErrorMessage += "Cost Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(hfCurrencyMaterial.Value) Then
                strErrorMessage += "Currency Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtConsumption.Text) Then
                strErrorMessage += "Consumption Piece Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtAmount.Text) Then
                strErrorMessage += "Amount Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("Material")

            For i As Integer = 0 To dtMaterial.Rows.Count - 1
                If dtMaterial.Rows(i).Item("Fk_MsMaterial").ToString = hfMaterial.Value Then
                    If dtMaterial.Rows(i).Item("MaterialName").ToString = txtMaterial.Text Then
                        If dtMaterial.Rows(i).Item("Fk_MsCurrency").ToString = hfCurrencyMaterial.Value Then
                            If dtMaterial.Rows(i).Item("CurrencyName").ToString = txtCurrencyMaterial.Text Then
                                If dtMaterial.Rows(i).Item("Consumption").ToString = txtConsumption.Text Then
                                    If dtMaterial.Rows(i).Item("Cost").ToString = txtCostMaterial.Text Then
                                        If dtMaterial.Rows(i).Item("Amount").ToString = txtAmount.Text Then
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If


            Next

            Dim drMaterial As DataRow
            drMaterial = dtMaterial.NewRow()
            drMaterial("Fk_MsMaterial") = hfMaterial.Value
            drMaterial("MaterialName") = txtMaterial.Text
            drMaterial("Fk_MsCurrency") = hfCurrencyMaterial.Value
            drMaterial("CurrencyName") = txtCurrencyMaterial.Text
            drMaterial("Consumption") = txtConsumption.Text
            drMaterial("Cost") = txtCostMaterial.Text
            drMaterial("Amount") = txtAmount.Text
            dtMaterial.Rows.Add(drMaterial)

            hfMaterial.Value = ""
            txtMaterial.Text = ""
            hfCurrencyMaterial.Value = ""
            txtCurrencyMaterial.Text = ""
            txtConsumption.Text = ""
            txtCostMaterial.Text = ""
            txtAmount.Text = ""

            If String.IsNullOrEmpty(dtMaterial.Rows(0).Item(0).ToString) Then
                dtMaterial.Rows.RemoveAt(0)
            End If

            ViewState("TotalAmount") += dtMaterial.Rows(dtMaterial.Rows.Count - 1).Item("Amount")

            ViewState("Material") = dtMaterial
            gvMaterial.DataSource = dtMaterial
            gvMaterial.DataBind()

            TotalAmount.Visible = True
            CalculateSubTotalMaterial()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvMaterial_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvMaterial.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvMaterial_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvMaterial.RowDeleting
        Try
            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("Material")
            ViewState("TotalAmount") -= dtMaterial.Rows(e.RowIndex).Item("Amount")
            Dim FkMaterial As String = dtMaterial.Rows(e.RowIndex).Item("Fk_MsMaterial")
            Dim FkCurrency As String = dtMaterial.Rows(e.RowIndex).Item("Fk_MsCurrency")

            dtMaterial.Rows.RemoveAt(e.RowIndex)
            lblTotalAmount.Text = "0"

            If dtMaterial.Rows.Count = 0 Then
                dtMaterial.Rows.Add()

                ViewState("Material") = dtMaterial

                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(6).Visible = False
                gvMaterial.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Material") = dtMaterial
                CalculateSubTotalMaterial()
                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
            End If



        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvMaterial_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvMaterial.RowEditing
        Try
            gvMaterial.EditIndex = e.NewEditIndex
            Dim dtMaterial As New DataTable
            dtMaterial = ViewState("Material")

            gvMaterial.DataSource = dtMaterial
            gvMaterial.DataBind()

            Dim RefNo1 As HiddenField = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("hfMaterial")
            Dim RefNo2 As HiddenField = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("hfCurrencyMaterial")
            Dim RefNo3 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblConsumption")
            Dim RefNo4 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblCostMaterial")
            Dim RefNo5 As Label = gvMaterial.Rows(gvMaterial.EditIndex).FindControl("lblAmount")


            ViewState("TotalAmount") -= dtMaterial.Rows(gvMaterial.EditIndex).Item("Amount")


            If dtMaterial.Rows.Count >= 1 Then
                For i As Integer = 0 To dtMaterial.Rows.Count - 1
                    If (dtMaterial.Rows(i).Item("Fk_MsMaterial") = RefNo1.Value) And (dtMaterial.Rows(i).Item("Fk_MsCurrency") = RefNo2.Value) And (dtMaterial.Rows(i).Item("Consumption") = RefNo3.Text) And (dtMaterial.Rows(i).Item("Cost") = RefNo4.Text) And (dtMaterial.Rows(i).Item("Amount") = RefNo5.Text) Then
                        hfMaterial.Value = dtMaterial.Rows(i).Item("Fk_MsMaterial")
                        txtMaterial.Text = dtMaterial.Rows(i).Item("MaterialName")
                        hfCurrencyMaterial.Value = dtMaterial.Rows(i).Item("Fk_MsCurrency")
                        txtCurrencyMaterial.Text = dtMaterial.Rows(i).Item("CurrencyName")
                        txtConsumption.Text = dtMaterial.Rows(i).Item("Consumption")
                        txtCostMaterial.Text = dtMaterial.Rows(i).Item("Cost")
                        txtAmount.Text = dtMaterial.Rows(i).Item("Amount")
                        dtMaterial.Rows.Remove(dtMaterial.Rows(i))

                        Exit For
                    End If
                Next
            End If
            gvMaterial.EditIndex = -1
            If dtMaterial.Rows.Count = 0 Then
                Dim drMaterial As DataRow
                drMaterial = dtMaterial.NewRow()

                drMaterial("Fk_MsMaterial") = ""
                drMaterial("MaterialName") = ""
                drMaterial("Fk_MsCurrency") = ""
                drMaterial("CurrencyName") = ""
                drMaterial("Consumption") = ""
                drMaterial("Cost") = ""
                drMaterial("Amount") = ""
                dtMaterial.Rows.Add(drMaterial)


                ViewState("Material") = dtMaterial
                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(6).Visible = False
                gvMaterial.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Material") = dtMaterial
                gvMaterial.DataSource = dtMaterial
                gvMaterial.DataBind()
                gvMaterial.Rows(0).Cells(6).Visible = False
                gvMaterial.Rows(0).Cells(7).Visible = False
                CalculateSubTotalMaterial()
            End If

        Catch ex As Exception
            gvMaterial.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddPurchasePart_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddPurchasePart.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfPurchasePart.Value) Then
                strErrorMessage += "Purchase Part Code Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtQuantity.Text) Then
                strErrorMessage += "Quantity Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(hfCurrencyPP.Value) Then
                strErrorMessage += "Currency Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCostPiecePurchasePart.Text) Then
                strErrorMessage += "Cost Piece Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtPartValue.Text) Then
                strErrorMessage += "Part Value Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("PurchasePart")

            For i As Integer = 0 To dtPurchasePart.Rows.Count - 1
                If dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart").ToString = hfPurchasePart.Value Then
                    If dtPurchasePart.Rows(i).Item("PurchasePartCode").ToString = txtPurchasePartCode.Text Then
                        If dtPurchasePart.Rows(i).Item("PurchasePartName").ToString = txtPurchasePartName.Text Then
                            If dtPurchasePart.Rows(i).Item("Quantity").ToString = txtQuantity.Text Then
                                If dtPurchasePart.Rows(i).Item("Fk_MsCurrency").ToString = hfCurrencyPP.Value Then
                                    If dtPurchasePart.Rows(i).Item("CurrencyName").ToString = txtCurrencyPP.Text Then
                                        If dtPurchasePart.Rows(i).Item("CostPiece").ToString = txtCostPiecePurchasePart.Text Then
                                            If dtPurchasePart.Rows(i).Item("PartValue").ToString = txtPartValue.Text Then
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

            Dim drPurchasePart As DataRow
            drPurchasePart = dtPurchasePart.NewRow()
            drPurchasePart("Fk_MsPurchasePart") = hfPurchasePart.Value
            drPurchasePart("PurchasePartCode") = txtPurchasePartCode.Text
            drPurchasePart("PurchasePartName") = txtPurchasePartName.Text
            drPurchasePart("Quantity") = txtQuantity.Text
            drPurchasePart("Fk_MsCurrency") = hfCurrencyPP.Value
            drPurchasePart("CurrencyName") = txtCurrencyPP.Text
            drPurchasePart("CostPiece") = txtCostPiecePurchasePart.Text
            drPurchasePart("PartValue") = txtPartValue.Text
            dtPurchasePart.Rows.Add(drPurchasePart)

            hfPurchasePart.Value = ""
            txtPurchasePartCode.Text = ""
            txtPurchasePartName.Text = ""
            txtQuantity.Text = ""
            hfCurrencyPP.Value = ""
            txtCurrencyPP.Text = ""
            txtCostPiecePurchasePart.Text = ""
            txtPartValue.Text = ""

            If String.IsNullOrEmpty(dtPurchasePart.Rows(0).Item(0).ToString) Then
                dtPurchasePart.Rows.RemoveAt(0)
            End If

            ViewState("TotalPartValue") += dtPurchasePart.Rows(dtPurchasePart.Rows.Count - 1).Item("PartValue")

            ViewState("PurchasePart") = dtPurchasePart
            gvPurchasePart.DataSource = dtPurchasePart
            gvPurchasePart.DataBind()

            TotalPartValue.Visible = True
            CalculateSubTotalPurchasePart()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPurchasePart_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPurchasePart.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvPurchasePart_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvPurchasePart.RowDeleting
        Try
            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("PurchasePart")
            ViewState("TotalPartValue") -= dtPurchasePart.Rows(e.RowIndex).Item("PartValue")

            Dim FkPurchasePart As String = dtPurchasePart.Rows(e.RowIndex).Item("Fk_MsPurchasePart")
            Dim FkCurrency As String = dtPurchasePart.Rows(e.RowIndex).Item("Fk_MsCurrency")

            dtPurchasePart.Rows.RemoveAt(e.RowIndex)

            lblTotalPartValue.Text = "0"

            If dtPurchasePart.Rows.Count = 0 Then
                dtPurchasePart.Rows.Add()

                ViewState("PurchasePart") = dtPurchasePart

                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(7).Visible = False
                gvPurchasePart.Rows(0).Cells(8).Visible = False
            Else
                ViewState("PurchasePart") = dtPurchasePart
                CalculateSubTotalPurchasePart()
                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchasePart_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvPurchasePart.RowEditing
        Try
            gvPurchasePart.EditIndex = e.NewEditIndex
            Dim dtPurchasePart As New DataTable
            dtPurchasePart = ViewState("PurchasePart")

            gvPurchasePart.DataSource = dtPurchasePart
            gvPurchasePart.DataBind()
            Dim RefNo1 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfPurchasePart")
            Dim RefNo2 As Label = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("lblQuantity")
            Dim RefNo3 As HiddenField = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("hfCurrencyPP")
            Dim RefNo4 As Label = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("lblCostPiecePP")
            Dim RefNo5 As Label = gvPurchasePart.Rows(gvPurchasePart.EditIndex).FindControl("lblPartValue")

            ViewState("TotalPartValue") -= dtPurchasePart.Rows(gvPurchasePart.EditIndex).Item("PartValue")

            If dtPurchasePart.Rows.Count >= 1 Then
                For i As Integer = 0 To dtPurchasePart.Rows.Count - 1
                    If (dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart") = RefNo1.Value) And (dtPurchasePart.Rows(i).Item("Quantity") = RefNo2.Text) And (dtPurchasePart.Rows(i).Item("Fk_MsCurrency") = RefNo3.Value) And (dtPurchasePart.Rows(i).Item("CostPiece") = RefNo4.Text) And (dtPurchasePart.Rows(i).Item("PartValue") = RefNo5.Text) Then
                        hfPurchasePart.Value = dtPurchasePart.Rows(i).Item("Fk_MsPurchasePart")
                        txtPurchasePartCode.Text = dtPurchasePart.Rows(i).Item("PurchasePartCode")
                        txtPurchasePartName.Text = dtPurchasePart.Rows(i).Item("PurchasePartName")
                        txtQuantity.Text = dtPurchasePart.Rows(i).Item("Quantity")
                        hfCurrencyPP.Value = dtPurchasePart.Rows(i).Item("Fk_MsCurrency")
                        txtCurrencyPP.Text = dtPurchasePart.Rows(i).Item("CurrencyName")
                        txtCostPiecePurchasePart.Text = dtPurchasePart.Rows(i).Item("CostPiece")
                        txtPartValue.Text = dtPurchasePart.Rows(i).Item("PartValue")
                        dtPurchasePart.Rows.Remove(dtPurchasePart.Rows(i))

                        Exit For
                    End If
                Next
            End If
            gvPurchasePart.EditIndex = -1
            If dtPurchasePart.Rows.Count = 0 Then
                Dim drPurchasePart As DataRow
                drPurchasePart = dtPurchasePart.NewRow()

                drPurchasePart("Fk_MsPurchasePart") = ""
                drPurchasePart("PurchasePartCode") = ""
                drPurchasePart("PurchasePartName") = ""
                drPurchasePart("Quantity") = ""
                drPurchasePart("Fk_MsCurrency") = ""
                drPurchasePart("CurrencyName") = ""
                drPurchasePart("CostPiece") = ""
                drPurchasePart("PartValue") = ""
                dtPurchasePart.Rows.Add(drPurchasePart)

                ViewState("PurchasePart") = dtPurchasePart

                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(7).Visible = False
                gvPurchasePart.Rows(0).Cells(8).Visible = False
            Else
                ViewState("PurchasePart") = dtPurchasePart
                gvPurchasePart.DataSource = dtPurchasePart
                gvPurchasePart.DataBind()
                gvPurchasePart.Rows(0).Cells(7).Visible = False
                gvPurchasePart.Rows(0).Cells(8).Visible = False
                CalculateSubTotalPurchasePart()
            End If

        Catch ex As Exception
            gvPurchasePart.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddProcessCost_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddProcessCost.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtProcesses.Text) Then
                strErrorMessage += "Processes Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(hfProcessCost.Value) Then
                strErrorMessage += "ProcessCost Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCTSec.Text) Then
                strErrorMessage += "CT Sec Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(hfUomCTSec.Value) Then
                strErrorMessage += "Uom CT Sec Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCavity.Text) Then
                strErrorMessage += "Cavity Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtPrepareHour.Text) Then
                strErrorMessage += "Prepare Hour Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtProcessesValue.Text) Then
                strErrorMessage += "Processes Value Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("ProcessCost")

            For i As Integer = 0 To dtProcessCost.Rows.Count - 1
                If dtProcessCost.Rows(i).Item("Processes").ToString = txtProcesses.Text Then
                    If dtProcessCost.Rows(i).Item("Fk_MsProcess").ToString = hfProcessCost.Value Then
                        If dtProcessCost.Rows(i).Item("ProcessCostName").ToString = txtProcessCost.Text Then
                            If dtProcessCost.Rows(i).Item("CTSec").ToString = txtCTSec.Text Then
                                If dtProcessCost.Rows(i).Item("Fk_UomCTSec").ToString = hfUomCTSec.Value Then
                                    If dtProcessCost.Rows(i).Item("UomCTSec").ToString = txtUomCTSec.Text Then
                                        If dtProcessCost.Rows(i).Item("Cavity").ToString = txtCavity.Text Then
                                            If dtProcessCost.Rows(i).Item("PrepareHour").ToString = txtPrepareHour.Text Then
                                                If dtProcessCost.Rows(i).Item("ProcessesValue").ToString = txtProcessesValue.Text Then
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

            Dim drProcessCost As DataRow
            drProcessCost = dtProcessCost.NewRow()
            drProcessCost("Processes") = txtProcesses.Text
            drProcessCost("Fk_MsProcess") = hfProcessCost.Value
            drProcessCost("ProcessCostName") = txtProcessCost.Text
            drProcessCost("CTSec") = txtCTSec.Text
            drProcessCost("Fk_UomCTSec") = hfUomCTSec.Value
            drProcessCost("UomCTSec") = txtUomCTSec.Text
            drProcessCost("Cavity") = txtCavity.Text
            drProcessCost("PrepareHour") = txtPrepareHour.Text
            drProcessCost("ProcessesValue") = txtProcessesValue.Text
            dtProcessCost.Rows.Add(drProcessCost)

            txtProcesses.Text = ""
            hfProcessCost.Value = ""
            txtProcessCost.Text = ""
            txtCTSec.Text = ""
            hfUomCTSec.Value = ""
            txtUomCTSec.Text = ""
            txtCavity.Text = ""
            txtPrepareHour.Text = ""
            txtProcessesValue.Text = ""

            If String.IsNullOrEmpty(dtProcessCost.Rows(0).Item(0).ToString) Then
                dtProcessCost.Rows.RemoveAt(0)
            End If

            ViewState("TotalProcessValue") += dtProcessCost.Rows(dtProcessCost.Rows.Count - 1).Item("ProcessesValue")

            ViewState("ProcessCost") = dtProcessCost
            gvProcessCost.DataSource = dtProcessCost
            gvProcessCost.DataBind()

            TotalProcessValue.Visible = True
            CalculateSubTotalProcessCost()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvProcessCost_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvProcessCost.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvProcessCost_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvProcessCost.RowDeleting
        Try
            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("ProcessCost")
            ViewState("TotalProcessValue") -= dtProcessCost.Rows(e.RowIndex).Item("ProcessesValue")

            Dim FkPurchasePart As String = dtProcessCost.Rows(e.RowIndex).Item("Fk_MsProcess")

            dtProcessCost.Rows.RemoveAt(e.RowIndex)

            lblTotalProcessValue.Text = "0"

            If dtProcessCost.Rows.Count = 0 Then
                dtProcessCost.Rows.Add()

                ViewState("ProcessCost") = dtProcessCost

                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(8).Visible = False
                gvProcessCost.Rows(0).Cells(9).Visible = False
            Else
                ViewState("ProcessCost") = dtProcessCost
                CalculateSubTotalProcessCost()
                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvProcessCost_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvProcessCost.RowEditing
        Try
            gvProcessCost.EditIndex = e.NewEditIndex
            Dim dtProcessCost As New DataTable
            dtProcessCost = ViewState("ProcessCost")

            gvProcessCost.DataSource = dtProcessCost
            gvProcessCost.DataBind()
            Dim RefNo1 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblProcesses")
            Dim RefNo2 As HiddenField = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("hfProcessCost")
            Dim RefNo3 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblCTSec")
            Dim RefNo4 As HiddenField = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("hfUomCTSec")
            Dim RefNo5 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblCavity")
            Dim RefNo6 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblPrepareHour")
            Dim RefNo7 As Label = gvProcessCost.Rows(gvProcessCost.EditIndex).FindControl("lblProcessesValue")

            ViewState("TotalProcessValue") -= dtProcessCost.Rows(gvProcessCost.EditIndex).Item("ProcessesValue")

            If dtProcessCost.Rows.Count >= 1 Then
                For i As Integer = 0 To dtProcessCost.Rows.Count - 1
                    If (dtProcessCost.Rows(i).Item("Processes") = RefNo1.Text) And (dtProcessCost.Rows(i).Item("Fk_MsProcess") = RefNo2.Value) And (dtProcessCost.Rows(i).Item("CTSec") = RefNo3.Text) And (dtProcessCost.Rows(i).Item("Fk_UomCTSec") = RefNo4.Value) And (dtProcessCost.Rows(i).Item("Cavity") = RefNo5.Text) And (dtProcessCost.Rows(i).Item("PrepareHour") = RefNo6.Text) And (dtProcessCost.Rows(i).Item("ProcessesValue") = RefNo7.Text) Then
                        txtProcesses.Text = dtProcessCost.Rows(i).Item("Processes")
                        hfProcessCost.Value = dtProcessCost.Rows(i).Item("Fk_MsProcess")
                        txtProcessCost.Text = dtProcessCost.Rows(i).Item("ProcessCostName")
                        txtCTSec.Text = dtProcessCost.Rows(i).Item("CTSec")
                        hfUomCTSec.Value = dtProcessCost.Rows(i).Item("Fk_UomCTSec")
                        txtUomCTSec.Text = dtProcessCost.Rows(i).Item("UomCTSec")
                        txtCavity.Text = dtProcessCost.Rows(i).Item("Cavity")
                        txtPrepareHour.Text = dtProcessCost.Rows(i).Item("PrepareHour")
                        txtProcessesValue.Text = dtProcessCost.Rows(i).Item("ProcessesValue")
                        dtProcessCost.Rows.Remove(dtProcessCost.Rows(i))


                        Exit For
                    End If
                Next
            End If
            gvProcessCost.EditIndex = -1
            If dtProcessCost.Rows.Count = 0 Then
                Dim drProcessCost As DataRow
                drProcessCost = dtProcessCost.NewRow()

                drProcessCost("Processes") = ""
                drProcessCost("Fk_MsProcess") = ""
                drProcessCost("ProcessCostName") = ""
                drProcessCost("CTSec") = ""
                drProcessCost("Fk_UomCTSec") = ""
                drProcessCost("UomCTSec") = ""
                drProcessCost("Cavity") = ""
                drProcessCost("PrepareHour") = ""
                drProcessCost("ProcessesValue") = ""
                dtProcessCost.Rows.Add(drProcessCost)

                ViewState("ProcessCost") = dtProcessCost

                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(8).Visible = False
                gvProcessCost.Rows(0).Cells(9).Visible = False
            Else
                ViewState("ProcessCost") = dtProcessCost
                gvProcessCost.DataSource = dtProcessCost
                gvProcessCost.DataBind()
                gvProcessCost.Rows(0).Cells(8).Visible = False
                gvProcessCost.Rows(0).Cells(9).Visible = False
                CalculateSubTotalProcessCost()
            End If

        Catch ex As Exception
            gvProcessCost.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddOther_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddOther.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtOthers.Text) Then
                strErrorMessage += "Others Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCostOther.Text) Then
                strErrorMessage += "Cost Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtPiece.Text) Then
                strErrorMessage += "Piece Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtOtherValue.Text) Then
                strErrorMessage += "Other Value Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtOther As New DataTable
            dtOther = ViewState("Other")

            For i As Integer = 0 To dtOther.Rows.Count - 1
                If dtOther.Rows(i).Item("Others").ToString = txtOthers.Text Then
                    If dtOther.Rows(i).Item("Cost").ToString = txtCostOther.Text Then
                        If dtOther.Rows(i).Item("Pieces").ToString = txtPiece.Text Then
                            If dtOther.Rows(i).Item("OtherValue").ToString = txtOtherValue.Text Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                End If
            Next

            Dim drOther As DataRow
            drOther = dtOther.NewRow()
            drOther("Others") = txtOthers.Text
            drOther("Cost") = txtCostOther.Text
            drOther("Pieces") = txtPiece.Text
            drOther("OtherValue") = txtOtherValue.Text
            dtOther.Rows.Add(drOther)

            txtOthers.Text = ""
            txtCostOther.Text = ""
            txtPiece.Text = ""
            txtOtherValue.Text = ""

            If String.IsNullOrEmpty(dtOther.Rows(0).Item(0).ToString) Then
                dtOther.Rows.RemoveAt(0)
            End If

            ViewState("TotalOtherValue") += dtOther.Rows(dtOther.Rows.Count - 1).Item("OtherValue")

            ViewState("Other") = dtOther
            gvOther.DataSource = dtOther
            gvOther.DataBind()


            TotalOtherValue.Visible = True
            CalculateSubTotalOther()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOther_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvOther.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvOther_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvOther.RowDeleting
        Try
            Dim dtOther As New DataTable
            dtOther = ViewState("Other")
            ViewState("TotalOtherValue") -= dtOther.Rows(e.RowIndex).Item("OtherValue")

            dtOther.Rows.RemoveAt(e.RowIndex)

            lblTotalOtherValue.Text = "0"

            If dtOther.Rows.Count = 0 Then
                dtOther.Rows.Add()

                ViewState("Other") = dtOther

                gvOther.DataSource = dtOther
                gvOther.DataBind()
                gvOther.Rows(0).Cells(5).Visible = False
                gvOther.Rows(0).Cells(6).Visible = False
            Else
                ViewState("Other") = dtOther
                CalculateSubTotalOther()
                gvOther.DataSource = dtOther
                gvOther.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvOther_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvOther.RowEditing
        Try
            gvOther.EditIndex = e.NewEditIndex
            Dim dtOther As New DataTable
            dtOther = ViewState("Other")

            gvOther.DataSource = dtOther
            gvOther.DataBind()

            Dim RefNo1 As Label = gvOther.Rows(gvOther.EditIndex).FindControl("lblOthers")
            Dim RefNo2 As Label = gvOther.Rows(gvOther.EditIndex).FindControl("lblCostOther")
            Dim RefNo3 As Label = gvOther.Rows(gvOther.EditIndex).FindControl("lblPieces")
            Dim RefNo4 As Label = gvOther.Rows(gvOther.EditIndex).FindControl("lblOtherValue")

            ViewState("TotalOtherValue") -= dtOther.Rows(gvOther.EditIndex).Item("OtherValue")

            If dtOther.Rows.Count >= 1 Then
                For i As Integer = 0 To dtOther.Rows.Count - 1
                    If (dtOther.Rows(i).Item("Others") = RefNo1.Text) And (dtOther.Rows(i).Item("Cost") = RefNo2.Text) And (dtOther.Rows(i).Item("Pieces") = RefNo3.Text) And (dtOther.Rows(i).Item("OtherValue") = RefNo4.Text) Then
                        txtOthers.Text = dtOther.Rows(i).Item("Others")
                        txtCostOther.Text = dtOther.Rows(i).Item("Cost")
                        txtPiece.Text = dtOther.Rows(i).Item("Pieces")
                        txtOtherValue.Text = dtOther.Rows(i).Item("OtherValue")
                        dtOther.Rows.Remove(dtOther.Rows(i))
                        Exit For
                    End If
                Next
            End If

            gvOther.EditIndex = -1
            If dtOther.Rows.Count = 0 Then

                Dim drOther As DataRow
                drOther = dtOther.NewRow()
                drOther("Others") = ""
                drOther("Cost") = ""
                drOther("Pieces") = ""
                drOther("OtherValue") = ""
                dtOther.Rows.Add(drOther)


                ViewState("Other") = dtOther

                gvOther.DataSource = dtOther
                gvOther.DataBind()
                gvOther.Rows(0).Cells(5).Visible = False
                gvOther.Rows(0).Cells(6).Visible = False
            Else
                ViewState("Other") = dtOther
                gvOther.DataSource = dtOther
                gvOther.DataBind()
                gvOther.Rows(0).Cells(5).Visible = False
                gvOther.Rows(0).Cells(6).Visible = False
                CalculateSubTotalOther()
            End If

        Catch ex As Exception
            gvOther.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddTooling_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddTooling.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfToolingCode.Value) Then
                strErrorMessage += "Tooling Code Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtToolingValue.Text) Then
                strErrorMessage += "Tooling Value Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtMonth.Text) Then
                strErrorMessage += "Month Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtDepreciation.Text) Then
                strErrorMessage += "Depreciation Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtCostPieceTooling.Text) Then
                strErrorMessage += "Cost Piece Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtTooling As New DataTable
            dtTooling = ViewState("Tooling")

            For i As Integer = 0 To dtTooling.Rows.Count - 1
                If dtTooling.Rows(i).Item("Fk_MsTooling").ToString = hfToolingCode.Value Then
                    If dtTooling.Rows(i).Item("ToolingCode").ToString = txtToolingCode.Text Then
                        If dtTooling.Rows(i).Item("ToolingName").ToString = txtToolingName.Text Then
                            If dtTooling.Rows(i).Item("ToolingValue").ToString = txtToolingValue.Text Then
                                If dtTooling.Rows(i).Item("Month").ToString = txtMonth.Text Then
                                    If dtTooling.Rows(i).Item("Depreciation").ToString = txtDepreciation.Text Then
                                        If dtTooling.Rows(i).Item("CostPiece").ToString = txtCostPieceTooling.Text Then
                                            Throw New Exception(strErrorMessage)
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If

            Next

            Dim drTooling As DataRow
            drTooling = dtTooling.NewRow()
            drTooling("Fk_MsTooling") = hfToolingCode.Value
            drTooling("ToolingCode") = txtToolingCode.Text
            drTooling("ToolingName") = txtToolingName.Text
            drTooling("ToolingValue") = txtToolingValue.Text
            drTooling("Month") = txtMonth.Text
            drTooling("Depreciation") = txtDepreciation.Text
            drTooling("CostPiece") = txtCostPieceTooling.Text
            dtTooling.Rows.Add(drTooling)


            hfToolingCode.Value = ""
            txtToolingCode.Text = ""
            txtToolingName.Text = ""
            txtToolingValue.Text = ""
            txtMonth.Text = ""
            txtDepreciation.Text = ""
            txtCostPieceTooling.Text = ""

            If String.IsNullOrEmpty(dtTooling.Rows(0).Item(0).ToString) Then
                dtTooling.Rows.RemoveAt(0)
            End If

            ViewState("TotalCostPiece") += dtTooling.Rows(dtTooling.Rows.Count - 1).Item("CostPiece")

            ViewState("Tooling") = dtTooling
            gvTooling.DataSource = dtTooling
            gvTooling.DataBind()

            TotalCostPiece.Visible = True
            CalculateSubTotalTooling()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTooling_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTooling.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTooling_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTooling.RowDeleting
        Try
            Dim dtTooling As New DataTable
            dtTooling = ViewState("Tooling")
            ViewState("TotalCostPiece") -= dtTooling.Rows(e.RowIndex).Item("CostPiece")
            Dim FkTooling As String = dtTooling.Rows(e.RowIndex).Item("Fk_MsTooling")

            dtTooling.Rows.RemoveAt(e.RowIndex)
            lblTotalCostPiece.Text = "0"


            If dtTooling.Rows.Count = 0 Then
                dtTooling.Rows.Add()

                ViewState("Tooling") = dtTooling

                gvTooling.DataSource = dtTooling
                gvTooling.DataBind()
                gvTooling.Rows(0).Cells(7).Visible = False
                gvTooling.Rows(0).Cells(8).Visible = False
            Else
                ViewState("Tooling") = dtTooling
                CalculateSubTotalTooling()
                gvTooling.DataSource = dtTooling
                gvTooling.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTooling_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTooling.RowEditing
        Try
            gvTooling.EditIndex = e.NewEditIndex
            Dim dtTooling As New DataTable
            dtTooling = ViewState("Tooling")

            gvTooling.DataSource = dtTooling
            gvTooling.DataBind()
            Dim RefNo1 As HiddenField = gvTooling.Rows(gvTooling.EditIndex).FindControl("hfToolingCode")
            Dim RefNo2 As Label = gvTooling.Rows(gvTooling.EditIndex).FindControl("lblToolingValue")
            Dim RefNo3 As Label = gvTooling.Rows(gvTooling.EditIndex).FindControl("lblMonth")
            Dim RefNo4 As Label = gvTooling.Rows(gvTooling.EditIndex).FindControl("lblDepreciation")
            Dim RefNo5 As Label = gvTooling.Rows(gvTooling.EditIndex).FindControl("lblCostPieceTooling")

            ViewState("TotalCostPiece") -= dtTooling.Rows(gvTooling.EditIndex).Item("CostPiece")

            If dtTooling.Rows.Count >= 1 Then
                For i As Integer = 0 To dtTooling.Rows.Count - 1
                    If (dtTooling.Rows(i).Item("Fk_MsTooling") = RefNo1.Value) And (dtTooling.Rows(i).Item("ToolingValue") = RefNo2.Text) And (dtTooling.Rows(i).Item("Month") = RefNo3.Text) And (dtTooling.Rows(i).Item("Depreciation") = RefNo4.Text) And (dtTooling.Rows(i).Item("CostPiece") = RefNo5.Text) Then
                        hfToolingCode.Value = dtTooling.Rows(i).Item("Fk_MsTooling")
                        txtToolingCode.Text = dtTooling.Rows(i).Item("ToolingCode")
                        txtToolingName.Text = dtTooling.Rows(i).Item("ToolingName")
                        txtToolingValue.Text = dtTooling.Rows(i).Item("ToolingValue")
                        txtMonth.Text = dtTooling.Rows(i).Item("Month")
                        txtDepreciation.Text = dtTooling.Rows(i).Item("Depreciation")
                        txtCostPieceTooling.Text = dtTooling.Rows(i).Item("CostPiece")
                        dtTooling.Rows.Remove(dtTooling.Rows(i))


                        Exit For
                    End If
                Next
            End If
            gvTooling.EditIndex = -1
            If dtTooling.Rows.Count = 0 Then
                Dim drTooling As DataRow
                drTooling = dtTooling.NewRow()

                drTooling("Fk_MsTooling") = ""
                drTooling("ToolingCode") = ""
                drTooling("ToolingName") = ""
                drTooling("ToolingValue") = ""
                drTooling("Month") = ""
                drTooling("Depreciation") = ""
                drTooling("CostPiece") = ""
                dtTooling.Rows.Add(drTooling)

                ViewState("Tooling") = dtTooling

                gvTooling.DataSource = dtTooling
                gvTooling.DataBind()
                gvTooling.Rows(0).Cells(7).Visible = False
                gvTooling.Rows(0).Cells(8).Visible = False
            Else
                ViewState("Tooling") = dtTooling
                gvTooling.DataSource = dtTooling
                gvTooling.DataBind()
                gvTooling.Rows(0).Cells(7).Visible = False
                gvTooling.Rows(0).Cells(8).Visible = False
                CalculateSubTotalTooling()
            End If

        Catch ex As Exception
            gvTooling.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtTemplateQuotationCode.Text) Then
                strErrorMessage += "TemplateQuotation Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTemplateQuotationName.Text) Then
                strErrorMessage += "TemplateQuotation Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTemplateQuotation As New clsQuotation
            cTemplateQuotation.Pk_MsTemplateQuotation = Session("TemplateQuotationEdit.Code")
            cTemplateQuotation.TemplateQuotationCode = txtTemplateQuotationCode.Text
            cTemplateQuotation.TemplateQuotationName = txtTemplateQuotationName.Text
            cTemplateQuotation.TemplateQuotationDescription = txtDescription.Text
            If lblTotalAmount.Text = "" Then
                cTemplateQuotation.TemplateQuotationTotalAmount = 0
            Else
                cTemplateQuotation.TemplateQuotationTotalAmount = lblTotalAmount.Text
            End If
            If lblTotalPartValue.Text = "" Then
                cTemplateQuotation.TemplateQuotationTotalPartValue = 0
            Else
                cTemplateQuotation.TemplateQuotationTotalPartValue = lblTotalPartValue.Text
            End If
            If lblTotalProcessValue.Text = "" Then
                cTemplateQuotation.TemplateQuotationTotalProcessValue = 0
            Else
                cTemplateQuotation.TemplateQuotationTotalProcessValue = lblTotalProcessValue.Text
            End If
            If lblTotalCostPiece.Text = "" Then
                cTemplateQuotation.TemplateQuotationTotalCostPiece = 0
            Else
                cTemplateQuotation.TemplateQuotationTotalCostPiece = lblTotalCostPiece.Text
            End If
            If lblTotalOtherValue.Text = "" Then
                cTemplateQuotation.TemplateQuotationTotalOtherValue = 0
            Else
                cTemplateQuotation.TemplateQuotationTotalOtherValue = lblTotalOtherValue.Text
            End If
            cTemplateQuotation.dtTemplateQuotationMaterial = ViewState("Material")
            cTemplateQuotation.dtTemplateQuotationPurchasePart = ViewState("PurchasePart")
            cTemplateQuotation.dtTemplateQuotationProcessCost = ViewState("ProcessCost")
            cTemplateQuotation.dtTemplateQuotationTooling = ViewState("Tooling")
            cTemplateQuotation.dtTemplateQuotationOther = ViewState("Other")
            cTemplateQuotation.PICByTemplateQuotation = Session("UserPK")
            cTemplateQuotation.PICDateTemplateQuotation = Date.Now
            'If cBOM.CheckBOM(strErrorMessage) Then
            '    If cBOM.ResultBOM = cBOM.Pk_TrBOMHeader Or cBOM.ResultBOM = 0 Then
            If cTemplateQuotation.EditTemplateQuotation(strErrorMessage) Then
                Dim cAuditTrail As New clsQuotation
                cAuditTrail.TypeTemplateQuotation = "Edit"
                cAuditTrail.PICByTemplateQuotation = Session("UserPK")
                cAuditTrail.PICDateTemplateQuotation = Date.Now
                cAuditTrail.PageTemplateQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Edit.aspx"
                cAuditTrail.DescriptionTemplateQuotation = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtTemplateQuotationCode.Text
                If Not cAuditTrail.CreateActionTrailTemplateQuotation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("TemplateQuotation_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    Else
            '        Throw New Exception("BOM Code Already Exist. Please Insert Different Item Code Name.")
            '    End If
            'Else
            '    Throw New Exception(strErrorMessage)
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtCostMaterial_TextChanged(sender As Object, e As EventArgs) Handles txtCostMaterial.TextChanged
        Try

            Dim bool_CostMaterial As Boolean

            Dim d_CostMaterial As Double = 0


            Double.TryParse(txtCostMaterial.Text, bool_CostMaterial)


            If bool_CostMaterial Then
                d_CostMaterial = Double.Parse(txtCostMaterial.Text)
                txtCostMaterial.Text = FormatNumber(txtCostMaterial.Text, 0)
            Else
                txtCostMaterial.Text = ""
            End If

            getPrice()

            txtAmount.Text = CDec(txtConsumption.Text) * CDec(txtCostMaterial.Text)

            txtAmount.Text = FormatNumber(txtAmount.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtConsumption_TextChanged(sender As Object, e As EventArgs) Handles txtConsumption.TextChanged
        Try

            Dim bool_Consumption As Boolean

            Dim d_Consumption As Double = 0


            Double.TryParse(txtConsumption.Text, bool_Consumption)


            If bool_Consumption Then
                d_Consumption = Double.Parse(txtConsumption.Text)
                txtConsumption.Text = FormatNumber(txtConsumption.Text, 0)
            Else
                txtConsumption.Text = ""
            End If

            getPrice()

            txtAmount.Text = CDec(txtConsumption.Text) * CDec(txtCostMaterial.Text)

            txtAmount.Text = FormatNumber(txtAmount.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtCostPiecePurchasePart_TextChanged(sender As Object, e As EventArgs) Handles txtCostPiecePurchasePart.TextChanged
        Try

            Dim bool_CostPiecePP As Boolean

            Dim d_CostPiecePP As Double = 0


            Double.TryParse(txtCostPiecePurchasePart.Text, bool_CostPiecePP)


            If bool_CostPiecePP Then
                d_CostPiecePP = Double.Parse(txtCostPiecePurchasePart.Text)
                txtCostPiecePurchasePart.Text = FormatNumber(txtCostPiecePurchasePart.Text, 0)
            Else
                txtCostPiecePurchasePart.Text = ""
            End If

            getPrice()

            txtPartValue.Text = CDec(txtQuantity.Text) * CDec(txtCostPiecePurchasePart.Text)

            txtPartValue.Text = FormatNumber(txtPartValue.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtQuantity_TextChanged(sender As Object, e As EventArgs) Handles txtQuantity.TextChanged
        Try

            Dim bool_Quantity As Boolean

            Dim d_Quantity As Double = 0


            Double.TryParse(txtQuantity.Text, bool_Quantity)


            If bool_Quantity Then
                d_Quantity = Double.Parse(txtQuantity.Text)
                txtQuantity.Text = FormatNumber(txtQuantity.Text, 0)
            Else
                txtQuantity.Text = ""
            End If

            getPrice()

            txtPartValue.Text = CDec(txtQuantity.Text) * CDec(txtCostPiecePurchasePart.Text)

            txtPartValue.Text = FormatNumber(txtPartValue.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtProcessesValue_TextChanged(sender As Object, e As EventArgs) Handles txtProcessesValue.TextChanged
        txtProcessesValue.Text = FormatNumber(txtProcessesValue.Text, 2)
    End Sub
    Protected Sub txtCostOther_TextChanged(sender As Object, e As EventArgs) Handles txtCostOther.TextChanged
        Try

            Dim bool_OtherValue As Boolean

            Dim d_OtherValue As Double = 0


            Double.TryParse(txtCostOther.Text, bool_OtherValue)


            If bool_OtherValue Then
                d_OtherValue = Double.Parse(txtCostOther.Text)
                txtCostOther.Text = FormatNumber(txtCostOther.Text, 0)
            Else
                txtCostOther.Text = ""
            End If

            getPrice()

            txtOtherValue.Text = CDec(txtCostOther.Text) * CDec(txtPiece.Text)

            txtOtherValue.Text = FormatNumber(txtOtherValue.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPiece_TextChanged(sender As Object, e As EventArgs) Handles txtPiece.TextChanged
        Try

            Dim bool_Piece As Boolean

            Dim d_Piece As Double = 0


            Double.TryParse(txtPiece.Text, bool_Piece)


            If bool_Piece Then
                d_Piece = Double.Parse(txtPiece.Text)
                txtPiece.Text = FormatNumber(txtPiece.Text, 0)
            Else
                txtPiece.Text = ""
            End If

            getPrice()

            txtOtherValue.Text = CDec(txtCostOther.Text) * CDec(txtPiece.Text)

            txtOtherValue.Text = FormatNumber(txtOtherValue.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtToolingValue_TextChanged(sender As Object, e As EventArgs) Handles txtToolingValue.TextChanged
        Try

            Dim bool_Piece As Boolean

            Dim d_Piece As Double = 0


            Double.TryParse(txtToolingValue.Text, bool_Piece)


            If bool_Piece Then
                d_Piece = Double.Parse(txtToolingValue.Text)
                txtToolingValue.Text = FormatNumber(txtToolingValue.Text, 0)
            Else
                txtToolingValue.Text = ""
            End If

            getPrice()

            txtDepreciation.Text = CDec(txtToolingValue.Text) / CDec(txtMonth.Text)

            txtCostPieceTooling.Text = CDec(txtToolingValue.Text) / CDec(txtDepreciation.Text)

            txtDepreciation.Text = FormatNumber(txtDepreciation.Text, 2)
            txtCostPieceTooling.Text = FormatNumber(txtCostPieceTooling.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtMonth_TextChanged(sender As Object, e As EventArgs) Handles txtMonth.TextChanged
        Try

            Dim bool_Month As Boolean

            Dim d_Month As Double = 0


            Double.TryParse(txtMonth.Text, bool_Month)


            If bool_Month Then
                d_Month = Double.Parse(txtMonth.Text)
                txtMonth.Text = FormatNumber(txtMonth.Text, 0)
            Else
                txtMonth.Text = ""
            End If

            getPrice()

            txtDepreciation.Text = CDec(txtToolingValue.Text) / CDec(txtMonth.Text)
            txtCostPieceTooling.Text = CDec(txtToolingValue.Text) / CDec(txtDepreciation.Text)


            txtDepreciation.Text = FormatNumber(txtDepreciation.Text, 2)
            txtCostPieceTooling.Text = FormatNumber(txtCostPieceTooling.Text, 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtToolingCode_TextChanged(sender As Object, ByVal e As EventArgs) Handles txtToolingCode.TextChanged

        Dim dsTooling As New DataSet
        Dim cTooling As New ClsPPIC
        cTooling.Pk_MsToolingHeader = hfToolingCode.Value
        If cTooling.RetrieveToolingByPk(strErrorMessage) Then
            txtToolingName.Text = cTooling.ToolingName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtPurchasePartCode_TextChanged(sender As Object, ByVal e As EventArgs) Handles txtPurchasePartCode.TextChanged

        Dim dsPurchasePart As New DataSet
        Dim cPurchasePart As New clsPurchasing
        cPurchasePart.Pk_MsPurchasingPart = hfPurchasePart.Value
        If cPurchasePart.RetrievePurchasePartbypk(strErrorMessage) Then
            txtPurchasePartName.Text = cPurchasePart.PurchasePartName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Sub getPrice()

        Try

            Dim bool_Consumption As Boolean
            Dim bool_CostMaterial As Boolean
            Dim bool_Amount As Boolean
            Dim bool_Quantity As Boolean
            Dim bool_CostPiecePP As Boolean
            Dim bool_PartValue As Boolean
            Dim bool_Value As Boolean
            Dim bool_Month As Boolean
            Dim bool_Depreciation As Boolean
            Dim bool_CostPieceTooling As Boolean
            Dim bool_CostOther As Boolean
            Dim bool_Piece As Boolean
            Dim bool_OtherValue As Boolean

            Dim d_Consumption As Double = 0
            Dim d_CostMaterial As Double = 0
            Dim d_Amount As Double = 0
            Dim d_Quantity As Double = 0
            Dim d_CostPiecePP As Double = 0
            Dim d_PartValue As Double = 0
            Dim d_Value As Double = 0
            Dim d_Month As Double = 0
            Dim d_Depreciation As Double = 0
            Dim d_CostPieceTooling As Double = 0
            Dim d_CostOther As Double = 0
            Dim d_Piece As Double = 0
            Dim d_OtherValue As Double = 0


            Double.TryParse(txtConsumption.Text, bool_Consumption)
            Double.TryParse(txtCostMaterial.Text, bool_CostMaterial)
            Double.TryParse(txtAmount.Text, bool_Amount)

            Double.TryParse(txtQuantity.Text, bool_Quantity)
            Double.TryParse(txtCostPiecePurchasePart.Text, bool_CostPiecePP)
            Double.TryParse(txtPartValue.Text, bool_PartValue)

            Double.TryParse(txtToolingValue.Text, bool_Value)
            Double.TryParse(txtMonth.Text, bool_Month)
            Double.TryParse(txtDepreciation.Text, bool_Depreciation)
            Double.TryParse(txtCostPieceTooling.Text, bool_CostPieceTooling)

            Double.TryParse(txtCostOther.Text, bool_CostOther)
            Double.TryParse(txtPiece.Text, bool_Piece)
            Double.TryParse(txtOtherValue.Text, bool_OtherValue)


            If bool_Consumption Then
                d_Consumption = Double.Parse(txtConsumption.Text)
                txtConsumption.Text = FormatNumber(txtConsumption.Text, 0)
            Else
                txtConsumption.Text = FormatNumber(0, 0)
            End If

            If bool_CostMaterial Then
                d_CostMaterial = Double.Parse(txtCostMaterial.Text)
                txtCostMaterial.Text = FormatNumber(txtCostMaterial.Text, 0)
            Else
                txtCostMaterial.Text = FormatNumber(0, 0)
            End If

            If bool_Amount Then
                d_Amount = Double.Parse(txtAmount.Text)
                txtAmount.Text = FormatNumber(txtAmount.Text, 0)
            Else
                txtAmount.Text = FormatNumber(0, 0)
            End If

            If bool_Quantity Then
                d_Quantity = Double.Parse(txtQuantity.Text)
                txtQuantity.Text = FormatNumber(txtQuantity.Text, 0)
            Else
                txtQuantity.Text = FormatNumber(0, 0)
            End If

            If bool_CostPiecePP Then
                d_CostPiecePP = Double.Parse(txtCostPiecePurchasePart.Text)
                txtCostPiecePurchasePart.Text = FormatNumber(txtCostPiecePurchasePart.Text, 0)
            Else
                txtCostPiecePurchasePart.Text = FormatNumber(0, 0)
            End If

            If bool_PartValue Then
                d_PartValue = Double.Parse(txtPartValue.Text)
                txtPartValue.Text = FormatNumber(txtPartValue.Text, 0)
            Else
                txtPartValue.Text = FormatNumber(0, 0)
            End If

            If bool_Value Then
                d_Value = Double.Parse(txtToolingValue.Text)
                txtToolingValue.Text = FormatNumber(txtToolingValue.Text, 0)
            Else
                txtToolingValue.Text = FormatNumber(0, 0)
            End If


            If bool_Month Then
                d_Month = Double.Parse(txtMonth.Text)
                txtMonth.Text = FormatNumber(txtMonth.Text, 0)
            Else
                txtMonth.Text = 1
            End If

            If bool_Depreciation Then
                d_Depreciation = Double.Parse(txtDepreciation.Text)
                txtDepreciation.Text = FormatNumber(txtDepreciation.Text, 0)
            Else
                txtDepreciation.Text = FormatNumber(0, 0)
            End If

            If bool_CostPieceTooling Then
                d_CostPieceTooling = Double.Parse(txtCostPieceTooling.Text)
                txtCostPieceTooling.Text = FormatNumber(txtCostPieceTooling.Text, 0)
            Else
                txtCostPieceTooling.Text = FormatNumber(0, 0)
            End If

            If bool_CostOther Then
                d_CostOther = Double.Parse(txtCostOther.Text)
                txtCostOther.Text = FormatNumber(txtCostOther.Text, 0)
            Else
                txtCostOther.Text = FormatNumber(0, 0)
            End If
            If bool_Piece Then
                d_Piece = Double.Parse(txtPiece.Text)
                txtPiece.Text = FormatNumber(txtPiece.Text, 0)
            Else
                txtPiece.Text = FormatNumber(0, 0)
            End If
            If bool_OtherValue Then
                d_OtherValue = Double.Parse(txtOtherValue.Text)
                txtOtherValue.Text = FormatNumber(txtOtherValue.Text, 0)
            Else
                txtOtherValue.Text = FormatNumber(0, 0)
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Public Sub CalculateSubTotalMaterial()
        Try

            Dim bool_TotalAmount As Boolean

            Dim d_TotalAmount As Double = 0

            Double.TryParse(lblTotalAmount.Text, bool_TotalAmount)


            If bool_TotalAmount Then
                d_TotalAmount = Double.Parse(lblTotalAmount.Text)
                lblTotalAmount.Text = FormatNumber(lblTotalAmount.Text, 2)
            Else
                lblTotalAmount.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("Material")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalAmount.Text = FormatNumber(CDec(d_TotalAmount) + CDec(dtHeader.Rows(i)("Amount")), 2)
            Next

            lblTotalAmount.Text = FormatNumber(ViewState("TotalAmount"), 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub


    Public Sub CalculateSubTotalPurchasePart()
        Try

            Dim bool_TotalPartValue As Boolean

            Dim d_TotalPartValue As Double = 0

            Double.TryParse(lblTotalPartValue.Text, bool_TotalPartValue)


            If bool_TotalPartValue Then
                d_TotalPartValue = Double.Parse(lblTotalPartValue.Text)
                lblTotalPartValue.Text = FormatNumber(lblTotalPartValue.Text, 2)
            Else
                lblTotalPartValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("PurchasePart")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalPartValue.Text = FormatNumber(CDec(d_TotalPartValue) + CDec(dtHeader.Rows(i)("PartValue")), 2)
            Next

            lblTotalPartValue.Text = FormatNumber(ViewState("TotalPartValue"), 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub CalculateSubTotalProcessCost()
        Try

            Dim bool_TotalProcessValue As Boolean

            Dim d_TotalProcessValue As Double = 0

            Double.TryParse(lblTotalProcessValue.Text, bool_TotalProcessValue)


            If bool_TotalProcessValue Then
                d_TotalProcessValue = Double.Parse(lblTotalProcessValue.Text)
                lblTotalProcessValue.Text = FormatNumber(lblTotalProcessValue.Text, 2)
            Else
                lblTotalProcessValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("ProcessCost")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalProcessValue.Text = FormatNumber(CDec(d_TotalProcessValue) + CDec(dtHeader.Rows(i)("ProcessesValue")), 2)
            Next

            lblTotalProcessValue.Text = FormatNumber(ViewState("TotalProcessValue"), 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub CalculateSubTotalTooling()
        Try

            Dim bool_TotalCostPiece As Boolean

            Dim d_TotalCostPiece As Double = 0

            Double.TryParse(lblTotalCostPiece.Text, bool_TotalCostPiece)


            If bool_TotalCostPiece Then
                d_TotalCostPiece = Double.Parse(lblTotalCostPiece.Text)
                lblTotalCostPiece.Text = FormatNumber(lblTotalCostPiece.Text, 2)
            Else
                lblTotalCostPiece.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("Tooling")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalCostPiece.Text = FormatNumber(CDec(d_TotalCostPiece) + CDec(dtHeader.Rows(i)("CostPiece")), 2)
            Next

            lblTotalCostPiece.Text = FormatNumber(ViewState("TotalCostPiece"), 2)
            'hfTotalClaim.Value = FormatNumber(ViewState("TotalPartValue"), 0)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub CalculateSubTotalOther()
        Try

            Dim bool_TotalOtherValue As Boolean

            Dim d_TotalOtherValue As Double = 0

            Double.TryParse(lblTotalOtherValue.Text, bool_TotalOtherValue)


            If bool_TotalOtherValue Then
                d_TotalOtherValue = Double.Parse(lblTotalOtherValue.Text)
                lblTotalOtherValue.Text = FormatNumber(lblTotalOtherValue.Text, 2)
            Else
                lblTotalOtherValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("Other")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalOtherValue.Text = FormatNumber(CDec(d_TotalOtherValue) + CDec(dtHeader.Rows(i)("OtherValue")), 2)
            Next

            lblTotalOtherValue.Text = FormatNumber(ViewState("TotalOtherValue"), 2)
            'hfTotalClaim.Value = FormatNumber(ViewState("TotalPartValue"), 0)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
End Class