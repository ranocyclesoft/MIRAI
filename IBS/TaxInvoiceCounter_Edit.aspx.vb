Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class TaxInvoiceCounter_Edit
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
                            'btnBrowseBank.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBank.ClientID & "','" & txtbank.ClientID & "')")
                            'txtbank.Attributes.Add("readonly", "readonly")

                            'btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfName.ClientID & "','" & txtnamecontact.ClientID & "')")
                            'txtnamecontact.Attributes.Add("readonly", "readonly")

                            If String.IsNullOrEmpty(Session("TaxInvoiceCounterEdit.Pk").ToString) Then
                                Response.Redirect("TaxInvoiceCounter_View.aspx")
                            End If

                            Dim PkId As String = Session("TaxInvoiceCounterEdit.Pk")

                            Dim cTaxCounter As New ClsCounter
                            cTaxCounter.PkTaxCounter = PkId
                            If cTaxCounter.RetrieveTaxCounters(strErrorMessage) Then
                                txtno.Text = cTaxCounter.TaxCounterCode
                                txtCode.Text = cTaxCounter.TaxCounterStart
                                txtName.Text = cTaxCounter.TaxCounterEnd
                                txtstart.Text = cTaxCounter.StartDateCounter.ToString("dd-MMM-yyyy")
                                txtend.Text = cTaxCounter.EndDateCounter.ToString("dd-MMM-yyyy")
                                txtconter.Text = cTaxCounter.TaxCounterNo
                            End If
                        End If
                        Dim cAuditTrail As New ClsCounter
                        cAuditTrail.PICByTaxCounter = Session("BranchPK")
                        cAuditTrail.PICDateTaxCounter = Date.Now
                        cAuditTrail.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionTaxCounter = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                        If Not cAuditTrail.CreateAccessTrailTaxCounter(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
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
        Response.Redirect("TaxInvoiceCounter_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtno.Text) Then
                strErrorMessage += "Tax Invoice No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Tax Invoice Start No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Tax Invoice End No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtstart.Text) Then
                strErrorMessage += "Start Date Tax Invoice Counter Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtend.Text) Then
                strErrorMessage += "End Date Tax Invoice Counter Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTaxCounter As New ClsCounter
            cTaxCounter.PkTaxCounter = Session("TaxInvoiceCounterEdit.Pk")
            cTaxCounter.TaxCounterCode = txtno.Text
            cTaxCounter.TaxCounterStart = txtCode.Text
            cTaxCounter.TaxCounterEnd = txtName.Text
            cTaxCounter.StartDateCounter = txtstart.Text
            cTaxCounter.EndDateCounter = txtend.Text
            cTaxCounter.PICByTaxCounter = Session("UserPK")
            cTaxCounter.PICDateTaxCounter = Date.Now
            cTaxCounter.TaxCounterNo = txtconter.Text
            'If cBranch.CheckBranch(strErrorMessage) Then
            '    If cBranch.Result = 0 Then
            If cTaxCounter.EditTaxCounter(strErrorMessage) Then
                Dim cAuditTrail As New ClsCounter
                cAuditTrail.TypeTaxCounter = "Edit"
                cAuditTrail.PICByTaxCounter = Session("UserPK")
                cAuditTrail.PICDateTaxCounter = Date.Now
                cAuditTrail.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionTaxCounter = "Edit Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                If Not cAuditTrail.CreateActionTrailTaxCounter(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Response.Redirect("TaxInvoiceCounter_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
            '    End If
            'End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtCode_TextChanged(sender As Object, e As EventArgs) Handles txtCode.TextChanged
        txtconter.Text = txtCode.Text
    End Sub
End Class