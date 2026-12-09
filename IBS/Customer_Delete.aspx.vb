'Imports ClsGKDI
Imports System.Data
Imports System.IO

Partial Public Class Customer_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")


                    End If
                Next
                If Not Page.IsPostBack Then
                    If String.IsNullOrEmpty(Session("CustomerDelete.Pk").ToString) Then
                        Response.Redirect("Customer_View.aspx")
                    End If
                    Dim PkId As String = Session("CustomerDelete.Pk")

                    Dim cCustomer As New ClsMaxfoss.clsSales

                    cCustomer.PKMsCustomer = PkId
                    Dim NONPWP As String = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
                    If cCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                        txtCustomerCode.Text = cCustomer.CustCode
                        txtCustomerName.Text = cCustomer.CustName
                        txtNoNPWP.Text = cCustomer.CustNPWPNo.ToString.Substring(0, 2)
                        txtNoNPWP1.Text = cCustomer.CustNPWPNo.ToString.Substring(3, 3)
                        txtNoNPWP2.Text = cCustomer.CustNPWPNo.ToString.Substring(7, 3)
                        txtNoNPWP3.Text = cCustomer.CustNPWPNo.ToString.Substring(11, 1)
                        txtNoNPWP4.Text = cCustomer.CustNPWPNo.ToString.Substring(13, 3)
                        txtNoNPWP5.Text = cCustomer.CustNPWPNo.ToString.Substring(17, 3)
                        TxtNameNPWP.Text = cCustomer.CustNPWPName
                        TxtAddressNPWP.Text = cCustomer.CustNPWPAddress
                        txtNikCust.Text = cCustomer.NikCust
                        RdbCustType.SelectedValue = cCustomer.CustType
                        txtCustCat.Text = cCustomer.CategoryCust
                        txtCoaCust.Text = cCustomer.CoaCust
                        'If cCustomer.TypeCust Then
                        '    RdbCustType.SelectedValue = "1"
                        'Else
                        '    RdbCustType.SelectedValue = "0"
                        'End If
                        hfCustCat.Value = cCustomer.FkCategory
                        If cCustomer.PPN Then
                            rdbPPN.SelectedValue = "1"
                        Else
                            rdbPPN.SelectedValue = "0"
                        End If
                        TxtScore.Text = cCustomer.CustScore
                        TxtWebSite.Text = cCustomer.CustWebSite
                        TxtEmail.Text = cCustomer.CustEmail
                        ddlPaymentTerm.SelectedValue = cCustomer.CustPaymentTerm
                        txtterm.Text = cCustomer.TermDays
                        TxtReceivableLimit.Text = FormatNumber(cCustomer.CustReceivableLimit, 2)
                        If cCustomer.BlackList Then
                            rdbblacklist.SelectedValue = "1"
                        Else
                            rdbblacklist.SelectedValue = "0"
                        End If
                        txtreason.Text = cCustomer.Reason
                        DropDownList1.SelectedValue = cCustomer.PrintType
                        txtDescription.Text = cCustomer.DescriptionCust.Replace("[newline]", Environment.NewLine)


                        Dim dsDetil As New DataSet
                        If cCustomer.RetrieveDetilCustomer(dsDetil, strErrorMessage) Then
                            ViewState("Customer_Delete.dtContact") = ""
                            Dim dtAccount As DataTable = dsDetil.Tables(1)
                            GridView1.DataSource = dtAccount
                            GridView1.DataBind()
                            ViewState("Customer_Delete.dtContact") = dtAccount

                            ViewState("Customer_Delete.dtAddress") = ""
                            Dim dtContact As DataTable = dsDetil.Tables(2)
                            GridView2.DataSource = dtContact
                            GridView2.DataBind()
                            ViewState("Customer_Delete.dtAddress") = dtContact

                            ViewState("Customer_Delete.dtOffice") = ""
                            Dim dtOffice As DataTable = dsDetil.Tables(3)
                            GridView3.DataSource = dtOffice
                            GridView3.DataBind()
                            ViewState("Customer_Delete.dtOffice") = dtOffice
                        End If
                    Else
                        Throw New Exception(strErrorMessage)
                    End If

                    Dim cAuditTrail As New ClsMaxfoss.clsSales
                    cAuditTrail.PICByCust = Session("UserPK")
                    cAuditTrail.TypeCust = "Accessing File"
                    cAuditTrail.PICDateCust = Date.Now
                    cAuditTrail.PageCust = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.DescriptionCust = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                    If Not cAuditTrail.CreateAccessTrailCustomer(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Customer_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cCustCat As New ClsMaxfoss.clsSales
            cCustCat.PKMsCustomer = Session("CustomerDelete.Pk")
            cCustCat.PICByCust = Session("UserPK")
            cCustCat.PICDateCust = Date.Now
            cCustCat.CustCode = txtCustomerCode.Text
            cCustCat.CustName = txtCustomerName.Text
            'If cCustCat.CheckCustomer(strErrorMessage) Then
            If cCustCat.RemoveCustomer(strErrorMessage) Then
                    Dim cAuditTrail As New ClsMaxfoss.clsSales
                    cAuditTrail.TypeCust = "Delete"
                    cAuditTrail.PICByCust = Session("UserPK")
                    cAuditTrail.PICDateCust = Date.Now
                    cAuditTrail.PageCust = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.DescriptionCust = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Name " & txtCustomerName.Text
                    If Not cAuditTrail.CreateActionTrailCustomer(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("Customer_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            'End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class