Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient

Partial Public Class HRDCashLoanApproval_Detail
    Inherits System.Web.UI.Page
    'Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isView_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            If String.IsNullOrEmpty(Session("HRDCashLoanApproval_Detail.Pk")) Then
                                Response.Redirect("HRDCashLoanApproval_Detail.Pk")
                            End If
                            Dim PkId As String = Session("HRDCashLoanApproval_Detail.Pk")

                            GetLoanPurpose()

                            Dim cTrHRDCashBond As New ClsCashBond
                            cTrHRDCashBond.PkCashBond = PkId
                            If cTrHRDCashBond.RetrieveCashBonds(strErrorMessage) Then
                                txtCashBondNo.Text = cTrHRDCashBond.Code
                                hfCode.Value = cTrHRDCashBond.FkCreatorEmp
                                txtCreateDate.Text = cTrHRDCashBond.DateCashLoan.ToString("dd-MMM-yyyy")
                                txtCode.Text = cTrHRDCashBond.NikCashLoan
                                txtCreatorName.Text = cTrHRDCashBond.NameCashLoan
                                hfDept.Value = cTrHRDCashBond.FkCreatorDept
                                txtCreatorDept.Text = cTrHRDCashBond.DepartmentNameCashBond
                                hfPosition.Value = cTrHRDCashBond.FkCreatorPosition
                                txtCreatorPosition.Text = cTrHRDCashBond.PositionNameCashBond
                                ddPurposeLoan.SelectedValue = cTrHRDCashBond.LoanPurpose
                                txtPrevLoan.Text = FormatNumber(cTrHRDCashBond.PreviousLoan, 0)
                                txtLoanNeeded.Text = FormatNumber(cTrHRDCashBond.LoanNeeded, 0)
                                txtMonthRequested.Text = cTrHRDCashBond.LoanMonth
                                cbDeductSalary.Checked = cTrHRDCashBond.DeductSalary

                                '---------- DETAIL ----------
                                Try
                                    Dim strConnString As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                                    Using con As New SqlConnection(strConnString)
                                        Using cmd As New SqlCommand()
                                            cmd.Parameters.Add("@Pk", SqlDbType.VarChar, 50).Value = cTrHRDCashBond.PkCashBond
                                            cmd.CommandType = CommandType.Text
                                            cmd.CommandText = "exec HRD_CashBond_RetrieveByPk_Detail @Pk"
                                            cmd.Connection = con
                                            con.Open()
                                            gvEmployee.DataSource = Nothing
                                            gvEmployee.DataBind()
                                            gvEmployee.DataSource = cmd.ExecuteReader()
                                            gvEmployee.DataBind()
                                            con.Close()
                                        End Using
                                    End Using

                                Catch ex As Exception
                                    cvErrorMessage.IsValid = False
                                    cvErrorMessage.ErrorMessage = ex.Message
                                End Try


                                lblCreatedBy.Text = cTrHRDCashBond.CreatorBy
                                lblLastApprovedBy.Text = cTrHRDCashBond.LastEditorBy
                                lblLastApprovalDate.Text = cTrHRDCashBond.LastEditorDate
                                lblApprovalRemarks.Text = cTrHRDCashBond.ApprovalRemarks
                                lblLastApprovalStatus.Text = cTrHRDCashBond.ApprovalStatus

                                If String.IsNullOrEmpty(cTrHRDCashBond.ApprovalRemarks) Then
                                    lblApprovalRemarks.Text = ""
                                Else
                                    lblApprovalRemarks.Text = cTrHRDCashBond.ApprovalRemarks.Replace("[newline]", Environment.NewLine)
                                End If
                                If cTrHRDCashBond.ApprovalStatus = "Full Approved" Or cTrHRDCashBond.ApprovalStatus = "Rejected" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If

                                Dim cAuditTrail As New ClsCashBond
                                cAuditTrail.PICByCashBond = Session("UserPK")
                                cAuditTrail.PICDateCashBond = Date.Now
                                cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionCashBond = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrailCashBond(strErrorMessage) Then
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("HRDCashLoanApproval_View.aspx")
    End Sub
    Private Sub GetLoanPurpose()

        Try
            Dim conGetLoanPurpose As New SqlConnection(ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString)
            Dim cmdGetLoanPurpose As New SqlCommand("EXEC HRD_GetLoanPurpose", conGetLoanPurpose)
            Dim sdaGetLoanPurpose As New SqlDataAdapter(cmdGetLoanPurpose)
            Dim dtGetLoanPurpose As New DataTable()
            sdaGetLoanPurpose.Fill(dtGetLoanPurpose)
            ddPurposeLoan.DataSource = dtGetLoanPurpose
            ddPurposeLoan.DataTextField = "LoanPurpose"
            ddPurposeLoan.DataValueField = "LoanPurpose"
            ddPurposeLoan.DataBind()
            conGetLoanPurpose.Close()

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try

    End Sub
    Protected Sub btnApprove_Click(sender As Object, e As EventArgs) Handles btnApprove.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.PkCashBond = Session("HRDCashLoanApproval_Detail.Pk")
            cTrHRDCashBond.ApprovalRemarks = "Approved By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cTrHRDCashBond.FkPICByEditorCashLoan = Session("UserPK")
            'cPurchaseRequest.PICDateCashBond = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cTrHRDCashBond.EditorPositionCL = Session("PkPosition")
            If cTrHRDCashBond.ApproveCashLoan(strErrorMessage) Then
                Dim cAuditTrail As New ClsCashBond
                cAuditTrail.TypeCashBond = "Approval Approve"
                cAuditTrail.PICByCashBond = Session("UserPK")
                cAuditTrail.PICDateCashBond = Date.Now
                cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionCashBond = "Approve " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCashBondNo.Text
                If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDCashLoanApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnPending_Click(sender As Object, e As EventArgs) Handles btnPending.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.PkCashBond = Session("HRDCashLoanApproval_Detail.Pk")
            cTrHRDCashBond.ApprovalRemarks = "Pending By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cTrHRDCashBond.FkPICByEditorCashLoan = Session("UserPK")
            'cPurchaseRequest.PICDateCashBond = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cTrHRDCashBond.EditorPositionCL = Session("PkPosition")
            If cTrHRDCashBond.PendingCashLoan(strErrorMessage) Then
                Dim cAuditTrail As New ClsCashBond
                cAuditTrail.TypeCashBond = "Approval Pending"
                cAuditTrail.PICByCashBond = Session("UserPK")
                cAuditTrail.PICDateCashBond = Date.Now
                cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionCashBond = "Pending " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCashBondNo.Text
                If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDCashLoanApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btReject_Click(sender As Object, e As EventArgs) Handles btReject.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtApprovalRemarks.Text) Then
                strErrorMessage += "Remarks Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cTrHRDCashBond As New ClsCashBond
            cTrHRDCashBond.PkCashBond = Session("HRDCashLoanApproval_Detail.Pk")
            cTrHRDCashBond.ApprovalRemarks = "Reject By " & Session("Username") & " : " & txtApprovalRemarks.Text.Replace(Environment.NewLine, "[newline]")
            cTrHRDCashBond.FkPICByEditorCashLoan = Session("UserPK")
            'cPurchaseRequest.PICDateCashBond = Date.Now
            'cPurchaseRequest.PICBranch = Session("BranchId")
            cTrHRDCashBond.EditorPositionCL = Session("PositionId")
            If cTrHRDCashBond.RejectCashLoan(strErrorMessage) Then
                Dim cAuditTrail As New ClsCashBond
                cAuditTrail.TypeCashBond = "Approval Reject"
                cAuditTrail.PICByCashBond = Session("UserPK")
                cAuditTrail.PICDateCashBond = Date.Now
                cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.DescriptionCashBond = "Reject " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtCashBondNo.Text
                If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDCashLoanApproval_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
    Protected Sub gvEmployee_SelectedIndexChanging(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewSelectEventArgs) Handles gvEmployee.SelectedIndexChanging
        Try
            gvEmployee.SelectedIndex = e.NewSelectedIndex
            Session("HRDCashLoanApproval_Detail.Pk") = ""
            Session("HRDCashLoanApproval_Detail.Pk") = gvEmployee.SelectedDataKey.Item(0)

            Response.Redirect("HRDCashLoanApproval_Detail.aspx")
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub
End Class