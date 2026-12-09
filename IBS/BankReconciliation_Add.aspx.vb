Imports ClsMaxfoss
Imports System.Data
Imports System.IO
Imports System.Data.SqlClient


Public Class BankReconciliation_Add
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isAdd_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then

                            btnBrowsePlant.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfPlant.ClientID & "','" & txtPlant.ClientID & "')")
                            txtPlant.Attributes.Add("readonly", "readonly")

                            btnARVoucher.Attributes.Add("onclick", "javascript:return OpenPopupARVoucher('" & hfAR.ClientID & "','" & txtARCode.ClientID & "','" & txtReceivableType.ClientID & "','" & txtPaymentType.ClientID & "','" & txtTotalReceive.ClientID & "')")
                            txtARCode.Attributes.Add("readonly", "readonly")
                            txtReceivableType.Attributes.Add("readonly", "readonly")
                            txtPaymentType.Attributes.Add("readonly", "readonly")
                            txtTotalReceive.Attributes.Add("readonly", "readonly")


                            Dim cAuditTrail As New clsFinCon
                            cAuditTrail.PICByBR = Session("UserPK")
                            cAuditTrail.PICDateBR = Date.Now
                            cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_New.aspx"
                            cAuditTrail.DescriptionBR = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrailBankReconciliation(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If



                            txtTotalReceive.Text = 0
                            txtBRDate.Text = Date.Now.ToString("dd-MMM-yyyy")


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
        Response.Redirect("BankReconciliation_View.aspx")
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtARCode.Text) Then
                strErrorMessage += "AR Voucher Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPlant.Text) Then
                strErrorMessage += "Plant Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            If hfPlant.Value = "" Then
                hfPlant.Value = 0
            End If
            If hfAR.Value = "" Then
                hfAR.Value = 0
            End If


            Dim cCounter As New ClsCounter

            Dim strCode As String
            cCounter.ModuleCounter = "Bank Reconciliation"
            cCounter.FkPlant = hfPlant.Value
            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.Result
            Else
                Throw New Exception(strErrorMessage)
            End If

            Dim cBankRecon As New clsFinCon
            cBankRecon.BRCode = strCode
            cBankRecon.FkBranchBR = hfPlant.Value
            cBankRecon.FkARVoucher = hfAR.Value
            cBankRecon.TotalReceiveBR = txtTotalReceive.Text
            cBankRecon.DescHeaderBR = txtDescription.Text

            cBankRecon.PICPositionBR = Session("PkPosition")
            cBankRecon.PICByBR = Session("UserPK")
            cBankRecon.PICDateBR = Date.Now




            If cBankRecon.CreateBankReconciliation(strErrorMessage) Then

                Dim constr2 As String = ConfigurationManager.ConnectionStrings("IBSConnectionString").ConnectionString
                Dim con2 As New SqlConnection(constr2)
                Dim cmd2 As New SqlCommand
                con2.Open()
                cmd2.CommandType = CommandType.Text
                cmd2.CommandText = "update ms_counter set Counter = counter + 1 WHERE MODULE = 'Bank Reconciliation' and Fk_Plant = " + hfPlant.Value
                cmd2.Connection = con2
                cmd2.ExecuteNonQuery()

                con2.Close()

                Dim cAuditTrail As New clsFinCon
                cAuditTrail.TypeBR = "Create New"
                cAuditTrail.PICByBR = Session("UserPK")
                cAuditTrail.PICDateBR = Date.Now
                cAuditTrail.PageBR = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx"
                cAuditTrail.DescriptionBR = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtBRCode.Text
                If Not cAuditTrail.CreateActionTrailBankReconciliation(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("BankReconciliation_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtTotalReceive_TextChanged(sender As Object, e As EventArgs) Handles txtTotalReceive.TextChanged
        txtTotalReceive.Text = FormatNumber(txtTotalReceive.Text, 2)
    End Sub


End Class