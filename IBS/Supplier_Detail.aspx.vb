Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class Supplier_Detail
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
                            If String.IsNullOrEmpty(Session("SupplierDetail.Pk").ToString) Then
                                Response.Redirect("Supplier_View.aspx")
                            End If
                            Dim PkID As String = Session("SupplierDetail.Pk")

                            Dim cSupplier As New clsPurchasing
                            cSupplier.PkMsSupplier = PkID
                            'Dim NONPWP As String = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
                            If cSupplier.RetrieveSuppliers(strErrorMessage) Then
                                txtSupplierCode.Text = cSupplier.SupplierCode
                                txtSupplierName.Text = cSupplier.SupplierName
                                txtAddress.Text = cSupplier.SupplierAddress
                                txtrt.Text = cSupplier.RT
                                txtrw.Text = cSupplier.RW
                                txtPhoneSupplier.Text = cSupplier.SupplierPhone
                                txtFaxSupplier.Text = cSupplier.SupplierFax
                                txtwebsite.Text = cSupplier.SupplierWebsite
                                txtEmailSupplier.Text = cSupplier.Email
                                txtNoNPWP.Text = If(String.IsNullOrEmpty(cSupplier.NPWPNo.ToString), cSupplier.NPWPNo.ToString, cSupplier.NPWPNo.ToString.Substring(0, 2))
                                If (cSupplier.NPWPNo.Length >= 6) Then
                                    txtNoNPWP1.Text = cSupplier.NPWPNo.ToString.Substring(3, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSupplier.NPWPNo.Length >= 10) Then
                                    txtNoNPWP1.Text = cSupplier.NPWPNo.ToString.Substring(7, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSupplier.NPWPNo.Length >= 12) Then
                                    txtNoNPWP1.Text = cSupplier.NPWPNo.ToString.Substring(11, 1)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSupplier.NPWPNo.Length >= 16) Then
                                    txtNoNPWP1.Text = cSupplier.NPWPNo.ToString.Substring(13, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                If (cSupplier.NPWPNo.Length >= 20) Then
                                    txtNoNPWP1.Text = cSupplier.NPWPNo.ToString.Substring(17, 3)
                                Else
                                    txtNoNPWP1.Text = ""
                                End If
                                txtNPWPName.Text = cSupplier.NPWPName
                                txtNPWPAddress.Text = cSupplier.NPWPAddress
                                txtDescription.Text = cSupplier.DescriptionSupplier
                                If ddlPaymentTerm.SelectedValue = 1 Then
                                    trDay.Visible = False
                                Else
                                    trDay.Visible = True
                                End If
                                txtdays.Text = cSupplier.Days
                                hfCOASupplier.Value = cSupplier.FkCOASupplier
                                txtCoaSupplier.Text = cSupplier.COASupplier

                                Dim dsDataDetail As New DataSet
                                If cSupplier.RetrieveDetilSupplier(dsDataDetail, strErrorMessage) Then
                                    ViewState("Supplier_Edit.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDataDetail.Tables(1)
                                    ViewState("Supplier_Edit.dtAccount") = dtAccount
                                    If dtAccount.Rows.Count = 0 Then
                                        dtAccount.Rows.Add()
                                        gvSupAcc.DataSource = dtAccount
                                        gvSupAcc.DataBind()
                                        gvSupAcc.Rows(0).Cells(1).Visible = False
                                        gvSupAcc.Rows(0).Cells(2).Visible = False
                                    Else
                                        gvSupAcc.DataSource = dtAccount
                                        gvSupAcc.DataBind()
                                    End If

                                    ViewState("Supplier_Edit.dtContact") = ""
                                    Dim dtContact As DataTable = dsDataDetail.Tables(2)
                                    ViewState("Supplier_Edit.dtContact") = dtContact
                                    If dtContact.Rows.Count = 0 Then
                                        dtContact.Rows.Add()
                                        gvSuppCon.DataSource = dtContact
                                        gvSuppCon.DataBind()
                                        gvSuppCon.Rows(0).Cells(7).Visible = False
                                        gvSuppCon.Rows(0).Cells(8).Visible = False
                                    Else
                                        gvSuppCon.DataSource = dtContact
                                        gvSuppCon.DataBind()
                                    End If
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("Supplier_View.aspx")
    End Sub
End Class