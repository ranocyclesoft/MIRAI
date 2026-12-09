Imports ClsMaxfoss
Imports System.IO
Imports System.Data
Imports System.Data.SqlClient
Public Class AssetMriteOff_Add
    Inherits System.Web.UI.Page
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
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

                            btnBrowseEmployeeDisposal.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployeeDisposal.ClientID & "','" & txtEmployeeDisposal.ClientID & "','" & txtEmployeeNameDisposal.ClientID & "')")
                            txtEmployeeDisposal.Attributes.Add("readonly", "readonly")
                            txtEmployeeNameDisposal.Attributes.Add("readonly", "readonly")

                            btnBrowseEmployeeTrade.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployeeTrade.ClientID & "','" & txtEmployeeTrade.ClientID & "','" & txtEmployeeNameTrade.ClientID & "')")
                            txtEmployeeTrade.Attributes.Add("readonly", "readonly")
                            txtEmployeeNameTrade.Attributes.Add("readonly", "readonly")

                            btnBrowseEmployeeSales.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfEmployeeSales.ClientID & "','" & txtEmployeeSales.ClientID & "','" & txtEmployeeNameSales.ClientID & "')")
                            txtEmployeeSales.Attributes.Add("readonly", "readonly")
                            txtEmployeeNameSales.Attributes.Add("readonly", "readonly")

                            btnBrowseCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomerCode.ClientID & "','" & txtCustomerCode.ClientID & "','" & txtCustomerName.ClientID & "')")
                            txtCustomerCode.Attributes.Add("readonly", "readonly")
                            txtCustomerName.Attributes.Add("readonly", "readonly")

                            btnBrowseCustomerContact.Attributes.Add("onclick", "javascript:return OpenPopupCustomerContactSales('" & hfCustomerContact.ClientID & "','" & txtCustomerContact.ClientID & "')")
                            txtCustomerContact.Attributes.Add("readonly", "readonly")

                            btnBrowseSupplierName.Attributes.Add("onclick", "javascript:return OpenPopupSupplier('" & hfSupplierName.ClientID & "','" & txtSupplierName.ClientID & "')")
                            txtSupplierName.Attributes.Add("readonly", "readonly")

                            btnBrowseFADisposal.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetWO('" & hfFADisposal.ClientID & "','" & txtFADisposalCode.ClientID & "')")
                            txtFADisposalCode.Attributes.Add("readonly", "readonly")

                            btnBrowseFATradeOut.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetTradeOut('" & hfFATradeOut.ClientID & "','" & txtFATradeCodeOut.ClientID & "')")
                            txtFATradeCodeOut.Attributes.Add("readonly", "readonly")

                            btnBrowseFASales.Attributes.Add("onclick", "javascript:return OpenPopupFixedAssetWO('" & hfFASales.ClientID & "','" & txtFASalesCode.ClientID & "')")
                            txtFASalesCode.Attributes.Add("readonly", "readonly")

                            btnBrowseTradeInPlant.Attributes.Add("onclick", "javascript:return OpenPopupPlant('" & hfTradeInPlant.ClientID & "','" & txtTradeInplant.ClientID & "')")
                            txtTradeInplant.Attributes.Add("readonly", "readonly")

                            btnBrowseCOATrade.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOATrade.ClientID & "','" & txtCOATrade.ClientID & "','" & txtCOANameTrade.ClientID & "')")
                            txtCOATrade.Attributes.Add("readonly", "readonly")
                            txtCOANameTrade.Attributes.Add("readonly", "readonly")

                            btnBrowseCOASales.Attributes.Add("onclick", "javascript:return OpenPopupCOA('" & hfCOASales.ClientID & "','" & txtCOASales.ClientID & "','" & txtCOANameSales.ClientID & "')")
                            txtCOASales.Attributes.Add("readonly", "readonly")
                            txtCOANameSales.Attributes.Add("readonly", "readonly")

                            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")
                            lblTradeInDate.Text = Date.Now.ToString("dd-MMM-yyyy")

                            getprice()

                            txtSubTotal.Text = 0
                            txtPPN.Text = 10
                            lblTotal.Text = 0

                            lblTotalTradeOutValue.Text = 0
                            lblTotalTradeOutResidueValue.Text = 0
                            lblTotalTradeOutBookValue.Text = 0

                            lblTotalTradeInValue.Text = 0

                            ViewState("TotalTradeOutValue") = 0
                            ViewState("TotalTradeOutResidueValue") = 0
                            ViewState("TotalTradeOutBookValue") = 0

                            ViewState("TotalTradeInValue") = 0

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByAssetWriteOff = Session("UserPK")
                            cAuditTrail.PICDateAssetWriteOff = Date.Now
                            cAuditTrail.PageAssetWriteOff = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionAssetWriteOff = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailAssetWriteOff(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If

                            'Disposal
                            Dim dtDisposal As DataTable = New DataTable()
                            dtDisposal.Columns.Add("Fk_TrAssetRegistration")
                            dtDisposal.Columns.Add("AssetDisposalCode")
                            dtDisposal.Columns.Add("AssetDisposalName")
                            dtDisposal.Columns.Add("AssetDisposalPlant")
                            dtDisposal.Columns.Add("AssetDisposalPrice")
                            dtDisposal.Columns.Add("AssetDisposalResidueValue")
                            dtDisposal.Columns.Add("AssetDispsoalBookValue")

                            Dim drDisposal As DataRow
                            drDisposal = dtDisposal.NewRow()
                            drDisposal("Fk_TrAssetRegistration") = ""
                            drDisposal("AssetDisposalCode") = ""
                            drDisposal("AssetDisposalName") = ""
                            drDisposal("AssetDisposalPlant") = ""
                            drDisposal("AssetDisposalPrice") = ""
                            drDisposal("AssetDisposalResidueValue") = ""
                            drDisposal("AssetDispsoalBookValue") = ""
                            dtDisposal.Rows.Add(drDisposal)

                            ViewState("Disposal") = dtDisposal

                            gvDisposal.DataSource = dtDisposal
                            gvDisposal.DataBind()

                            gvDisposal.Rows(0).Cells(7).Visible = False
                            If String.IsNullOrEmpty(dtDisposal.Rows(0).Item(0).ToString) Then
                                dtDisposal.Rows.RemoveAt(0)
                            End If

                            'Trade Out
                            Dim dtTradeOut As DataTable = New DataTable()
                            dtTradeOut.Columns.Add("Fk_TrAssetRegistration")
                            dtTradeOut.Columns.Add("AssetTradeOutCode")
                            dtTradeOut.Columns.Add("AssetTradeOutName")
                            dtTradeOut.Columns.Add("AssetTradeOutDate")
                            dtTradeOut.Columns.Add("TradeOutPlant")
                            dtTradeOut.Columns.Add("AssetTradeOutCategory")
                            dtTradeOut.Columns.Add("AssetTradeOutPrice")
                            dtTradeOut.Columns.Add("AssetTradeOutDurability")
                            dtTradeOut.Columns.Add("AssetTradeOutResidueValue")
                            dtTradeOut.Columns.Add("AssetTradeOutBookValue")

                            Dim drTradeOut As DataRow
                            drTradeOut = dtTradeOut.NewRow()
                            drTradeOut("Fk_TrAssetRegistration") = ""
                            drTradeOut("AssetTradeOutCode") = ""
                            drTradeOut("AssetTradeOutName") = ""
                            drTradeOut("AssetTradeOutDate") = ""
                            drTradeOut("TradeOutPlant") = ""
                            drTradeOut("AssetTradeOutCategory") = ""
                            drTradeOut("AssetTradeOutPrice") = ""
                            drTradeOut("AssetTradeOutDurability") = ""
                            drTradeOut("AssetTradeOutResidueValue") = ""
                            drTradeOut("AssetTradeOutBookValue") = ""
                            dtTradeOut.Rows.Add(drTradeOut)

                            ViewState("TradeOut") = dtTradeOut

                            gvTradeOut.DataSource = dtTradeOut
                            gvTradeOut.DataBind()

                            gvTradeOut.Rows(0).Cells(10).Visible = False
                            If String.IsNullOrEmpty(dtTradeOut.Rows(0).Item(0).ToString) Then
                                dtTradeOut.Rows.RemoveAt(0)
                            End If

                            'Trade In
                            Dim dtTradeIn As DataTable = New DataTable()
                            dtTradeIn.Columns.Add("AssetTradeInName")
                            dtTradeIn.Columns.Add("AssetTradeInDate")
                            dtTradeIn.Columns.Add("Fk_MsPlant")
                            dtTradeIn.Columns.Add("TradeInPlant")
                            dtTradeIn.Columns.Add("AssetTradeInCategory")
                            dtTradeIn.Columns.Add("AssetTradeInPrice")
                            dtTradeIn.Columns.Add("AssetTradeInDurability")

                            Dim drTradeIn As DataRow
                            drTradeIn = dtTradeIn.NewRow()
                            drTradeIn("AssetTradeInName") = ""
                            drTradeIn("AssetTradeInDate") = ""
                            drTradeIn("Fk_MsPlant") = ""
                            drTradeIn("TradeInPlant") = ""
                            drTradeIn("AssetTradeInCategory") = ""
                            drTradeIn("AssetTradeInPrice") = ""
                            drTradeIn("AssetTradeInDurability") = ""
                            dtTradeIn.Rows.Add(drTradeIn)

                            ViewState("TradeIn") = dtTradeIn

                            gvTradeIn.DataSource = dtTradeIn
                            gvTradeIn.DataBind()

                            gvTradeIn.Rows(0).Cells(7).Visible = False
                            gvTradeIn.Rows(0).Cells(8).Visible = False
                            If String.IsNullOrEmpty(dtTradeIn.Rows(0).Item(0).ToString) Then
                                dtTradeIn.Rows.RemoveAt(0)
                            End If

                            'Sales
                            Dim dtSales As DataTable = New DataTable()
                            dtSales.Columns.Add("Fk_TrAssetRegistration")
                            dtSales.Columns.Add("AssetSalesCode")
                            dtSales.Columns.Add("AssetSalesName")
                            dtSales.Columns.Add("AssetSalesPlant")
                            dtSales.Columns.Add("AssetSalesPrice")
                            dtSales.Columns.Add("AssetSalesResidueValue")
                            dtSales.Columns.Add("AssetSalesBookValue")
                            dtSales.Columns.Add("Subtotal_AssetSales")
                            dtSales.Columns.Add("PPN_AssetSales")
                            dtSales.Columns.Add("GrandTotal_AssetSales")

                            Dim drSales As DataRow
                            drSales = dtSales.NewRow()
                            drSales("Fk_TrAssetRegistration") = ""
                            drSales("AssetSalesCode") = ""
                            drSales("AssetSalesName") = ""
                            drSales("AssetSalesPlant") = ""
                            drSales("AssetSalesPrice") = ""
                            drSales("AssetSalesResidueValue") = ""
                            drSales("AssetSalesBookValue") = ""
                            drSales("Subtotal_AssetSales") = ""
                            drSales("PPN_AssetSales") = ""
                            drSales("GrandTotal_AssetSales") = ""
                            dtSales.Rows.Add(drSales)

                            ViewState("Sales") = dtSales

                            gvSales.DataSource = dtSales
                            gvSales.DataBind()

                            gvSales.Rows(0).Cells(10).Visible = False
                            gvSales.Rows(0).Cells(11).Visible = False
                            If String.IsNullOrEmpty(dtSales.Rows(0).Item(0).ToString) Then
                                dtSales.Rows.RemoveAt(0)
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
        Response.Redirect("AssetWriteOff_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Dim cCounter As New ClsCounter

        Try
            strErrorMessage = ""
            If ddlWriteOffType.SelectedValue = "Disposal" Then
                If String.IsNullOrEmpty(txtEmployeeDisposal.Text) Then
                    strErrorMessage += "Disposal : Employee Code Must Be Selected.<br />"
                End If
            ElseIf ddlWriteOffType.SelectedValue = "Trade" Then
                If String.IsNullOrEmpty(txtEmployeeTrade.Text) Then
                    strErrorMessage += "Trade : Employee Code Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtSupplierName.Text) Then
                    strErrorMessage += "Trade : Supplier Must Be Selected.<br />"
                End If
            ElseIf ddlWriteOffType.SelectedValue = "Sales" Then
                If String.IsNullOrEmpty(txtEmployeeSales.Text) Then
                    strErrorMessage += "Sales : Employee Code Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtCustomerCode.Text) Then
                    strErrorMessage += "Sales : Customer Must Be Filled In.<br />"
                End If

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim strCode As String
            cCounter.ModuleCounter = "Asset Write Off"
            cCounter.FkPlant = "0"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cAssetWriteOff As New ClsAsset
            cAssetWriteOff.Code_WriteOff = strCode
            cAssetWriteOff.Date_WriteOff = CDate(lblDate.Text)
            cAssetWriteOff.Type_WriteOff = ddlWriteOffType.SelectedValue

            If ddlWriteOffType.SelectedValue = "Disposal" Then
                cAssetWriteOff.Fk_MsEmployeeDisposal = hfEmployeeDisposal.Value
                cAssetWriteOff.Description_AssetDisposal = txtDescriptionDisposal.Text
                cAssetWriteOff.dtDisposal = ViewState("Disposal")

            ElseIf ddlWriteOffType.SelectedValue = "Trade" Then
                cAssetWriteOff.Fk_MsEmployeeTrade = hfEmployeeTrade.Value
                cAssetWriteOff.Fk_MsCOAAssetTrade = hfCOATrade.Value
                cAssetWriteOff.Fk_MsSupplier = hfSupplierName.Value
                cAssetWriteOff.TotalAssetTradeOutPrice = lblTotalTradeOutValue.Text
                cAssetWriteOff.TotalAssetTradeOutResidueValue = lblTotalTradeOutResidueValue.Text
                cAssetWriteOff.TotalAssetTradeOutBookValue = lblTotalTradeOutBookValue.Text
                cAssetWriteOff.TotalAssetTradeInPrice = lblTotalTradeInValue.Text
                cAssetWriteOff.Description_AssetTrade = txtDescriptionTrade.Text
                cAssetWriteOff.dtTradeOut = ViewState("TradeOut")
                cAssetWriteOff.dtTradeIn = ViewState("TradeIn")

            ElseIf ddlWriteOffType.SelectedValue = "Sales" Then
                cAssetWriteOff.Fk_MsEmployeeSales = hfEmployeeSales.Value
                cAssetWriteOff.Fk_MsCOAAssetSales = hfCOASales.Value
                cAssetWriteOff.Fk_MsCustomerSales = hfCustomerCode.Value
                cAssetWriteOff.Fk_MsCustomerContactSales = hfCustomerContact.Value
                cAssetWriteOff.Description_AssetSales = txtDescriptionSales.Text
                cAssetWriteOff.dtSales = ViewState("Sales")
            End If

            cAssetWriteOff.PICPositionAssetWriteOff = Session("PkPosition")
            cAssetWriteOff.PICByAssetWriteOff = Session("UserPK")
            cAssetWriteOff.PICDateAssetWriteOff = Date.Now

            If cAssetWriteOff.CreateAssetWriteOff(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Asset Write Off' and Fk_Plant = 0 "
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                If ddlWriteOffType.SelectedValue = "Disposal" Then
                    cAssetWriteOff.CreateAssetDisposal(strErrorMessage)
                ElseIf ddlWriteOffType.SelectedValue = "Trade" Then
                    cAssetWriteOff.CreateAssetTrade(strErrorMessage)
                ElseIf ddlWriteOffType.SelectedValue = "Sales" Then
                    cAssetWriteOff.CreateAssetSales(strErrorMessage)

                End If
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetWriteOff = "Create New"
                cAuditTrail.PICByAssetWriteOff = Session("UserPK")
                cAuditTrail.PICDateAssetWriteOff = Date.Now
                cAuditTrail.PageAssetWriteOff = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                cAuditTrail.DescriptionAssetWriteOff = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetWriteOff.Code_WriteOff
                If Not cAuditTrail.CreateActionTrailAssetWriteOff(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("AssetWriteOff_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub ddlTradeInCategory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlTradeInCategory.SelectedIndexChanged
        If ddlTradeInCategory.SelectedValue = "--Select Category--" Then
            txtTradeInDurability.Enabled = False
            txtTradeInDurability.Text = 0
        Else
            txtTradeInDurability.Enabled = True
            txtTradeInDurability.Text = 0
        End If
    End Sub

    Protected Sub txtFATradeCodeOut_TextChanged(sender As Object, e As EventArgs) Handles txtFATradeCodeOut.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfFATradeOut.Value
        If cAsset.RetrievePopFixedAssetWObypk(strErrorMessage) Then
            lblFATradeNameOut.Text = cAsset.AssetRegistrationName
            lblTradeOutDate.Text = cAsset.AssetRegistrationDate.ToString("dd-MMM-yyyy")
            lblTradeOutPlant.Text = cAsset.PlantCodeAssetRegistration
            lblTradeOutCategory.Text = cAsset.AssetRegistrationCategory
            lblTradeOutPrice.Text = cAsset.AssetRegistrationPrice
            lblTradeOutDurability.Text = cAsset.AssetRegistrationDurability
            lblTradeOutPrice.Text = cAsset.AssetRegistrationPrice
            lblTradeOutResidueValue.Text = cAsset.ResidueValueWriteOff
            lblTradeOutBookValue.Text = cAsset.BookValueWriteOff
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtFADisposalCode_TextChanged(sender As Object, e As EventArgs) Handles txtFADisposalCode.TextChanged
        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfFADisposal.Value
        If cAsset.RetrievePopFixedAssetWObypk(strErrorMessage) Then
            lblFADisposalName.Text = cAsset.AssetRegistrationName
            lblFADisposalBranch.Text = cAsset.PlantCodeAssetRegistration
            lblFADisposalPrice.Text = cAsset.AssetRegistrationPrice
            lblFADisposalResidueValue.Text = cAsset.ResidueValueWriteOff
            lblFADisposalBookValue.Text = cAsset.BookValueWriteOff
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtFASalesCode_TextChanged(sender As Object, ByVal e As EventArgs) Handles txtFASalesCode.TextChanged

        Dim cAsset As New ClsAsset
        cAsset.Pk_TrAssetRegistration = hfFASales.Value
        If cAsset.RetrievePopFixedAssetWObypk(strErrorMessage) Then
            lblFASalesName.Text = cAsset.AssetRegistrationName
            lblFASalesBranch.Text = cAsset.PlantCodeAssetRegistration
            lblFASalesPrice.Text = cAsset.AssetRegistrationPrice
            lblFASalesResidueValue.Text = cAsset.ResidueValueWriteOff
            lblFASalesBookValue.Text = cAsset.BookValueWriteOff
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
    Protected Sub txtTradeInPrice_TextChanged(sender As Object, e As EventArgs) Handles txtTradeInPrice.TextChanged
        txtTradeInPrice.Text = FormatNumber(txtTradeInPrice.Text, 2)
    End Sub
    Protected Sub txtCOASales_TextChanged(sender As Object, e As EventArgs) Handles txtCOASales.TextChanged
        Dim dsdata As New DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCOASales.Value
        If cCOA.RetrieveCOAViewXLS(dsdata, strErrorMessage) Then
            txtCOANameSales.Text = cCOA.COAName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub txtCOATrade_TextChanged(sender As Object, e As EventArgs) Handles txtCOATrade.TextChanged
        Dim dsdata As New DataSet
        Dim cCOA As New clsFinCon
        cCOA.Pk_MsCOA = hfCOATrade.Value
        If cCOA.RetrieveCOAViewXLS(dsdata, strErrorMessage) Then
            txtCOANameTrade.Text = cCOA.COAName
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub

    Protected Sub ddlWriteOffType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlWriteOffType.SelectedIndexChanged
        If ddlWriteOffType.SelectedValue = "Disposal" Then
            PnlDisposal.Visible = True
            pnlTrade.Visible = False
            pnlSales.Visible = False

            hfEmployeeDisposal.Value = 0
            txtEmployeeDisposal.Text = ""
            txtEmployeeNameDisposal.Text = ""
            txtDescriptionDisposal.Text = ""
            hfEmployeeTrade.Value = 0
            txtEmployeeTrade.Text = ""
            txtEmployeeNameTrade.Text = ""
            hfCOATrade.Value = 0
            txtCOATrade.Text = ""
            hfSupplierName.Value = 0
            txtSupplierName.Text = ""
            txtDescriptionTrade.Text = ""
            hfEmployeeSales.Value = ""
            txtEmployeeSales.Text = ""
            txtEmployeeNameSales.Text = ""
            hfCOASales.Value = 0
            txtCOASales.Text = ""
            hfCustomerCode.Value = 0
            txtCustomerCode.Text = ""
            hfCustomerContact.Value = 0
            txtCustomerContact.Text = ""
            txtMobile.Text = ""
            txtDescriptionSales.Text = ""

            hfFADisposal.Value = 0
            txtFADisposalCode.Text = ""
            lblFADisposalName.Text = "[Fixed Asset Name]"
            lblFADisposalBranch.Text = "[Plant]"
            lblFADisposalPrice.Text = "[Price]"
            lblFADisposalResidueValue.Text = "[Residue Value]"
            lblFADisposalBookValue.Text = "[Book Value]"

            hfFATradeOut.Value = ""
            txtFATradeCodeOut.Text = ""
            lblFATradeNameOut.Text = "[Fixed Asset Name]"
            lblTradeOutDate.Text = "[Date]"
            lblTradeOutPlant.Text = "[Plant]"
            lblTradeOutCategory.Text = "[Category]"
            lblTradeOutPrice.Text = "[Price]"
            lblTradeOutDurability.Text = "[Durability]"
            lblTradeOutResidueValue.Text = "[Residue Value]"
            lblTradeOutBookValue.Text = "[Book Value]"

            txtFATradeNameIn.Text = ""
            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")
            hfTradeInPlant.Value = 0
            txtTradeInplant.Text = ""
            ddlTradeInCategory.SelectedValue = "--Select Category--"
            txtTradeInPrice.Text = ""
            txtTradeInDurability.Text = "0"
            txtTradeInDurability.Enabled = False

            hfFASales.Value = 0
            txtFASalesCode.Text = ""
            lblFASalesName.Text = "[Fixed Asset Name]"
            lblFASalesBranch.Text = "[Plant]"
            lblFASalesPrice.Text = "[Price]"
            lblFASalesResidueValue.Text = "[Residue Value]"
            lblFASalesBookValue.Text = "[Book Value]"
            txtSubTotal.Text = 0
            txtPPN.Text = 10
            lblTotal.Text = 0

            ViewState("Disposal") = ""

            Dim dtDisposal As DataTable = New DataTable()
            dtDisposal.Columns.Add("Fk_TrAssetRegistration")
            dtDisposal.Columns.Add("AssetDisposalCode")
            dtDisposal.Columns.Add("AssetDisposalName")
            dtDisposal.Columns.Add("AssetDisposalPlant")
            dtDisposal.Columns.Add("AssetDisposalPrice")
            dtDisposal.Columns.Add("AssetDisposalResidueValue")
            dtDisposal.Columns.Add("AssetDispsoalBookValue")

            Dim drDisposal As DataRow
            drDisposal = dtDisposal.NewRow()
            drDisposal("Fk_TrAssetRegistration") = ""
            drDisposal("AssetDisposalCode") = ""
            drDisposal("AssetDisposalName") = ""
            drDisposal("AssetDisposalPlant") = ""
            drDisposal("AssetDisposalPrice") = ""
            drDisposal("AssetDisposalResidueValue") = ""
            drDisposal("AssetDispsoalBookValue") = ""
            dtDisposal.Rows.Add(drDisposal)

            ViewState("Disposal") = dtDisposal

            gvDisposal.DataSource = dtDisposal
            gvDisposal.DataBind()

            gvDisposal.Rows(0).Cells(7).Visible = False
            If String.IsNullOrEmpty(dtDisposal.Rows(0).Item(0).ToString) Then
                dtDisposal.Rows.RemoveAt(0)
            End If

            ViewState("TradeOut") = ""
            ViewState("TradeIn") = ""
            ViewState("Sales") = ""

        ElseIf ddlWriteOffType.SelectedValue = "Trade" Then
            PnlDisposal.Visible = False
            pnlTrade.Visible = True
            pnlSales.Visible = False

            hfEmployeeDisposal.Value = 0
            txtEmployeeDisposal.Text = ""
            txtEmployeeNameDisposal.Text = ""
            txtDescriptionDisposal.Text = ""
            hfEmployeeTrade.Value = 0
            txtEmployeeTrade.Text = ""
            txtEmployeeNameTrade.Text = ""
            hfCOATrade.Value = 0
            txtCOATrade.Text = ""
            hfSupplierName.Value = 0
            txtSupplierName.Text = ""
            txtDescriptionTrade.Text = ""
            hfEmployeeSales.Value = ""
            txtEmployeeSales.Text = ""
            txtEmployeeNameSales.Text = ""
            hfCOASales.Value = 0
            txtCOASales.Text = ""
            hfCustomerCode.Value = 0
            txtCustomerCode.Text = ""
            hfCustomerContact.Value = 0
            txtCustomerContact.Text = ""
            txtMobile.Text = ""
            txtDescriptionSales.Text = ""

            hfFADisposal.Value = 0
            txtFADisposalCode.Text = ""
            lblFADisposalName.Text = "[Fixed Asset Name]"
            lblFADisposalBranch.Text = "[Plant]"
            lblFADisposalPrice.Text = "[Price]"
            lblFADisposalResidueValue.Text = "[Residue Value]"
            lblFADisposalBookValue.Text = "[Book Value]"

            hfFATradeOut.Value = ""
            txtFATradeCodeOut.Text = ""
            lblFATradeNameOut.Text = "[Fixed Asset Name]"
            lblTradeOutDate.Text = "[Date]"
            lblTradeOutPlant.Text = "[Plant]"
            lblTradeOutCategory.Text = "[Category]"
            lblTradeOutPrice.Text = "[Price]"
            lblTradeOutDurability.Text = "[Durability]"
            lblTradeOutResidueValue.Text = "[Residue Value]"
            lblTradeOutBookValue.Text = "[Book Value]"

            txtFATradeNameIn.Text = ""
            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")
            hfTradeInPlant.Value = 0
            txtTradeInplant.Text = ""
            ddlTradeInCategory.SelectedValue = "--Select Category--"
            txtTradeInPrice.Text = ""
            txtTradeInDurability.Text = "0"
            txtTradeInDurability.Enabled = False

            hfFASales.Value = 0
            txtFASalesCode.Text = ""
            lblFASalesName.Text = "[Fixed Asset Name]"
            lblFASalesBranch.Text = "[Plant]"
            lblFASalesPrice.Text = "[Price]"
            lblFASalesResidueValue.Text = "[Residue Value]"
            lblFASalesBookValue.Text = "[Book Value]"
            txtSubTotal.Text = 0
            txtPPN.Text = 10
            lblTotal.Text = 0

            ViewState("Disposal") = ""
            ViewState("Sales") = ""

            ViewState("TradeOut") = ""
            Dim dtTradeOut As DataTable = New DataTable()
            dtTradeOut.Columns.Add("Fk_TrAssetRegistration")
            dtTradeOut.Columns.Add("AssetTradeOutCode")
            dtTradeOut.Columns.Add("AssetTradeOutName")
            dtTradeOut.Columns.Add("AssetTradeOutDate")
            dtTradeOut.Columns.Add("TradeOutPlant")
            dtTradeOut.Columns.Add("AssetTradeOutCategory")
            dtTradeOut.Columns.Add("AssetTradeOutPrice")
            dtTradeOut.Columns.Add("AssetTradeOutDurability")
            dtTradeOut.Columns.Add("AssetTradeOutResidueValue")
            dtTradeOut.Columns.Add("AssetTradeOutBookValue")

            Dim drTradeOut As DataRow
            drTradeOut = dtTradeOut.NewRow()
            drTradeOut("Fk_TrAssetRegistration") = ""
            drTradeOut("AssetTradeOutCode") = ""
            drTradeOut("AssetTradeOutName") = ""
            drTradeOut("AssetTradeOutDate") = ""
            drTradeOut("TradeOutPlant") = ""
            drTradeOut("AssetTradeOutCategory") = ""
            drTradeOut("AssetTradeOutPrice") = ""
            drTradeOut("AssetTradeOutDurability") = ""
            drTradeOut("AssetTradeOutResidueValue") = ""
            drTradeOut("AssetTradeOutBookValue") = ""
            dtTradeOut.Rows.Add(drTradeOut)

            ViewState("TradeOut") = dtTradeOut

            gvTradeOut.DataSource = dtTradeOut
            gvTradeOut.DataBind()

            gvTradeOut.Rows(0).Cells(10).Visible = False
            If String.IsNullOrEmpty(dtTradeOut.Rows(0).Item(0).ToString) Then
                dtTradeOut.Rows.RemoveAt(0)
            End If

            ViewState("TradeIn") = ""
            Dim dtTradeIn As DataTable = New DataTable()
            dtTradeIn.Columns.Add("AssetTradeInName")
            dtTradeIn.Columns.Add("AssetTradeInDate")
            dtTradeIn.Columns.Add("Fk_MsPlant")
            dtTradeIn.Columns.Add("TradeInPlant")
            dtTradeIn.Columns.Add("AssetTradeInCategory")
            dtTradeIn.Columns.Add("AssetTradeInPrice")
            dtTradeIn.Columns.Add("AssetTradeInDurability")

            Dim drTradeIn As DataRow
            drTradeIn = dtTradeIn.NewRow()
            drTradeIn("AssetTradeInName") = ""
            drTradeIn("AssetTradeInDate") = ""
            drTradeIn("Fk_MsPlant") = ""
            drTradeIn("TradeInPlant") = ""
            drTradeIn("AssetTradeInCategory") = ""
            drTradeIn("AssetTradeInPrice") = ""
            drTradeIn("AssetTradeInDurability") = ""
            dtTradeIn.Rows.Add(drTradeIn)

            ViewState("TradeIn") = dtTradeIn

            gvTradeIn.DataSource = dtTradeIn
            gvTradeIn.DataBind()

            gvTradeIn.Rows(0).Cells(7).Visible = False
            gvTradeIn.Rows(0).Cells(8).Visible = False
            If String.IsNullOrEmpty(dtTradeIn.Rows(0).Item(0).ToString) Then
                dtTradeIn.Rows.RemoveAt(0)
            End If

        ElseIf ddlWriteOffType.SelectedValue = "Sales" Then
            PnlDisposal.Visible = False
            pnlTrade.Visible = False
            pnlSales.Visible = True

            hfEmployeeDisposal.Value = 0
            txtEmployeeDisposal.Text = ""
            txtEmployeeNameDisposal.Text = ""
            txtDescriptionDisposal.Text = ""
            hfEmployeeTrade.Value = 0
            txtEmployeeTrade.Text = ""
            txtEmployeeNameTrade.Text = ""
            hfCOATrade.Value = 0
            txtCOATrade.Text = ""
            hfSupplierName.Value = 0
            txtSupplierName.Text = ""
            txtDescriptionTrade.Text = ""
            hfEmployeeSales.Value = ""
            txtEmployeeSales.Text = ""
            txtEmployeeNameSales.Text = ""
            hfCOASales.Value = 0
            txtCOASales.Text = ""
            hfCustomerCode.Value = 0
            txtCustomerCode.Text = ""
            hfCustomerContact.Value = 0
            txtCustomerContact.Text = ""
            txtMobile.Text = ""
            txtDescriptionSales.Text = ""

            hfFADisposal.Value = 0
            txtFADisposalCode.Text = ""
            lblFADisposalName.Text = "[Fixed Asset Name]"
            lblFADisposalBranch.Text = "[Plant]"
            lblFADisposalPrice.Text = "[Price]"
            lblFADisposalResidueValue.Text = "[Residue Value]"
            lblFADisposalBookValue.Text = "[Book Value]"

            hfFATradeOut.Value = ""
            txtFATradeCodeOut.Text = ""
            lblFATradeNameOut.Text = "[Fixed Asset Name]"
            lblTradeOutDate.Text = "[Date]"
            lblTradeOutPlant.Text = "[Plant]"
            lblTradeOutCategory.Text = "[Category]"
            lblTradeOutPrice.Text = "[Price]"
            lblTradeOutDurability.Text = "[Durability]"
            lblTradeOutResidueValue.Text = "[Residue Value]"
            lblTradeOutBookValue.Text = "[Book Value]"

            txtFATradeNameIn.Text = ""
            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")
            hfTradeInPlant.Value = 0
            txtTradeInplant.Text = ""
            ddlTradeInCategory.SelectedValue = "--Select Category--"
            txtTradeInPrice.Text = ""
            txtTradeInDurability.Text = "0"
            txtTradeInDurability.Enabled = False

            hfFASales.Value = 0
            txtFASalesCode.Text = ""
            lblFASalesName.Text = "[Fixed Asset Name]"
            lblFASalesBranch.Text = "[Plant]"
            lblFASalesPrice.Text = "[Price]"
            lblFASalesResidueValue.Text = "[Residue Value]"
            lblFASalesBookValue.Text = "[Book Value]"
            txtSubTotal.Text = 0
            txtPPN.Text = 10
            lblTotal.Text = 0

            ViewState("Disposal") = ""
            ViewState("TradeOut") = ""
            ViewState("TradeIn") = ""
            ViewState("Sales") = ""

            Dim dtSales As DataTable = New DataTable()
            dtSales.Columns.Add("Fk_TrAssetRegistration")
            dtSales.Columns.Add("AssetSalesCode")
            dtSales.Columns.Add("AssetSalesName")
            dtSales.Columns.Add("AssetSalesPlant")
            dtSales.Columns.Add("AssetSalesPrice")
            dtSales.Columns.Add("AssetSalesResidueValue")
            dtSales.Columns.Add("AssetSalesBookValue")
            dtSales.Columns.Add("Subtotal_AssetSales")
            dtSales.Columns.Add("PPN_AssetSales")
            dtSales.Columns.Add("GrandTotal_AssetSales")

            Dim drSales As DataRow
            drSales = dtSales.NewRow()
            drSales("Fk_TrAssetRegistration") = ""
            drSales("AssetSalesCode") = ""
            drSales("AssetSalesName") = ""
            drSales("AssetSalesPlant") = ""
            drSales("AssetSalesPrice") = ""
            drSales("AssetSalesResidueValue") = ""
            drSales("AssetSalesBookValue") = ""
            drSales("Subtotal_AssetSales") = ""
            drSales("PPN_AssetSales") = ""
            drSales("GrandTotal_AssetSales") = ""
            dtSales.Rows.Add(drSales)

            ViewState("Sales") = dtSales

            gvSales.DataSource = dtSales
            gvSales.DataBind()

            gvSales.Rows(0).Cells(10).Visible = False
            gvSales.Rows(0).Cells(11).Visible = False
            If String.IsNullOrEmpty(dtSales.Rows(0).Item(0).ToString) Then
                dtSales.Rows.RemoveAt(0)
            End If

        End If
    End Sub
    Sub getprice()

        Try

            Dim bool_Price As Boolean
            Dim bool_Value As Boolean
            Dim bool_GrandTotal As Boolean

            Dim d_Price As Double = 0
            Dim d_Value As Double = 0
            Dim d_GrandTotal As Double = 0


            Double.TryParse(txtSubTotal.Text, bool_Price)
            Double.TryParse(txtPPN.Text, bool_Value)
            Double.TryParse(lblTotal.Text, bool_GrandTotal)

            If bool_Price Then
                d_Price = Double.Parse(txtSubTotal.Text)
                txtSubTotal.Text = FormatNumber(txtSubTotal.Text, 0)
            Else
                txtSubTotal.Text = FormatNumber(0, 0)
            End If

            If bool_Value Then
                d_Value = Double.Parse(txtPPN.Text)
                txtPPN.Text = FormatNumber(txtPPN.Text, 0)
            Else
                txtPPN.Text = FormatNumber(0, 0)
            End If

            If bool_GrandTotal Then
                d_GrandTotal = Double.Parse(lblTotal.Text)
                lblTotal.Text = FormatNumber(lblTotal.Text, 0)
            Else
                lblTotal.Text = FormatNumber(0, 0)
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Sub gettotalprice()

        Try

            Dim bool_Price As Boolean
            Dim bool_Value As Boolean
            Dim bool_GrandTotal As Boolean

            Dim d_Price As Double = 0
            Dim d_Value As Double = 0
            Dim d_GrandTotal As Double = 0


            Double.TryParse(txtSubTotal.Text, bool_Price)
            Double.TryParse(txtPPN.Text, bool_Value)
            Double.TryParse(lblTotal.Text, bool_GrandTotal)

            If bool_Price Then
                d_Price = Double.Parse(txtSubTotal.Text)
                txtSubTotal.Text = FormatNumber(txtSubTotal.Text, 0)
            Else
                txtSubTotal.Text = FormatNumber(0, 0)
            End If

            If bool_Value Then
                d_Value = Double.Parse(txtPPN.Text)
                txtPPN.Text = FormatNumber(txtPPN.Text, 0)
            Else
                txtPPN.Text = FormatNumber(0, 0)
            End If

            If bool_GrandTotal Then
                d_GrandTotal = Double.Parse(lblTotal.Text)
                lblTotal.Text = FormatNumber(lblTotal.Text, 0)
            Else
                lblTotal.Text = FormatNumber(0, 0)
            End If

        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    Protected Sub txtSubTotal_TextChanged(sender As Object, e As EventArgs) Handles txtSubTotal.TextChanged
        Try

            Dim bool_Price As Boolean

            Dim d_Price As Double = 0


            Double.TryParse(txtSubTotal.Text, bool_Price)


            If bool_Price Then
                d_Price = Double.Parse(txtSubTotal.Text)
                txtSubTotal.Text = FormatNumber(txtSubTotal.Text, 0)
            Else
                txtSubTotal.Text = ""
            End If

            gettotalprice()
            lblTotal.Text = CDec(txtSubTotal.Text) + (CDec(txtSubTotal.Text) * CDec(txtPPN.Text) / 100)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub txtPPN_TextChanged(sender As Object, e As EventArgs) Handles txtPPN.TextChanged
        Try

            Dim bool_Value As Boolean

            Dim d_Value As Double = 0


            Double.TryParse(txtPPN.Text, bool_Value)


            If bool_Value Then
                d_Value = Double.Parse(txtPPN.Text)
                txtPPN.Text = FormatNumber(txtPPN.Text, 0)
            Else
                txtPPN.Text = ""
            End If

            gettotalprice()
            lblTotal.Text = CDec(txtSubTotal.Text) + (CDec(txtSubTotal.Text) * CDec(txtPPN.Text) / 100)
        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Protected Sub btnAddDisposal_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddDisposal.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfFADisposal.Value) Then
                strErrorMessage += "FA Code Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("Disposal")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrAssetRegistration").ToString = hfFADisposal.Value Then
                    If dtHeader.Rows(i).Item("AssetDisposalCode").ToString = txtFADisposalCode.Text Then
                        If dtHeader.Rows(i).Item("AssetDisposalName").ToString = lblFADisposalName.Text Then
                            If dtHeader.Rows(i).Item("AssetDisposalPlant").ToString = lblFADisposalBranch.Text Then
                                If dtHeader.Rows(i).Item("AssetDisposalPrice").ToString = lblFADisposalPrice.Text Then
                                    If dtHeader.Rows(i).Item("AssetDisposalResidueValue").ToString = lblFADisposalResidueValue.Text Then
                                        If dtHeader.Rows(i).Item("AssetDispsoalBookValue").ToString = lblFADisposalBookValue.Text Then
                                            Throw New Exception(strErrorMessage)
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
            dr("Fk_TrAssetRegistration") = hfFADisposal.Value
            dr("AssetDisposalCode") = txtFADisposalCode.Text
            dr("AssetDisposalName") = lblFADisposalName.Text
            dr("AssetDisposalPlant") = lblFADisposalBranch.Text
            dr("AssetDisposalPrice") = lblFADisposalPrice.Text
            dr("AssetDisposalResidueValue") = lblFADisposalResidueValue.Text
            dr("AssetDispsoalBookValue") = lblFADisposalBookValue.Text
            dtHeader.Rows.Add(dr)


            hfFADisposal.Value = ""
            txtFADisposalCode.Text = ""
            lblFADisposalName.Text = "[Fixed Asset Name]"
            lblFADisposalBranch.Text = "[Plant]"
            lblFADisposalPrice.Text = "[Price]"
            lblFADisposalResidueValue.Text = "[Residue Value]"
            lblFADisposalBookValue.Text = "[Book Value]"

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("Disposal") = dtHeader
            gvDisposal.DataSource = dtHeader
            gvDisposal.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDisposal_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvDisposal.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvDisposal_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvDisposal.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Disposal")
            Dim FkAssetRegistration As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrAssetRegistration")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Disposal") = dtHeader

                gvDisposal.DataSource = dtHeader
                gvDisposal.DataBind()
                gvDisposal.Rows(0).Cells(7).Visible = False
            Else
                ViewState("Disposal") = dtHeader
                gvDisposal.DataSource = dtHeader
                gvDisposal.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub


    Protected Sub btnAddTradeOut_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddTradeOut.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(hfFATradeOut.Value) Then
                strErrorMessage += "FA Code Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeOut")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrAssetRegistration").ToString = hfFATradeOut.Value Then
                    If dtHeader.Rows(i).Item("AssetTradeOutCode").ToString = txtFATradeCodeOut.Text Then
                        If dtHeader.Rows(i).Item("AssetTradeOutName").ToString = lblFATradeNameOut.Text Then
                            If dtHeader.Rows(i).Item("AssetTradeOutDate").ToString = lblTradeOutDate.Text Then
                                If dtHeader.Rows(i).Item("TradeOutPlant").ToString = lblTradeOutPlant.Text Then
                                    If dtHeader.Rows(i).Item("AssetTradeOutCategory").ToString = lblTradeOutCategory.Text Then
                                        If dtHeader.Rows(i).Item("AssetTradeOutPrice").ToString = lblTradeOutPrice.Text Then
                                            If dtHeader.Rows(i).Item("AssetTradeOutDurability").ToString = lblTradeOutDurability.Text Then
                                                If dtHeader.Rows(i).Item("AssetTradeOutResidueValue").ToString = lblTradeOutResidueValue.Text Then
                                                    If dtHeader.Rows(i).Item("AssetTradeOutBookValue").ToString = lblTradeOutBookValue.Text Then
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
                End If
            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_TrAssetRegistration") = hfFATradeOut.Value
            dr("AssetTradeOutCode") = txtFATradeCodeOut.Text
            dr("AssetTradeOutName") = lblFATradeNameOut.Text
            dr("AssetTradeOutDate") = lblTradeOutDate.Text
            dr("TradeOutPlant") = lblTradeOutPlant.Text
            dr("AssetTradeOutCategory") = lblTradeOutCategory.Text
            dr("AssetTradeOutPrice") = lblTradeOutPrice.Text
            dr("AssetTradeOutDurability") = lblTradeOutDurability.Text
            dr("AssetTradeOutResidueValue") = lblTradeOutResidueValue.Text
            dr("AssetTradeOutBookValue") = lblTradeOutBookValue.Text
            dtHeader.Rows.Add(dr)


            hfFATradeOut.Value = ""
            txtFATradeCodeOut.Text = ""
            lblFATradeNameOut.Text = "[Fixed Asset Name]"
            lblTradeOutDate.Text = "[Date]"
            lblTradeOutPlant.Text = "[Plant]"
            lblTradeOutCategory.Text = "[Category]"
            lblTradeOutPrice.Text = "[Price]"
            lblTradeOutDurability.Text = "[Durability]"
            lblTradeOutResidueValue.Text = "[Residue Value]"
            lblTradeOutBookValue.Text = "[Book Value]"

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("TotalTradeOutValue") += dtHeader.Rows(dtHeader.Rows.Count - 1).Item("AssetTradeOutPrice")
            ViewState("TotalTradeOutResidueValue") += dtHeader.Rows(dtHeader.Rows.Count - 1).Item("AssetTradeOutResidueValue")
            ViewState("TotalTradeOutBookValue") += dtHeader.Rows(dtHeader.Rows.Count - 1).Item("AssetTradeOutBookValue")

            ViewState("TradeOut") = dtHeader
            gvTradeOut.DataSource = dtHeader
            gvTradeOut.DataBind()

            CalculateSubTotalTradeOutValue()
            CalculateSubTotalTradeOutResidueValue()
            CalculateSubTotalTradeOutBookValue()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTradeOut_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTradeOut.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTradeOut_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTradeOut.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeOut")
            ViewState("TotalTradeOutValue") -= dtHeader.Rows(e.RowIndex).Item("AssetTradeOutPrice")
            ViewState("TotalTradeOutResidueValue") -= dtHeader.Rows(e.RowIndex).Item("AssetTradeOutResidueValue")
            ViewState("TotalTradeOutBookValue") -= dtHeader.Rows(e.RowIndex).Item("AssetTradeOutBookValue")

            Dim FkAssetRegistration As String = dtHeader.Rows(e.RowIndex).Item("Fk_TrAssetRegistration")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("TradeOut") = dtHeader

                gvTradeOut.DataSource = dtHeader
                gvTradeOut.DataBind()
                gvTradeOut.Rows(0).Cells(10).Visible = False
                lblTotalTradeOutValue.Text = 0
            Else
                ViewState("TradeOut") = dtHeader
                CalculateSubTotalTradeOutValue()
                CalculateSubTotalTradeOutResidueValue()
                CalculateSubTotalTradeOutBookValue()
                gvTradeOut.DataSource = dtHeader
                gvTradeOut.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub btnAddTradeIn_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddTradeIn.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtFATradeNameIn.Text) Then
                strErrorMessage += "Trade In : Fixed Asset Name Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtTradeInplant.Text) Then
                strErrorMessage += "Trade In : Plant Must Be Selected.<br />"
            End If

            If ddlTradeInCategory.SelectedValue = "--Select Category--" Then
                strErrorMessage += "Trade In : Category Must Be Filled Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtTradeInPrice.Text) Then
                strErrorMessage += "Trade In : Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeIn")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("AssetTradeInName").ToString = txtFATradeNameIn.Text Then
                    If dtHeader.Rows(i).Item("AssetTradeInDate").ToString = lblTradeInDate.Text Then
                        If dtHeader.Rows(i).Item("Fk_MsPlant").ToString = hfTradeInPlant.Value Then
                            If dtHeader.Rows(i).Item("TradeInPlant").ToString = txtTradeInplant.Text Then
                                If dtHeader.Rows(i).Item("AssetTradeInCategory").ToString = ddlTradeInCategory.SelectedValue Then
                                    If dtHeader.Rows(i).Item("AssetTradeInPrice").ToString = txtTradeInPrice.Text Then
                                        If dtHeader.Rows(i).Item("AssetTradeInDurability").ToString = txtTradeInDurability.Text Then
                                            Throw New Exception(strErrorMessage)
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
            dr("AssetTradeInName") = txtFATradeNameIn.Text
            dr("AssetTradeInDate") = lblTradeInDate.Text
            dr("Fk_MsPlant") = hfTradeInPlant.Value
            dr("TradeInPlant") = txtTradeInplant.Text
            dr("AssetTradeInCategory") = ddlTradeInCategory.SelectedValue
            dr("AssetTradeInPrice") = txtTradeInPrice.Text
            dr("AssetTradeInDurability") = txtTradeInDurability.Text
            dtHeader.Rows.Add(dr)


            txtFATradeNameIn.Text = ""
            lblDate.Text = Date.Now.ToString("dd-MMM-yyyy")
            hfTradeInPlant.Value = ""
            txtTradeInplant.Text = ""
            ddlTradeInCategory.SelectedValue = "--Select Category--"
            txtTradeInPrice.Text = ""
            txtTradeInDurability.Text = "0"

            txtTradeInDurability.Enabled = False

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("TotalTradeInValue") += dtHeader.Rows(dtHeader.Rows.Count - 1).Item("AssetTradeInPrice")

            ViewState("TradeIn") = dtHeader
            gvTradeIn.DataSource = dtHeader
            gvTradeIn.DataBind()

            CalculateSubTotalTradeInValue()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTradeIn_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTradeIn.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvTradeIn_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTradeIn.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeIn")
            ViewState("TotalTradeInValue") -= dtHeader.Rows(e.RowIndex).Item("AssetTradeInPrice")
            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("TradeIn") = dtHeader

                gvTradeIn.DataSource = dtHeader
                gvTradeIn.DataBind()
                gvTradeIn.Rows(0).Cells(7).Visible = False
                gvTradeIn.Rows(0).Cells(8).Visible = False
                lblTotalTradeInValue.Text = 0
            Else
                ViewState("TradeIn") = dtHeader
                CalculateSubTotalTradeInValue()
                gvTradeIn.DataSource = dtHeader
                gvTradeIn.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTradeIn_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTradeIn.RowEditing
        Try
            gvTradeIn.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeIn")
            gvTradeIn.DataSource = dtHeader
            gvTradeIn.DataBind()
            Dim RefNo1 As Label = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("lblTradeInName")
            Dim RefNo2 As Label = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("lblTradeInDate")
            Dim RefNo3 As HiddenField = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("hfTradeInPlant")
            Dim RefNo4 As Label = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("lblTradeInPlant")
            Dim RefNo5 As Label = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("lblTradeInCategory")
            Dim RefNo6 As Label = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("lblTradeInPrice")
            Dim RefNo7 As Label = gvTradeIn.Rows(gvTradeIn.EditIndex).FindControl("lblTradeInDurability")

            ViewState("TotalTradeInValue") -= dtHeader.Rows(gvTradeIn.EditIndex).Item("AssetTradeInPrice")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("AssetTradeInName") = RefNo1.Text) And (dtHeader.Rows(i).Item("AssetTradeInDate") = RefNo2.Text) And (dtHeader.Rows(i).Item("Fk_MsPlant") = RefNo3.Value) And (dtHeader.Rows(i).Item("TradeInPlant") = RefNo4.Text) And (dtHeader.Rows(i).Item("AssetTradeInCategory") = RefNo5.Text) And (dtHeader.Rows(i).Item("AssetTradeInPrice") = RefNo6.Text) And (dtHeader.Rows(i).Item("AssetTradeInDurability") = RefNo7.Text) Then
                        txtFATradeNameIn.Text = dtHeader.Rows(i).Item("AssetTradeInName")
                        lblDate.Text = dtHeader.Rows(i).Item("AssetTradeInDate")
                        hfTradeInPlant.Value = dtHeader.Rows(i).Item("Fk_MsPlant")
                        txtTradeInplant.Text = dtHeader.Rows(i).Item("TradeInPlant")
                        ddlTradeInCategory.SelectedValue = dtHeader.Rows(i).Item("AssetTradeInCategory")
                        txtTradeInPrice.Text = dtHeader.Rows(i).Item("AssetTradeInPrice")
                        txtTradeInDurability.Text = dtHeader.Rows(i).Item("AssetTradeInDurability")
                        txtTradeInDurability.Enabled = True
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvTradeIn.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("AssetTradeInName") = ""
                dr("AssetTradeInDate") = ""
                dr("Fk_MsPlant") = ""
                dr("TradeInPlant") = ""
                dr("AssetTradeInCategory") = ""
                dr("AssetTradeInPrice") = ""
                dr("AssetTradeInDurability") = ""
                dtHeader.Rows.Add(dr)

                ViewState("TradeIn") = dtHeader

                gvTradeIn.DataSource = dtHeader
                gvTradeIn.DataBind()
                gvTradeIn.Rows(0).Cells(7).Visible = False
                gvTradeIn.Rows(0).Cells(8).Visible = False
                lblTotalTradeInValue.Text = 0
            Else
                ViewState("TradeIn") = dtHeader
                gvTradeIn.DataSource = dtHeader
                gvTradeIn.DataBind()
                gvTradeIn.Rows(0).Cells(7).Visible = False
                gvTradeIn.Rows(0).Cells(8).Visible = False
                CalculateSubTotalTradeInValue()
            End If

        Catch ex As Exception
            gvTradeIn.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Protected Sub btnAddSales_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnAddSales.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtFASalesCode.Text) Then
                strErrorMessage += "Sales : Fixed Asset Name Must Be Selected.<br />"
            End If

            If String.IsNullOrEmpty(txtSubTotal.Text) Then
                strErrorMessage += "Sales : Subtotal Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtPPN.Text) Then
                strErrorMessage += "Sales : PPN Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim dtHeader As New DataTable
            dtHeader = ViewState("Sales")

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If dtHeader.Rows(i).Item("Fk_TrAssetRegistration").ToString = hfFASales.Value Then
                    If dtHeader.Rows(i).Item("AssetSalesCode").ToString = txtFASalesCode.Text Then
                        If dtHeader.Rows(i).Item("AssetSalesName").ToString = lblFASalesName.Text Then
                            If dtHeader.Rows(i).Item("AssetSalesPlant").ToString = lblFASalesBranch.Text Then
                                If dtHeader.Rows(i).Item("AssetSalesPrice").ToString = lblFASalesPrice.Text Then
                                    If dtHeader.Rows(i).Item("AssetSalesResidueValue").ToString = lblFASalesResidueValue.Text Then
                                        If dtHeader.Rows(i).Item("AssetSalesBookValue").ToString = lblFASalesBookValue.Text Then
                                            If dtHeader.Rows(i).Item("Subtotal_AssetSales").ToString = txtSubTotal.Text Then
                                                If dtHeader.Rows(i).Item("PPN_AssetSales").ToString = txtPPN.Text Then
                                                    If dtHeader.Rows(i).Item("GrandTotal_AssetSales").ToString = lblTotal.Text Then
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
                End If


            Next

            Dim dr As DataRow
            dr = dtHeader.NewRow()
            dr("Fk_TrAssetRegistration") = hfFASales.Value
            dr("AssetSalesCode") = txtFASalesCode.Text
            dr("AssetSalesName") = lblFASalesName.Text
            dr("AssetSalesPlant") = lblFASalesBranch.Text
            dr("AssetSalesPrice") = lblFASalesPrice.Text
            dr("AssetSalesResidueValue") = lblFASalesResidueValue.Text
            dr("AssetSalesBookValue") = lblFASalesBookValue.Text
            dr("Subtotal_AssetSales") = txtSubTotal.Text
            dr("PPN_AssetSales") = txtPPN.Text
            dr("GrandTotal_AssetSales") = lblTotal.Text
            dtHeader.Rows.Add(dr)

            hfFASales.Value = ""
            txtFASalesCode.Text = ""
            lblFASalesName.Text = "[Fixed Asset Name]"
            lblFASalesBranch.Text = "[Plant]"
            lblFASalesPrice.Text = "[Price]"
            lblFASalesResidueValue.Text = "[Residue Value]"
            lblFASalesBookValue.Text = "[Book Value]"
            txtSubTotal.Text = 0
            txtPPN.Text = 10
            lblTotal.Text = 0

            If String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                dtHeader.Rows.RemoveAt(0)
            End If

            ViewState("Sales") = dtHeader
            gvSales.DataSource = dtHeader
            gvSales.DataBind()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSales_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvSales.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then

            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvSales_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvSales.RowDeleting
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Sales")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                dtHeader.Rows.Add()

                ViewState("Sales") = dtHeader

                gvSales.DataSource = dtHeader
                gvSales.DataBind()
                gvSales.Rows(0).Cells(10).Visible = False
                gvSales.Rows(0).Cells(11).Visible = False
            Else
                ViewState("Sales") = dtHeader
                gvSales.DataSource = dtHeader
                gvSales.DataBind()
            End If

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvSales_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvSales.RowEditing
        Try
            gvSales.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("Sales")
            gvSales.DataSource = dtHeader
            gvSales.DataBind()
            Dim RefNo1 As HiddenField = gvSales.Rows(gvSales.EditIndex).FindControl("hfFASales")
            Dim RefNo2 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblFASalesName")
            Dim RefNo3 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblFASalesPlant")
            Dim RefNo4 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblFASalesPrice")
            Dim RefNo5 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblFASalesResidueValue")
            Dim RefNo6 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblFASalesBookValue")
            Dim RefNo7 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblSubTotal")
            Dim RefNo8 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblPPN")
            Dim RefNo9 As Label = gvSales.Rows(gvSales.EditIndex).FindControl("lblGrandTotal")

            If dtHeader.Rows.Count >= 1 Then
                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If (dtHeader.Rows(i).Item("Fk_TrAssetRegistration") = RefNo1.Value) And (dtHeader.Rows(i).Item("AssetSalesName") = RefNo2.Text) And (dtHeader.Rows(i).Item("AssetSalesPlant") = RefNo3.Text) And (dtHeader.Rows(i).Item("AssetSalesPrice") = RefNo4.Text) And (dtHeader.Rows(i).Item("AssetSalesResidueValue") = RefNo5.Text) And (dtHeader.Rows(i).Item("AssetSalesBookValue") = RefNo6.Text) And (dtHeader.Rows(i).Item("Subtotal_AssetSales") = RefNo7.Text) And (dtHeader.Rows(i).Item("PPN_AssetSales") = RefNo8.Text) And (dtHeader.Rows(i).Item("GrandTotal_AssetSales") = RefNo9.Text) Then
                        hfFASales.Value = dtHeader.Rows(i).Item("Fk_TrAssetRegistration")
                        txtFASalesCode.Text = dtHeader.Rows(i).Item("AssetSalesCode")
                        lblFASalesName.Text = dtHeader.Rows(i).Item("AssetSalesName")
                        lblFASalesBranch.Text = dtHeader.Rows(i).Item("AssetSalesPlant")
                        lblFASalesPrice.Text = dtHeader.Rows(i).Item("AssetSalesPrice")
                        lblFASalesResidueValue.Text = dtHeader.Rows(i).Item("AssetSalesResidueValue")
                        lblFASalesBookValue.Text = dtHeader.Rows(i).Item("AssetSalesBookValue")
                        txtSubTotal.Text = dtHeader.Rows(i).Item("Subtotal_AssetSales")
                        txtPPN.Text = dtHeader.Rows(i).Item("PPN_AssetSales")
                        lblTotal.Text = dtHeader.Rows(i).Item("GrandTotal_AssetSales")
                        dtHeader.Rows.Remove(dtHeader.Rows(i))
                        Exit For
                    End If
                Next
            End If
            gvSales.EditIndex = -1
            If dtHeader.Rows.Count = 0 Then
                Dim dr As DataRow
                dr = dtHeader.NewRow()

                dr("Fk_TrAssetRegistration") = ""
                dr("AssetSalesCode") = ""
                dr("AssetSalesName") = ""
                dr("AssetSalesPlant") = ""
                dr("AssetSalesName") = ""
                dr("AssetSalesResidueValue") = ""
                dr("AssetSalesBookValue") = ""
                dr("Subtotal_AssetSales") = ""
                dr("PPN_AssetSales") = ""
                dr("GrandTotal_AssetSales") = ""
                dtHeader.Rows.Add(dr)

                ViewState("Sales") = dtHeader

                gvSales.DataSource = dtHeader
                gvSales.DataBind()
                gvSales.Rows(0).Cells(10).Visible = False
                gvSales.Rows(0).Cells(11).Visible = False
            Else
                ViewState("Sales") = dtHeader
                gvSales.DataSource = dtHeader
                gvSales.DataBind()
                gvSales.Rows(0).Cells(10).Visible = False
                gvSales.Rows(0).Cells(11).Visible = False
            End If

        Catch ex As Exception
            gvSales.EditIndex = -1
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message

        End Try
    End Sub

    Public Sub CalculateSubTotalTradeOutValue()
        Try

            Dim bool_TotalTradeOutValue As Boolean

            Dim d_TotalTradeOutValue As Double = 0

            Double.TryParse(lblTotalTradeOutValue.Text, bool_TotalTradeOutValue)


            If bool_TotalTradeOutValue Then
                d_TotalTradeOutValue = Double.Parse(lblTotalTradeOutValue.Text)
                lblTotalTradeOutValue.Text = FormatNumber(lblTotalTradeOutValue.Text, 2)
            Else
                lblTotalTradeOutValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeOut")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalTradeOutValue.Text = FormatNumber(CDec(d_TotalTradeOutValue) + CDec(dtHeader.Rows(i)("AssetTradeOutPrice")), 2)
            Next

            lblTotalTradeOutValue.Text = FormatNumber(ViewState("TotalTradeOutValue"), 2)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub CalculateSubTotalTradeOutResidueValue()
        Try

            Dim bool_TotalTradeOutResidueValue As Boolean

            Dim d_TotalTradeOutResidueValue As Double = 0

            Double.TryParse(lblTotalTradeOutResidueValue.Text, bool_TotalTradeOutResidueValue)


            If bool_TotalTradeOutResidueValue Then
                d_TotalTradeOutResidueValue = Double.Parse(lblTotalTradeOutResidueValue.Text)
                lblTotalTradeOutResidueValue.Text = FormatNumber(lblTotalTradeOutResidueValue.Text, 2)
            Else
                lblTotalTradeOutResidueValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeOut")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalTradeOutResidueValue.Text = FormatNumber(CDec(d_TotalTradeOutResidueValue) + CDec(dtHeader.Rows(i)("AssetTradeOutResidueValue")), 2)
            Next

            lblTotalTradeOutResidueValue.Text = FormatNumber(ViewState("TotalTradeOutResidueValue"), 2)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub CalculateSubTotalTradeOutBookValue()
        Try

            Dim bool_TotalTradeOutBookValue As Boolean

            Dim d_TotalTradeOutBookValue As Double = 0

            Double.TryParse(lblTotalTradeOutBookValue.Text, bool_TotalTradeOutBookValue)


            If bool_TotalTradeOutBookValue Then
                d_TotalTradeOutBookValue = Double.Parse(lblTotalTradeOutBookValue.Text)
                lblTotalTradeOutBookValue.Text = FormatNumber(lblTotalTradeOutBookValue.Text, 2)
            Else
                lblTotalTradeOutBookValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeOut")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalTradeOutBookValue.Text = FormatNumber(CDec(d_TotalTradeOutBookValue) + CDec(dtHeader.Rows(i)("AssetTradeOutBookValue")), 2)
            Next

            lblTotalTradeOutBookValue.Text = FormatNumber(ViewState("TotalTradeOutBookValue"), 2)


        Catch ex As Exception
            Throw ex
        End Try
    End Sub
    Public Sub CalculateSubTotalTradeInValue()
        Try

            Dim bool_TotalTradeInValue As Boolean

            Dim d_TotalTradeInValue As Double = 0

            Double.TryParse(lblTotalTradeInValue.Text, bool_TotalTradeInValue)


            If bool_TotalTradeInValue Then
                d_TotalTradeInValue = Double.Parse(lblTotalTradeInValue.Text)
                lblTotalTradeInValue.Text = FormatNumber(lblTotalTradeInValue.Text, 2)
            Else
                lblTotalTradeInValue.Text = "0"
            End If


            Dim dtHeader As New DataTable
            dtHeader = ViewState("TradeIn")

            For i As Double = 0 To dtHeader.Rows.Count - 1
                lblTotalTradeInValue.Text = FormatNumber(CDec(d_TotalTradeInValue) + CDec(dtHeader.Rows(i)("AssetTradeInPrice")), 2)
            Next

            lblTotalTradeInValue.Text = FormatNumber(ViewState("TotalTradeInValue"), 2)

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Protected Sub txtCustomerCode_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerCode.TextChanged
        Dim DsCustomer As New DataSet
        Dim cCustomer As New clsSales
        cCustomer.PKMsCustomer = hfCustomerCode.Value
        If cCustomer.RetrieveCustomer(DsCustomer, strErrorMessage) Then
            txtCustomerName.Text = cCustomer.CustName
        Else
            Throw New Exception(strErrorMessage)
        End If

        Session("FkCustomer") = hfCustomerCode.Value
    End Sub

    Protected Sub txtCustomerContact_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerContact.TextChanged
        Dim cCustomer As New clsSales
        cCustomer.PKMsCustomer = hfCustomerContact.Value
        If cCustomer.RetrieveCustomerContactSalesByPK(strErrorMessage) Then
            txtMobile.Text = cCustomer.CustomerContactMobile
        Else
            Throw New Exception(strErrorMessage)
        End If
    End Sub
End Class

