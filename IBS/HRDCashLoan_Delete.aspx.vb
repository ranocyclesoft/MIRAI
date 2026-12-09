Imports System.Data
Imports System.IO
Imports ClsMaxfoss
Imports System.Data.SqlClient
Public Class HRDCashLoan_Delete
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
                            If String.IsNullOrEmpty(Session("HRDCashLoanDelete.Pk").ToString) Then
                                Response.Redirect("HRDCashLoan_Delete.aspx")
                            End If
                            Dim PkId As String = Session("HRDCashLoanDelete.Pk")

                            GetLoanPurpose()

                            Dim cTrHRDCashBond As New ClsCashBond
                            cTrHRDCashBond.PkCashBond = PkId
                            If cTrHRDCashBond.RetrieveCashBonds(strErrorMessage) Then
                                txtNo.Text = cTrHRDCashBond.Code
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
                                'lblCreatedBy.Text = cVehicle.CreatorByMutasion
                                'lblLastApprovalStatus.Text = cVehicle.ApprovalStatusMutasion
                                'If lblLastApprovalStatus.Text <> "Open Submit" Then
                                '    lblLastApprovedBy.Text = cVehicle.ApprovalNameMutasion
                                '    lblLastApprovalDate.Text = cVehicle.LastEditorDateMutasion
                                'End If
                                'lblPICName.Text = cVehicle.FullNameMutasion
                                'If String.IsNullOrEmpty(cVehicle.ApprovalRemaksMutasion) Then
                                '    lblApprovalRemarks.Text = ""
                                'Else
                                '    lblApprovalRemarks.Text = cVehicle.ApprovalRemaksMutasion.Replace("[newline]", Environment.NewLine)
                                'End If
                                'If cVehicle.ApprovalStatusMutasion = "Full Approved" Or cVehicle.ApprovalStatusMutasion = "Rejected" Then
                                '    lblFinishWorflow.Text = "Yes"
                                'Else
                                '    lblFinishWorflow.Text = "No"
                                'End If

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

    Protected Sub BtnDelete_Click(sender As Object, e As EventArgs) Handles BtnDelete.Click
        Try
            Dim cVehicle As New ClsCashBond
            cVehicle.PkCashBond = Session("HRDCashLoanDelete.Pk")
            cVehicle.PICByCashBond = Session("UserPK")
            cVehicle.PICDateCashBond = Date.Now
            cVehicle.Code = txtNo.Text
            'If cVehicle.CheckShift(strErrorMessage) Then
            If cVehicle.DeleteCashBond(strErrorMessage) Then
                Dim cAuditTrail As New ClsCashBond
                cAuditTrail.TypeCashBond = "Delete"
                cAuditTrail.PICByCashBond = Session("UserPK")
                cAuditTrail.PICDateCashBond = Date.Now
                cAuditTrail.PageCashBond = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionCashBond = "Deleting Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtNo.Text
                If Not cAuditTrail.CreateActionTrailCashBond(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("HRDCashLoan_View.aspx")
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