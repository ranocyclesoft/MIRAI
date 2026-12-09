Imports ClsMaxfoss
Imports System.Data
Imports System.IO


Public Class MatrixCosting_Delete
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
                            If String.IsNullOrEmpty(Session("MatrixCostingDelete.Code")) Then
                                Response.Redirect("MatrixCosting_View.aspx")
                            End If
                            Dim PkId As String = Session("MatrixCostingDelete.Code")

                            Dim cMatrix As New clsFinCon
                            cMatrix.PkMatrixCosting = PkId
                            If cMatrix.RetrieveMatrixCostingbypk(strErrorMessage) Then
                                txtCostingCode.Text = cMatrix.MatrixCode
                                txtYear.Text = cMatrix.MatrixYear
                                txtMonth.Text = cMatrix.MatrixMonth
                                hfPlant.Value = cMatrix.FkPlantMC
                                txtPlant.Text = cMatrix.BranchCodeMC
                                txtDescription.Text = cMatrix.DescHeaderMC.Replace("[newline]", Environment.NewLine)

                                Dim dsDataDetail As New DataTable
                                If cMatrix.RetrieveMatrixCostingDetail(dsDataDetail, strErrorMessage) Then

                                    ViewState("MatrixCosting.dtItem") = dsDataDetail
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


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByMC = Session("UserPK")
                            cAuditTrail.PICDateMC = Date.Now
                            cAuditTrail.PageMC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                            cAuditTrail.DescriptionMC = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailMatrixCosting(strErrorMessage) Then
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
        Response.Redirect("MatrixCosting_View.aspx")
    End Sub

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cMatrixCosting As New clsFinCon
            cMatrixCosting.PkMatrixCosting = Session("MatrixCostingDelete.Code")
            cMatrixCosting.PICByMC = Session("UserPK")
            'cMatrixCosting.PICPositionMC = Session("PkPosition")


            If cMatrixCosting.RemoveMatrixCosting(strErrorMessage) Then
                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeMC = "Delete"
                cAuditTrail.PICByMC = Session("UserPK")
                cAuditTrail.PICDateMC = Date.Now
                cAuditTrail.PageMC = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionMC = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCostingCode.Text
                If Not cAuditTrail.CreateActionTrailMatrixCosting(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("MatrixCosting_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If


        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class