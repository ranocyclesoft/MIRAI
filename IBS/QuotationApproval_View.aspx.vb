Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class QuotationApproval_View
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim TotalPage As Integer

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cQuotation As New clsSales
            Dim dsdata1 As New DataSet
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")

                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnCustomer.Attributes.Add("onclick", "javascript:return OpenPopupCustomer('" & hfCustomer.ClientID & "','" & txtCustomer.ClientID & "')")
                            txtCustomer.Attributes.Add("readonly", "readonly")


                            btnBrowseItemCode.Attributes.Add("onclick", "javascript:return OpenPopupItem('" & hfItemCode.ClientID & "','" & txtItemCode.ClientID & "','" & txtItemName.ClientID & "')")
                            txtItemCode.Attributes.Add("readonly", "readonly")
                            txtItemName.Attributes.Add("readonly", "readonly")


                            ' txtItemName.Enabled = False

                            'cQuotation.PICByQuotation = Session("UserPK")
                            'cQuotation.PICDateQuotation = Date.Now
                            'cQuotation.PageQuotation = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            'cQuotation.DescriptionSQ = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            'If Not cQuotation.CreateAccessTrailQuotation(strErrorMessage) Then
                            '    Throw New Exception(strErrorMessage)
                            'End If

                            If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                            If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(7).Visible = False
                            If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(8).Visible = False

                            hfItemCode.Value = 0
                            hfItemName.Value = 0
                            hfCustomer.Value = 0


                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If

            If Not Page.IsPostBack Then
                ViewState("CurrentPage") = 1
                txtCurrentPage.Text = "1"
                ViewState("SortColumn") = "SalesQuotationDate"
                ViewState("SortDirection") = "desc"
                GetData()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Sub GetData()
        Try
            Dim cQuotation As New clsSales
            cQuotation.SearchTermQuotation = " AND a.isActive = 1 AND a.ApprovalStatus_Quotation NOT IN ('Full Approved','Rejected') AND ((a.ApproverPosition_Quotation = '" & Session("PkPosition") & "') OR (a.AlternatePosition_Quotation = '" & Session("PkPosition") & "' AND dbo.Alternate_Calculate(a.LastEditorDate) >= (ApprovalDays_Quotation)))"
            cQuotation.CurrentPageQuotation = ViewState("CurrentPage")
            cQuotation.OrderTermQuotation = ViewState("SortColumn") & " " & ViewState("SortDirection")
            Dim dsData As New DataSet
            If cQuotation.RetrieveQuotation(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                gvData.DataSource = dvData
                gvData.DataBind()

                TotalPage = Math.Ceiling(dsData.Tables(1).Rows(0).Item("TotalRow") / 10)
                ViewState("TotalPage") = TotalPage
                lblTotalPage.Text = " of " & TotalPage
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub gvData_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvData.SelectedIndexChanging
        Try
            gvData.SelectedIndex = e.NewSelectedIndex
            Session("QuotationApprovalView.Code") = ""
            Session("QuotationApprovalView.Code") = gvData.SelectedDataKey.Item(0)

            Response.Redirect("QuotationApproval_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class