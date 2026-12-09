Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Public Class PurchaseRequest_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("PurchaseRequestDelete.Code")) Then
                                Response.Redirect("PurchaseRequest_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchaseRequestDelete.Code")

                            Dim cPurchaseRequest As New clsPurchasing
                            cPurchaseRequest.Pk_MsPurchaseRequest = PkId
                            If cPurchaseRequest.RetrievePurchaseRequestbypk(strErrorMessage) Then
                                txtPRCode.Text = cPurchaseRequest.PurchaseRequestCode
                                txtPRDate.Text = cPurchaseRequest.PurchaseRequestDate.ToString("dd-MMM-yyyy")
                                hfEmployee.Value = cPurchaseRequest.FkEmployee
                                hfDepartment.Value = cPurchaseRequest.FkDepartment
                                txtDescription.Text = cPurchaseRequest.DescriptionPurchaseRequest.Replace("[newline]", Environment.NewLine)
                                txtRequestor.Text = cPurchaseRequest.EmployeeName
                                txtDepartment.Text = cPurchaseRequest.DepartmentName


                                Dim dsDataDetail As New DataTable
                                If cPurchaseRequest.RetrievePurchaseRequestDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("dtAccount") = dsDataDetail
                                    If dsDataDetail.Rows.Count = 0 Then
                                        dsDataDetail.Rows.Add()
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                        
                                    Else
                                        gvItem.DataSource = dsDataDetail
                                        gvItem.DataBind()
                                    End If
                                End If
                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New clsPurchasing
                            cAuditTrail.PICByPurchaseRequest = Session("UserPK")
                            cAuditTrail.PICDatePurchaseRequest = Date.Now
                            cAuditTrail.PagePurchaseRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionPR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailPurchaseRequest(strErrorMessage) Then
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
        Response.Redirect("PurchaseRequest_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cPurchaseRequest As New clsPurchasing
            cPurchaseRequest.Pk_MsPurchaseRequest = Session("PurchaseRequestDelete.Code")
            cPurchaseRequest.PICByPurchaseRequest = Session("UserPK")
            cPurchaseRequest.PICPositionPR = Session("PkPosition")


            If cPurchaseRequest.RemovePurchaseRequest(strErrorMessage) Then
                Dim cAuditTrail As New clsPurchasing
                cAuditTrail.TypePurchaseRequest = "Delete"
                cAuditTrail.PICByPurchaseRequest = Session("UserPK")
                cAuditTrail.PICDatePurchaseRequest = Date.Now
                cAuditTrail.PagePurchaseRequest = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionPR = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtPRCode.Text
                If Not cAuditTrail.CreateActionTrailPurchaseRequest(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseRequest_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class