Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class HRDCashLoan_Detail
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
                            If String.IsNullOrEmpty(Session("HRDCashLoanDetail.Pk").ToString) Then
                                Response.Redirect("HRDCashLoan_Detail.aspx")
                            End If
                            Dim PkId As String = Session("HRDCashLoanDetail.Pk")

                            GetLoanPurpose()

                            Dim cTrHRDCashBond As New ClsCashBond
                            cTrHRDCashBond.PkCashBond = PkId
                            If cTrHRDCashBond.RetrieveCashBonds(strErrorMessage) Then
                                txtCashBondNo.Text = cTrHRDCashBond.Code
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
                                cbFullPaid.Checked = cTrHRDCashBond.IsFullPaid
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

                                If lblLastApprovalStatus.Text = "Full Approved" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If

                                Dim cAuditTrail As New ClsCashBond
                                cAuditTrail.PICByCashBond = Session("UserPK")
                                cAuditTrail.PICDateCashBond = Date.Now
                                cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                                cAuditTrail.DescriptionCashBond = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If cAuditTrail.GetCheckbox_FullPaid(strErrorMessage) Then
                                    If cAuditTrail.ResultCashBond = 0 Then
                                        cbFullPaid.Visible = False
                                        labelFullPaid.Visible = False
                                    Else
                                        cbFullPaid.Visible = True
                                        labelFullPaid.Visible = True
                                    End If
                                End If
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

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As EventArgs) Handles btnBack.Click
        Response.Redirect("HRDCashLoan_View.aspx")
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
End Class