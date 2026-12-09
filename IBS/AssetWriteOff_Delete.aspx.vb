Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class AssetWriteOff_Delete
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
                            If String.IsNullOrEmpty(Session("AssetWriteOffDelete.Code").ToString) Then
                                Response.Redirect("AssetWriteOff_View.aspx")
                            End If
                            Dim PkId As String = Session("AssetWriteOffDelete.Code")

                            Dim cAssetWriteOff As New ClsAsset
                            cAssetWriteOff.Pk_TrAssetWriteOff = PkId
                            If cAssetWriteOff.RetrieveAssetWriteOffbypk(strErrorMessage) Then
                                lblWriteOffCode.Text = cAssetWriteOff.Code_WriteOff
                                lblDate.Text = cAssetWriteOff.Date_WriteOff.ToString("dd-MMM-yyyy")
                                lblWriteOffType.Text = cAssetWriteOff.Type_WriteOff
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            lblCreatedBy.Text = cAssetWriteOff.PICCreateByAssetWriteOff
                            lblLastApprovalStatus.Text = cAssetWriteOff.ApprovalStatus_WriteOff
                            lblLastApprovedBy.Text = cAssetWriteOff.PICApproveByAssetWriteOff
                            lblLastApprovalDate.Text = cAssetWriteOff.PICDateApproveAssetWriteOff
                            lblApprovalRemarks.Text = cAssetWriteOff.ApprovalRemarks_WriteOff

                            If lblLastApprovalStatus.Text = "Full Approved" Then
                                lblFinishWorflow.Text = "Yes"
                            Else
                                lblFinishWorflow.Text = "No"
                            End If

                            If lblWriteOffType.Text = "Disposal" Then
                                PnlDisposal.Visible = True
                                pnlTrade.Visible = False
                                pnlSales.Visible = False

                                If cAssetWriteOff.RetrieveAssetDisposalbypk(strErrorMessage) Then
                                    hfEmployeeDisposal.Value = cAssetWriteOff.Fk_MsEmployeeDisposal
                                    lblEmployeeDisposal.Text = cAssetWriteOff.EmployeeCodeDisposal
                                    lblEmployeeNameDisposal.Text = cAssetWriteOff.User_AssetDisposal
                                    txtDescriptionDisposal.Text = cAssetWriteOff.Description_AssetDisposal

                                    Dim dsDisposal As New DataSet
                                    If cAssetWriteOff.RetrieveAssetDisposalDetail(dsDisposal, strErrorMessage) Then
                                        ViewState("Disposal") = ""
                                        Dim dtDisposal As DataTable = dsDisposal.Tables(0)
                                        ViewState("Disposal") = dtDisposal
                                        If dtDisposal.Rows.Count = 0 Then
                                            dtDisposal.Rows.Add()
                                            gvDisposal.DataSource = dtDisposal
                                            gvDisposal.DataBind()
                                        Else
                                            gvDisposal.DataSource = dtDisposal
                                            gvDisposal.DataBind()
                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            ElseIf lblWriteOffType.Text = "Trade" Then
                                PnlDisposal.Visible = False
                                pnlTrade.Visible = True
                                pnlSales.Visible = False

                                If cAssetWriteOff.RetrieveAssetTradebypk(strErrorMessage) Then
                                    hfEmployeeTrade.Value = cAssetWriteOff.Fk_MsEmployeeTrade
                                    lblEmployeeTrade.Text = cAssetWriteOff.EmployeeCodeTrade
                                    lblEmployeeNameTrade.Text = cAssetWriteOff.User_AssetTrade
                                    hfCOATrade.Value = cAssetWriteOff.Fk_MsCOAAssetTrade
                                    lblCOATrade.Text = cAssetWriteOff.COACodeAssetTrade
                                    lblCOANameTrade.Text = cAssetWriteOff.COANameAssetTrade
                                    hfSupplierName.Value = cAssetWriteOff.Fk_MsSupplier
                                    lblSupplierName.Text = cAssetWriteOff.SupplierName
                                    lblTotalTradeOutValue.Text = FormatNumber(cAssetWriteOff.TotalAssetTradeOutPrice, 2)
                                    lblTotalTradeOutResidueValue.Text = FormatNumber(cAssetWriteOff.TotalAssetTradeOutResidueValue, 2)
                                    lblTotalTradeOutBookValue.Text = FormatNumber(cAssetWriteOff.TotalAssetTradeOutBookValue, 2)
                                    lblTotalTradeInValue.Text = FormatNumber(cAssetWriteOff.TotalAssetTradeInPrice, 2)
                                    txtDescriptionTrade.Text = cAssetWriteOff.Description_AssetTrade

                                    Dim dsTradeOut As New DataSet
                                    If cAssetWriteOff.RetrieveAssetTradeOut(dsTradeOut, strErrorMessage) Then
                                        ViewState("TradeOut") = ""
                                        Dim dtTradeOut As DataTable = dsTradeOut.Tables(0)
                                        ViewState("TradeOut") = dtTradeOut
                                        If dtTradeOut.Rows.Count = 0 Then
                                            dtTradeOut.Rows.Add()
                                            gvTradeOut.DataSource = dtTradeOut
                                            gvTradeOut.DataBind()
                                        Else
                                            gvTradeOut.DataSource = dtTradeOut
                                            gvTradeOut.DataBind()
                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If


                                    Dim dsTradeIn As New DataSet
                                    If cAssetWriteOff.RetrieveAssetTradeIn(dsTradeIn, strErrorMessage) Then
                                        ViewState("TradeIn") = ""
                                        Dim dtTradeIn As DataTable = dsTradeIn.Tables(0)
                                        ViewState("TradeIn") = dtTradeIn
                                        If dtTradeIn.Rows.Count = 0 Then
                                            dtTradeIn.Rows.Add()
                                            gvTradeIn.DataSource = dtTradeIn
                                            gvTradeIn.DataBind()

                                        Else
                                            gvTradeIn.DataSource = dtTradeIn
                                            gvTradeIn.DataBind()

                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            ElseIf lblWriteOffType.Text = "Sales" Then
                                PnlDisposal.Visible = False
                                pnlTrade.Visible = False
                                pnlSales.Visible = True

                                If cAssetWriteOff.RetrieveAssetSalesbypk(strErrorMessage) Then
                                    hfEmployeeSales.Value = cAssetWriteOff.Fk_MsEmployeeSales
                                    lblEmployeeSales.Text = cAssetWriteOff.EmployeeCodeSales
                                    lblEmployeeNameSales.Text = cAssetWriteOff.User_AssetSales
                                    hfCOASales.Value = cAssetWriteOff.Fk_MsCOAAssetSales
                                    lblCOASales.Text = cAssetWriteOff.COACodeAssetSales
                                    lblCOANameSales.Text = cAssetWriteOff.COANameAssetSales
                                    hfCustomerCode.Value = cAssetWriteOff.Fk_MsCustomerSales
                                    lblCustomerCode.Text = cAssetWriteOff.CustomerCodeSales
                                    lblCustomerName.Text = cAssetWriteOff.Buyer_AssetSales
                                    hfCustomerContact.Value = cAssetWriteOff.Fk_MsCustomerContactSales
                                    lblCustomerContact.Text = cAssetWriteOff.ContactNameSales
                                    lblMobile.Text = cAssetWriteOff.NoTelp_AssetSales
                                    txtDescriptionSales.Text = cAssetWriteOff.Description_AssetSales

                                    Dim dsSales As New DataSet
                                    If cAssetWriteOff.RetrieveAssetSalesDetail(dsSales, strErrorMessage) Then
                                        ViewState("Sales") = ""
                                        Dim dtSales As DataTable = dsSales.Tables(0)
                                        ViewState("Sales") = dtSales
                                        If dtSales.Rows.Count = 0 Then
                                            dtSales.Rows.Add()
                                            gvSales.DataSource = dtSales
                                            gvSales.DataBind()
                                        Else
                                            gvSales.DataSource = dtSales
                                            gvSales.DataBind()
                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If

                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If

                            Dim cAuditTrail As New ClsAsset
                            cAuditTrail.PICByAssetWriteOff = Session("UserPK")
                            cAuditTrail.PICDateAssetWriteOff = Date.Now
                            cAuditTrail.PageAssetWriteOff = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                            cAuditTrail.DescriptionAssetWriteOff = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailAssetWriteOff(strErrorMessage) Then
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
            Dim cAssetWriteOff As New ClsAsset
            cAssetWriteOff.Pk_TrAssetWriteOff = Session("AssetWriteOffDelete.Code")
            cAssetWriteOff.PICByAssetWriteOff = Session("UserPK")
            cAssetWriteOff.PICDateAssetWriteOff = Date.Now
            If cAssetWriteOff.RemoveAssetWriteOff(strErrorMessage) Then
                Dim cAuditTrail As New ClsAsset
                cAuditTrail.TypeAssetWriteOff = "Delete"
                cAuditTrail.PICByAssetWriteOff = Session("UserPK")
                cAuditTrail.PICDateAssetWriteOff = Date.Now
                cAuditTrail.PageAssetWriteOff = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                cAuditTrail.DescriptionAssetWriteOff = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & cAssetWriteOff.Code_WriteOff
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("AssetWriteOff_View.aspx")
    End Sub
End Class