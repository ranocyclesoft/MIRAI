Imports System.IO
Imports ClsMaxfoss
Public Class Supplier_Delete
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
                            If String.IsNullOrEmpty(Session("SupplierDelete.Pk").ToString) Then
                                Response.Redirect("Supplier_View.aspx")
                            End If

                            Dim PkId As String = Session("SupplierDelete.Pk")
                            Dim cSupplier As New clsPurchasing
                            cSupplier.PkMsSupplier = PkId
                            Dim NONPWP As String = txtNoNPWP.Text & lblNPWP.Text & txtNoNPWP1.Text & lblNPWP1.Text & txtNoNPWP2.Text & lblNPWP2.Text & txtNoNPWP3.Text & lblNPWP3.Text & txtNoNPWP4.Text & lblNPWP4.Text & txtNoNPWP5.Text
                            If cSupplier.RetrieveSuppliers(strErrorMessage) Then
                                txtSupplierCode.Text = cSupplier.SupplierCode
                                txtSupplierName.Text = cSupplier.SupplierName
                                txtaddress.Text = cSupplier.SupplierAddress
                                txtrt.Text = cSupplier.RT
                                txtrw.Text = cSupplier.RW
                                txtphone.Text = cSupplier.SupplierPhone
                                txtfax.Text = cSupplier.SupplierFax
                                txtwebsite.Text = cSupplier.SupplierWebsite
                                txtemail.Text = cSupplier.Email
                                txtNoNPWP.Text = cSupplier.NPWPNo.ToString.Substring(0, 2)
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
                                'txtNoNPWP1.Text = cSupplier.NPWPNo.ToString.Substring(3, 3)
                                'txtNoNPWP2.Text = cSupplier.NPWPNo.ToString.Substring(7, 3)
                                'txtNoNPWP3.Text = cSupplier.NPWPNo.ToString.Substring(11, 1)
                                'txtNoNPWP4.Text = cSupplier.NPWPNo.ToString.Substring(13, 3)
                                'txtNoNPWP5.Text = cSupplier.NPWPNo.ToString.Substring(17, 3)
                                txtnpwpname.Text = cSupplier.NPWPName
                                txtnpwpaddress.Text = cSupplier.NPWPAddress
                                txtNikSupplier.Text = cSupplier.NIK
                                If ddlPaymentTerm.SelectedValue = 1 Then
                                    trDay.Visible = False
                                Else
                                    trDay.Visible = True
                                End If
                                txtdays.Text = cSupplier.Days
                                txtDescription.Text = cSupplier.DescriptionSupplier
                                txtCoaSupplier.Text = cSupplier.COASupplier

                                Dim dsDataDetail As New DataSet
                                If cSupplier.RetrieveDetilSupplier(dsDataDetail, strErrorMessage) Then
                                    ViewState("Supplier_Delete.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDataDetail.Tables(1)
                                    ViewState("Supplier_Delete.dtAccount") = dtAccount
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

                                    ViewState("Supplier_Delete.dtContact") = ""
                                    Dim dtContact As DataTable = dsDataDetail.Tables(2)
                                    ViewState("Supplier_Delete.dtContact") = dtContact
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

                                    '    ViewState("Supplier_Delete.dtDelivery") = ""
                                    '    Dim dtDelivery As DataTable = dsDataDetail.Tables(3)
                                    '    ViewState("Supplier_Delete.dtDelivery") = dtDelivery
                                    '    If dtDelivery.Rows.Count = 0 Then
                                    '        dtDelivery.Rows.Add()
                                    '        GridView1.DataSource = dtDelivery
                                    '        GridView1.DataBind()
                                    '        GridView1.Rows(0).Cells(5).Visible = False
                                    '        GridView1.Rows(0).Cells(6).Visible = False
                                    '    Else
                                    '        GridView1.DataSource = dtDelivery
                                    '        GridView1.DataBind()
                                    '    End If
                                    'Else
                                    '    Throw New Exception(strErrorMessage)
                                    'End If


                                    Dim cAuditTrail As New clsPurchasing
                                    cAuditTrail.PICBySupplier = Session("Suppliername")
                                    cAuditTrail.PICDateSupplier = Date.Now
                                    cAuditTrail.PageSupplier = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                                    cAuditTrail.DescriptionSupplier = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                    If Not cAuditTrail.CreateAccessTrailSupplier(strErrorMessage) Then
                                        Throw New Exception(strErrorMessage)
                                    End If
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cSupplier As New clsPurchasing
            cSupplier.PkMsSupplier = Session("SupplierDelete.Pk")
            cSupplier.PICBySupplier = Session("UserPK")
            cSupplier.PICDateSupplier = Date.Now
            cSupplier.SupplierCode = txtSupplierCode.Text
            cSupplier.SupplierName = txtSupplierName.Text
            cSupplier.dtDetailsupplier = ViewState("Detail")
            cSupplier.Description = txtDescription.Text
            If cSupplier.CheckSupplier(strErrorMessage) Then
                If cSupplier.RemoveSupplier(strErrorMessage) Then
                    Dim cAuditTrail As New clsPurchasing
                    cAuditTrail.TypeSupplier = "Delete"
                    cAuditTrail.PICBySupplier = Session("UserPK")
                    cAuditTrail.PICDateSupplier = Date.Now
                    cAuditTrail.PageSupplier = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_Delete.aspx"
                    cAuditTrail.DescriptionSupplier = "Deleting Page " & txtSupplierCode.Text
                    If Not cAuditTrail.CreateAccessTrailSupplier(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("Supplier_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("Supplier_View.aspx")
    End Sub

    'Protected Sub rdbPaymentTerm_SelectedIndexChanged(sender As Object, e As EventArgs) Handles rdbPaymentTerm.SelectedIndexChanged
    '    If rdbPaymentTerm.SelectedValue = "2" Then
    '        txtdays.Enabled = False
    '    Else
    '        txtdays.Enabled = True
    '    End If
    'End Sub
End Class