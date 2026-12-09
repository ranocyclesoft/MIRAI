Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Public Class CompanyInfo_Delete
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
                            If String.IsNullOrEmpty(Session("CompanyInfoDelete.Pk").ToString) Then
                                Response.Redirect("CompanyInfo_View.aspx")
                            End If
                            Dim PkId As String = Session("CompanyInfoDelete.Pk")

                            Dim cBranch As New ClsCompro
                            cBranch.Pk = PkId
                            If cBranch.RetrieveCompros(strErrorMessage) Then
                                txtname.Text = cBranch.ComproName
                                txtaddress1.Text = cBranch.Address1
                                txtAddress2.Text = cBranch.Address2
                                txtrt.Text = cBranch.RT
                                txtrw.Text = cBranch.RW
                                txtzipcode.Text = cBranch.ZipCode
                                txtphone.Text = cBranch.Phone
                                txtfax.Text = cBranch.Fax
                                txtemail.Text = cBranch.Email
                                txtNoNPWP.Text = cBranch.NPWPNo.ToString.Substring(0, 2)
                                txtNoNPWP1.Text = cBranch.NPWPNo.ToString.Substring(3, 3)
                                txtNoNPWP2.Text = cBranch.NPWPNo.ToString.Substring(7, 3)
                                txtNoNPWP3.Text = cBranch.NPWPNo.ToString.Substring(11, 1)
                                txtNoNPWP4.Text = cBranch.NPWPNo.ToString.Substring(13, 3)
                                txtNoNPWP5.Text = cBranch.NPWPNo.ToString.Substring(17, 3)
                                txtnpwpdate.Text = cBranch.NPWPDate
                                txtvatsign.Text = cBranch.NPWPSigning
                                txttaxno.Text = cBranch.TaxNo

                                Dim dsDetil As New DataSet
                                If cBranch.RetrieveDetilCompro(dsDetil, strErrorMessage) Then
                                    ViewState("CompanyInfo_Delete.dtAccount") = ""
                                    Dim dtAccount As DataTable = dsDetil.Tables(0)
                                    gvAccNo.DataSource = dtAccount
                                    gvAccNo.DataBind()
                                    ViewState("CompanyInfo_Delete.dtAccount") = dtAccount
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New ClsCompro
                            cAuditTrail.PICBy = Session("UserPK")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("CompanyInfo_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            Dim cCustCat As New ClsCompro
            cCustCat.Pk = Session("CompanyInfoDelete.Pk")
            cCustCat.PICBy = Session("UserPK")
            cCustCat.PICDate = Date.Now
            cCustCat.ComproName = txtname.Text
            If cCustCat.CheckCompro(strErrorMessage) Then
                If cCustCat.RemoveCompro(strErrorMessage) Then
                    Dim cAuditTrail As New ClsCompro
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PICBy = Session("UserPK")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                    cAuditTrail.Description = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtname.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If

                    Response.Redirect("CompanyInfo_View.aspx")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class