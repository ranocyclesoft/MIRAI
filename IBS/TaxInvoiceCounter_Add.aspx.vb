Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class TaxInvoiceCounter_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0).ToString & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            'btnBrowseBank.Attributes.Add("onclick", "javascript:return OpenPopupBank('" & hfBank.ClientID & "','" & txtbank.ClientID & "')")
                            'txtbank.Attributes.Add("readonly", "readonly")

                            'btnBrowseName.Attributes.Add("onclick", "javascript:return OpenPopupEmployeeNew('" & hfName.ClientID & "','" & txtnamecontact.ClientID & "')")
                            'txtnamecontact.Attributes.Add("readonly", "readonly")


                            Dim cAuditTrail As New ClsCounter
                            cAuditTrail.PICByTaxCounter = Session("BranchPK")
                            cAuditTrail.PICDateTaxCounter = Date.Now
                            cAuditTrail.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionTaxCounter = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailTaxCounter(strErrorMessage) Then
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
        Response.Redirect("TaxInvoiceCounter_View.aspx")
    End Sub

    Protected Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtno.Text) Then
                strErrorMessage += "Tax Invoice No Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCode.Text) Then
                strErrorMessage += "Tax Invoice No Start Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtName.Text) Then
                strErrorMessage += "Tax Invoice No End Must Be Filled In.<br />"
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
            cTaxCounter.TaxCounterCode = txtno.Text
            cTaxCounter.TaxCounterStart = txtCode.Text
            cTaxCounter.TaxCounterEnd = txtName.Text
            cTaxCounter.StartDateCounter = txtstart.Text
            cTaxCounter.EndDateCounter = txtend.Text
            cTaxCounter.TaxCounterNo = txtconter.Text
            cTaxCounter.PICByTaxCounter = Session("UserPK")
            cTaxCounter.PICDateTaxCounter = Date.Now
            If cTaxCounter.CheckConflicted(strErrorMessage) Then
                If cTaxCounter.ResultTaxCounter = 0 Then
                    If cTaxCounter.SaveTaxCounter(strErrorMessage) Then
                        Dim cAuditTrail As New ClsCounter
                        cAuditTrail.TypeTaxCounter = "Create New"
                        cAuditTrail.PICByTaxCounter = Session("UserPK")
                        cAuditTrail.PICDateTaxCounter = Date.Now
                        cAuditTrail.PageTaxCounter = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                        cAuditTrail.DescriptionTaxCounter = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCode.Text
                        If Not cAuditTrail.CreateActionTrailTaxCounter(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Response.Redirect("TaxInvoiceCounter_View.aspx")
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                End If
            Else
                Throw New Exception("Tax Counter Start Date or Finish Date Conflicted.")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtCode_TextChanged(sender As Object, e As EventArgs) Handles txtCode.TextChanged
        txtconter.Text = txtCode.Text
    End Sub
End Class